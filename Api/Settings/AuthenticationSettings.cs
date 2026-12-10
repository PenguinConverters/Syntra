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
    /// Gets or sets how a caller authenticates, when there is one way only. Ignored when
    /// <see cref="Modes"/> is set.
    /// </summary>
    public AuthenticationMode Mode { get; set; } = AuthenticationMode.Entra;

    /// <summary>
    /// Gets or sets every way a caller may authenticate, when there is more than one: for
    /// example <c>Negotiate</c> for people and <c>Basic</c> for a scheduled job with its own SQL
    /// Server login. When set, it wins over <see cref="Mode"/>, and each way carries the caller
    /// into the database in the way that belongs with it.
    /// </summary>
    public List<AuthenticationMode>? Modes { get; set; }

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
