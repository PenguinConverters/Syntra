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
    Negotiate
}
