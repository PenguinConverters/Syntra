using System.Data;
using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens sessions with the user name and password of the SQL Server login the caller presented.
/// The account the API runs under needs no login. A connection is pooled by the credential it
/// was opened with, and a credential is only ever held for the password the database accepted.
/// </summary>
public sealed class SqlLoginConnectionFactory : ISqlConnectionFactory
{
    #region Constants

    /// <summary>
    /// Statement that returns the name of the login of the session.
    /// </summary>
    private const string SessionIdentityStatement = """
        SELECT
            SUSER_SNAME();
        """;

    #endregion

    #region Fields

    /// <summary>
    /// The database settings.
    /// </summary>
    private readonly DatabaseSettings _settings;

    /// <summary>
    /// The connection strings.
    /// </summary>
    private readonly SqlConnectionStrings _connectionStrings;

    /// <summary>
    /// The credentials the database has accepted.
    /// </summary>
    private readonly SqlLoginCredentialCache _credentials;

    /// <summary>
    /// The realm named in a challenge.
    /// </summary>
    private readonly string _realm;

    /// <summary>
    /// The logger.
    /// </summary>
    private readonly ILogger<SqlLoginConnectionFactory> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginConnectionFactory"/> class.
    /// </summary>
    /// <param name="settings">The database settings.</param>
    /// <param name="connectionStrings">The connection strings.</param>
    /// <param name="credentials">The credentials the database has accepted.</param>
    /// <param name="authentication">The options of the authentication scheme.</param>
    /// <param name="logger">The logger.</param>
    public SqlLoginConnectionFactory(
        IOptions<DatabaseSettings> settings,
        SqlConnectionStrings connectionStrings,
        SqlLoginCredentialCache credentials,
        IOptionsMonitor<SqlLoginAuthenticationOptions> authentication,
        ILogger<SqlLoginConnectionFactory> logger)
    {
        _settings = settings.Value;
        _connectionStrings = connectionStrings;
        _credentials = credentials;
        _realm = authentication.Get(SqlLoginAuthenticationHandler.SchemeName).Realm;
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// A credential the database refuses - a changed password, a disabled login - is forgotten,
    /// and the request is answered with status 401 so the caller signs in again. After the
    /// connection is opened, the login of the session is read back and compared with the caller.
    /// </remarks>
    public async Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken)
    {
        if (caller.Identity is not SqlLoginIdentity identity)
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "SqlLoginRequired",
                "The caller did not authenticate with a SQL Server login.");
        }

        SqlConnection connection = new SqlConnection(_connectionStrings.Get(readOnly), identity.Credential);

        try
        {
            await connection.OpenAsync(cancellationToken);
            await VerifyAsync(connection, identity.Credential.UserId, cancellationToken);
            return connection;
        }
        catch (SqlException exception) when (IsRefusedLogin(exception.Number))
        {
            await connection.DisposeAsync();
            _credentials.Remove(identity.CacheKey);

            throw new ApiException(
                StatusCodes.Status401Unauthorized,
                "LoginRefused",
                "The database refused the login. Sign in again.")
            {
                WwwAuthenticate = SqlLoginAuthenticationHandler.GetChallenge(_realm)
            };
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Determines whether an error number means the database refused a login, rather than that
    /// it could not be reached.
    /// </summary>
    /// <param name="number">The error number.</param>
    /// <returns>
    /// <c>true</c> for a failed login (18456), a login not allowed for SQL Server authentication
    /// (18452), a disabled login (18470), a locked-out login (18486), an expired password
    /// (18487, 18488) and a login without access to the database (4060).
    /// </returns>
    public static bool IsRefusedLogin(int number)
    {
        return number is 18456 or 18452 or 18470 or 18486 or 18487 or 18488 or 4060;
    }

    /// <summary>
    /// Verifies that a session belongs to the caller.
    /// </summary>
    /// <param name="connection">The open connection.</param>
    /// <param name="expected">The login name of the caller.</param>
    /// <param name="cancellationToken">Token that cancels the verification.</param>
    /// <returns>A task that completes when the session is verified.</returns>
    /// <exception cref="ApiException">The session belongs to another login.</exception>
    private async Task VerifyAsync(SqlConnection connection, string expected, CancellationToken cancellationToken)
    {
        await using SqlCommand command = new SqlCommand(SessionIdentityStatement, connection)
        {
            CommandType = CommandType.Text,
            CommandTimeout = _settings.CommandTimeoutSeconds
        };

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        if (result is string actual && string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            return;

        _logger.LogCritical(
            "A database session opened for a SQL Server login belongs to another login. The session and its pool are discarded.");
        SqlConnection.ClearPool(connection);

        throw new ApiException(
            StatusCodes.Status500InternalServerError,
            "SessionIdentityMismatch",
            "The database session could not be bound to the caller.");
    }

    #endregion
}
