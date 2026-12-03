using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace PenguinConverters.Syntra.ActiveDirectory;

/// <summary>
/// Names the GUIDs an access control entry limits its rights by when the directory itself does
/// not: the <c>schemaIDGUID</c> of the classes and attributes of the base schema an access
/// control list commonly names, by LDAP display name, and the <c>rightsGuid</c> of every extended
/// right, property set and validated write Windows Server defines, by common name.
/// </summary>
/// <remarks>
/// These GUIDs are fixed by Microsoft and the same in every forest; the names are those the
/// directory returns, so a name taken from here equals the one read from the schema. Where a
/// validated write shares its GUID with the attribute it writes, the attribute name is given,
/// as the schema is read first. The names read from the directory take precedence; schema
/// extensions whose GUIDs differ per forest, such as the attributes of legacy LAPS, are named
/// only by the directory.
/// </remarks>
public static class WellKnownObjectTypes
{
    #region Fields

    /// <summary>The names, keyed by GUID.</summary>
    private static readonly FrozenDictionary<Guid, string> NamesByGuid = new Dictionary<Guid, string>
    {                { new Guid("bf967915-0de6-11d0-a285-00aa003049e2"), "accountExpires" },
                { new Guid("bf967918-0de6-11d0-a285-00aa003049e2"), "adminCount" },
                { new Guid("00fbf30c-91fe-11d1-aebc-0000f80367c1"), "altSecurityIdentities" },
                { new Guid("bf967a81-0de6-11d0-a285-00aa003049e2"), "builtinDomain" },
                { new Guid("3fdfee50-47f4-11d1-a9c3-0000f80367c1"), "certificationAuthority" },
                { new Guid("bf96793f-0de6-11d0-a285-00aa003049e2"), "cn" },
                { new Guid("bf967a86-0de6-11d0-a285-00aa003049e2"), "computer" },
                { new Guid("5cb41ed0-0e4c-11d0-a286-00aa003049e2"), "contact" },
                { new Guid("bf967a8b-0de6-11d0-a285-00aa003049e2"), "container" },
                { new Guid("bf967950-0de6-11d0-a285-00aa003049e2"), "description" },
                { new Guid("bf967953-0de6-11d0-a285-00aa003049e2"), "displayName" },
                { new Guid("bf9679e4-0de6-11d0-a285-00aa003049e2"), "distinguishedName" },
                { new Guid("72e39547-7b18-11d1-adef-00c04fd8d5cd"), "dNSHostName" },
                { new Guid("e0fa1e8c-9b45-11d0-afdd-00c04fd930c9"), "dnsNode" },
                { new Guid("e0fa1e8b-9b45-11d0-afdd-00c04fd930c9"), "dnsZone" },
                { new Guid("19195a5b-6da0-11d0-afd3-00c04fd930c9"), "domainDNS" },
                { new Guid("89e31c12-8530-11d0-afda-00c04fd930c9"), "foreignSecurityPrincipal" },
                { new Guid("f30e3bc1-9ff0-11d1-b603-0000f80367c1"), "gPCFileSysPath" },
                { new Guid("f30e3bbe-9ff0-11d1-b603-0000f80367c1"), "gPLink" },
                { new Guid("f30e3bbf-9ff0-11d1-b603-0000f80367c1"), "gPOptions" },
                { new Guid("bf967a9c-0de6-11d0-a285-00aa003049e2"), "group" },
                { new Guid("f30e3bc2-9ff0-11d1-b603-0000f80367c1"), "groupPolicyContainer" },
                { new Guid("bf967985-0de6-11d0-a285-00aa003049e2"), "homeDirectory" },
                { new Guid("4828cc14-1437-45bc-9b07-ad6f015e5f28"), "inetOrgPerson" },
                { new Guid("28630ebf-41d5-11d1-a9c1-0000f80367c1"), "lockoutTime" },
                { new Guid("bf9679ab-0de6-11d0-a285-00aa003049e2"), "logonHours" },
                { new Guid("bf967961-0de6-11d0-a285-00aa003049e2"), "mail" },
                { new Guid("0296c120-40da-11d1-a9c0-0000f80367c1"), "managedBy" },
                { new Guid("bf9679c0-0de6-11d0-a285-00aa003049e2"), "member" },
                { new Guid("80863791-dbe9-4eb8-837e-7f0ab55d9ac7"), "msDS-AdditionalDnsHostName" },
                { new Guid("3f78c3e5-f79a-46bd-a0b8-9d18116ddc79"), "msDS-AllowedToActOnBehalfOfOtherIdentity" },
                { new Guid("800d94d7-b7a1-42a1-b14d-7cae1423d07f"), "msDS-AllowedToDelegateTo" },
                { new Guid("23773dc2-b63a-11d2-90e1-00c04fd91ab1"), "mS-DS-ConsistencyGuid" },
                { new Guid("0feb936f-47b3-49f2-9386-1dedc2c23765"), "msDS-DelegatedManagedServiceAccount" },
                { new Guid("7b8b558a-93a5-4af7-adca-c017e67f1057"), "msDS-GroupManagedServiceAccount" },
                { new Guid("888eedd6-ce04-df40-b462-b8a50e41ba38"), "msDS-GroupMSAMembership" },
                { new Guid("80641043-15a2-40e1-92a2-8ca866f70776"), "msDS-HostServiceAccount" },
                { new Guid("5b47d60f-6090-40b2-9f37-2a4de88f3063"), "msDS-KeyCredentialLink" },
                { new Guid("e362ed86-b728-0842-b27d-2dea7a9df218"), "msDS-ManagedPassword" },
                { new Guid("ce206244-5827-4a86-ba1c-1c0c386c1b64"), "msDS-ManagedServiceAccount" },
                { new Guid("3bcd9db8-f84b-451c-952f-6c52b81f9ec6"), "msDS-PasswordSettings" },
                { new Guid("20119867-1d04-4ab7-9371-cfc3d5df0afd"), "msDS-SupportedEncryptionTypes" },
                { new Guid("ea1dddc4-60ff-416e-8cc0-17cee534bce7"), "msPKI-Certificate-Name-Flag" },
                { new Guid("d15ef7d8-f226-46db-ae79-b34e560bd12c"), "msPKI-Enrollment-Flag" },
                { new Guid("9201ac6f-1d69-4dfb-802e-d95510109599"), "msTSInitialProgram" },
                { new Guid("bf967a0e-0de6-11d0-a285-00aa003049e2"), "name" },
                { new Guid("bf9679e3-0de6-11d0-a285-00aa003049e2"), "nTSecurityDescriptor" },
                { new Guid("bf9679e5-0de6-11d0-a285-00aa003049e2"), "objectClass" },
                { new Guid("bf967aa5-0de6-11d0-a285-00aa003049e2"), "organizationalUnit" },
                { new Guid("e5209ca2-3bba-11d2-90cc-00c04fd91ab1"), "pKICertificateTemplate" },
                { new Guid("ee4aa692-3bba-11d2-90cc-00c04fd91ab1"), "pKIEnrollmentService" },
                { new Guid("18976af6-3b9e-11d2-90cc-00c04fd91ab1"), "pKIExtendedKeyUsage" },
                { new Guid("bf967a00-0de6-11d0-a285-00aa003049e2"), "primaryGroupID" },
                { new Guid("bf967aa8-0de6-11d0-a285-00aa003049e2"), "printQueue" },
                { new Guid("bf967a05-0de6-11d0-a285-00aa003049e2"), "profilePath" },
                { new Guid("bf967a0a-0de6-11d0-a285-00aa003049e2"), "pwdLastSet" },
                { new Guid("3e0abfd0-126a-11d0-a060-00aa006c33ed"), "sAMAccountName" },
                { new Guid("bf9679a8-0de6-11d0-a285-00aa003049e2"), "scriptPath" },
                { new Guid("28630ec1-41d5-11d1-a9c1-0000f80367c1"), "serviceConnectionPoint" },
                { new Guid("f3a64788-5306-11d1-a9c5-0000f80367c1"), "servicePrincipalName" },
                { new Guid("17eb4278-d167-11d0-b002-0000f80367c1"), "sIDHistory" },
                { new Guid("bf967ab3-0de6-11d0-a285-00aa003049e2"), "site" },
                { new Guid("bf967ab8-0de6-11d0-a285-00aa003049e2"), "trustedDomain" },
                { new Guid("bf9679e1-0de6-11d0-a285-00aa003049e2"), "unicodePwd" },
                { new Guid("bf967aba-0de6-11d0-a285-00aa003049e2"), "user" },
                { new Guid("bf967a68-0de6-11d0-a285-00aa003049e2"), "userAccountControl" },
                { new Guid("bf967a7f-0de6-11d0-a285-00aa003049e2"), "userCertificate" },
                { new Guid("bf967a6e-0de6-11d0-a285-00aa003049e2"), "userPassword" },
                { new Guid("28630ebb-41d5-11d1-a9c1-0000f80367c1"), "userPrincipalName" },
                { new Guid("bf9679d7-0de6-11d0-a285-00aa003049e2"), "userWorkstations" },
                { new Guid("440820ad-65b4-11d1-a3da-0000f875ae0d"), "Add-GUID" },
                { new Guid("1abd7cf8-0a99-11d1-adbb-00c04fd8d5cd"), "Allocate-Rids" },
                { new Guid("68b1d179-0d15-4d4f-ab71-46152e79a7bc"), "Allowed-To-Authenticate" },
                { new Guid("edacfd8f-ffb3-11d1-b41d-00a0c968f939"), "Apply-Group-Policy" },
                { new Guid("a05b8cc2-17bc-4802-a710-e7c15ab866a2"), "Certificate-AutoEnrollment" },
                { new Guid("0e10c968-78fb-11d2-90d4-00c04f79dc55"), "Certificate-Enrollment" },
                { new Guid("014bf69c-7b3b-11d1-85f6-08002be74fab"), "Change-Domain-Master" },
                { new Guid("cc17b1fb-33d9-11d2-97d4-00c04fd8d5cd"), "Change-Infrastructure-Master" },
                { new Guid("bae50096-4752-11d1-9052-00c04fc2d4cf"), "Change-PDC" },
                { new Guid("d58d5f36-0a98-11d1-adbb-00c04fd8d5cd"), "Change-Rid-Master" },
                { new Guid("e12b56b6-0a95-11d1-adbb-00c04fd8d5cd"), "Change-Schema-Master" },
                { new Guid("e2a36dc9-ae17-47c3-b58b-be34c55ba633"), "Create-Inbound-Forest-Trust" },
                { new Guid("fec364e0-0a98-11d1-adbb-00c04fd8d5cd"), "Do-Garbage-Collection" },
                { new Guid("ab721a52-1e2f-11d0-9819-00aa0040529b"), "Domain-Administer-Server" },
                { new Guid("b8119fd0-04f6-4762-ab7a-4986c76b3f9a"), "Domain-Other-Parameters" },
                { new Guid("c7407360-20bf-11d0-a768-00aa006e0529"), "Domain-Password" },
                { new Guid("88a9933e-e5c8-4f2a-9dd7-2527416b8092"), "DS-Bypass-Quota" },
                { new Guid("69ae6200-7f46-11d2-b9ad-00c04f79f805"), "DS-Check-Stale-Phantoms" },
                { new Guid("3e0f7e18-2c7a-4c10-ba82-4d926db99a3e"), "DS-Clone-Domain-Controller" },
                { new Guid("2f16c4a5-b98e-432c-952a-cb388ba33f2e"), "DS-Execute-Intentions-Script" },
                { new Guid("9923a32a-3607-11d2-b9be-0000f87a36b2"), "DS-Install-Replica" },
                { new Guid("4ecc03fe-ffc0-4947-b630-eb672a8a9dbc"), "DS-Query-Self-Quota" },
                { new Guid("084c93a2-620d-4879-a836-f0ae47de0e89"), "DS-Read-Partition-Secrets" },
                { new Guid("1131f6aa-9c07-11d1-f79f-00c04fc2dcd2"), "DS-Replication-Get-Changes" },
                { new Guid("1131f6ad-9c07-11d1-f79f-00c04fc2dcd2"), "DS-Replication-Get-Changes-All" },
                { new Guid("89e95b76-444d-4c62-991a-0facbeda640c"), "DS-Replication-Get-Changes-In-Filtered-Set" },
                { new Guid("1131f6ac-9c07-11d1-f79f-00c04fc2dcd2"), "DS-Replication-Manage-Topology" },
                { new Guid("f98340fb-7c5b-4cdb-a00b-2ebdfa115a96"), "DS-Replication-Monitor-Topology" },
                { new Guid("1131f6ab-9c07-11d1-f79f-00c04fc2dcd2"), "DS-Replication-Synchronize" },
                { new Guid("4125c71f-7fac-4ff0-bcb7-f09a41325286"), "DS-Set-Owner" },
                { new Guid("9b026da6-0d3c-465c-8bee-5199d7165cba"), "DS-Validated-Write-Computer" },
                { new Guid("94825a8d-b171-4116-8146-1e34d8f54401"), "DS-Write-Partition-Secrets" },
                { new Guid("e45795b2-9455-11d1-aebd-0000f80367c1"), "Email-Information" },
                { new Guid("05c74c5e-4deb-43b4-bd9f-86664c2a7fd5"), "Enable-Per-User-Reversibly-Encrypted-Password" },
                { new Guid("59ba2f42-79a2-11d0-9020-00c04fc2d3cf"), "General-Information" },
                { new Guid("b7b1b3de-ab09-4242-9e30-9980e5d322f7"), "Generate-RSoP-Logging" },
                { new Guid("b7b1b3dd-ab09-4242-9e30-9980e5d322f7"), "Generate-RSoP-Planning" },
                { new Guid("7c0e2a7c-a419-48e4-a995-10180aad54dd"), "Manage-Optional-Features" },
                { new Guid("bc0ac240-79a9-11d0-9020-00c04fc2d4cf"), "Membership" },
                { new Guid("ba33815a-4f93-4c76-87f3-57574bff8109"), "Migrate-SID-History" },
                { new Guid("b4e60130-df3f-11d1-9c86-006008764d0e"), "msmq-Open-Connector" },
                { new Guid("06bd3201-df3e-11d1-9c86-006008764d0e"), "msmq-Peek" },
                { new Guid("4b6e08c3-df3c-11d1-9c86-006008764d0e"), "msmq-Peek-computer-Journal" },
                { new Guid("4b6e08c1-df3c-11d1-9c86-006008764d0e"), "msmq-Peek-Dead-Letter" },
                { new Guid("06bd3200-df3e-11d1-9c86-006008764d0e"), "msmq-Receive" },
                { new Guid("4b6e08c2-df3c-11d1-9c86-006008764d0e"), "msmq-Receive-computer-Journal" },
                { new Guid("4b6e08c0-df3c-11d1-9c86-006008764d0e"), "msmq-Receive-Dead-Letter" },
                { new Guid("06bd3203-df3e-11d1-9c86-006008764d0e"), "msmq-Receive-journal" },
                { new Guid("06bd3202-df3e-11d1-9c86-006008764d0e"), "msmq-Send" },
                { new Guid("ffa6f046-ca4b-4feb-b40d-04dfee722543"), "MS-TS-GatewayAccess" },
                { new Guid("a1990816-4298-11d1-ade2-00c04fd8d5cd"), "Open-Address-Book" },
                { new Guid("77b5b886-944a-11d1-aebd-0000f80367c1"), "Personal-Information" },
                { new Guid("91e647de-d96f-4b70-9557-d63ff4f3ccd8"), "Private-Information" },
                { new Guid("e48d0154-bcf8-11d1-8702-00c04fb96050"), "Public-Information" },
                { new Guid("037088f8-0ae1-11d2-b422-00a0c968f939"), "RAS-Information" },
                { new Guid("1131f6ae-9c07-11d1-f79f-00c04fc2dcd2"), "Read-Only-Replication-Secret-Synchronization" },
                { new Guid("45ec5156-db7e-47bb-b53f-dbeb2d03c40f"), "Reanimate-Tombstones" },
                { new Guid("0bc1554e-0a99-11d1-adbb-00c04fd8d5cd"), "Recalculate-Hierarchy" },
                { new Guid("62dd28a8-7f46-11d2-b9ad-00c04f79f805"), "Recalculate-Security-Inheritance" },
                { new Guid("ab721a56-1e2f-11d0-9819-00aa0040529b"), "Receive-As" },
                { new Guid("9432c620-033c-4db7-8b58-14ef6d0bf477"), "Refresh-Group-Cache" },
                { new Guid("1a60ea8d-58a6-4b20-bcdc-fb71eb8a9ff8"), "Reload-SSL-Certificate" },
                { new Guid("7726b9d5-a4b4-4288-a6b2-dce952e80a7f"), "Run-Protect-Admin-Groups-Task" },
                { new Guid("91d67418-0135-4acc-8d79-c08e857cfbec"), "SAM-Enumerate-Entire-Domain" },
                { new Guid("ab721a54-1e2f-11d0-9819-00aa0040529b"), "Send-As" },
                { new Guid("ab721a55-1e2f-11d0-9819-00aa0040529b"), "Send-To" },
                { new Guid("5805bc62-bdc9-4428-a5e2-856a0f4c185e"), "Terminal-Server-License-Server" },
                { new Guid("ccc2dc7d-a6ad-4a7a-8846-c04e3cc53501"), "Unexpire-Password" },
                { new Guid("280f369c-67c7-438e-ae98-1d46f3c6f541"), "Update-Password-Not-Required-Bit" },
                { new Guid("be2bb760-7f46-11d2-b9ad-00c04f79f805"), "Update-Schema-Cache" },
                { new Guid("4c164200-20c0-11d0-a768-00aa006e0529"), "User-Account-Restrictions" },
                { new Guid("ab721a53-1e2f-11d0-9819-00aa0040529b"), "User-Change-Password" },
                { new Guid("00299570-246d-11d0-a768-00aa006e0529"), "User-Force-Change-Password" },
                { new Guid("5f202010-79a5-11d0-9020-00c04fc2d4cf"), "User-Logon" },
                { new Guid("e45795b3-9455-11d1-aebd-0000f80367c1"), "Web-Information" },
                { new Guid("d31a8757-2447-4545-8081-3bb610cacbf2"), "msDS-Behavior-Version" },
                { new Guid("da823a60-41f0-4c89-942b-2b70a6c003d4"), "msDS-JetDBPageSize" },
    }.ToFrozenDictionary();

    #endregion

    #region Properties

    /// <summary>
    /// Gets the names of the well-known GUIDs, keyed by GUID.
    /// </summary>
    public static IReadOnlyDictionary<Guid, string> Names => NamesByGuid;

    #endregion

    #region Methods

    /// <summary>
    /// Gets the name of a well-known class, attribute, extended right, property set or validated
    /// write.
    /// </summary>
    /// <param name="objectType">The GUID an access control entry names.</param>
    /// <param name="name">The name, when the GUID is well known; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the GUID is well known.</returns>
    public static bool TryGetName(Guid objectType, [NotNullWhen(true)] out string? name)
    {
        return NamesByGuid.TryGetValue(objectType, out name);
    }

    #endregion
}