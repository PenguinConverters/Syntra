using Microsoft.AspNetCore.Authentication;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// Settings of the scheme that authenticates a caller with the user name and password of a SQL
/// Server login, sent with HTTP Basic authentication.
/// </summary>
public sealed class SqlLoginAuthenticationOptions : AuthenticationSchemeOptions
{
    #region Constants

    /// <summary>
    /// Name of the configuration section these settings are read from.
    /// </summary>
    public const string SectionName = "Authentication:Basic";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the realm named in the challenge sent to a caller that is not authenticated.
    /// </summary>
    public string Realm { get; set; } = "Syntra";

    /// <summary>
    /// Gets or sets a value indicating whether credentials that arrive over an unencrypted
    /// request are refused. Behind a proxy that terminates TLS, the forwarded headers of the
    /// proxy have to be applied for a request to count as encrypted.
    /// </summary>
    public bool RequireHttps { get; set; } = true;

    #endregion
}
