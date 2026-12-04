using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Provider.Exchange.Source;

/// <summary>
/// Configuration settings for the Exchange Online source provider.
/// Defines Microsoft Graph API connection parameters for Exchange mailbox data.
/// </summary>
public class Configuration
{
    #region Properties

    /// <summary>
    /// Gets or sets the Azure AD tenant identifier.
    /// </summary>
    /// <example>"00000000-0000-0000-0000-000000000000"</example>
    public string? TenantId { get; set; }

    /// <summary>
    /// Gets or sets the application (client) identifier.
    /// </summary>
    /// <example>"00000000-0000-0000-0000-000000000000"</example>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the client secret credential.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the Graph API endpoint path for Exchange data
    /// (e.g., "/users/{id}/mailFolders", "/users/{id}/messages").
    /// </summary>
    /// <example>"/users/{id}/mailFolders"</example>
    public string? EndPoint { get; set; }

    #endregion
}
