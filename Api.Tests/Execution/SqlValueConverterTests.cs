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
    /// A value a column is compared with has to be held by the type of the column exactly:
    /// text and binary data within its length, a number within its digits and decimal places,
    /// a point in time within its fraction of a second, a row version of eight bytes.
    /// </summary>
    /// <param name="literal">The literal.</param>
    /// <param name="typeName">Name of the declared type.</param>
    /// <param name="bytes">Maximum length of the type in bytes.</param>
    /// <param name="precision">Precision of the type.</param>
    /// <param name="scale">Scale of the type.</param>
    /// <param name="fits">Whether the value fits.</param>
    [TestCase("'ABCDEFGHIJ'", "varchar", 10, 0, 0, true)]
    [TestCase("'ABCDEFGHIJK'", "varchar", 10, 0, 0, false)]
    [TestCase("'ABCDEFGHIJ'", "nvarchar", 20, 0, 0, true)]
    [TestCase("'ABCDEFGHIJK'", "nvarchar", 20, 0, 0, false)]
    [TestCase("'ABCDEFGHIJK'", "nvarchar", -1, 0, 0, true)]
    [TestCase("'ABCDEFGHIJK'", "text", 16, 0, 0, true)]
    [TestCase("100.00", "decimal", 5, 9, 2, true)]
    [TestCase("100.5", "decimal", 5, 9, 2, true)]
    [TestCase("100.500", "decimal", 5, 9, 2, true)]
    [TestCase("100.004", "decimal", 5, 9, 2, false)]
    [TestCase("9999999.99", "decimal", 5, 9, 2, true)]
    [TestCase("10000000", "decimal", 5, 9, 2, false)]
    [TestCase("-10000000", "decimal", 5, 9, 2, false)]
    [TestCase("1.2345", "money", 8, 19, 4, true)]
    [TestCase("1.23456", "money", 8, 19, 4, false)]
    [TestCase("2026-01-01T10:00:00.123Z", "datetime2", 8, 23, 3, true)]
    [TestCase("2026-01-01T10:00:00.1234Z", "datetime2", 8, 23, 3, false)]
    [TestCase("2026-01-01T10:00:00.1234567Z", "datetime2", 8, 27, 7, true)]
    [TestCase("2026-01-01T10:00:00Z", "datetime2", 6, 19, 0, true)]
    [TestCase("2026-01-01T10:00:00.5Z", "datetime2", 6, 19, 0, false)]
    [TestCase("2026-01-01T10:00:00.123Z", "datetime", 8, 23, 3, true)]
    [TestCase("2026-01-01T10:00:00.1234Z", "datetime", 8, 23, 3, false)]
    [TestCase("2026-01-01T10:05:00Z", "smalldatetime", 4, 16, 0, true)]
    [TestCase("2026-01-01T10:05:30Z", "smalldatetime", 4, 16, 0, false)]
    [TestCase("2026-01-01T10:00:00.12+02:00", "datetimeoffset", 10, 34, 2, true)]
    [TestCase("2026-01-01T10:00:00.123+02:00", "datetimeoffset", 10, 34, 2, false)]
    [TestCase("10:00:00.1", "time", 5, 16, 1, true)]
    [TestCase("10:00:00.12", "time", 5, 16, 1, false)]
    [TestCase("AAAAAAAAB9E=", "timestamp", 8, 0, 0, true)]
    [TestCase("AAAA", "timestamp", 8, 0, 0, false)]
    [TestCase("AAAAAAAAB9EA", "timestamp", 8, 0, 0, false)]
    [TestCase("AAAA", "varbinary", 3, 0, 0, true)]
    [TestCase("AAAAAA==", "varbinary", 3, 0, 0, false)]
    public void EnsureFits_ComparedValue_HasToBeHeldExactly(string literal, string typeName, int bytes, int precision, int scale, bool fits)
    {
        //Arrange
        CatalogType type = new CatalogType(typeName, bytes, (byte)precision, (byte)scale);
        object? value = SqlValueConverter.FromLiteral(literal, type);

        //Act
        Exception? thrown = Catch(() => SqlValueConverter.EnsureFits(value, type, true));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(thrown is null, Is.EqualTo(fits), thrown?.Message);

            if (!fits)
                Assert.That(thrown, Is.TypeOf<FormatException>());
        });
    }

    /// <summary>
    /// A value that is assigned must not be longer than the type and has to be within its
    /// range, while decimal places and fractions of a second beyond its scale are left to the
    /// database to round.
    /// </summary>
    /// <param name="literal">The literal.</param>
    /// <param name="typeName">Name of the declared type.</param>
    /// <param name="bytes">Maximum length of the type in bytes.</param>
    /// <param name="precision">Precision of the type.</param>
    /// <param name="scale">Scale of the type.</param>
    /// <param name="fits">Whether the value fits.</param>
    [TestCase("'ABCDEFGHIJK'", "varchar", 10, 0, 0, false)]
    [TestCase("AAAAAA==", "varbinary", 3, 0, 0, false)]
    [TestCase("10000000", "decimal", 5, 9, 2, false)]
    [TestCase("100.004", "decimal", 5, 9, 2, true)]
    [TestCase("2026-01-01T10:00:00.1234Z", "datetime2", 8, 23, 3, true)]
    [TestCase("1.23456", "money", 8, 19, 4, true)]
    public void EnsureFits_AssignedValue_ChecksLengthAndRangeOnly(string literal, string typeName, int bytes, int precision, int scale, bool fits)
    {
        //Arrange
        CatalogType type = new CatalogType(typeName, bytes, (byte)precision, (byte)scale);
        object? value = SqlValueConverter.FromLiteral(literal, type);

        //Act
        Exception? thrown = Catch(() => SqlValueConverter.EnsureFits(value, type, false));

        //Assert
        Assert.That(thrown is null, Is.EqualTo(fits), thrown?.Message);
    }

    /// <summary>
    /// No value at all fits every type.
    /// </summary>
    [Test]
    public void EnsureFits_Null_Fits()
    {
        //Arrange
        CatalogType type = new CatalogType("varchar", 10, 0, 0);

        //Act
        Exception? thrown = Catch(() => SqlValueConverter.EnsureFits(null, type, true));

        //Assert
        Assert.That(thrown, Is.Null);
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

    /// <summary>
    /// Runs an action and returns what it threw.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <returns>The exception, or <c>null</c> when the action completed.</returns>
    private static Exception? Catch(Action action)
    {
        try
        {
            action();
            return null;
        }
        catch (FormatException exception)
        {
            return exception;
        }
    }

    #endregion
}
