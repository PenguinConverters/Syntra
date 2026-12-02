using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens sessions with a database token acquired on behalf of the caller. The token of a user
/// is exchanged for one of that same user, so the database sees the person. A connection is
/// pooled by its token, so a pooled session is only ever reused for the token it was opened
/// with.
/// </summary>
public sealed class EntraOnBehalfOfConnectionFactory : ISqlConnectionFactory
{
    #region Constants

    /// <summary>
    /// Claim type of the delegated scopes of a token, in its short form.
    /// </summary>
    private const string ScopeClaim = "scp";

    /// <summary>
    /// Claim type of the delegated scopes of a token, in its mapped form.
    /// </summary>
    private const string MappedScopeClaim = "http://schemas.microsoft.com/identity/claims/scope";

    #endregion

    #region Fields

    /// <summary>
    /// Acquires the database tokens.
    /// </summary>
    private readonly ITokenAcquisition _tokenAcquisition;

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
    private readonly ILogger<EntraOnBehalfOfConnectionFactory> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="EntraOnBehalfOfConnectionFactory"/> class.
    /// </summary>
    /// <param name="tokenAcquisition">Acquires the database tokens.</param>
    /// <param name="settings">The database settings.</param>
    /// <param name="connectionStrings">The connection strings.</param>
    /// <param name="logger">The logger.</param>
    public EntraOnBehalfOfConnectionFactory(
        ITokenAcquisition tokenAcquisition,
        IOptions<DatabaseSettings> settings,
        SqlConnectionStrings connectionStrings,
        ILogger<EntraOnBehalfOfConnectionFactory> logger)
    {
        _tokenAcquisition = tokenAcquisition;
        _settings = settings.Value;
        _connectionStrings = connectionStrings;
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// A caller whose token carries a delegated scope is a user, and the session is opened as
    /// that user. A caller without one is an application: it is served on a session of the API
    /// identity when <see cref="DatabaseSettings.AllowApplicationCallers"/> is on, and refused
    /// otherwise. A failed exchange is never answered with a session of another identity.
    /// </remarks>
    public async Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken)
    {
        string token;

        if (IsUser(caller))
        {
            token = await _tokenAcquisition.GetAccessTokenForUserAsync([_settings.SqlScope], user: caller);
        }
        else if (_settings.AllowApplicationCallers)
        {
            token = await _tokenAcquisition.GetAccessTokenForAppAsync(_settings.SqlScope);
            _logger.LogDebug("An application caller is served on a session of the API identity.");
        }
        else
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "ApplicationCallersNotAllowed",
                "This deployment serves callers that act for a signed-in user only.");
        }

        SqlConnection connection = new SqlConnection(_connectionStrings.Get(readOnly))
        {
            AccessToken = token
        };

        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Determines whether a caller acts for a signed-in user.
    /// </summary>
    /// <param name="caller">The caller.</param>
    /// <returns><c>true</c> when the token of the caller carries a delegated scope.</returns>
    public static bool IsUser(ClaimsPrincipal caller)
    {
        return caller.HasClaim(claim => claim.Type is ScopeClaim or MappedScopeClaim);
    }

    #endregion
}
