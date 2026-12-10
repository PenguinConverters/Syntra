using Microsoft.AspNetCore.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// Settings of <see cref="CallerAuthenticationHandler"/>: the scheme that authenticates each
/// enabled way.
/// </summary>
public sealed class CallerAuthenticationOptions : AuthenticationSchemeOptions
{
    #region Properties

    /// <summary>
    /// Gets the name of the authentication scheme of each enabled way. A way that is not in it is
    /// not accepted.
    /// </summary>
    public Dictionary<AuthenticationMode, string> Schemes { get; } = new Dictionary<AuthenticationMode, string>();

    #endregion
}
