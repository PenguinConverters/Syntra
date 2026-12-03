using System.Text.Json.Nodes;

namespace PenguinConverters.Syntra.ConfigurationSchema.Tests;

/// <summary>
/// Tests for <see cref="YamlValue"/>.
/// </summary>
[TestFixture]
public class YamlValueTests
{
    #region Methods

    /// <summary>
    /// A scalar is read by the YAML core schema, and a quoted one is always a string.
    /// </summary>
    /// <param name="yaml">The value as a job file writes it.</param>
    /// <param name="json">The JSON it stands for.</param>
    [TestCase("contoso.com", "\"contoso.com\"")]
    [TestCase("636", "636")]
    [TestCase("true", "true")]
    [TestCase("\"34\"", "\"34\"")]
    [TestCase("\"(objectCategory=group)\"", "\"(objectCategory=group)\"")]
    [TestCase("", "null")]
    public void Parse_Scalar_ReturnsJsonValue(string yaml, string json)
    {
        //Arrange
        string expected = json;

        //Act
        JsonNode? node = YamlValue.Parse(yaml);

        //Assert
        Assert.That(node?.ToJsonString() ?? "null", Is.EqualTo(expected));
    }

    /// <summary>
    /// Flow mappings and sequences become objects and arrays, an empty value becoming null.
    /// </summary>
    [Test]
    public void Parse_FlowCollections_ReturnsObjectsAndArrays()
    {
        //Arrange
        string yaml = "{ Value: \"<ciphertext>\", Protected: true, Keys: [ a, 2 ], Empty: }";

        //Act
        JsonNode? node = YamlValue.Parse(yaml);

        //Assert
        Assert.That(node!.ToJsonString(), Is.EqualTo("{\"Value\":\"\\u003Cciphertext\\u003E\",\"Protected\":true,\"Keys\":[\"a\",2],\"Empty\":null}"));
    }

    /// <summary>
    /// Text that is not a single YAML value is refused.
    /// </summary>
    [Test]
    public void Parse_Malformed_ThrowsFormatException()
    {
        //Arrange
        string yaml = "{ unclosed: [ a ";

        //Act
        Action parse = () => YamlValue.Parse(yaml);

        //Assert
        Assert.That(parse, Throws.TypeOf<FormatException>());
    }

    #endregion
}
