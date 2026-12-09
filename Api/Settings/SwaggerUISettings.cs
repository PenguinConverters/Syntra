namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// Settings of the Swagger UI page, which renders the OpenAPI description of the API in a
/// browser and sends requests from it.
/// </summary>
/// <remarks>
/// The page shows the description the caller receives from <c>api/openapi.json</c>, so it lists
/// only the objects that caller may reach. Fetching that description already requires
/// authentication, which the browser performs by itself for Negotiate and Basic. A bearer token
/// of Microsoft Entra ID cannot be obtained before the description is loaded, so the page is
/// refused at start when callers authenticate with Entra.
/// </remarks>
public sealed class SwaggerUISettings
{
    #region Constants

    /// <summary>
    /// Name of the configuration section these settings are read from.
    /// </summary>
    public const string SectionName = "Api:SwaggerUI";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets a value indicating whether the page is served.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the path the page is served under, without leading or trailing slash.
    /// </summary>
    public string RoutePrefix { get; set; } = "swagger";

    #endregion
}
