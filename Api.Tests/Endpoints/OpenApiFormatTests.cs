using Microsoft.Extensions.Primitives;
using PenguinConverters.Syntra.Api.Endpoints;

namespace PenguinConverters.Syntra.Api.Tests.Endpoints;

/// <summary>
/// Verifies the choice of the OpenAPI format from the <c>Accept</c> header and from a file
/// extension.
/// </summary>
[TestFixture]
public class OpenApiFormatTests
{
    #region Methods

    /// <summary>
    /// A header that names JSON, YAML or a wildcard selects the format it covers.
    /// </summary>
    /// <param name="accept">The <c>Accept</c> header.</param>
    /// <param name="extension">The extension of the format expected.</param>
    [TestCase("", "json")]
    [TestCase("application/json", "json")]
    [TestCase("application/yaml", "yaml")]
    [TestCase("application/x-yaml", "yaml")]
    [TestCase("text/yaml", "yaml")]
    [TestCase("text/x-yaml", "yaml")]
    [TestCase("APPLICATION/YAML", "yaml")]
    [TestCase("application/yaml; charset=utf-8", "yaml")]
    [TestCase("*/*", "json")]
    [TestCase("application/*", "json")]
    [TestCase("text/*", "yaml")]
    [TestCase("text/html, application/yaml", "yaml")]
    [TestCase("application/json;q=0.5, application/yaml", "yaml")]
    [TestCase("application/yaml;q=0.9, application/json", "json")]
    [TestCase("application/yaml, application/json", "yaml")]
    [TestCase("application/json;q=0, */*;q=0.1", "yaml")]
    public void Negotiate_NamedFormat_SelectsIt(string accept, string extension)
    {
        //Arrange
        StringValues header = new StringValues(accept);

        //Act
        OpenApiFormat format = OpenApiFormat.Negotiate(header);

        //Assert
        Assert.That(format.Extension, Is.EqualTo(extension));
    }

    /// <summary>
    /// A header that names no format the description is served in is refused with status 406.
    /// </summary>
    /// <param name="accept">The <c>Accept</c> header.</param>
    [TestCase("application/xml")]
    [TestCase("text/html, image/*")]
    [TestCase("application/json;q=0, application/yaml;q=0")]
    public void Negotiate_NoServedFormat_IsNotAcceptable(string accept)
    {
        //Arrange
        StringValues header = new StringValues(accept);

        //Act
        ApiException failure = Assert.Throws<ApiException>(() => OpenApiFormat.Negotiate(header))!;

        //Assert
        Assert.That(failure.StatusCode, Is.EqualTo(406));
    }

    /// <summary>
    /// The file extension selects the format of that extension, ignoring case, and no other.
    /// </summary>
    /// <param name="extension">The extension.</param>
    /// <param name="expected">The extension of the format expected, or <c>null</c> for none.</param>
    [TestCase("json", "json")]
    [TestCase("yaml", "yaml")]
    [TestCase("YAML", "yaml")]
    [TestCase("yml", null)]
    [TestCase("xml", null)]
    public void FromExtension_Extension_SelectsItsFormat(string extension, string? expected)
    {
        //Arrange
        string requested = extension;

        //Act
        OpenApiFormat? format = OpenApiFormat.FromExtension(requested);

        //Assert
        Assert.That(format?.Extension, Is.EqualTo(expected));
    }

    #endregion
}
