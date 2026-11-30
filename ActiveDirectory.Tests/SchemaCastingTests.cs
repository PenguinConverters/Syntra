using System.Text;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class SchemaCastingTests
{
    #region Methods

    private static byte[][] Bytes(params string[] values)
    {
        return values.Select(value => Encoding.UTF8.GetBytes(value)).ToArray();
    }

    [Test]
    [TestCase("2.5.5.8", 1, AttributeType.Boolean)]
    [TestCase("2.5.5.9", 2, AttributeType.Integer)]
    [TestCase("2.5.5.9", 10, AttributeType.Integer)]
    [TestCase("2.5.5.16", 65, AttributeType.LargeInteger)]
    [TestCase("2.5.5.11", 23, AttributeType.DateTime)]
    [TestCase("2.5.5.11", 24, AttributeType.DateTime)]
    [TestCase("2.5.5.17", 4, AttributeType.Sid)]
    [TestCase("2.5.5.10", 4, AttributeType.Base64)]
    [TestCase("2.5.5.15", 66, AttributeType.Base64)]
    [TestCase("2.5.5.1", 127, AttributeType.String)]
    [TestCase("2.5.5.12", 64, AttributeType.String)]
    [TestCase("2.5.5.5", 22, AttributeType.String)]
    [TestCase("2.5.5.2", 6, AttributeType.String)]
    [TestCase("9.9.9.9", 0, AttributeType.String)]
    public void MapType_SyntaxPair_MapsToRepresentation(string attributeSyntax, int omSyntax, AttributeType expected)
    {
        //Act
        AttributeType type = SchemaProvider.MapType(attributeSyntax, omSyntax);

        //Assert
        Assert.That(type, Is.EqualTo(expected));
    }

    [Test]
    public void CreateDecoder_SingleValued_ReturnsScalar()
    {
        //Arrange
        Func<byte[][], object?> decoder = SchemaProvider.CreateDecoder(AttributeType.Integer, true);

        //Act
        object? value = decoder(Bytes("512"));

        //Assert
        Assert.That(value, Is.EqualTo(512));
    }

    [Test]
    public void CreateDecoder_MultiValued_ReturnsArrayWhateverTheCount()
    {
        //Arrange
        Func<byte[][], object?> decoder = SchemaProvider.CreateDecoder(AttributeType.String, false);

        //Act
        object? one = decoder(Bytes("a"));
        object? two = decoder(Bytes("a", "b"));

        //Assert
        Assert.That(one, Is.EqualTo(new object?[] { "a" }));
        Assert.That(two, Is.EqualTo(new object?[] { "a", "b" }));
    }

    [Test]
    public void CreateDecoder_OverrideMakesMultiValuedScalar_ReturnsFirstValue()
    {
        //Arrange
        AttributeSchema schema = new AttributeSchema("description", "2.5.5.12", 64, false, AttributeType.String);
        AttributeOverride attributeOverride = new AttributeOverride { MultiValue = false };

        //Act
        object? value = SchemaProvider.CreateDecoder(schema, attributeOverride)(Bytes("first", "second"));

        //Assert
        Assert.That(value, Is.EqualTo("first"));
    }

    [Test]
    public void CreateDecoder_OverrideChangesType_KeepsSchemaShape()
    {
        //Arrange
        AttributeSchema schema = new AttributeSchema("lastLogonTimestamp", "2.5.5.16", 65, true, AttributeType.LargeInteger);
        AttributeOverride attributeOverride = new AttributeOverride { Type = "filetime" };

        //Act
        object? value = SchemaProvider.CreateDecoder(schema, attributeOverride)(Bytes("134399823256456653"));

        //Assert
        Assert.That(value, Is.EqualTo(DateTime.FromFileTimeUtc(134399823256456653)));
    }

    [Test]
    public void CreateDecoder_OverrideWithoutSchema_UsesOverride()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        AttributeOverride attributeOverride = new AttributeOverride { Type = "Guid", MultiValue = false };

        //Act
        object? value = SchemaProvider.CreateDecoder(null, attributeOverride)([guid.ToByteArray()]);

        //Assert
        Assert.That(value, Is.EqualTo(guid.ToString()));
    }

    [Test]
    public void CreateDecoder_OverrideWithUnknownType_Throws()
    {
        //Arrange
        AttributeOverride attributeOverride = new AttributeOverride { Type = "Nonsense" };

        //Assert
        Assert.That(() => SchemaProvider.CreateDecoder(null, attributeOverride), Throws.ArgumentException);
    }

    [Test]
    public void Flatten_ArrayDecoder_ReturnsFirstElement()
    {
        //Arrange
        Func<byte[][], object?> decoder = SchemaProvider.Flatten(SchemaProvider.Array(SchemaProvider.DecoderUnicode));

        //Act
        object? value = decoder(Bytes("first", "second"));

        //Assert
        Assert.That(value, Is.EqualTo("first"));
    }

    [Test]
    public void DecodeDefault_Text_IsScalarForOneValueAndArrayForSeveral()
    {
        //Act
        object? one = SchemaProvider.DecodeDefault(Bytes("a"));
        object? two = SchemaProvider.DecodeDefault(Bytes("a", "b"));

        //Assert
        Assert.That(one, Is.EqualTo("a"));
        Assert.That(two, Is.EqualTo(new object?[] { "a", "b" }));
    }

    [Test]
    public void DecodeDefault_BytesThatAreNotText_BecomeBase64()
    {
        //Arrange
        byte[] binary = [0xFF, 0xFE, 0x00, 0x80];

        //Act
        object? value = SchemaProvider.DecodeDefault([binary]);

        //Assert
        Assert.That(value, Is.EqualTo(Convert.ToBase64String(binary)));
    }

    [Test]
    [TestCase("0")]
    [TestCase("9223372036854775807")]
    [TestCase("not a number")]
    public void DecoderFileTime_NeverOrUnreadable_ReturnsNull(string value)
    {
        //Act
        object? decoded = SchemaProvider.DecoderFileTime(Encoding.UTF8.GetBytes(value));

        //Assert
        Assert.That(decoded, Is.Null);
    }

    [Test]
    public void DecoderInteger_NotANumber_ReturnsTextRatherThanZero()
    {
        //Act
        object? decoded = SchemaProvider.DecoderInteger(Encoding.UTF8.GetBytes("abc"));

        //Assert
        Assert.That(decoded, Is.EqualTo("abc"));
    }

    [Test]
    public void DecoderDateTime_GeneralizedTime_ReturnsUtc()
    {
        //Act
        object? decoded = SchemaProvider.DecoderDateTime(Encoding.UTF8.GetBytes("20261124082525.0Z"));

        //Assert
        Assert.That(decoded, Is.EqualTo(new DateTime(2026, 11, 24, 8, 25, 25, DateTimeKind.Utc)));
        Assert.That(((DateTime)decoded!).Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [Test]
    public async Task GetDecodersAsync_SchemaOfDirectory_DecidesTypeAndShape()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory().AddDefaultSchema();
        await using Connection connection = new ConnectionBuilder()
            .AddDomainController("dc01.example.com")
            .AddBaseDN("DC=example,DC=com")
            .SetPageSize(4)
            .SetClientFactory(_ => directory.CreateClient())
            .Build();

        //Act
        Dictionary<string, Func<byte[][], object?>> decoders = await new SchemaProvider(connection).GetDecodersAsync();

        //Assert
        Assert.That(decoders, Has.Count.EqualTo(13));
        Assert.That(decoders["USNCHANGED"](Bytes("42")), Is.EqualTo(42L));
        Assert.That(decoders["description"](Bytes("x")), Is.EqualTo(new object?[] { "x" }));
        Assert.That(decoders["sAMAccountName"](Bytes("x")), Is.EqualTo("x"));
        Assert.That(decoders["isDeleted"](Bytes("TRUE")), Is.EqualTo(true));
    }

    [Test]
    public async Task GetAttributesAsync_ServerNamesNoSchemaPartition_Throws()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();
        directory.Add(string.Empty, ("dnsHostName", ["dc01.example.com"]));

        await using Connection connection = new ConnectionBuilder()
            .AddDomainController("dc01.example.com")
            .AddBaseDN("DC=example,DC=com")
            .SetClientFactory(_ => directory.CreateClient())
            .Build();

        //Assert
        Assert.That(async () => await new SchemaProvider(connection).GetAttributesAsync(), Throws.InvalidOperationException);
    }

    #endregion
}
