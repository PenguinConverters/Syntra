using System.DirectoryServices.Protocols;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Security;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class SecurityDescriptorTests
{
    #region Constants

    private const string DomainAdmins = "S-1-5-21-1000-2000-3000-512";
    private const string Helpdesk = "S-1-5-21-1000-2000-3000-1105";
    private const string AuthenticatedUsers = "S-1-5-11";
    private const string Administrators = "S-1-5-32-544";
    private const byte ContainerInherit = AccessControlEntry.ContainerInheritFlag;
    private const byte InheritOnly = AccessControlEntry.InheritOnlyFlag;
    private const byte Inherited = AccessControlEntry.InheritedFlag;

    #endregion

    #region Fields

    private static readonly Guid ResetPassword = Guid.Parse("00299570-246d-11d0-a768-00aa006e0529");
    private static readonly Guid UserClass = Guid.Parse("bf967aba-0de6-11d0-a285-00aa003049e2");
    private static readonly Guid Member = Guid.Parse("bf9679c0-0de6-11d0-a285-00aa003049e2");

    #endregion

    #region Methods

    [Test]
    public void Parse_OwnerGroupAndEntries_ReadsEveryPart()
    {
        //Arrange
        byte[] bytes = new SecurityDescriptorBuilder()
            .Owner(DomainAdmins)
            .Group(Administrators)
            .Add(AccessControlType.Allow, DirectoryRights.ReadControl | DirectoryRights.ListChildren, AuthenticatedUsers)
            .AddObject(AccessControlType.Allow, DirectoryRights.ExtendedRight, Helpdesk, ResetPassword, UserClass, ContainerInherit | InheritOnly)
            .Add(AccessControlType.Deny, DirectoryRights.Delete, Helpdesk, Inherited)
            .Build();

        //Act
        SecurityDescriptor descriptor = SecurityDescriptor.Parse(bytes);

        //Assert
        Assert.That(descriptor.OwnerSid, Is.EqualTo(DomainAdmins));
        Assert.That(descriptor.GroupSid, Is.EqualTo(Administrators));
        Assert.That(descriptor.IsDaclProtected, Is.False);
        Assert.That(descriptor.Entries, Has.Count.EqualTo(3));
        Assert.That(descriptor.Entries[1], Is.EqualTo(new AccessControlEntry(
            AccessControlType.Allow, DirectoryRights.ExtendedRight, Helpdesk, ResetPassword, UserClass, ContainerInherit | InheritOnly)));
        Assert.That(descriptor.Entries[1].Inheritance, Is.EqualTo(SecurityInheritance.Descendents));
        Assert.That(descriptor.Entries[2].Type, Is.EqualTo(AccessControlType.Deny));
        Assert.That(descriptor.Entries[2].IsInherited, Is.True);
    }

    [Test]
    public void Parse_ProtectedDacl_ReportsProtection()
    {
        //Arrange
        byte[] bytes = new SecurityDescriptorBuilder().Owner(DomainAdmins).Protect().Build();

        //Act
        SecurityDescriptor descriptor = SecurityDescriptor.Parse(bytes);

        //Assert
        Assert.That(descriptor.IsDaclProtected, Is.True);
        Assert.That(descriptor.Entries, Is.Empty);
    }

    [TestCase(new byte[] { 1, 0 })]
    [TestCase(new byte[] { 1, 0, 4, 0x80, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
    public void Parse_MalformedBytes_ThrowsFormatException(byte[] bytes)
    {
        //Arrange
        //Act
        //Assert
        Assert.That(() => SecurityDescriptor.Parse(bytes), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void Parse_EntryOverrunningDescriptor_ThrowsFormatException()
    {
        //Arrange
        byte[] bytes = new SecurityDescriptorBuilder().Add(AccessControlType.Allow, DirectoryRights.Delete, Helpdesk).Build();
        byte[] truncated = bytes[..^4];

        //Act
        //Assert
        Assert.That(() => SecurityDescriptor.Parse(truncated), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void GetPermissions_Default_ReturnsOwnerAndExplicitRightsOnePerBit()
    {
        //Arrange
        SecurityDescriptor descriptor = SecurityDescriptor.Parse(new SecurityDescriptorBuilder()
            .Owner(DomainAdmins)
            .AddObject(AccessControlType.Allow, DirectoryRights.ReadProperty | DirectoryRights.WriteProperty, Helpdesk, Member, Guid.Empty)
            .Add(AccessControlType.Allow, DirectoryRights.ReadControl, AuthenticatedUsers, Inherited)
            .Build());

        //Act
        IReadOnlyList<Permission> permissions = descriptor.GetPermissions();

        //Assert
        Assert.That(permissions, Is.EqualTo(new[]
        {
            new Permission(DomainAdmins, AccessControlType.Allow, Permission.OwnerRight, Guid.Empty, Guid.Empty, SecurityInheritance.None, false),
            new Permission(Helpdesk, AccessControlType.Allow, "ReadProperty", Member, Guid.Empty, SecurityInheritance.None, false),
            new Permission(Helpdesk, AccessControlType.Allow, "WriteProperty", Member, Guid.Empty, SecurityInheritance.None, false)
        }));
    }

    [Test]
    public void GetPermissions_IncludeInherited_PrefersTheExplicitOfTwoEqualRights()
    {
        //Arrange
        SecurityDescriptor descriptor = SecurityDescriptor.Parse(new SecurityDescriptorBuilder()
            .Add(AccessControlType.Allow, DirectoryRights.ReadControl, AuthenticatedUsers, Inherited)
            .Add(AccessControlType.Allow, DirectoryRights.ReadControl | DirectoryRights.Delete, AuthenticatedUsers)
            .Build());

        //Act
        IReadOnlyList<Permission> permissions = descriptor.GetPermissions(includeInherited: true);

        //Assert
        Assert.That(permissions.Select(permission => (permission.Right, permission.IsInherited)), Is.EqualTo(new[]
        {
            ("ReadControl", false),
            ("Delete", false)
        }));
    }

    [Test]
    public void GetRightNames_FullControlWithGenericBit_ReportsGenericAllThenTheRest()
    {
        //Arrange
        DirectoryRights rights = DirectoryRights.GenericAll | DirectoryRights.GenericRead;

        //Act
        List<string> names = SecurityDescriptor.GetRightNames(rights).ToList();

        //Assert
        Assert.That(names, Is.EqualTo(new[] { "GenericAll", "GenericRead" }));
    }

    [TestCase((byte)0, SecurityInheritance.None)]
    [TestCase(ContainerInherit, SecurityInheritance.All)]
    [TestCase((byte)(ContainerInherit | InheritOnly), SecurityInheritance.Descendents)]
    [TestCase((byte)(ContainerInherit | AccessControlEntry.NoPropagateInheritFlag), SecurityInheritance.SelfAndChildren)]
    [TestCase((byte)(ContainerInherit | AccessControlEntry.NoPropagateInheritFlag | InheritOnly), SecurityInheritance.Children)]
    public void Inheritance_AceFlags_MapToTheObjectsTheEntryAppliesTo(byte flags, SecurityInheritance expected)
    {
        //Arrange
        AccessControlEntry entry = new AccessControlEntry(AccessControlType.Allow, DirectoryRights.Delete, Helpdesk, Guid.Empty, Guid.Empty, flags);

        //Act
        SecurityInheritance inheritance = entry.Inheritance;

        //Assert
        Assert.That(inheritance, Is.EqualTo(expected));
    }

    [TestCase(new[] { "objectGUID", "nTSecurityDescriptor" }, SecurityDescriptor.ReadableParts)]
    [TestCase(new[] { "ntsecuritydescriptor;range=0-*" }, SecurityDescriptor.ReadableParts)]
    [TestCase(new[] { "objectGUID", "msDS-AllowedToActOnBehalfOfOtherIdentity" }, SecurityMasks.None)]
    public void GetSearchFlags_RequestedAttributes_RequestTheReadablePartsOnlyForTheSecurityDescriptor(string[] attributes, SecurityMasks expected)
    {
        //Arrange
        //Act
        SecurityMasks flags = SecurityDescriptor.GetSearchFlags(attributes);

        //Assert
        Assert.That(flags, Is.EqualTo(expected));
    }

    [Test]
    public void EncodeSecurityDescriptorFlags_OwnerGroupDacl_IsTheBerSequenceOfTheControl()
    {
        //Arrange
        //Act
        byte[] encoded = NovellLdapClient.EncodeSecurityDescriptorFlags(SecurityDescriptor.ReadableParts);

        //Assert
        Assert.That(encoded, Is.EqualTo(new byte[] { 0x30, 0x03, 0x02, 0x01, 0x07 }));
    }

    #endregion
}
