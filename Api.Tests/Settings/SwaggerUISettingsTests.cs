using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using PenguinConverters.Syntra.Api.Settings;
using PenguinConverters.Syntra.Api.Tests.Integration;

namespace PenguinConverters.Syntra.Api.Tests.Settings;

/// <summary>
/// Tests for <see cref="SwaggerUISettings"/>: when the Swagger UI page is served, where it finds
/// the OpenAPI description, and which configuration refuses it.
/// </summary>
[TestFixture]
public class SwaggerUISettingsTests
{
    #region Methods

    /// <summary>
    /// The page is served under its route prefix when it is enabled, without authentication: it
    /// holds no data, and the description it loads is authenticated as any other request.
    /// </summary>
    [Test]
    public async Task Page_Enabled_IsServed()
    {
        //Arrange
        using SwaggerUIApiFactory factory = new SwaggerUIApiFactory(true);
        using HttpClient client = factory.CreateClient();

        //Act
        using HttpResponseMessage response = await client.GetAsync(new Uri("swagger/index.html", UriKind.Relative));
        string body = await response.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("text/html"));
            Assert.That(body, Does.Contain("Syntra API"));
        });
    }

    /// <summary>
    /// The page is not served unless it is enabled.
    /// </summary>
    [Test]
    public async Task Page_NotEnabled_IsNotServed()
    {
        //Arrange
        using SwaggerUIApiFactory factory = new SwaggerUIApiFactory(false);
        using HttpClient client = factory.CreateClient();

        //Act
        using HttpResponseMessage response = await client.GetAsync(new Uri("swagger/index.html", UriKind.Relative));

        //Assert
        Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));
    }

    /// <summary>
    /// The page is refused at start when callers authenticate with Microsoft Entra ID, since it
    /// cannot obtain a bearer token before it has loaded the description.
    /// </summary>
    [Test]
    public void ConfigureServices_EnabledWithEntra_IsRefused()
    {
        //Arrange
        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Authentication:Mode"] = "Entra",
            ["Database:Mode"] = "EntraOnBehalfOf",
            ["Database:ConnectionString"] = "Server=sql.example.com;Database=Syntra;",
            ["Api:SwaggerUI:Enabled"] = "true"
        });

        //Act
        Action act = () => Program.ConfigureServices(builder);

        //Assert
        Assert.That(act, Throws.InvalidOperationException.With.Message.Contains("Api:SwaggerUI"));
    }

    /// <summary>
    /// The address of the description is relative to the page, one level up for each segment
    /// of the route prefix, so it holds under any path base.
    /// </summary>
    /// <param name="routePrefix">The route prefix of the page.</param>
    /// <param name="expected">The address of the description.</param>
    [TestCase("", "api/openapi.json")]
    [TestCase("swagger", "../api/openapi.json")]
    [TestCase("docs/swagger", "../../api/openapi.json")]
    public void GetOpenApiUrl_RoutePrefix_IsRelativeToThePage(string routePrefix, string expected)
    {
        //Act
        string result = Program.GetOpenApiUrl(routePrefix);

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    #endregion
}
