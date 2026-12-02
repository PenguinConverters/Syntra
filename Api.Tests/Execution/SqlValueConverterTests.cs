using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Tests.Execution;

/// <summary>
/// Verifies that a value sent to the database takes the declared type it is meant for.
/// </summary>
[TestFixture]
public class SqlValueConverterTests
{
    #region Methods

    /// <summary>
    /// A parameter carries the type and the length of the declaration, in characters.
    /// </summary>
    /// <param name="typeName">Name of the declared type.</param>
    /// <param name="bytes">Declared length in bytes.</param>
    /// <param name="expectedType">The expected parameter type.</param>
    /// <param name="expectedSize">The expected parameter size.</param>
    [TestCase("varchar", 36, SqlDbType.VarChar, 36)]
    [TestCase("nvarchar", 512, SqlDbType.NVarChar, 256)]
    [TestCase("nvarchar", -1, SqlDbType.NVarChar, -1)]
    [TestCase("sysname", 256, SqlDbType.Variant, 0)]
    [TestCase("timestamp", 8, SqlDbType.Binary, 8)]
    [TestCase("ntext", 16, SqlDbType.NVarChar, -1)]
    public void CreateParameter_UsesTheDeclaredTypeAndLength(string typeName, int bytes, SqlDbType expectedType, int expectedSize)
    {
        //Arrange
        CatalogType type = new CatalogType(typeName, bytes, 0, 0);

        //Act
        SqlParameter parameter = SqlValueConverter.CreateParameter("@p", type, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(parameter.SqlDbType, Is.EqualTo(expectedType));
            Assert.That(parameter.Size, Is.EqualTo(expectedSize));
            Assert.That(parameter.Value, Is.EqualTo(DBNull.Value));
        });
    }

    /// <summary>
    /// A literal of an address becomes a value of the declared type.
    /// </summary>
    [Test]
    public void FromLiteral_ConvertsToTheDeclaredType()
    {
        //Arrange
        CatalogType text = new CatalogType("varchar", 50, 0, 0);
        CatalogType whole = new CatalogType("int", 4, 10, 0);
        CatalogType exact = new CatalogType("decimal", 9, 9, 2);
        CatalogType moment = new CatalogType("datetime2", 8, 27, 7);
        CatalogType flag = new CatalogType("bit", 1, 1, 0);

        //Act
        object?[] values =
        [
            SqlValueConverter.FromLiteral("'o''brien'", text),
            SqlValueConverter.FromLiteral("plain", text),
            SqlValueConverter.FromLiteral("42", whole),
            SqlValueConverter.FromLiteral("12.5", exact),
            SqlValueConverter.FromLiteral("2026-01-02T03:04:05+01:00", moment),
            SqlValueConverter.FromLiteral("1", flag),
            SqlValueConverter.FromLiteral("null", text)
        ];

        //Assert
        Assert.That(values, Is.EqualTo(new object?[]
        {
            "o'brien", "plain", 42, 12.5m, new DateTime(2026, 1, 2, 2, 4, 5, DateTimeKind.Utc), true, null
        }));
    }

    /// <summary>
    /// A JSON value becomes a value of the declared type, and a JSON object is passed as text.
    /// </summary>
    [Test]
    public void FromJson_ConvertsToTheDeclaredType()
    {
        //Arrange
        using JsonDocument document = JsonDocument.Parse("""{"a":"x","b":7,"c":1.25,"d":true,"e":null,"f":{"k":[1,2]}}""");
        JsonElement root = document.RootElement;
        CatalogType text = new CatalogType("nvarchar", -1, 0, 0);

        //Act
        object?[] values =
        [
            SqlValueConverter.FromJson(root.GetProperty("a"), text),
            SqlValueConverter.FromJson(root.GetProperty("b"), new CatalogType("bigint", 8, 19, 0)),
            SqlValueConverter.FromJson(root.GetProperty("c"), new CatalogType("decimal", 9, 9, 2)),
            SqlValueConverter.FromJson(root.GetProperty("d"), new CatalogType("bit", 1, 1, 0)),
            SqlValueConverter.FromJson(root.GetProperty("e"), text),
            SqlValueConverter.FromJson(root.GetProperty("f"), text)
        ];

        //Assert
        Assert.That(values, Is.EqualTo(new object?[] { "x", 7L, 1.25m, true, null, """{"k":[1,2]}""" }));
    }

    /// <summary>
    /// A value that is not of the declared type is refused.
    /// </summary>
    /// <param name="literal">The literal.</param>
    /// <param name="typeName">Name of the declared type.</param>
    [TestCase("abc", "int")]
    [TestCase("99999999999", "int")]
    [TestCase("'x'", "uniqueidentifier")]
    [TestCase("yes", "bit")]
    [TestCase("tomorrow", "datetime2")]
    public void FromLiteral_WrongType_Throws(string literal, string typeName)
    {
        //Arrange
        CatalogType type = new CatalogType(typeName, 4, 0, 0);

        //Act
        FormatException? exception = Assert.Throws<FormatException>(() => SqlValueConverter.FromLiteral(literal, type));

        //Assert
        Assert.That(exception!.Message, Does.Contain(typeName));
    }

    /// <summary>
    /// The text a page is continued from converts back to the value it was written from.
    /// </summary>
    [Test]
    public void ToText_ThenFromText_RoundTrips()
    {
        //Arrange
        (object Value, CatalogType Type)[] samples =
        [
            (12.50m, new CatalogType("decimal", 9, 9, 2)),
            (new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Unspecified), new CatalogType("datetime2", 8, 27, 7)),
            (new byte[] { 0, 0, 0, 0, 0, 0, 7, 209 }, new CatalogType("timestamp", 8, 0, 0)),
            (Guid.Parse("7f0a1c1e-0000-4000-8000-000000000001"), new CatalogType("uniqueidentifier", 16, 0, 0)),
            (true, new CatalogType("bit", 1, 1, 0)),
            (1.1d, new CatalogType("float", 8, 53, 0))
        ];

        //Act
        List<object?> restored = samples
            .Select(sample => SqlValueConverter.FromText(SqlValueConverter.ToText(sample.Value), sample.Type))
            .ToList();

        //Assert
        Assert.That(restored, Is.EqualTo(samples.Select(sample => sample.Value)));
    }

    #endregion
}
