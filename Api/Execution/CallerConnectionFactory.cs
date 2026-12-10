using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens the session of the caller of a request in the way that belongs with how the caller
/// authenticated: a Windows caller through Kerberos delegation, an Entra caller on its behalf, a
/// SQL Server login with its own password. The way is the one
/// <see cref="CallerAuthenticationHandler"/> recorded for the request, never one guessed from
/// the claims of the caller.
/// </summary>
public sealed class CallerConnectionFactory
{
    #region Fields

    /// <summary>
    /// The services of the request, which hold the factory of every enabled way.
    /// </summary>
    private readonly IServiceProvider _services;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CallerConnectionFactory"/> class.
    /// </summary>
    /// <param name="services">The services of the request.</param>
    public CallerConnectionFactory(IServiceProvider services)
    {
        _services = services;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Opens the session of the caller of a request.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="readOnly">Whether the request only reads.</param>
    /// <returns>An open connection, which the caller of this method disposes.</returns>
    /// <exception cref="ApiException">
    /// The request was not authenticated by a way this deployment carries into the database.
    /// </exception>
    public Task<SqlConnection> OpenAsync(HttpContext context, bool readOnly)
    {
        ArgumentNullException.ThrowIfNull(context);

        ISqlConnectionFactory? factory = CallerModes.Of(context) switch
        {
            AuthenticationMode.Negotiate => _services.GetService<KerberosDelegationConnectionFactory>(),
            AuthenticationMode.Entra => _services.GetService<EntraOnBehalfOfConnectionFactory>(),
            AuthenticationMode.Basic => _services.GetService<SqlLoginConnectionFactory>(),
            _ => null
        };

        if (factory is null)
        {
            throw new ApiException(
                StatusCodes.Status403Forbidden,
                "CallerModeNotEnabled",
                "The caller did not authenticate in a way this deployment carries into the database.");
        }

        return factory.OpenAsync(context.User, readOnly, context.RequestAborted);
    }

    #endregion
}
