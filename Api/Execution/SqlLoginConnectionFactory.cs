using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Authentication;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens sessions with the user name and password of the SQL Server login the caller presented.
/// The account the API runs under needs no login. Pooling is that of SqlClient alone: a
/// connection is pooled by its exact connection string, which holds the login and the password,
/// so a pooled session is only ever reused for the login and password it was opened with.
/// </summary>
public sealed class SqlLoginConnectionFactory : ISqlConnectionFactory
{
    #region Fields

    /// <summary>
    /// The connection strings.
    /// </summary>
    private readonly SqlConnectionStrings _connectionStrings;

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
    /// <param name="authentication">The options of the authentication scheme.</param>
    public SqlLoginConnectionFactory(
        SqlConnectionStrings connectionStrings,
        IOptionsMonitor<SqlLoginAuthenticationOptions> authentication)
    {
        _connectionStrings = connectionStrings;
        _realm = authentication.Get(SqlLoginAuthenticationHandler.SchemeName).Realm;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// A login the database refuses - a changed password, a disabled login - is answered with
    /// status 401, so the caller signs in again.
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

        SqlConnection connection = new SqlConnection(_connectionStrings.Get(readOnly, identity.UserName, identity.Password));

        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch (SqlException exception) when (IsRefusedLogin(exception.Number))
        {
            await connection.DisposeAsync();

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
