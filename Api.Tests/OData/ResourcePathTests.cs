using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Tests.OData;

/// <summary>
/// Verifies how the address of a request is taken apart.
/// </summary>
[TestFixture]
public class ResourcePathTests
{
    #region Methods

    /// <summary>
    /// A name alone addresses the object in the default schema.
    /// </summary>
    [Test]
    public void Parse_NameOnly_HasNoSchemaAndNoArguments()
    {
        //Arrange
        const string path = "VA_ADUser";

        //Act
        ResourcePath result = ResourcePath.Parse(path);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Schema, Is.Null);
            Assert.That(result.Name, Is.EqualTo("VA_ADUser"));
            Assert.That(result.HasArguments, Is.False);
        });
    }

    /// <summary>
    /// Named arguments are split at the commas outside quoted text.
    /// </summary>
    [Test]
    public void Parse_NamedArguments_KeepsCommasAndEqualsInsideQuotes()
    {
        //Arrange
        const string path = "report.FN_Search(Name='a,b=c''d', @Top=5)";

        //Act
        ResourcePath result = ResourcePath.Parse(path);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.Schema, Is.EqualTo("report"));
            Assert.That(result.Name, Is.EqualTo("FN_Search"));
            Assert.That(result.NamedArguments["name"], Is.EqualTo("'a,b=c''d'"));
            Assert.That(result.NamedArguments["Top"], Is.EqualTo("5"));
            Assert.That(result.PositionalArguments, Is.Empty);
        });
    }

    /// <summary>
    /// A key is given in parentheses or as a segment, and a segment is taken as text.
    /// </summary>
    /// <param name="path">The path.</param>
    /// <param name="expected">The expected literal.</param>
    [TestCase("S1Identity('abc')", "'abc'")]
    [TestCase("S1Identity(42)", "42")]
    [TestCase("S1Identity/abc", "'abc'")]
    [TestCase("S1Identity/o'brien/", "'o''brien'")]
    public void Parse_Key_IsOnePositionalArgument(string path, string expected)
    {
        //Arrange
        string address = path;

        //Act
        ResourcePath result = ResourcePath.Parse(address);

        //Assert
        Assert.That(result.PositionalArguments, Is.EqualTo(new[] { expected }));
    }

    /// <summary>
    /// A malformed address is refused.
    /// </summary>
    /// <param name="path">The path.</param>
    [TestCase("")]
    [TestCase("Name(a=1")]
    [TestCase("Name(a='x)")]
    [TestCase("Name(a=1,a=2)")]
    [TestCase("Name(a=1,2)")]
    [TestCase(".Name")]
    public void Parse_Malformed_Throws(string path)
    {
        //Arrange
        string address = path;

        //Act
        ApiException? exception = Assert.Throws<ApiException>(() => ResourcePath.Parse(address));

        //Assert
        Assert.That(exception!.StatusCode, Is.EqualTo(400));
    }

    #endregion
}
