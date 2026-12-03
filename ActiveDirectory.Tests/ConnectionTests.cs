using System.DirectoryServices.Protocols;
using System.Text;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class ConnectionTests
{
    #region Constants

    private const string BaseDn = "DC=example,DC=com";

    #endregion

    #region Methods

    private static Connection CreateConnection(FakeDirectory directory, int pageSize = 2)
    {
        return new ConnectionBuilder()
            .AddDomainController("dc01.example.com")
            .AddBaseDN(BaseDn)
            .SetPageSize(pageSize)
            .SetClientFactory(_ => directory.CreateClient())
            .Build();
    }

    private static async Task<List<IDictionary<string, object?>>> ToListAsync(IAsyncEnumerable<IDictionary<string, object?>> source)
    {
        List<IDictionary<string, object?>> result = [];

        await foreach (IDictionary<string, object?> item in source)
        {
            result.Add(item);
        }

        return result;
    }

    [Test]
    public async Task RetrieveAsync_ResultLargerThanPage_ReturnsEveryEntry()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();

        for (int index = 0; index < 5; index++)
        {
            directory.Add($"CN=user{index},{BaseDn}", ("objectClass", ["user"]), ("sAMAccountName", [$"user{index}"]));
        }

        await using Connection connection = CreateConnection(directory, pageSize: 2);

        //Act
        List<IDictionary<string, object?>> entries = await ToListAsync(
            connection.RetrieveAsync("(objectClass=user)", ["sAMAccountName"]));

        //Assert
        Assert.That(entries.Select(entry => entry["sAMAccountName"]), Is.EqualTo(new[] { "user0", "user1", "user2", "user3", "user4" }));
        Assert.That(directory.Searches.Count(search => search.Scope == SearchScope.Subtree), Is.EqualTo(3));
    }

    [Test]
    public async Task RetrieveAsync_TextualValue_IsCastByRegisteredDecoder()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory()
            .Add($"CN=alice,{BaseDn}", ("objectClass", ["user"]), ("uSNChanged", ["4711"]), ("userAccountControl", ["512"]));

        await using Connection connection = CreateConnection(directory);
        connection.AddDecoder("uSNChanged", SchemaProvider.CreateDecoder(AttributeType.LargeInteger, true));
        connection.AddDecoder("userAccountControl", SchemaProvider.CreateDecoder(AttributeType.Integer, true));

        //Act
        List<IDictionary<string, object?>> entries = await ToListAsync(
            connection.RetrieveAsync("(objectClass=user)", ["uSNChanged", "userAccountControl"]));

        //Assert
        Assert.That(entries[0]["uSNChanged"], Is.EqualTo(4711L));
        Assert.That(entries[0]["userAccountControl"], Is.EqualTo(512));
    }

    [Test]
    public async Task RetrieveAsync_SecurityDescriptorRequested_SendsTheReadablePartsAsFlags()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory().Add($"CN=alice,{BaseDn}", ("objectClass", ["user"]));

        await using Connection connection = CreateConnection(directory);

        //Act
        await ToListAsync(connection.RetrieveAsync("(objectClass=user)", ["objectGUID", "nTSecurityDescriptor"]));
        await ToListAsync(connection.RetrieveAsync("(objectClass=user)", ["objectGUID"]));

        //Assert
        List<SearchQuery> searches = directory.Searches.Where(search => search.Scope == SearchScope.Subtree).ToList();
        Assert.That(searches[0].SecurityDescriptorFlags, Is.EqualTo(SecurityMasks.Owner | SecurityMasks.Group | SecurityMasks.Dacl));
        Assert.That(searches[1].SecurityDescriptorFlags, Is.EqualTo(SecurityMasks.None));
    }

    [Test]
    public async Task RetrieveCollectionBytesAsync_SecurityDescriptor_SendsTheConfiguredParts()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory().Add($"CN=alice,{BaseDn}", ("objectClass", ["user"]));

        await using Connection connection = CreateConnection(directory);
        connection.SecurityDescriptorParts = SecurityMasks.Dacl;

        //Act
        await connection.RetrieveCollectionBytesAsync($"CN=alice,{BaseDn}", "nTSecurityDescriptor");

        //Assert
        Assert.That(directory.Searches.Single().SecurityDescriptorFlags, Is.EqualTo(SecurityMasks.Dacl));
    }

    [Test]
    public async Task RetrieveAsync_MultiValuedDecoder_ReturnsArrayForSingleValue()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory()
            .Add($"CN=alice,{BaseDn}", ("objectClass", ["user"]), ("description", ["only one"]));

        await using Connection connection = CreateConnection(directory);
        connection.AddDecoder("description", SchemaProvider.CreateDecoder(AttributeType.String, false));

        //Act
        List<IDictionary<string, object?>> entries = await ToListAsync(
            connection.RetrieveAsync("(objectClass=user)", ["description"]));

        //Assert
        Assert.That(entries[0]["description"], Is.EqualTo(new object?[] { "only one" }));
    }

    [Test]
    public async Task RetrieveAsync_BinaryGuidThatIsValidUtf8_IsStillDecodedAsGuid()
    {
        //Arrange
        Guid guid = new Guid(Encoding.ASCII.GetBytes("ABCDEFGHIJKLMNOP"));
        FakeDirectory directory = new FakeDirectory()
            .Add($"CN=alice,{BaseDn}", ("objectClass", ["user"]))
            .SetBytes($"CN=alice,{BaseDn}", "objectGUID", guid.ToByteArray());

        await using Connection connection = CreateConnection(directory);
        connection.AddDecoder("objectGUID", SchemaProvider.Scalar(SchemaProvider.DecoderObjectGUID));

        //Act
        List<IDictionary<string, object?>> entries = await ToListAsync(
            connection.RetrieveAsync("(objectClass=user)", ["objectGUID"]));

        //Assert
        Assert.That(entries[0]["objectGUID"], Is.EqualTo(guid.ToString()));
    }

    [Test]
    public async Task RetrieveAsync_AttributeReturnedInPart_IsCompletedByRangeRetrieval()
    {
        //Arrange
        string[] members = Enumerable.Range(0, 7).Select(index => $"CN=user{index},{BaseDn}").ToArray();
        FakeDirectory directory = new FakeDirectory { MaxValRange = 3 }
            .Add($"CN=group,{BaseDn}", ("objectClass", ["group"]), ("member", members));

        await using Connection connection = CreateConnection(directory);
        connection.AddDecoder("member", SchemaProvider.CreateDecoder(AttributeType.String, false));

        //Act
        List<IDictionary<string, object?>> entries = await ToListAsync(
            connection.RetrieveAsync("(objectClass=group)", ["member"]));

        //Assert
        Assert.That(entries[0]["member"], Is.EqualTo(members));
        Assert.That(entries[0].Keys.Any(key => key.Contains(';')), Is.False);
    }

    [Test]
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(3)]
    [TestCase(1500)]
    public async Task RetrieveCollectionAttributeAsync_AnyServerRangeLimit_ReturnsEveryValue(int maxValRange)
    {
        //Arrange
        string[] members = Enumerable.Range(0, 10).Select(index => $"CN=user{index},{BaseDn}").ToArray();
        FakeDirectory directory = new FakeDirectory { MaxValRange = maxValRange }
            .Add($"CN=group,{BaseDn}", ("objectClass", ["group"]), ("member", members));

        await using Connection connection = CreateConnection(directory);

        //Act
        List<object?> values = await connection.RetrieveCollectionAttributeAsync($"CN=group,{BaseDn}", "member");

        //Assert
        Assert.That(values, Is.EqualTo(members));
    }

    [Test]
    public async Task RetrieveCollectionAttributeAsync_AttributeWithoutValues_ReturnsEmpty()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory()
            .Add($"CN=group,{BaseDn}", ("objectClass", ["group"]));

        await using Connection connection = CreateConnection(directory);

        //Act
        List<object?> values = await connection.RetrieveCollectionAttributeAsync($"CN=group,{BaseDn}", "member");

        //Assert
        Assert.That(values, Is.Empty);
    }

    [Test]
    public async Task TryAttributeModificationAddAsync_DirectoryRefuses_ReturnsFalse()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();
        await using Connection connection = CreateConnection(directory);

        //Act
        bool modified = await connection.TryAttributeModificationAddAsync($"CN=missing,{BaseDn}", "member", "CN=x");

        //Assert
        Assert.That(modified, Is.False);
    }

    [Test]
    public async Task TryAddRequestAsync_NewObject_IsCreatedWithEveryValue()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();
        await using Connection connection = CreateConnection(directory);

        //Act
        bool created = await connection.TryAddRequestAsync(
            $"CN=group,{BaseDn}",
            new Dictionary<string, object> { ["objectClass"] = new[] { "top", "group" }, ["sAMAccountName"] = "group" });

        //Assert
        Assert.That(created, Is.True);
        Assert.That(directory.GetValues($"CN=group,{BaseDn}", "objectClass"), Is.EqualTo(new[] { "top", "group" }));
        Assert.That(directory.GetValues($"CN=group,{BaseDn}", "sAMAccountName"), Is.EqualTo(new[] { "group" }));
    }

    [Test]
    public async Task OpenAsync_ConfiguredCredential_IsPassedToClient()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();
        await using Connection connection = new ConnectionBuilder()
            .AddDomainController("dc01.example.com")
            .AddBaseDN(BaseDn)
            .AddCredentials(new Secret { Value = "svc_sync" }, new Secret { Value = "secret" })
            .SetClientFactory(_ => directory.CreateClient())
            .Build();

        //Act
        await connection.OpenAsync();

        //Assert
        Assert.That(directory.Connections, Has.Count.EqualTo(1));
        Assert.That(directory.Connections[0].Credential!.UserName, Is.EqualTo("svc_sync"));
        Assert.That(directory.Connections[0].Settings.Server, Is.EqualTo("dc01.example.com"));
        Assert.That(directory.Connections[0].Settings.FullyQualifiedDnsHostName, Is.True);
    }

    [Test]
    public void ResolveVendor_Auto_FollowsOperatingSystem()
    {
        //Act
        LdapClientVendor vendor = Connection.ResolveVendor(LdapClientVendor.Auto);

        //Assert
        Assert.That(vendor, Is.EqualTo(OperatingSystem.IsWindows() ? LdapClientVendor.Microsoft : LdapClientVendor.Novell));
    }

    [Test]
    [TestCase(LdapClientVendor.Microsoft)]
    [TestCase(LdapClientVendor.Novell)]
    public void ResolveVendor_Explicit_IsKept(LdapClientVendor configured)
    {
        //Act
        LdapClientVendor vendor = Connection.ResolveVendor(configured);

        //Assert
        Assert.That(vendor, Is.EqualTo(configured));
    }

    [Test]
    public void NovellClient_WithoutCredential_RefusesToConnect()
    {
        //Arrange
        NovellLdapClient client = new NovellLdapClient();
        LdapClientSettings settings = new LdapClientSettings(
            "dc01.example.com", 636, true, AuthType.Negotiate, ReferralChasingOptions.None, TimeSpan.FromSeconds(5));

        //Assert
        Assert.That(
            async () => await client.ConnectAsync(settings, null, CancellationToken.None),
            Throws.InvalidOperationException.With.Message.Contains("user name and password"));
    }

    [Test]
    public void Clone_CopiesSettingsAndDecoders()
    {
        //Arrange
        FakeDirectory directory = new FakeDirectory();
        Connection connection = CreateConnection(directory);
        connection.Vendor = LdapClientVendor.Novell;
        connection.Timeout = TimeSpan.FromSeconds(42);
        connection.AddDecoder("description", SchemaProvider.Scalar(SchemaProvider.DecoderUnicode));

        //Act
        Connection clone = connection.Clone();

        //Assert
        Assert.That(clone.Vendor, Is.EqualTo(LdapClientVendor.Novell));
        Assert.That(clone.Timeout, Is.EqualTo(TimeSpan.FromSeconds(42)));
        Assert.That(clone.DomainControllers, Is.EqualTo(connection.DomainControllers));
        Assert.That(clone.DecodersByName.ContainsKey("description"), Is.True);
        Assert.That(clone.ClientFactory, Is.SameAs(connection.ClientFactory));
    }

    #endregion
}
