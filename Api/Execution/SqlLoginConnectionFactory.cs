using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Authentication;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens sessions with the user name and password of the SQL Server login the caller presented.
/// The account the API runs under needs no login. SqlClient pools a connection by the instance
/// of its credential, and one instance is held per login and password the database accepted, so
/// a pooled session is only ever reused for the login it was opened with.
/// </summary>
public sealed class SqlLoginConnectionFactory : ISqlConnectionFactory
{
    #region Fields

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

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginConnectionFactory"/> class.
    /// </summary>
    /// <param name="connectionStrings">The connection strings.</param>
    /// <param name="credentials">The credentials the database has accepted.</param>
    /// <param name="authentication">The options of the authentication scheme.</param>
    public SqlLoginConnectionFactory(
        SqlConnectionStrings connectionStrings,
        SqlLoginCredentialCache credentials,
        IOptionsMonitor<SqlLoginAuthenticationOptions> authentication)
    {
        _connectionStrings = connectionStrings;
        _credentials = credentials;
        _realm = authentication.Get(SqlLoginAuthenticationHandler.SchemeName).Realm;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// A credential the database refuses - a changed password, a disabled login - is forgotten,
    /// and the request is answered with status 401 so the caller signs in again.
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

    #endregion
}
