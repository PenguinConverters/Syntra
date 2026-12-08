using Oracle.ManagedDataAccess.Client;
using PenguinConverters.Syntra.Provider.Oracle.Settings;
using PenguinConverters.Syntra.Provider.Oracle.Source;

namespace PenguinConverters.Syntra.Provider.Oracle.Tests.Source;

[TestFixture]
public class OffsetTests
{
    #region Methods

    [Test]
    public void IsGreater_NumbersOfDifferentLength_ComparesByValue()
    {
        //Act
        bool greater = Offset.IsGreater(1000m, 999m);

        //Assert
        Assert.That(greater, Is.True);
    }

    [Test]
    public void IsGreater_NothingReadYet_IsTrue()
    {
        //Act
        bool greater = Offset.IsGreater(new DateTime(2026, 1, 1), null);

        //Assert
        Assert.That(greater, Is.True);
    }

    [Test]
    public void IsGreater_EarlierDate_IsFalse()
    {
        //Act
        bool greater = Offset.IsGreater(new DateTime(2025, 1, 1), new DateTime(2026, 1, 1));

        //Assert
        Assert.That(greater, Is.False);
    }

    [Test]
    public void IsSupported_BinaryValue_IsFalse()
    {
        //Act
        bool supported = Offset.IsSupported(new byte[] { 1 });

        //Assert
        Assert.That(supported, Is.False);
    }

    [Test]
    public void TryRead_DescribedNumber_ReadsItBackWithTheColumnType()
    {
        //Arrange
        State state = Offset.Describe("MODIFIED", 1718705418054m, "Decimal");

        //Act
        bool read = Offset.TryRead(state, out object? value, out OracleDbType? oracleType);

        //Assert
        Assert.That(read, Is.True);
        Assert.That(value, Is.EqualTo(1718705418054m));
        Assert.That(oracleType, Is.EqualTo(OracleDbType.Decimal));
    }

    [Test]
    public void TryRead_DescribedDate_ReadsItBackExactly()
    {
        //Arrange
        DateTime modified = new DateTime(2026, 12, 9, 13, 45, 12, 123, DateTimeKind.Unspecified).AddTicks(4567);
        State state = Offset.Describe("MODIFIED", modified, "Date");

        //Act
        bool read = Offset.TryRead(state, out object? value, out OracleDbType? oracleType);

        //Assert
        Assert.That(read, Is.True);
        Assert.That(value, Is.EqualTo(modified));
        Assert.That(((DateTime)value!).Kind, Is.EqualTo(DateTimeKind.Unspecified));
        Assert.That(oracleType, Is.EqualTo(OracleDbType.Date));
    }

    [Test]
    public void TryRead_UnknownOracleType_LeavesTheTypeToTheValue()
    {
        //Arrange
        State state = Offset.Describe("CODE", "A-17", null);

        //Act
        bool read = Offset.TryRead(state, out object? value, out OracleDbType? oracleType);

        //Assert
        Assert.That(read, Is.True);
        Assert.That(value, Is.EqualTo("A-17"));
        Assert.That(oracleType, Is.Null);
    }

    [TestCase("System.Byte[]", "AQ==")]
    [TestCase("System.Decimal", "not a number")]
    public void TryRead_ValueThatCannotBeRead_IsFalse(string type, string offset)
    {
        //Arrange
        State state = new State { OffsetColumn = "MODIFIED", Offset = offset, OffsetType = type };

        //Act
        bool read = Offset.TryRead(state, out object? value, out OracleDbType? _);

        //Assert
        Assert.That(read, Is.False);
        Assert.That(value, Is.Null);
    }

    #endregion
}
