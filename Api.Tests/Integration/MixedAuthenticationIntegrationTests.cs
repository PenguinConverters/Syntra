using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Runs one API that accepts two ways at once - Windows for people, the SQL Server login of a
/// scheduled job - against SQL Server LocalDB, and verifies that each request runs as the
/// caller it presented and never as the other. The fixture is ignored when no LocalDB instance
/// is reachable, the host is not Windows, or the instance does not accept SQL Server
/// authentication.
/// </summary>
[TestFixture]
[Category("Integration")]
public class MixedAuthenticationIntegrationTests
{
    #region Constants

    /// <summary>
    /// Connection string of the LocalDB instance, without a database.
    /// </summary>
    private const string ServerConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=60;Encrypt=false";

    #endregion

    #region Fields

    /// <summary>
    /// Name of the database created for this fixture.
    /// </summary>
    private string _databaseName = string.Empty;

    /// <summary>
    /// Name of the SQL Server login of the scheduled job.
    /// </summary>
    private readonly string _login = "syntra_job_" + Guid.NewGuid().ToString("N")[..8];

    /// <summary>
    /// Password of the login.
    /// </summary>
    private readonly string _password = "Sy:" + Guid.NewGuid().ToString("N") + "!ä";

    /// <summary>
    /// Name of the Windows account of the test process, the person.
    /// </summary>
    private string _windowsName = string.Empty;

    /// <summary>
    /// The hosted API.
    /// </summary>
    private ApiFactory? _factory;

    /// <summary>
    /// Client of the hosted API, without credentials of its own.
    /// </summary>
    private HttpClient _client = new HttpClient();

    #endregion

    #region Methods

    /// <summary>
    /// Creates the database, its objects, the login and the hosted API.
    /// </summary>
    [OneTimeSetUp]
    public void CreateDatabase()
    {
        if (!OperatingSystem.IsWindows())
            Assert.Ignore("The fixture needs Windows.");

        _windowsName = WindowsIdentity.GetCurrent().Name;
        _databaseName = "SyntraApiMixedTests_" + Guid.NewGuid().ToString("N");

        try
        {
            using SqlConnection connection = new SqlConnection(ServerConnectionString);
            connection.Open();

            if (Scalar<int>(connection, "SELECT CAST(SERVERPROPERTY('IsIntegratedSecurityOnly') As INT);") == 1)
                Assert.Ignore("The LocalDB instance does not accept SQL Server authentication.");

            Execute(connection, $"CREATE DATABASE [{_databaseName}];");
            Execute(connection, $"CREATE LOGIN [{_login}] WITH PASSWORD = N'{_password}', CHECK_POLICY = OFF, DEFAULT_DATABASE = [{_databaseName}];");
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or PlatformNotSupportedException)
        {
            Assert.Ignore($"SQL Server LocalDB is not available: {ex.Message}");
        }

        using (SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName))
        {
            connection.Open();

            foreach (string batch in SampleDatabase.Batches)
                Execute(connection, batch);

            Execute(connection, $"CREATE USER [{_login}] FOR LOGIN [{_login}];");
            Execute(connection, $"GRANT SELECT ON SCHEMA::dbo TO [{_login}];");
        }

        _factory = new ApiFactory(@"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Database=" + _databaseName);
        _factory.Settings["Authentication:Modes:0"] = "Negotiate";
        _factory.Settings["Authentication:Modes:1"] = "Basic";
        _factory.ClientOptions.BaseAddress = new Uri("https://localhost");
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Disposes the hosted API, drops the database and the login.
    /// </summary>
    [OneTimeTearDown]
    public void DropDatabase()
    {
        _client.Dispose();
        _factory?.Dispose();

        if (_factory is null)
            return;

        SqlConnection.ClearAllPools();

        using SqlConnection connection = new SqlConnection(ServerConnectionString);
        connection.Open();
        Execute(connection,
            $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_databaseName}];");
        Execute(connection, $"IF SUSER_ID(N'{_login}') IS NOT NULL DROP LOGIN [{_login}];");
    }

    /// <summary>
    /// A request without an Authorization header runs as the Windows account, one with a Basic
    /// header as the SQL Server login, on the same API.
    /// </summary>
    /// <param name="basic">Whether the request carries the login.</param>
    [TestCase(false)]
    [TestCase(true)]
    public async Task Get_EachWay_RunsAsItsCaller(bool basic)
    {
        //Arrange
        string expected = basic ? _login : _windowsName;

        //Act
        string login = await LoginOfAsync(basic);

        //Assert
        Assert.That(login, Is.EqualTo(expected).IgnoreCase);
    }

    /// <summary>
    /// Many requests of both ways at once each run as the caller that sent them.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_BothWaysAtOnce_EachRunsAsItsCaller()
    {
        //Arrange
        bool[] callers = Enumerable.Range(0, 60).Select(index => index % 2 == 0).ToArray();

        //Act
        string[] logins = await Task.WhenAll(callers.Select(LoginOfAsync));

        //Assert
        Assert.Multiple(() =>
        {
            for (int index = 0; index < callers.Length; index++)
                Assert.That(logins[index], Is.EqualTo(callers[index] ? _login : _windowsName).IgnoreCase);
        });
    }

    /// <summary>
    /// A physical connection opened for one way is never handed to the other: the Windows
    /// sessions and the sessions of the login come from pools of their own.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Open_BothWaysInterleaved_NoPhysicalConnectionServesBoth()
    {
        //Arrange
        IServiceProvider services = _factory!.Services;
        KerberosDelegationConnectionFactory windows = services.GetRequiredService<KerberosDelegationConnectionFactory>();
        SqlLoginConnectionFactory sqlLogin = services.GetRequiredService<SqlLoginConnectionFactory>();
        ClaimsPrincipal person = new ClaimsPrincipal(WindowsIdentity.GetCurrent());
        ClaimsPrincipal job = new ClaimsPrincipal(new SqlLoginIdentity(_login, _password));
        ConcurrentDictionary<Guid, ConcurrentBag<string>> loginsByConnection = new ConcurrentDictionary<Guid, ConcurrentBag<string>>();
        int opened = 0;

        //Act
        await Parallel.ForEachAsync(Enumerable.Range(0, 200), new ParallelOptions { MaxDegreeOfParallelism = 8 }, async (index, cancellationToken) =>
        {
            ISqlConnectionFactory factory = index % 2 == 0 ? windows : sqlLogin;
            await using SqlConnection connection = await factory.OpenAsync(index % 2 == 0 ? person : job, true, cancellationToken);
            await using SqlCommand command = new SqlCommand("SELECT SUSER_SNAME();", connection);
            string login = (string)(await command.ExecuteScalarAsync(cancellationToken))!;

            loginsByConnection.GetOrAdd(connection.ClientConnectionId, _ => new ConcurrentBag<string>()).Add(login);
            Interlocked.Increment(ref opened);
        });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(loginsByConnection.Values.Select(logins => logins.Distinct(StringComparer.OrdinalIgnoreCase).Count()), Is.All.EqualTo(1));
            Assert.That(opened, Is.GreaterThan(loginsByConnection.Count * 2), "The pools were not reused.");
        });
    }

    /// <summary>
    /// A wrong password is answered with status 401 and the Basic challenge; it is never retried
    /// as the Windows account the request also comes from.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WrongPassword_IsUnauthorizedAndNeverWindows()
    {
        //Arrange
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/VW_S1Session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Encode(_login + ":wrong"));

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), body);
            Assert.That(body, Does.Not.Contain(_windowsName));
            Assert.That(response.Headers.WwwAuthenticate.Select(header => header.Scheme), Is.EqualTo(new[] { "Basic" }));
        });
    }

    /// <summary>
    /// A bearer token where Entra is not enabled is refused, never served as the Windows account,
    /// and the answer names the ways that are enabled, Basic among the challenges.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_BearerWhileEntraIsOff_IsUnauthorizedWithTheInstruction()
    {
        //Arrange
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/VW_S1Session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJub25lIn0.e30.");

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        string message = JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("message").GetString()!;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), body);
            Assert.That(body, Does.Not.Contain(_windowsName));
            Assert.That(message, Does.Contain("Windows (Negotiate)").And.Contain("Authorization: Basic"));
            Assert.That(response.Headers.WwwAuthenticate.Select(header => header.Scheme), Does.Contain("Basic"));
        });
    }

    /// <summary>
    /// Reads the login of the session a request runs on.
    /// </summary>
    /// <param name="basic">Whether the request carries the SQL Server login; otherwise it carries no header.</param>
    /// <returns>The login.</returns>
    private async Task<string> LoginOfAsync(bool basic)
    {
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/VW_S1Session");

        if (basic)
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Encode(_login + ":" + _password));

        using HttpResponseMessage response = await _client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);

        return JsonDocument.Parse(body).RootElement.GetProperty("value")[0].GetProperty("Login").GetString()!;
    }

    /// <summary>
    /// Encodes Basic credentials.
    /// </summary>
    /// <param name="credentials">The <c>user:password</c> text.</param>
    /// <returns>The Base64 parameter of the header.</returns>
    private static string Encode(string credentials)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
    }

    /// <summary>
    /// Reads one value on a connection.
    /// </summary>
    /// <typeparam name="T">Type of the value.</typeparam>
    /// <param name="connection">The connection.</param>
    /// <param name="sql">The query.</param>
    /// <returns>The value.</returns>
    private static T Scalar<T>(SqlConnection connection, string sql)
    {
        using SqlCommand command = new SqlCommand(sql, connection);
        return (T)command.ExecuteScalar()!;
    }

    /// <summary>
    /// Executes a statement on a connection.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="sql">The statement.</param>
    private static void Execute(SqlConnection connection, string sql)
    {
        using SqlCommand command = new SqlCommand(sql, connection) { CommandTimeout = 120 };
        command.ExecuteNonQuery();
    }

    #endregion
}
