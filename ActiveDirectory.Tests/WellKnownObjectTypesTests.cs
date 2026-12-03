// -----------------------------------------------------------------------
// <copyright file="WellKnownObjectTypesTests.cs" company="Penguin Converters AG">
//     Copyright (c) Penguin Converters AG. All rights reserved.
// </copyright>
// <author>Syntra Team</author>
// -----------------------------------------------------------------------

namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class WellKnownObjectTypesTests
{
    #region Methods

    [TestCase("bf967aba-0de6-11d0-a285-00aa003049e2", "user")]
    [TestCase("bf967a86-0de6-11d0-a285-00aa003049e2", "computer")]
    [TestCase("bf967a9c-0de6-11d0-a285-00aa003049e2", "group")]
    [TestCase("bf967aa5-0de6-11d0-a285-00aa003049e2", "organizationalUnit")]
    [TestCase("7b8b558a-93a5-4af7-adca-c017e67f1057", "msDS-GroupManagedServiceAccount")]
    [TestCase("bf9679c0-0de6-11d0-a285-00aa003049e2", "member")]
    [TestCase("f3a64788-5306-11d1-a9c5-0000f80367c1", "servicePrincipalName")]
    [TestCase("5b47d60f-6090-40b2-9f37-2a4de88f3063", "msDS-KeyCredentialLink")]
    [TestCase("3f78c3e5-f79a-46bd-a0b8-9d18116ddc79", "msDS-AllowedToActOnBehalfOfOtherIdentity")]
    [TestCase("00299570-246d-11d0-a768-00aa006e0529", "User-Force-Change-Password")]
    [TestCase("1131f6ad-9c07-11d1-f79f-00c04fc2dcd2", "DS-Replication-Get-Changes-All")]
    [TestCase("4c164200-20c0-11d0-a768-00aa006e0529", "User-Account-Restrictions")]
    public void TryGetName_WellKnownGuid_ReturnsTheDirectoryName(string objectType, string expected)
    {
        //Arrange
        Guid guid = Guid.Parse(objectType);

        //Act
        bool found = WellKnownObjectTypes.TryGetName(guid, out string? name);

        //Assert
        Assert.That(found, Is.True);
        Assert.That(name, Is.EqualTo(expected));
    }

    [Test]
    public void TryGetName_UnknownGuid_ReturnsFalse()
    {
        //Arrange
        Guid guid = Guid.Parse("0d1f6e2a-7c3b-4e5f-8a9b-1c2d3e4f5a6b");

        //Act
        bool found = WellKnownObjectTypes.TryGetName(guid, out string? name);

        //Assert
        Assert.That(found, Is.False);
        Assert.That(name, Is.Null);
    }

    [Test]
    public void Names_EveryName_IsUnique()
    {
        //Arrange
        IReadOnlyDictionary<Guid, string> names = WellKnownObjectTypes.Names;

        //Act
        int distinct = names.Values.Distinct(StringComparer.OrdinalIgnoreCase).Count();

        //Assert
        Assert.That(distinct, Is.EqualTo(names.Count));
    }

    #endregion
}
