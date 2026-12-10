using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// The default scheme of the API. It hands every request to exactly one of the enabled ways to
/// authenticate, chosen by the <c>Authorization</c> header, and records which one, so the session
/// is opened the way that belongs with it.
/// </summary>
/// <remarks>
/// <para>
/// A request is never handed to a second way. A token that fails is answered with status 401,
/// not retried as a password or as the Windows account of the connection: the identity the
/// database sees is always the one the caller presented.
/// </para>
/// <para>
/// ASP.NET Core offers no scheme that does both of what is needed here. A policy scheme picks
/// one scheme but answers a caller with the challenge of that one only; listing every scheme on
/// the authorization policy runs all of them and merges the identities they find into one.
/// </para>
/// </remarks>
public sealed class CallerAuthenticationHandler : AuthenticationHandler<CallerAuthenticationOptions>
{
    #region Constants

    /// <summary>
    /// Name of the scheme.
    /// </summary>
    public const string SchemeName = "Syntra";

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CallerAuthenticationHandler"/> class.
    /// </summary>
    /// <param name="options">The options of the scheme.</param>
    /// <param name="logger">The logger factory.</param>
    /// <param name="encoder">The URL encoder.</param>
    public CallerAuthenticationHandler(
        IOptionsMonitor<CallerAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    #endregion

    #region Methods

    /// <summary>
    /// Chooses the way a request is authenticated.
    /// </summary>
    /// <param name="authorization">The <c>Authorization</c> header, or <c>null</c> when there is none.</param>
    /// <param name="enabled">The enabled ways.</param>
    /// <param name="presented">The scheme named in the header, when the header names one that is not enabled.</param>
    /// <returns>
    /// The way, or <c>null</c> when none applies. <c>Bearer</c> is Entra and <c>Basic</c> a SQL
    /// Server login. <c>Negotiate</c>, <c>NTLM</c> and no header at all are Windows: a connection
    /// Windows has already authenticated carries no header on later requests, and in IIS the
    /// server authenticates before the API sees the request.
    /// </returns>
    internal static AuthenticationMode? Select(string? authorization, IReadOnlyCollection<AuthenticationMode> enabled, out string? presented)
    {
        presented = null;

        if (string.IsNullOrWhiteSpace(authorization))
            return enabled.Contains(AuthenticationMode.Negotiate) ? AuthenticationMode.Negotiate : null;

        string scheme = authorization.Trim().Split(' ', 2)[0];
        AuthenticationMode? mode = scheme.ToUpperInvariant() switch
        {
            "BEARER" => AuthenticationMode.Entra,
            "BASIC" => AuthenticationMode.Basic,
            "NEGOTIATE" or "NTLM" => AuthenticationMode.Negotiate,
            _ => null
        };

        if (mode is AuthenticationMode chosen && enabled.Contains(chosen))
            return chosen;

        presented = scheme;
        return null;
    }

    /// <inheritdoc />
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        AuthenticationMode? mode = Select(Request.Headers.Authorization, Options.Schemes.Keys, out string? presented);

        if (mode is not AuthenticationMode chosen)
        {
            return presented is null
                ? AuthenticateResult.NoResult()
                : AuthenticateResult.Fail($"The '{presented}' authorization scheme is not accepted by this deployment.");
        }

        AuthenticateResult result = await Context.AuthenticateAsync(Options.Schemes[chosen]);

        if (!result.Succeeded)
            return result.None ? AuthenticateResult.NoResult() : AuthenticateResult.Fail(result.Failure ?? new InvalidOperationException("Authentication failed."));

        CallerModes.Set(Context, chosen);
        return AuthenticateResult.Success(new AuthenticationTicket(result.Principal, result.Properties, Scheme.Name));
    }

    /// <inheritdoc />
    /// <remarks>
    /// A caller that presented a way that is enabled is asked again for that way only. Any other
    /// caller is offered every enabled way, Basic last, so a browser asks for a password only
    /// when it cannot sign in with Windows.
    /// </remarks>
    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        string? authorization = Request.Headers.Authorization;

        if (!string.IsNullOrWhiteSpace(authorization)
            && Select(authorization, Options.Schemes.Keys, out _) is AuthenticationMode chosen)
        {
            await Context.ChallengeAsync(Options.Schemes[chosen], properties);
            return;
        }

        foreach (AuthenticationMode mode in CallerModes.ChallengeOrder)
        {
            if (Options.Schemes.TryGetValue(mode, out string? scheme))
                await Context.ChallengeAsync(scheme, properties);
        }
    }

    #endregion
}
