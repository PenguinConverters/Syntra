namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class ReplicationTimeTests
{
    #region Constants

    private const string DomainControllerValue =
        "<DS_REPL_VALUE_META_DATA>\n" +
        "\t<pszAttributeName>member</pszAttributeName>\n" +
        "\t<pszObjectDn>CN=Administrator,CN=Users,DC=example,DC=com</pszObjectDn>\n" +
        "\t<cbData>0</cbData>\n" +
        "\t<pbData></pbData>\n" +
        "\t<ftimeDeleted>1601-01-01T00:00:00Z</ftimeDeleted>\n" +
        "\t<ftimeCreated>2026-06-05T23:47:28Z</ftimeCreated>\n" +
        "\t<dwVersion>1</dwVersion>\n" +
        "\t<ftimeLastOriginatingChange>2026-06-05T23:47:28Z</ftimeLastOriginatingChange>\n" +
        "\t<uuidLastOriginatingDsaInvocationID>992cafb6-d097-4903-bc27-554aebf6a5be</uuidLastOriginatingDsaInvocationID>\n" +
        "\t<usnOriginatingChange>12384</usnOriginatingChange>\n" +
        "\t<usnLocalChange>12384</usnLocalChange>\n" +
        "\t<pszLastOriginatingDsaDN>CN=NTDS Settings,CN=DC01,CN=Servers,CN=Site,CN=Sites,CN=Configuration,DC=example,DC=com</pszLastOriginatingDsaDN>\n" +
        "</DS_REPL_VALUE_META_DATA>\n\0";

    #endregion

    #region Methods

    [Test]
    public void TryParse_ValueAsDomainControllerSendsIt_IsParsed()
    {
        //Act
        bool parsed = ReplValueMetaData.TryParse(DomainControllerValue, out ReplValueMetaData? metaData);

        //Assert
        Assert.That(parsed, Is.True);
        Assert.That(metaData!.AttributeName, Is.EqualTo("member"));
        Assert.That(metaData.ObjectDn, Is.EqualTo("CN=Administrator,CN=Users,DC=example,DC=com"));
        Assert.That(metaData.Version, Is.EqualTo(1));
        Assert.That(metaData.LocalChangeUsn, Is.EqualTo(12384));
        Assert.That(metaData.IsDeleted, Is.False);
        Assert.That(metaData.GetLastOriginatingChangeDateTime(), Is.EqualTo(new DateTime(2026, 6, 5, 23, 47, 28, DateTimeKind.Utc)));
    }

    [Test]
    public void IsDeleted_IsoDeletedTime_ReturnsTrue()
    {
        //Arrange
        ReplValueMetaData metaData = new ReplValueMetaData { DeletedTime = "2026-11-18T09:14:03Z" };

        //Act
        bool deleted = metaData.IsDeleted;

        //Assert
        Assert.That(deleted, Is.True);
    }

    [Test]
    [TestCase(null)]
    [TestCase("")]
    [TestCase("0")]
    [TestCase("1601-01-01T00:00:00Z")]
    [TestCase("garbage")]
    public void TryParse_NoPointInTime_ReturnsFalse(string? value)
    {
        //Act
        bool parsed = ReplicationTime.TryParse(value, out _);

        //Assert
        Assert.That(parsed, Is.False);
    }

    [Test]
    public void TryParse_IsoText_ReturnsUtc()
    {
        //Act
        bool parsed = ReplicationTime.TryParse("2026-06-05T23:47:28Z", out DateTime timestamp);

        //Assert
        Assert.That(parsed, Is.True);
        Assert.That(timestamp, Is.EqualTo(new DateTime(2026, 6, 5, 23, 47, 28, DateTimeKind.Utc)));
        Assert.That(timestamp.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    #endregion
}
