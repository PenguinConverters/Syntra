using System.Text;
using System.Text.Json;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Tests.Execution;

/// <summary>
/// Verifies how a row is written from its column names.
/// </summary>
[TestFixture]
public class RowShapeTests
{
    #region Methods

    /// <summary>
    /// A column name that is a path is written as nested objects, and a column left out is not
    /// written.
    /// </summary>
    [Test]
    public void Write_PathNames_NestsObjectsAndSkipsHiddenColumns()
    {
        //Arrange
        RowShape shape = new RowShape(["Name", "Buttons=>Approve=>.Method", "Buttons => Approve => .Link", null, "Buttons=>Reject=>.Method"]);
        object?[] values = ["Ada", "PATCH", "x/y", "hidden", "PATCH"];

        //Act
        string json = Write(shape, values);

        //Assert
        Assert.That(json, Is.EqualTo(
            """{"Name":"Ada","Buttons":{"Approve":{".Method":"PATCH",".Link":"x/y"},"Reject":{".Method":"PATCH"}}}"""));
    }

    /// <summary>
    /// A column that has a value and nested columns writes its value as a member of the object.
    /// </summary>
    [Test]
    public void Write_ValueWithNestedColumns_WritesTheValueAsMember()
    {
        //Arrange
        RowShape shape = new RowShape(["Stage", "Stage=>.FilterBy"]);
        object?[] values = ["1 of 3", "@Level"];

        //Act
        string json = Write(shape, values);

        //Assert
        Assert.That(json, Is.EqualTo("""{"Stage":{".Value":"1 of 3",".FilterBy":"@Level"}}"""));
    }

    /// <summary>
    /// Values are written in the JSON form of their type.
    /// </summary>
    [Test]
    public void Write_Values_UsesTheJsonFormOfEachType()
    {
        //Arrange
        RowShape shape = new RowShape(["Text", "Whole", "Exact", "Flag", "When", "Bytes", "Nothing", "Id"]);
        object?[] values =
        [
            "é",
            42L,
            12.50m,
            true,
            new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Unspecified),
            new byte[] { 1, 2, 3 },
            DBNull.Value,
            Guid.Parse("00000000-0000-0000-0000-00000000000a")
        ];

        //Act
        using JsonDocument document = JsonDocument.Parse(Write(shape, values));
        JsonElement row = document.RootElement;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(row.GetProperty("Text").GetString(), Is.EqualTo("é"));
            Assert.That(row.GetProperty("Whole").GetInt64(), Is.EqualTo(42));
            Assert.That(row.GetProperty("Exact").GetRawText(), Is.EqualTo("12.50"));
            Assert.That(row.GetProperty("Flag").GetBoolean(), Is.True);
            Assert.That(row.GetProperty("When").GetString(), Is.EqualTo("2026-01-02T03:04:05Z"));
            Assert.That(row.GetProperty("Bytes").GetString(), Is.EqualTo("AQID"));
            Assert.That(row.GetProperty("Nothing").ValueKind, Is.EqualTo(JsonValueKind.Null));
            Assert.That(row.GetProperty("Id").GetString(), Is.EqualTo("00000000-0000-0000-0000-00000000000a"));
        });
    }

    /// <summary>
    /// Writes one row and returns the JSON.
    /// </summary>
    /// <param name="shape">The shape of the row.</param>
    /// <param name="values">The values of the row.</param>
    /// <returns>The JSON text.</returns>
    private static string Write(RowShape shape, object?[] values)
    {
        using MemoryStream stream = new MemoryStream();

        using (Utf8JsonWriter writer = new Utf8JsonWriter(stream, new JsonWriterOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }))
        {
            shape.Write(writer, values);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    #endregion
}
