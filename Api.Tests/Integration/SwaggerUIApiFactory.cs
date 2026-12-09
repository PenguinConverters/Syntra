using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Hosts the API in memory, with callers that sign in with SQL Server logins and with the
/// Swagger UI page enabled or not. No request reaches a database: the page is served before
/// authentication, and the database is named but never opened.
/// </summary>
internal sealed class SwaggerUIApiFactory : WebApplicationFactory<ApiSettings>
{
    #region Fields

    /// <summary>
    /// Whether the Swagger UI page is enabled.
    /// </summary>
    private readonly bool _enabled;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SwaggerUIApiFactory"/> class.
    /// </summary>
    /// <param name="enabled">Whether the Swagger UI page is enabled.</param>
    public SwaggerUIApiFactory(bool enabled)
    {
        _enabled = enabled;
        ClientOptions.BaseAddress = new Uri("https://localhost");
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Authentication:Mode", "Basic");
        builder.UseSetting("Database:Mode", "SqlPassword");
        builder.UseSetting("Database:ConnectionString", "Server=sql.example.com;Database=Syntra;");
        builder.UseSetting("Api:SwaggerUI:Enabled", _enabled ? "true" : "false");
    }

    #endregion
}
