using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Provider.ServiceNow.Source;

/// <summary>
/// Configuration settings for the ServiceNow source provider.
/// Defines REST API connection parameters with JWT authentication.
/// </summary>
public class Configuration
{
    #region Properties

    /// <summary>
    /// Gets or sets the ServiceNow instance hostname (e.g., "instance.service-now.com").
    /// </summary>
    /// <example>contoso.service-now.com</example>
    public string? Host { get; set; }

    /// <summary>
    /// Gets or sets the REST API endpoint path (e.g., "/api/now/table/sys_user").
    /// </summary>
    /// <example>/api/now/table/sys_user</example>
    public string? Endpoint { get; set; }

    /// <summary>
    /// Gets or sets additional query parameters appended to the API request.
    /// </summary>
    /// <example>"sysparm_query=active=true&amp;sysparm_limit=1000"</example>
    public string? Parameters { get; set; }

    /// <summary>
    /// Gets or sets the property name that indicates a record has been deleted.
    /// Used during delta synchronization to identify soft-deleted records.
    /// </summary>
    /// <example>sys_deleted</example>
    public string? DeletedProperty { get; set; }

    /// <summary>
    /// Gets or sets the OAuth client identifier for JWT authentication.
    /// </summary>
    /// <example>"00000000000000000000000000000000"</example>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the OAuth client secret for JWT authentication.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? ClientSecret { get; set; }

    #endregion
}
