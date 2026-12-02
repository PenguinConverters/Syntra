namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// Settings of how a caller authenticates to the API.
/// </summary>
public sealed class AuthenticationSettings
{
    #region Constants

    /// <summary>
    /// Name of the configuration section these settings are read from.
    /// </summary>
    public const string SectionName = "Authentication";

    /// <summary>
    /// Name of the configuration section holding the Microsoft Entra ID registration of the API.
    /// </summary>
    public const string EntraSectionName = "Authentication:Entra";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets how a caller authenticates.
    /// </summary>
    public AuthenticationMode Mode { get; set; } = AuthenticationMode.Entra;

    /// <summary>
    /// Gets or sets the delegated scope a token issued for a user has to carry.
    /// </summary>
    public string Scope { get; set; } = "user_impersonation";

    /// <summary>
    /// Gets or sets the application role a token issued for an application has to carry.
    /// </summary>
    public string ApplicationRole { get; set; } = "Syntra.AccessAsApp";

    #endregion
}
