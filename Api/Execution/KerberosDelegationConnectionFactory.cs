using System.Data;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens sessions as the Windows identity of the caller. The caller is impersonated while the
/// connection is opened, and Kerberos constrained delegation issues the ticket for the
/// database, so the account the API runs under needs no login there. A connection is pooled by
/// the Windows identity it was opened under.
/// </summary>
public sealed class KerberosDelegationConnectionFactory : ISqlConnectionFactory
{
    #region Constants

    /// <summary>
    /// Authentication type of an identity that authenticated with NTLM.
    /// </summary>
    private const string NtlmAuthenticationType = "NTLM";

    /// <summary>
    /// Statement that returns the security identifier of the login of the session.
    /// </summary>
    private const string SessionIdentityStatement = """
        SELECT
            SUSER_SID();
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
    /// The logger.
    /// </summary>
    private readonly ILogger<KerberosDelegationConnectionFactory> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="KerberosDelegationConnectionFactory"/> class.
    /// </summary>
    /// <param name="settings">The database settings.</param>
    /// <param name="connectionStrings">The connection strings.</param>
    /// <param name="logger">The logger.</param>
    public KerberosDelegationConnectionFactory(
        IOptions<DatabaseSettings> settings,
        SqlConnectionStrings connectionStrings,
        ILogger<KerberosDelegationConnectionFactory> logger)
    {
        _settings = settings.Value;
        _connectionStrings = connectionStrings;
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// After the connection is opened, the login of the session is read back and compared with
    /// the caller. A session that turns out to belong to somebody else is discarded with its
    /// pool, and the request fails.
    /// </remarks>
    /// <exception cref="PlatformNotSupportedException">The host is not Windows.</exception>
    public async Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Kerberos delegation needs a Windows host.");

        if (caller.Identity is not WindowsIdentity identity || identity.User is null)
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "WindowsIdentityRequired",
                "The caller did not authenticate with a Windows identity.");
        }

        if (_settings.RequireKerberos
            && string.Equals(identity.AuthenticationType, NtlmAuthenticationType, StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "KerberosRequired",
                "The caller authenticated with NTLM, which cannot be delegated to the database. Kerberos is required.");
        }

        SqlConnection connection = new SqlConnection(_connectionStrings.GetIntegrated(readOnly));

        try
        {
            await WindowsIdentity.RunImpersonatedAsync(identity.AccessToken, () => connection.OpenAsync(cancellationToken));
            await VerifyAsync(connection, identity.User, cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Verifies that a session belongs to the caller.
    /// </summary>
    /// <param name="connection">The open connection.</param>
    /// <param name="expected">The security identifier of the caller.</param>
    /// <param name="cancellationToken">Token that cancels the verification.</param>
    /// <returns>A task that completes when the session is verified.</returns>
    /// <exception cref="ApiException">The session belongs to another login.</exception>
    private async Task VerifyAsync(SqlConnection connection, SecurityIdentifier expected, CancellationToken cancellationToken)
    {
        if (!OperatingSystem.IsWindows())
            return;

        await using SqlCommand command = new SqlCommand(SessionIdentityStatement, connection)
        {
            CommandType = CommandType.Text,
            CommandTimeout = _settings.CommandTimeoutSeconds
        };

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        byte[] expectedBytes = new byte[expected.BinaryLength];
        expected.GetBinaryForm(expectedBytes, 0);

        if (result is byte[] actual && actual.AsSpan().SequenceEqual(expectedBytes))
            return;

        _logger.LogCritical(
            "A database session opened for {Caller} belongs to another login. The session and its pool are discarded.",
            expected.Value);
        SqlConnection.ClearPool(connection);

        throw new ApiException(
            StatusCodes.Status500InternalServerError,
            "SessionIdentityMismatch",
            "The database session could not be bound to the caller.");
    }

    #endregion
}
