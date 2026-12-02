// -----------------------------------------------------------------------
// <copyright file="ValueClassifierTests.cs" company="Penguin Converters AG">
//     Copyright (c) Penguin Converters AG. All rights reserved.
// </copyright>
// <author>Syntra Team</author>
// -----------------------------------------------------------------------

using System.Text.Json;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Tests.Analysis;

[TestFixture]
public class ValueClassifierTests
{
    #region Methods

    [TestCase("2026-01-05T10:00:00Z", ValueKind.DateTime)]
    [TestCase("2026-01-05 10:00", ValueKind.DateTime)]
    [TestCase("2026-01-05T10:00:00.123+01:00", ValueKind.DateTime)]
    [TestCase("2026-01-05", ValueKind.Date)]
    [TestCase("42", ValueKind.Integer)]
    [TestCase("-7", ValueKind.Integer)]
    [TestCase("12.50", ValueKind.Decimal)]
    [TestCase("99999999999999999999", ValueKind.Decimal)]
    [TestCase("true", ValueKind.Boolean)]
    [TestCase("FALSE", ValueKind.Boolean)]
    [TestCase("d4248947-6dfd-4476-b73e-56825eaf225c", ValueKind.Guid)]
    [TestCase("{\"a\":1}", ValueKind.Json)]
    [TestCase("[1,2]", ValueKind.Json)]
    [TestCase("hello", ValueKind.Text)]
    [TestCase("", ValueKind.Empty)]
    public void Classify_Text_IsJudgedByContent(string text, ValueKind expected)
    {
        //Act
        Observation observation = ValueClassifier.Classify(text);

        //Assert
        Assert.That(observation.Kind, Is.EqualTo(expected));
    }

    [TestCase("007")]
    [TestCase("+5")]
    [TestCase("1e5")]
    [TestCase("1,5")]
    [TestCase("05.01.2026")]
    [TestCase("1/5/2026")]
    [TestCase("yes")]
    [TestCase("{not json}")]
    public void Classify_TextInAnAmbiguousSpelling_StaysText(string text)
    {
        //Act
        Observation observation = ValueClassifier.Classify(text);

        //Assert
        Assert.That(observation.Kind, Is.EqualTo(ValueKind.Text), "a value a target might read differently must not be typed");
    }

    [Test]
    public void Classify_Text_RecordsLengthAndCharacters()
    {
        //Act
        Observation ascii = ValueClassifier.Classify("Meier");
        Observation unicode = ValueClassifier.Classify("Müller");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(ascii.TextLength, Is.EqualTo(5));
            Assert.That(ascii.NonAscii, Is.False);
            Assert.That(unicode.TextLength, Is.EqualTo(6));
            Assert.That(unicode.NonAscii, Is.True);
            Assert.That(unicode.FromText, Is.True);
        });
    }

    [Test]
    public void Classify_Decimal_RecordsDigitsBeforeAndAfterThePoint()
    {
        //Act
        Observation observation = ValueClassifier.Classify("1234.50");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(observation.IntegerDigits, Is.EqualTo(4));
            Assert.That(observation.Scale, Is.EqualTo(2));
            Assert.That(observation.Number, Is.EqualTo(1234.50m));
        });
    }

    [Test]
    public void Classify_DateTimeText_RecordsFractionAndOffset()
    {
        //Act
        Observation utc = ValueClassifier.Classify("2026-01-05T10:00:00.123Z");
        Observation offset = ValueClassifier.Classify("2026-01-05T10:00:00+01:00");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(utc.FractionDigits, Is.EqualTo(3));
            Assert.That(utc.HasOffset, Is.False);
            Assert.That(offset.HasOffset, Is.True);
            Assert.That(offset.Instant, Is.EqualTo(new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc)));
        });
    }

    [Test]
    public void Classify_TypedValues_KeepTheirKind()
    {
        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(ValueClassifier.Classify(null).Kind, Is.EqualTo(ValueKind.Null));
            Assert.That(ValueClassifier.Classify(true).Kind, Is.EqualTo(ValueKind.Boolean));
            Assert.That(ValueClassifier.Classify(5).Kind, Is.EqualTo(ValueKind.Integer));
            Assert.That(ValueClassifier.Classify(5).Wide, Is.False);
            Assert.That(ValueClassifier.Classify(5L).Wide, Is.True);
            Assert.That(ValueClassifier.Classify(1.5m).Kind, Is.EqualTo(ValueKind.Decimal));
            Assert.That(ValueClassifier.Classify(1.5d).Kind, Is.EqualTo(ValueKind.Float));
            Assert.That(ValueClassifier.Classify(DateTime.UtcNow).Kind, Is.EqualTo(ValueKind.DateTime));
            Assert.That(ValueClassifier.Classify(Guid.NewGuid()).Kind, Is.EqualTo(ValueKind.Guid));
            Assert.That(ValueClassifier.Classify(new byte[] { 1, 2, 3 }).BinaryLength, Is.EqualTo(3));
        });
    }

    [Test]
    public void Classify_Array_RecordsElementsAndTheJsonItIsStoredAs()
    {
        //Arrange
        object?[] values = ["top", "person", "user"];

        //Act
        Observation observation = ValueClassifier.Classify(values);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(observation.Kind, Is.EqualTo(ValueKind.Array));
            Assert.That(observation.Elements, Is.EqualTo(3));
            Assert.That(observation.TextLength, Is.EqualTo("[\"top\",\"person\",\"user\"]".Length));
            Assert.That(observation.Identity, Is.Null, "a list is no candidate for a key");
        });
    }

    [Test]
    public void Classify_JsonElement_IsUnwrapped()
    {
        //Arrange
        using JsonDocument document = JsonDocument.Parse("{\"n\":5,\"d\":1.25,\"s\":\"2026-01-05\",\"o\":{\"x\":1},\"z\":null}");
        JsonElement root = document.RootElement;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(ValueClassifier.Classify(root.GetProperty("n")).Kind, Is.EqualTo(ValueKind.Integer));
            Assert.That(ValueClassifier.Classify(root.GetProperty("d")).Kind, Is.EqualTo(ValueKind.Decimal));
            Assert.That(ValueClassifier.Classify(root.GetProperty("s")).Kind, Is.EqualTo(ValueKind.Date));
            Assert.That(ValueClassifier.Classify(root.GetProperty("o")).Kind, Is.EqualTo(ValueKind.Json));
            Assert.That(ValueClassifier.Classify(root.GetProperty("z")).Kind, Is.EqualTo(ValueKind.Null));
        });
    }

    #endregion
}
