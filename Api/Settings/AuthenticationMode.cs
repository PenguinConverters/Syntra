namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// The ways a caller authenticates to the API.
/// </summary>
public enum AuthenticationMode
{
    /// <summary>
    /// A bearer token issued by Microsoft Entra ID for the API.
    /// </summary>
    Entra,

    /// <summary>
    /// Windows integrated authentication over the Negotiate scheme.
    /// </summary>
    Negotiate,

    /// <summary>
    /// The user name and password of a SQL Server login, sent with HTTP Basic authentication.
    /// </summary>
    Basic
}
