using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Runs the API against a SQL Server LocalDB database with callers that sign in with the user
/// name and password of a SQL Server login, and verifies what each caller may do. The fixture is
/// ignored when no LocalDB instance is reachable, the host is not Windows, or the instance does
/// not accept SQL Server authentication.
/// </summary>
[TestFixture]
[Category("Integration")]
public class SqlLoginIntegrationTests
{
    #region Constants

    /// <summary>
    /// Connection string of the LocalDB instance, without a database.
    /// </summary>
    private const string ServerConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=60;Encrypt=false";

    /// <summary>
    /// Number of rows in the sample table.
    /// </summary>
    private const int SampleRows = 250;

    /// <summary>
    /// Number of seconds a pooled connection and an accepted credential are kept.
    /// </summary>
    private const int LifetimeSeconds = 2;

    #endregion

    #region Fields

    /// <summary>
    /// Name of the database created for this fixture.
    /// </summary>
    private string _databaseName = string.Empty;

    /// <summary>
    /// Suffix that makes the logins of this run unique on the instance.
    /// </summary>
    private readonly string _suffix = Guid.NewGuid().ToString("N")[..8];

    /// <summary>
    /// Login that may read every object of the schema and execute nothing.
    /// </summary>
    private Login _reader = new Login(string.Empty, string.Empty);

    /// <summary>
    /// Login that may read every object of the schema and execute every procedure.
    /// </summary>
    private Login _writer = new Login(string.Empty, string.Empty);

    /// <summary>
    /// Login whose password and state the tests change.
    /// </summary>
    private Login _rotated = new Login(string.Empty, string.Empty);

    /// <summary>
    /// The hosted API.
    /// </summary>
    private SqlLoginApiFactory? _factory;

    /// <summary>
    /// Client of the hosted API, without credentials of its own.
    /// </summary>
    private HttpClient _client = new HttpClient();

    #endregion

    #region Methods

    /// <summary>
    /// Creates the database, its objects, the logins and the hosted API.
    /// </summary>
    [OneTimeSetUp]
    public void CreateDatabase()
    {
        if (!OperatingSystem.IsWindows())
            Assert.Ignore("The fixture needs Windows.");

        _databaseName = "SyntraApiSqlLoginTests_" + Guid.NewGuid().ToString("N");
        _reader = new Login("syntra_reader_" + _suffix, NewPassword());
        _writer = new Login("syntra_writer_" + _suffix, NewPassword());
        _rotated = new Login("syntra_rotated_" + _suffix, NewPassword());

        try
        {
            using SqlConnection connection = new SqlConnection(ServerConnectionString);
            connection.Open();

            if (Scalar<int>(connection, "SELECT CAST(SERVERPROPERTY('IsIntegratedSecurityOnly') As INT);") == 1)
                Assert.Ignore("The LocalDB instance does not accept SQL Server authentication.");

            Execute(connection, $"CREATE DATABASE [{_databaseName}];");

            foreach (Login login in new[] { _reader, _writer, _rotated })
                Execute(connection, $"CREATE LOGIN [{login.Name}] WITH PASSWORD = N'{login.Password}', CHECK_POLICY = OFF, DEFAULT_DATABASE = [{_databaseName}];");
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

            foreach (Login login in new[] { _reader, _writer, _rotated })
            {
                Execute(connection, $"CREATE USER [{login.Name}] FOR LOGIN [{login.Name}];");
                Execute(connection, $"GRANT SELECT ON SCHEMA::dbo TO [{login.Name}];");
            }

            Execute(connection, $"GRANT EXECUTE ON SCHEMA::dbo TO [{_writer.Name}];");
        }

        _factory = new SqlLoginApiFactory(
            @"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Database=" + _databaseName, LifetimeSeconds);
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Disposes the hosted API, drops the database and the logins.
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

        foreach (Login login in new[] { _reader, _writer, _rotated })
            Execute(connection, $"IF SUSER_ID(N'{login.Name}') IS NOT NULL DROP LOGIN [{login.Name}];");
    }

    /// <summary>
    /// A request without credentials is challenged for them.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithoutCredentials_IsChallenged()
    {
        //Arrange
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/S1Sample");

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(response.Headers.WwwAuthenticate.ToString(), Is.EqualTo("Basic realm=\"Syntra\", charset=\"UTF-8\""));
        });
    }

    /// <summary>
    /// Credentials the database does not accept are refused, also for a login whose correct
    /// password has a pooled session open.
    /// </summary>
    /// <param name="credentials">Which credentials are sent.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("wrong password")]
    [TestCase("unknown login")]
    [TestCase("empty password")]
    [TestCase("no colon")]
    [TestCase("not base64")]
    public async Task Get_WithCredentialsTheDatabaseRefuses_IsUnauthorized(string credentials)
    {
        //Arrange
        await GetJsonAsync("api/VW_S1Session", _reader);
        string parameter = credentials switch
        {
            "wrong password" => Encode(_reader.Name + ":" + _reader.Password + "x"),
            "unknown login" => Encode("syntra_nobody_" + _suffix + ":" + _reader.Password),
            "empty password" => Encode(_reader.Name + ":"),
            "no colon" => Encode(_reader.Name),
            _ => "%%%"
        };
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/VW_S1Session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", parameter);

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    /// <summary>
    /// Credentials sent over an unencrypted request are refused, even when they are right.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_OverHttp_IsRefused()
    {
        //Arrange
        using HttpRequestMessage request = Request(HttpMethod.Get, "http://localhost/api/VW_S1Session", _reader);

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    /// <summary>
    /// Every session belongs to the login that made the request, also when two logins call at
    /// once through a small pool.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_TwoLoginsAtOnce_EachRunsAsItself()
    {
        //Arrange
        Login[] callers = Enumerable.Range(0, 40).Select(index => index % 2 == 0 ? _reader : _writer).ToArray();

        //Act
        JsonElement[] pages = await Task.WhenAll(callers.Select(caller => GetJsonAsync("api/VW_S1Session", caller)));

        //Assert
        Assert.Multiple(() =>
        {
            for (int index = 0; index < callers.Length; index++)
            {
                JsonElement row = pages[index].GetProperty("value")[0];
                Assert.That(row.GetProperty("Login").GetString(), Is.EqualTo(callers[index].Name));
                Assert.That(row.GetProperty("Program").GetString(), Is.EqualTo("Syntra.Api"));
                Assert.That(row.GetProperty("OpenTransactions").GetInt32(), Is.Zero);
            }
        });
    }

    /// <summary>
    /// Following the next links returns every row of the table once, in key order.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_FollowingNextLinks_ReturnsEveryRowOnce()
    {
        //Arrange
        List<int> sizes = new List<int>();
        List<string> all = new List<string>();
        string? link = "api/S1Sample?$top=60&$select=S1SampleId&$filter=" + Uri.EscapeDataString("startswith(S1SampleId,'00000000-')");

        //Act
        while (link is not null)
        {
            JsonElement page = await GetJsonAsync(link, _reader);
            List<string> ids = Ids(page);
            sizes.Add(ids.Count);
            all.AddRange(ids);
            link = page.TryGetProperty("@odata.nextLink", out JsonElement next) ? next.GetString() : null;
        }

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(all, Has.Count.EqualTo(SampleRows));
            Assert.That(all, Is.Unique);
            Assert.That(all, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
            Assert.That(sizes, Is.EqualTo(new[] { 60, 60, 60, 60, 10 }));
        });
    }

    /// <summary>
    /// A page that asks for the count carries the number of rows the filter selects.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithCountAndFilter_CountsTheSelectedRows()
    {
        //Arrange
        string address = "api/S1Sample?$top=5&$count=true&$filter=" + Uri.EscapeDataString("Category eq 'A' and Amount ge 100");
        int expected = Scalar<int>("SELECT COUNT(*) FROM dbo.S1Sample WHERE Category = 'A' AND Amount >= 100");

        //Act
        JsonElement page = await GetJsonAsync(address, _reader);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(page.GetProperty("@odata.count").GetInt32(), Is.EqualTo(expected));
            Assert.That(page.GetProperty("value").GetArrayLength(), Is.EqualTo(5));
        });
    }

    /// <summary>
    /// The changes made through the API after a high-water mark are returned by a delta read,
    /// in the order they were made, page by page; reading again from the newest mark returns
    /// nothing.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_DeltaAfterChangesMadeThroughTheApi_ReturnsExactlyThoseRows()
    {
        //Arrange
        string mark = await HighWaterMarkAsync();
        string created = Guid.NewGuid().ToString();
        const string updated = "00000000-0000-0000-0000-000000000123";

        using (HttpResponseMessage response = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE",
            JsonSerializer.Serialize(new { S1SampleId = created, Name = "Delta", Amount = 1.5m }), _writer))
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        using (HttpResponseMessage response = await SendAsync(HttpMethod.Patch, "api/SP_S1Sample_UPDATE",
            JsonSerializer.Serialize(new { S1SampleId = updated, Name = "Item 123 changed" }), _writer))
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        //Act
        List<JsonElement> rows = new List<JsonElement>();
        string? link = DeltaAddress(mark, 1);

        while (link is not null)
        {
            JsonElement page = await GetJsonAsync(link, _reader);
            rows.AddRange(page.GetProperty("value").EnumerateArray());
            link = page.TryGetProperty("@odata.nextLink", out JsonElement next) ? next.GetString() : null;
        }

        string newest = rows[^1].GetProperty("S1SampleRowVersion").GetString()!;
        JsonElement after = await GetJsonAsync(DeltaAddress(newest, 100), _reader);

        await SendAsync(HttpMethod.Delete, $"api/SP_S1Sample_DELETE?@S1SampleId='{created}'", string.Empty, _writer);
        Execute($"UPDATE dbo.S1Sample SET Name = N'Item 123' WHERE S1SampleId = '{updated}'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(rows.Select(row => row.GetProperty("S1SampleId").GetString()), Is.EqualTo(new[] { created, updated }));
            Assert.That(rows[1].GetProperty("Name").GetString(), Is.EqualTo("Item 123 changed"));
            Assert.That(after.GetProperty("value").GetArrayLength(), Is.Zero);
        });
    }

    /// <summary>
    /// A login with the grant executes a procedure and the database holds the result; a delete
    /// through the API removes the row again.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task PostThenDelete_AsWriter_CreatesAndRemovesTheRow()
    {
        //Arrange
        string id = Guid.NewGuid().ToString();
        string body = JsonSerializer.Serialize(new { S1SampleId = id, Name = "Written by a SQL login", Amount = 3m });

        //Act
        using HttpResponseMessage created = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE", body, _writer);
        JsonElement result = JsonDocument.Parse(await created.Content.ReadAsStringAsync()).RootElement;
        JsonElement row = await GetJsonAsync($"api/S1Sample('{id}')", _reader);
        using HttpResponseMessage deleted = await SendAsync(HttpMethod.Delete, $"api/SP_S1Sample_DELETE?@S1SampleId='{id}'", string.Empty, _writer);
        using HttpResponseMessage gone = await SendAsync(HttpMethod.Get, $"api/S1Sample('{id}')", string.Empty, _reader);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(created.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(result.GetProperty("value")[0].GetProperty("S1SampleId").GetString(), Is.EqualTo(id));
            Assert.That(result.GetProperty("@syntra.returnValue").GetInt32(), Is.EqualTo(7));
            Assert.That(row.GetProperty("Name").GetString(), Is.EqualTo("Written by a SQL login"));
            Assert.That(deleted.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(gone.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        });
    }

    /// <summary>
    /// A login without the grant to execute is answered as if the procedure did not exist, and
    /// nothing is written.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Post_AsReaderWithoutExecuteGrant_IsNotFoundAndWritesNothing()
    {
        //Arrange
        string id = Guid.NewGuid().ToString();
        string body = JsonSerializer.Serialize(new { S1SampleId = id, Name = "Must not exist" });

        //Act
        using HttpResponseMessage response = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE", body, _reader);
        int stored = Scalar<int>($"SELECT COUNT(*) FROM dbo.S1Sample WHERE S1SampleId = '{id}'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(stored, Is.Zero);
        });
    }

    /// <summary>
    /// After a password is changed in the database, the old one stops working within the
    /// lifetime of a pooled connection and the new one works at once; a disabled login is
    /// refused within the same time.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_AfterPasswordChangeAndDisable_OldPasswordAndDisabledLoginAreRefused()
    {
        //Arrange
        Login renewed = _rotated with { Password = NewPassword() };
        await GetJsonAsync("api/VW_S1Session", _rotated);

        //Act
        ExecuteOnServer($"ALTER LOGIN [{_rotated.Name}] WITH PASSWORD = N'{renewed.Password}';");
        await Task.Delay(TimeSpan.FromSeconds(LifetimeSeconds + 1));
        using HttpResponseMessage old = await SendAsync(HttpMethod.Get, "api/VW_S1Session", string.Empty, _rotated);
        using HttpResponseMessage current = await SendAsync(HttpMethod.Get, "api/VW_S1Session", string.Empty, renewed);

        ExecuteOnServer($"ALTER LOGIN [{_rotated.Name}] DISABLE;");
        await Task.Delay(TimeSpan.FromSeconds(LifetimeSeconds + 1));
        using HttpResponseMessage disabled = await SendAsync(HttpMethod.Get, "api/VW_S1Session", string.Empty, renewed);

        ExecuteOnServer($"ALTER LOGIN [{_rotated.Name}] ENABLE; ALTER LOGIN [{_rotated.Name}] WITH PASSWORD = N'{_rotated.Password}';");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(old.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(current.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(disabled.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    /// <summary>
    /// The description of the service is generated for the login that asks: an object the login
    /// may not execute is left out.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_OpenApi_ListsOnlyWhatTheLoginMayReach()
    {
        //Arrange
        const string procedure = "SP_S1Sample_CREATE";

        //Act
        using HttpResponseMessage asReader = await SendAsync(HttpMethod.Get, "api/openapi.json", string.Empty, _reader);
        using HttpResponseMessage asWriter = await SendAsync(HttpMethod.Get, "api/openapi.json", string.Empty, _writer);
        string readerDocument = await asReader.Content.ReadAsStringAsync();
        string writerDocument = await asWriter.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(asReader.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(readerDocument, Does.Not.Contain(procedure));
            Assert.That(writerDocument, Does.Contain(procedure));
        });
    }

    /// <summary>
    /// A physical connection, once opened for a login, is only ever handed to that login again:
    /// many interleaved and concurrent opens for two logins, with refused passwords between them,
    /// through the real handler and connection factory and a pool of four, never give one login
    /// a session of the other. The pool is shown to be reused, so the check is not vacuous.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Open_InterleavedLogins_EachPhysicalConnectionServesOneLoginOnly()
    {
        //Arrange
        IServiceProvider services = _factory!.Services;
        SqlLoginConnectionFactory connections = services.GetRequiredService<SqlLoginConnectionFactory>();
        Login wrong = _reader with { Password = _reader.Password + "x" };
        Login[] callers = Enumerable.Range(0, 300).Select(index => (index % 3) switch { 0 => _reader, 1 => _writer, _ => wrong }).ToArray();
        ConcurrentDictionary<Guid, ConcurrentBag<string>> loginsByConnection = new ConcurrentDictionary<Guid, ConcurrentBag<string>>();
        ConcurrentBag<string> mismatches = new ConcurrentBag<string>();
        int refused = 0;
        int opened = 0;

        //Act
        await Parallel.ForEachAsync(callers, new ParallelOptions { MaxDegreeOfParallelism = 8 }, async (caller, cancellationToken) =>
        {
            await using AsyncServiceScope scope = services.CreateAsyncScope();
            DefaultHttpContext context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
            context.Request.Scheme = "https";
            context.Request.Headers.Authorization = "Basic " + Encode(caller.Name + ":" + caller.Password);

            AuthenticateResult result = await context.AuthenticateAsync("Basic");

            if (!result.Succeeded)
            {
                Interlocked.Increment(ref refused);
                return;
            }

            await using SqlConnection connection = await connections.OpenAsync(result.Principal, true, cancellationToken);
            await using SqlCommand command = new SqlCommand("SELECT SUSER_SNAME();", connection);
            string login = (string)(await command.ExecuteScalarAsync(cancellationToken))!;

            if (caller == wrong || !string.Equals(login, caller.Name, StringComparison.Ordinal))
                mismatches.Add($"{caller.Name} got a session of {login}");

            loginsByConnection.GetOrAdd(connection.ClientConnectionId, _ => new ConcurrentBag<string>()).Add(login);
            Interlocked.Increment(ref opened);
        });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(mismatches, Is.Empty);
            Assert.That(refused, Is.EqualTo(callers.Count(caller => caller == wrong)));
            Assert.That(loginsByConnection.Values.Select(logins => logins.Distinct().Count()), Is.All.EqualTo(1));
            Assert.That(opened, Is.GreaterThan(loginsByConnection.Count * 2), "The pool was not reused.");
        });
    }

    /// <summary>
    /// A refused caller receives the error object of every other failure, with a code and a
    /// trace identifier, beside the challenge.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithAWrongPassword_AnswersWithAnErrorObject()
    {
        //Arrange
        using HttpRequestMessage request = Request(HttpMethod.Get, "api/VW_S1Session", _reader with { Password = "wrong" });

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);
        string content = await response.Content.ReadAsStringAsync();
        JsonElement error = JsonDocument.Parse(content).RootElement.GetProperty("error");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(error.GetProperty("code").GetString(), Is.EqualTo("Unauthorized"));
            Assert.That(error.GetProperty("innererror").GetProperty("traceId").GetString(), Is.Not.Empty);
            Assert.That(content, Does.Not.Contain(_reader.Name));
            Assert.That(response.Headers.WwwAuthenticate.ToString(), Does.StartWith("Basic"));
        });
    }

    /// <summary>
    /// A database that cannot be reached while the caller signs in is answered as unavailable,
    /// in the format of every other failure, and names neither the server nor the error of the
    /// database.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WhenTheDatabaseCannotBeReached_AnswersAsUnavailable()
    {
        //Arrange
        using SqlLoginApiFactory unreachable = new SqlLoginApiFactory(
            "Server=tcp:127.0.0.1,1;Connect Timeout=3;Encrypt=false;Database=Nowhere", LifetimeSeconds);
        using HttpClient client = unreachable.CreateClient();
        using HttpRequestMessage request = Request(HttpMethod.Get, "api/VW_S1Session", _reader);

        //Act
        using HttpResponseMessage response = await client.SendAsync(request);
        string content = await response.Content.ReadAsStringAsync();
        JsonElement error = JsonDocument.Parse(content).RootElement.GetProperty("error");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That((int)response.StatusCode, Is.AnyOf(503, 504), content);
            Assert.That(error.GetProperty("code").GetString(), Is.AnyOf("DatabaseUnavailable", "Timeout"));
            Assert.That(error.GetProperty("innererror").GetProperty("traceId").GetString(), Is.Not.Empty);
            Assert.That(content, Does.Not.Contain("127.0.0.1").And.Not.Contain("SqlException").And.Not.Contain("network"));
        });
    }

    /// <summary>
    /// With pooling turned off in the connection string the API serves each login as itself and
    /// still refuses a wrong password.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithPoolingOff_ServesEachLoginAndRefusesAWrongPassword()
    {
        //Arrange
        using SqlLoginApiFactory unpooled = new SqlLoginApiFactory(
            @"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Pooling=false;Database=" + _databaseName, LifetimeSeconds);
        using HttpClient client = unpooled.CreateClient();
        List<string?> logins = new List<string?>();

        //Act
        foreach (Login login in new[] { _reader, _writer, _reader, _writer })
        {
            using HttpRequestMessage request = Request(HttpMethod.Get, "api/VW_S1Session", login);
            using HttpResponseMessage response = await client.SendAsync(request);
            string body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            logins.Add(JsonDocument.Parse(body).RootElement.GetProperty("value")[0].GetProperty("Login").GetString());
        }

        using HttpRequestMessage wrong = Request(HttpMethod.Get, "api/VW_S1Session", _reader with { Password = _reader.Password + "x" });
        using HttpResponseMessage refused = await client.SendAsync(wrong);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(logins, Is.EqualTo(new[] { _reader.Name, _writer.Name, _reader.Name, _writer.Name }));
            Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    /// <summary>
    /// A shape another login brought into the cache is not revealed to a login that may not
    /// reach the object: describing it, or sending it an unknown parameter, answers as if it did
    /// not exist.
    /// </summary>
    /// <param name="method">The method of the request.</param>
    /// <param name="address">The address of the request.</param>
    /// <param name="body">The body of the request.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("GET", "api/$metadata/SP_S1Sample_CREATE", "")]
    [TestCase("GET", "api/SP_S1Sample_CREATE", "")]
    [TestCase("POST", "api/SP_S1Sample_CREATE", """{"Nope":1}""")]
    public async Task Send_ObjectCachedByAnotherLogin_IsNotFoundForALoginWithoutGrant(string method, string address, string body)
    {
        //Arrange
        using (HttpResponseMessage warm = await SendAsync(HttpMethod.Get, "api/$metadata/SP_S1Sample_CREATE", string.Empty, _writer))
            Assert.That(warm.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        //Act
        using HttpResponseMessage response = await SendAsync(new HttpMethod(method), address, body, _reader);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    /// Reads the row version of the newest row, which a delta read starts after.
    /// </summary>
    /// <returns>The row version, as the API writes it.</returns>
    private async Task<string> HighWaterMarkAsync()
    {
        JsonElement page = await GetJsonAsync("api/S1Sample?$top=1&$orderby=S1SampleRowVersion desc&$select=S1SampleRowVersion", _reader);
        return page.GetProperty("value")[0].GetProperty("S1SampleRowVersion").GetString()!;
    }

    /// <summary>
    /// Builds the address of a delta read.
    /// </summary>
    /// <param name="mark">The row version the read starts after.</param>
    /// <param name="top">The size of a page.</param>
    /// <returns>The address.</returns>
    private static string DeltaAddress(string mark, int top)
    {
        return $"api/S1Sample?$top={top}&$orderby=S1SampleRowVersion&$select=S1SampleId,Name,S1SampleRowVersion&$filter="
            + Uri.EscapeDataString($"S1SampleRowVersion gt binary'{mark}'");
    }

    /// <summary>
    /// Builds a request that carries the credentials of a login.
    /// </summary>
    /// <param name="method">The method.</param>
    /// <param name="address">The address.</param>
    /// <param name="login">The login.</param>
    /// <returns>The request.</returns>
    private static HttpRequestMessage Request(HttpMethod method, string address, Login login)
    {
        HttpRequestMessage request = new HttpRequestMessage(method, address);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Encode(login.Name + ":" + login.Password));
        return request;
    }

    /// <summary>
    /// Sends a request as a login.
    /// </summary>
    /// <param name="method">The method.</param>
    /// <param name="address">The address.</param>
    /// <param name="body">The JSON body; empty for none.</param>
    /// <param name="login">The login.</param>
    /// <returns>The response.</returns>
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string address, string body, Login login)
    {
        using HttpRequestMessage request = Request(method, address, login);

        if (body.Length > 0)
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        return await _client.SendAsync(request);
    }

    /// <summary>
    /// Reads an address as a login and parses the JSON it answers with.
    /// </summary>
    /// <param name="address">The address, relative or absolute.</param>
    /// <param name="login">The login.</param>
    /// <returns>The root of the document.</returns>
    private async Task<JsonElement> GetJsonAsync(string address, Login login)
    {
        using HttpResponseMessage response = await SendAsync(HttpMethod.Get, address, string.Empty, login);
        string body = await response.Content.ReadAsStringAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);

        return JsonDocument.Parse(body).RootElement.Clone();
    }

    /// <summary>
    /// Reads the identifiers of the rows of a page.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The identifiers, in order.</returns>
    private static List<string> Ids(JsonElement page)
    {
        return page.GetProperty("value").EnumerateArray()
            .Select(row => row.GetProperty("S1SampleId").GetString()!)
            .ToList();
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
    /// Creates a password of the run.
    /// </summary>
    /// <returns>The password.</returns>
    private static string NewPassword()
    {
        return "Sy:" + Guid.NewGuid().ToString("N") + "!ä;Database=master";
    }

    /// <summary>
    /// Reads one value from the fixture database.
    /// </summary>
    /// <typeparam name="T">Type of the value.</typeparam>
    /// <param name="sql">The query.</param>
    /// <returns>The value.</returns>
    private T Scalar<T>(string sql)
    {
        using SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName);
        connection.Open();
        return Scalar<T>(connection, sql);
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
    /// Executes a statement against the fixture database.
    /// </summary>
    /// <param name="sql">The statement.</param>
    private void Execute(string sql)
    {
        using SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName);
        connection.Open();
        Execute(connection, sql);
    }

    /// <summary>
    /// Executes a statement against the instance.
    /// </summary>
    /// <param name="sql">The statement.</param>
    private static void ExecuteOnServer(string sql)
    {
        using SqlConnection connection = new SqlConnection(ServerConnectionString);
        connection.Open();
        Execute(connection, sql);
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

    #region Nested Types

    /// <summary>
    /// A SQL Server login of the run.
    /// </summary>
    /// <param name="Name">The login name.</param>
    /// <param name="Password">The password.</param>
    private sealed record Login(string Name, string Password);

    #endregion
}
