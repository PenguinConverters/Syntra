using System.DirectoryServices.Protocols;
using System.Text;
using System.Text.Json;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Security;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Settings;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Source;

namespace PenguinConverters.Syntra.Provider.ActiveDirectory.Tests;

[TestFixture]
public class ProviderTests
{
    #region Constants

    private const string BaseDn = "DC=example,DC=com";
    private const string UserFilter = "(&(objectCategory=person)(objectClass=user))";

    #endregion

    #region Methods

    private static FakeDirectory CreateDirectory()
    {
        return new FakeDirectory(highestCommittedUsn: 5000)
            .AddDefaultSchema()
            .Add($"CN=alice,OU=People,{BaseDn}",
                ("objectClass", ["user"]), ("objectCategory", ["person"]), ("sAMAccountName", ["alice"]),
                ("description", ["first"]), ("uSNCreated", ["100"]), ("uSNChanged", ["4000"]), ("userAccountControl", ["512"]))
            .Add($"CN=bob,OU=People,{BaseDn}",
                ("objectClass", ["user"]), ("objectCategory", ["person"]), ("sAMAccountName", ["bob"]),
                ("uSNCreated", ["4500"]), ("uSNChanged", ["4600"]), ("userAccountControl", ["514"]))
            .Add($"CN=carol,OU=People,{BaseDn}",
                ("objectClass", ["user"]), ("objectCategory", ["person"]), ("sAMAccountName", ["carol"]),
                ("uSNCreated", ["200"]), ("uSNChanged", ["300"]), ("userAccountControl", ["512"]));
    }

    private static Provider CreateProvider(FakeDirectory directory, Configuration configuration, State? state = null)
    {
        Provider provider = new Provider
        {
            Configuration = configuration,
            DomainNameResolver = null,
            Connection = new ConnectionBuilder()
                .AddDomainController("example.com")
                .AddBaseDN(configuration.BaseDN!)
                .SetPageSize(2)
                .SetClientFactory(_ => directory.CreateClient())
                .Build()
        };

        if (state is not null)
        {
            provider.State = state;
        }

        return provider;
    }

    private static Configuration CreateConfiguration()
    {
        return new Configuration { BaseDN = BaseDn, ServerName = "example.com", LdapFilter = UserFilter };
    }

    private static State CreateState(FakeDirectory directory, long watermark)
    {
        return new State
        {
            HighestCommittedUSN = watermark,
            Server = "dc01.example.com",
            ServerObjectGuid = directory.ServerObjectGuid.ToString()
        };
    }

    private static async Task<List<IEntity>> RetrieveAsync(Provider provider, params string[] properties)
    {
        List<IEntity> entities = [];

        await foreach (IEntity entity in provider.RetrieveAsync(properties))
        {
            entities.Add(entity);
        }

        return entities;
    }

    [Test]
    public async Task RetrieveAsync_NoWatermark_ReturnsEveryObjectAsCreatedAndRecordsState()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Provider provider = CreateProvider(directory, CreateConfiguration());

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "sAMAccountName", "description", "userAccountControl");

        //Assert
        Assert.That(entities.Select(entity => entity.Identifier), Is.EqualTo(new[]
        {
            $"CN=alice,OU=People,{BaseDn}", $"CN=bob,OU=People,{BaseDn}", $"CN=carol,OU=People,{BaseDn}"
        }));
        Assert.That(entities.Select(entity => entity.State), Is.All.EqualTo(EntityState.Created));
        Assert.That(entities[0]["uSNChanged"], Is.EqualTo(4000L));
        Assert.That(entities[0]["userAccountControl"], Is.EqualTo(512));
        Assert.That(entities[0]["description"], Is.EqualTo(new object?[] { "first" }));

        using JsonDocument state = JsonDocument.Parse(provider.Metadata!);
        Assert.That(state.RootElement.GetProperty("HighestCommittedUSN").GetInt64(), Is.EqualTo(5000));
        Assert.That(state.RootElement.GetProperty("Server").GetString(), Is.EqualTo("dc01.example.com"));
        Assert.That(state.RootElement.GetProperty("ServerObjectGuid").GetString(), Is.EqualTo(directory.ServerObjectGuid.ToString()));
        Assert.That(provider.HadErrors, Is.False);
    }

    [Test]
    public async Task RetrieveAsync_WatermarkOfSameDomainController_ReturnsOnlyChangesAndClassifiesThem()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Provider provider = CreateProvider(directory, CreateConfiguration(), CreateState(directory, 3500));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "sAMAccountName");

        //Assert
        Assert.That(entities.Select(entity => entity["sAMAccountName"]), Is.EqualTo(new[] { "alice", "bob" }));
        Assert.That(entities[0].State, Is.EqualTo(EntityState.Updated));
        Assert.That(entities[1].State, Is.EqualTo(EntityState.Created));
        Assert.That(
            directory.Searches.Any(search => search.Filter == "(&(&(objectCategory=person)(objectClass=user))(uSNChanged>=3500))"),
            Is.True);
    }

    [Test]
    public async Task RetrieveAsync_WatermarkOfAnotherDomainController_PerformsFullPass()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        State state = new State { HighestCommittedUSN = 4900, Server = "old.example.com", ServerObjectGuid = Guid.NewGuid().ToString() };
        await using Provider provider = CreateProvider(directory, CreateConfiguration(), state);

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "sAMAccountName");

        //Assert
        Assert.That(entities, Has.Count.EqualTo(3));
        Assert.That(directory.Searches.Any(search => search.Filter.Contains("uSNChanged>=")), Is.False);

        using JsonDocument recorded = JsonDocument.Parse(provider.Metadata!);
        Assert.That(recorded.RootElement.GetProperty("ServerObjectGuid").GetString(), Is.EqualTo(directory.ServerObjectGuid.ToString()));
    }

    [Test]
    public async Task RetrieveAsync_SearchFailsAfterTwoEntries_ThrowsAndWithholdsState()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        directory.SearchFailure = new DirectoryRequestException("The server is busy.", 51);
        directory.SearchFailureFilter = "objectCategory=person";
        directory.FailAfterEntries = 2;

        await using Provider provider = CreateProvider(directory, CreateConfiguration(), CreateState(directory, 0));
        List<IEntity> received = [];

        //Act
        DirectoryRequestException? failure = null;

        try
        {
            await foreach (IEntity entity in provider.RetrieveAsync(["sAMAccountName"]))
            {
                received.Add(entity);
            }
        }
        catch (DirectoryRequestException ex)
        {
            failure = ex;
        }

        //Assert
        Assert.That(failure, Is.Not.Null);
        Assert.That(failure!.ResultCode, Is.EqualTo(51));
        Assert.That(received, Has.Count.EqualTo(2));
        Assert.That(provider.HadErrors, Is.True);
        Assert.That(provider.Metadata, Is.Null);
    }

    [Test]
    public void RetrieveAsync_NoDomainControllerAnswers_Throws()
    {
        //Arrange
        Provider provider = new Provider
        {
            Configuration = CreateConfiguration(),
            DomainNameResolver = null,
            Connection = new ConnectionBuilder()
                .AddDomainController("example.com")
                .AddBaseDN(BaseDn)
                .SetClientFactory(_ => new UnreachableClient())
                .Build()
        };

        //Assert
        Assert.That(async () => await RetrieveAsync(provider, "sAMAccountName"), Throws.InvalidOperationException);
        Assert.That(provider.HadErrors, Is.True);
        Assert.That(provider.Metadata, Is.Null);
    }

    [Test]
    public void RetrieveAsync_NoLdapFilter_ThrowsBeforeAnythingIsSearched()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Provider provider = CreateProvider(directory, new Configuration { BaseDN = BaseDn, ServerName = "example.com" });

        //Assert
        Assert.That(
            async () => await RetrieveAsync(provider, "sAMAccountName"),
            Throws.InvalidOperationException.With.Message.Contains("LdapFilter"));
        Assert.That(directory.Searches, Is.Empty);
    }

    [Test]
    public async Task RetrieveAsync_DeclaredPropertiesAndSettings_AreAddedAndTheAttributesTheyAreMadeFromLoaded()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateConfiguration();
        configuration.Properties = new SortedList<string, object>
        {
            { "account", "<%sAMAccountName%>@<%Source:ServerName%>" },
            { "kind", "user" }
        };
        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "account", "kind", "Source:ServerName", "Source:DomainController");

        //Assert
        Assert.That(entities[0]["account"], Is.EqualTo("alice@example.com"));
        Assert.That(entities.Select(entity => entity["kind"]), Is.All.EqualTo("user"));
        Assert.That(entities.Select(entity => entity["Source:ServerName"]), Is.All.EqualTo("example.com"));
        Assert.That(entities.Select(entity => entity["Source:DomainController"]), Is.All.EqualTo("dc01.example.com"));

        IReadOnlyList<string> loaded = directory.Searches.Last(search => search.Filter == UserFilter).Attributes!;
        Assert.That(loaded, Does.Contain("sAMAccountName"));
        Assert.That(loaded, Has.None.EqualTo("account").And.None.EqualTo("kind").And.None.StartsWith("Source:"));
    }

    [Test]
    public void RetrieveAsync_PlaceholderNamingASecretOrUnknownSetting_Throws()
    {
        //Arrange
        Configuration configuration = CreateConfiguration();
        configuration.Password = new PenguinConverters.Keyra.Settings.Secret { Value = "secret" };
        configuration.Properties = new SortedList<string, object> { { "leak", "<%Source:Password%>" } };
        Provider provider = CreateProvider(CreateDirectory(), configuration);

        //Assert
        Assert.That(
            async () => await RetrieveAsync(provider, "leak"),
            Throws.InvalidOperationException.With.Message.Contains("Source:Password"));
    }

    [Test]
    public void RetrieveAsync_NoConnection_Throws()
    {
        //Arrange
        Provider provider = new Provider { Configuration = CreateConfiguration() };

        //Assert
        Assert.That(async () => await RetrieveAsync(provider, "sAMAccountName"), Throws.InvalidOperationException);
        Assert.That(provider.HadErrors, Is.True);
    }

    [Test]
    public async Task RetrieveAsync_ConfiguredOverride_MakesMultiValuedAttributeScalar()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateConfiguration();
        configuration.Attributes = new Dictionary<string, AttributeOverride>
        {
            ["description"] = new AttributeOverride { MultiValue = false },
            ["userAccountControl"] = new AttributeOverride { Type = "String" }
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "description", "userAccountControl");

        //Assert
        Assert.That(entities[0]["description"], Is.EqualTo("first"));
        Assert.That(entities[0]["userAccountControl"], Is.EqualTo("512"));
    }

    [Test]
    public async Task RetrieveAsync_DecoderRegisteredInCode_WinsOverSchemaAndConfiguration()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateConfiguration();
        configuration.Attributes = new Dictionary<string, AttributeOverride>
        {
            ["description"] = new AttributeOverride { MultiValue = false }
        };

        await using Provider provider = CreateProvider(directory, configuration);
        provider.AddAttributeDecoder("description", values => $"{values.Length} value(s)");

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "description");

        //Assert
        Assert.That(entities[0]["description"], Is.EqualTo("1 value(s)"));
    }

    [Test]
    public void RetrieveAsync_OverrideWithUnknownType_Throws()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateConfiguration();
        configuration.Attributes = new Dictionary<string, AttributeOverride>
        {
            ["description"] = new AttributeOverride { Type = "Nonsense" }
        };

        Provider provider = CreateProvider(directory, configuration);

        //Assert
        Assert.That(
            async () => await RetrieveAsync(provider, "description"),
            Throws.InvalidOperationException.With.Message.Contains("description"));
    }

    [Test]
    public async Task RetrieveAsync_ChildProperty_ReturnsOneEntityPerValueWithWhatTheObjectDeclared()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        directory.MaxValRange = 2;
        directory.Add($"CN=staff,OU=Groups,{BaseDn}",
            ("objectClass", ["group"]), ("uSNCreated", ["10"]), ("uSNChanged", ["20"]),
            ("member", [$"CN=alice,OU=People,{BaseDn}", $"CN=bob,OU=People,{BaseDn}", $"CN=carol,OU=People,{BaseDn}"]));

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=group)",
            Properties = new SortedList<string, object> { { "group", "<%distinguishedName%>" } },
            Children = [new Child { Property = "member" }]
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> links = await RetrieveAsync(provider, "group", "member");

        //Assert
        Assert.That(links, Has.Count.EqualTo(3));
        Assert.That(links.Select(link => link["group"]), Is.All.EqualTo($"CN=staff,OU=Groups,{BaseDn}"));
        Assert.That(links.Select(link => link["member"]), Is.EqualTo(new[]
        {
            $"CN=alice,OU=People,{BaseDn}", $"CN=bob,OU=People,{BaseDn}", $"CN=carol,OU=People,{BaseDn}"
        }));
        Assert.That(links[0].Identifier, Is.EqualTo($"CN=staff,OU=Groups,{BaseDn}/CN=alice,OU=People,{BaseDn}"));
        Assert.That(links.Select(link => link.State), Is.All.EqualTo(EntityState.Created));
    }

    [Test]
    public async Task RetrieveAsync_SecurityDescriptorChild_ReturnsOneEntityPerRightWithNamesAndFlags()
    {
        //Arrange
        Guid resetPassword = Guid.Parse("00299570-246d-11d0-a768-00aa006e0529");
        Guid userClass = Guid.Parse("bf967aba-0de6-11d0-a285-00aa003049e2");
        Guid ouGuid = Guid.Parse("6f1c2a54-3b1e-4c47-9d4e-1a2b3c4d5e6f");
        string ou = $"OU=Staff,{BaseDn}";

        FakeDirectory directory = CreateDirectory()
            .AddSchemaAttribute("nTSecurityDescriptor", "2.5.5.15", 66, true)
            .AddSchemaClass("user", userClass)
            .AddExtendedRight("User-Force-Change-Password", resetPassword)
            .Add(ou, ("objectClass", ["organizationalUnit"]), ("uSNCreated", ["10"]), ("uSNChanged", ["20"]))
            .SetBytes(ou, "objectGUID", ouGuid.ToByteArray())
            .SetBytes(ou, "nTSecurityDescriptor", new SecurityDescriptorBuilder()
                .Owner("S-1-5-21-1000-2000-3000-512")
                .AddObject(
                    AccessControlType.Allow, DirectoryRights.ExtendedRight, "S-1-5-21-1000-2000-3000-1105",
                    resetPassword, userClass, AccessControlEntry.ContainerInheritFlag | AccessControlEntry.InheritOnlyFlag)
                .Add(AccessControlType.Allow, DirectoryRights.ReadControl, "S-1-5-11", AccessControlEntry.InheritedFlag)
                .Build());

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=organizationalUnit)",
            Properties = new SortedList<string, object> { { "objectGUID", "<%objectGUID%>" } },
            Children = [new Child { Property = "nTSecurityDescriptor" }]
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> rights = await RetrieveAsync(provider, "objectGUID", "trusteeSid", "accessRight");

        //Assert
        Assert.That(rights, Has.Count.EqualTo(2));
        Assert.That(rights.Select(right => right["objectGUID"]), Is.All.EqualTo(ouGuid.ToString()));
        Assert.That(rights.Select(right => right["securityAttribute"]), Is.All.EqualTo("nTSecurityDescriptor"));
        Assert.That(rights[0]["accessRight"], Is.EqualTo("Owner"));
        Assert.That(rights[0]["trusteeSid"], Is.EqualTo("S-1-5-21-1000-2000-3000-512"));
        Assert.That(rights[0]["objectType"], Is.EqualTo(Guid.Empty.ToString()));
        Assert.That(rights[0]["objectTypeName"], Is.Null);
        Assert.That(rights[1]["trusteeSid"], Is.EqualTo("S-1-5-21-1000-2000-3000-1105"));
        Assert.That(rights[1]["accessControlType"], Is.EqualTo("Allow"));
        Assert.That(rights[1]["accessRight"], Is.EqualTo("ExtendedRight"));
        Assert.That(rights[1]["objectType"], Is.EqualTo(resetPassword.ToString()));
        Assert.That(rights[1]["objectTypeName"], Is.EqualTo("User-Force-Change-Password"));
        Assert.That(rights[1]["inheritedObjectTypeName"], Is.EqualTo("user"));
        Assert.That(rights[1]["inheritanceType"], Is.EqualTo("Descendents"));
        Assert.That(rights[1]["isInherited"], Is.False);
        Assert.That(rights[1].Identifier, Does.StartWith($"{ou}/nTSecurityDescriptor/S-1-5-21-1000-2000-3000-1105/Allow/ExtendedRight/"));
        Assert.That(rights.Select(right => right.State), Is.All.EqualTo(EntityState.Created));
        Assert.That(
            directory.Searches.Single(search => search.Filter == "(objectClass=organizationalUnit)").SecurityDescriptorFlags,
            Is.EqualTo(SecurityDescriptor.ReadableParts));
    }

    [Test]
    public async Task RetrieveAsync_SecurityDescriptorChild_NamesWellKnownGuidsTheDirectoryDoesNotName()
    {
        //Arrange
        Guid resetPassword = Guid.Parse("00299570-246d-11d0-a768-00aa006e0529");
        Guid userClass = Guid.Parse("bf967aba-0de6-11d0-a285-00aa003049e2");
        Guid groupClass = Guid.Parse("bf967a9c-0de6-11d0-a285-00aa003049e2");
        Guid unknown = Guid.Parse("0d1f6e2a-7c3b-4e5f-8a9b-1c2d3e4f5a6b");
        string ou = $"OU=Staff,{BaseDn}";

        FakeDirectory directory = CreateDirectory()
            .AddSchemaAttribute("nTSecurityDescriptor", "2.5.5.15", 66, true)
            .AddSchemaClass("staffGroup", groupClass)
            .Add(ou, ("objectClass", ["organizationalUnit"]), ("uSNCreated", ["10"]), ("uSNChanged", ["20"]))
            .SetBytes(ou, "objectGUID", Guid.NewGuid().ToByteArray())
            .SetBytes(ou, "nTSecurityDescriptor", new SecurityDescriptorBuilder()
                .AddObject(AccessControlType.Allow, DirectoryRights.ExtendedRight, "S-1-5-21-1000-2000-3000-1105", resetPassword, userClass, 0)
                .AddObject(AccessControlType.Allow, DirectoryRights.CreateChild, "S-1-5-21-1000-2000-3000-1106", groupClass, Guid.Empty, 0)
                .AddObject(AccessControlType.Allow, DirectoryRights.WriteProperty, "S-1-5-21-1000-2000-3000-1107", unknown, Guid.Empty, 0)
                .Build());

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=organizationalUnit)",
            Properties = new SortedList<string, object> { { "objectGUID", "<%objectGUID%>" } },
            Children = [new Child { Property = "nTSecurityDescriptor" }]
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> rights = await RetrieveAsync(provider, "objectGUID", "trusteeSid", "accessRight");
        Dictionary<string, IEntity> byTrustee = rights.ToDictionary(right => (string)right["trusteeSid"]!);

        //Assert
        Assert.That(byTrustee["S-1-5-21-1000-2000-3000-1105"]["objectTypeName"], Is.EqualTo("User-Force-Change-Password"));
        Assert.That(byTrustee["S-1-5-21-1000-2000-3000-1105"]["inheritedObjectTypeName"], Is.EqualTo("user"));
        Assert.That(byTrustee["S-1-5-21-1000-2000-3000-1106"]["objectTypeName"], Is.EqualTo("staffGroup"));
        Assert.That(byTrustee["S-1-5-21-1000-2000-3000-1107"]["objectTypeName"], Is.Null);
    }

    [Test]
    public async Task RetrieveAsync_SecurityDescriptorChildInherited_AddsTheInheritedRights()
    {
        //Arrange
        string ou = $"OU=Staff,{BaseDn}";

        FakeDirectory directory = CreateDirectory()
            .Add(ou, ("objectClass", ["organizationalUnit"]), ("uSNCreated", ["10"]), ("uSNChanged", ["20"]))
            .SetBytes(ou, "nTSecurityDescriptor", new SecurityDescriptorBuilder()
                .Add(AccessControlType.Allow, DirectoryRights.ReadControl, "S-1-5-11", AccessControlEntry.InheritedFlag)
                .Build());

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=organizationalUnit)",
            Children = [new Child { Property = "nTSecurityDescriptor", Inherited = true }]
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> rights = await RetrieveAsync(provider, "trusteeSid");

        //Assert
        Assert.That(rights, Has.Count.EqualTo(1));
        Assert.That(rights[0]["trusteeSid"], Is.EqualTo("S-1-5-11"));
        Assert.That(rights[0]["isInherited"], Is.True);
    }

    [Test]
    public async Task RetrieveAsync_ResourceBasedDelegation_ReadsTheDescriptorWithoutFlags()
    {
        //Arrange
        string server = $"CN=APP01,OU=Servers,{BaseDn}";

        FakeDirectory directory = CreateDirectory()
            .AddSchemaAttribute("msDS-AllowedToActOnBehalfOfOtherIdentity", "2.5.5.15", 66, true)
            .Add(server, ("objectClass", ["computer"]), ("uSNCreated", ["10"]), ("uSNChanged", ["20"]))
            .SetBytes(server, "msDS-AllowedToActOnBehalfOfOtherIdentity", new SecurityDescriptorBuilder()
                .Owner("S-1-5-32-544")
                .Add(AccessControlType.Allow, DirectoryRights.GenericAll, "S-1-5-21-1000-2000-3000-2201")
                .Build());

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=computer)",
            Children = [new Child { Property = "msDS-AllowedToActOnBehalfOfOtherIdentity" }]
        };

        await using Provider provider = CreateProvider(directory, configuration);

        //Act
        List<IEntity> rights = await RetrieveAsync(provider, "trusteeSid");

        //Assert
        Assert.That(rights.Select(right => (right["trusteeSid"], right["accessRight"])), Is.EqualTo(new (object?, object?)[]
        {
            ("S-1-5-32-544", "Owner"),
            ("S-1-5-21-1000-2000-3000-2201", "GenericAll")
        }));
        Assert.That(rights.Select(right => right["securityAttribute"]), Is.All.EqualTo("msDS-AllowedToActOnBehalfOfOtherIdentity"));
        Assert.That(
            directory.Searches.Single(search => search.Filter == "(objectClass=computer)").SecurityDescriptorFlags,
            Is.EqualTo(SecurityMasks.None));
    }

    [Test]
    public async Task RetrieveAsync_ChildPropertyDelta_ReportsAddedAndRemovedValuesSinceWatermark()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        directory.Add($"CN=staff,OU=Groups,{BaseDn}",
            ("objectClass", ["group"]), ("uSNCreated", ["10"]), ("uSNChanged", ["4700"]),
            ("msDS-ReplValueMetaData",
            [
                ValueMetaData("member", $"CN=alice,OU=People,{BaseDn}", 1, 4700),
                ValueMetaData("member", $"CN=bob,OU=People,{BaseDn}", 2, 4650),
                ValueMetaData("member", $"CN=carol,OU=People,{BaseDn}", 1, 300),
                ValueMetaData("managedBy", $"CN=carol,OU=People,{BaseDn}", 1, 4800)
            ]));

        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "example.com",
            LdapFilter = "(objectClass=group)",
            Delta = true,
            Properties = new SortedList<string, object> { { "group", "<%distinguishedName%>" } },
            Children = [new Child { Property = "member" }]
        };

        await using Provider provider = CreateProvider(directory, configuration, CreateState(directory, 4000));

        //Act
        List<IEntity> links = await RetrieveAsync(provider, "group", "member");

        //Assert
        Assert.That(links, Has.Count.EqualTo(2));
        Assert.That(links[0]["member"], Is.EqualTo($"CN=alice,OU=People,{BaseDn}"));
        Assert.That(links[0].State, Is.EqualTo(EntityState.Created));
        Assert.That(links[1]["member"], Is.EqualTo($"CN=bob,OU=People,{BaseDn}"));
        Assert.That(links[1].State, Is.EqualTo(EntityState.Deleted));
    }

    [Test]
    public async Task RetrieveAsync_DeltaDeletionsEnabled_ReportsTombstonesWithinBaseDn()
    {
        //Arrange
        const string peopleDn = "OU=People," + BaseDn;
        FakeDirectory directory = CreateDirectory();
        directory.Add($"CN=dave\\0ADEL:1,CN=Deleted Objects,{BaseDn}",
            ("objectClass", ["user"]), ("isDeleted", ["TRUE"]), ("lastKnownParent", [peopleDn]),
            ("sAMAccountName", ["dave"]), ("uSNCreated", ["50"]), ("uSNChanged", ["4800"]));
        directory.Add($"CN=erin\\0ADEL:2,CN=Deleted Objects,{BaseDn}",
            ("objectClass", ["user"]), ("isDeleted", ["TRUE"]), ("lastKnownParent", [$"OU=Elsewhere,{BaseDn}"]),
            ("sAMAccountName", ["erin"]), ("uSNCreated", ["60"]), ("uSNChanged", ["4810"]));
        directory.Add($"CN=frank\\0ADEL:3,CN=Deleted Objects,{BaseDn}",
            ("objectClass", ["user"]), ("isDeleted", ["TRUE"]), ("lastKnownParent", [peopleDn]),
            ("sAMAccountName", ["frank"]), ("uSNCreated", ["70"]), ("uSNChanged", ["900"]));

        Configuration configuration = new Configuration
        {
            BaseDN = peopleDn,
            ServerName = "example.com",
            LdapFilter = UserFilter,
            LdapFilterDeleted = "(objectClass=user)",
            Delta = true,
            DeltaDeletions = true
        };

        await using Provider provider = CreateProvider(directory, configuration, CreateState(directory, 4550));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider, "sAMAccountName");

        //Assert
        Assert.That(entities.Select(entity => (entity["sAMAccountName"], entity.State)), Is.EqualTo(new[]
        {
            ((object?)"bob", EntityState.Updated),
            ((object?)"dave", EntityState.Deleted)
        }));
        Assert.That(
            directory.Searches.Any(search => search.ShowDeleted
                && search.BaseDn == $"<WKGUID=18E2EA80684F11D2B9AA00C04F79F805,{BaseDn}>"
                && search.Filter == "(&(&(objectClass=user)(isDeleted=*))(uSNChanged>=4550))"),
            Is.True);
    }

    [Test]
    public async Task RetrieveAsync_DeltaDeletionsNotEnabled_NeverSearchesTombstones()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateConfiguration();
        configuration.Delta = true;

        await using Provider provider = CreateProvider(directory, configuration, CreateState(directory, 3500));

        //Act
        await RetrieveAsync(provider, "sAMAccountName");

        //Assert
        Assert.That(directory.Searches.Any(search => search.ShowDeleted), Is.False);
    }

    [Test]
    [TestCase("OU=People,DC=example,DC=com", "DC=example,DC=com")]
    [TestCase("DC=example,DC=com", "DC=example,DC=com")]
    [TestCase("ou=a,ou=b,dc=corp,dc=example,dc=com", "dc=corp,dc=example,dc=com")]
    [TestCase("OU=People", null)]
    public void GetDomainDistinguishedName_ReturnsDomainSuffix(string distinguishedName, string? expected)
    {
        //Act
        string? domain = Provider.GetDomainDistinguishedName(distinguishedName);

        //Assert
        Assert.That(domain, Is.EqualTo(expected));
    }

    [Test]
    [TestCase("(objectClass=user)", "objectClass=user")]
    [TestCase("objectClass=user", "objectClass=user")]
    [TestCase("(&(a=b)(c=d))", "&(a=b)(c=d)")]
    [TestCase(" (a=b) ", "a=b")]
    public void TrimFilterParentheses_RemovesOneEnclosingPair(string filter, string expected)
    {
        //Act
        string trimmed = Provider.TrimFilterParentheses(filter);

        //Assert
        Assert.That(trimmed, Is.EqualTo(expected));
    }

    private static string ValueMetaData(string attribute, string objectDn, int version, long localUsn)
    {
        return new StringBuilder()
            .Append("<DS_REPL_VALUE_META_DATA>\n")
            .Append($"\t<pszAttributeName>{attribute}</pszAttributeName>\n")
            .Append($"\t<pszObjectDn>{objectDn}</pszObjectDn>\n")
            .Append("\t<cbData>0</cbData>\n\t<pbData></pbData>\n")
            .Append("\t<ftimeDeleted>1601-01-01T00:00:00Z</ftimeDeleted>\n")
            .Append("\t<ftimeCreated>2026-06-05T23:47:28Z</ftimeCreated>\n")
            .Append($"\t<dwVersion>{version}</dwVersion>\n")
            .Append("\t<ftimeLastOriginatingChange>2026-06-05T23:47:28Z</ftimeLastOriginatingChange>\n")
            .Append($"\t<usnOriginatingChange>{localUsn}</usnOriginatingChange>\n")
            .Append($"\t<usnLocalChange>{localUsn}</usnLocalChange>\n")
            .Append("</DS_REPL_VALUE_META_DATA>\n\0")
            .ToString();
    }

    #endregion

    #region Nested Types

    private sealed class UnreachableClient : ILdapClient
    {
        #region Methods

        public Task ConnectAsync(LdapClientSettings settings, System.Net.NetworkCredential? credential, CancellationToken cancellationToken)
        {
            throw new DirectoryRequestException("The LDAP server is unavailable.", 81);
        }

        public Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException();
        }

        public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException();
        }

        public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException();
        }

        public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException();
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }

        #endregion
    }

    #endregion
}
