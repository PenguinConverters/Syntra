using System.Runtime.CompilerServices;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;
using PenguinConverters.Syntra.Consumer.ActiveDirectory.Target;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Source;

namespace PenguinConverters.Syntra.Consumer.ActiveDirectory.Tests;

[TestFixture]
public class ConsumerTests
{
    #region Constants

    private const string BaseDn = "OU=Groups,DC=example,DC=com";
    private const string People = "OU=People,DC=example,DC=com";

    #endregion

    #region Methods

    private static Consumer CreateConsumer(FakeDirectory directory, Configuration configuration)
    {
        return new Consumer
        {
            Configuration = configuration,
            Connection = new ConnectionBuilder()
                .AddDomainController("dc01.example.com")
                .AddBaseDN(configuration.BaseDN!)
                .SetPageSize(2)
                .SetClientFactory(_ => directory.CreateClient())
                .Build()
        };
    }

    private static Configuration CreateObjectConfiguration()
    {
        return new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "dc01.example.com",
            LdapFilter = "(objectClass=group)",
            DistinguishedName = "CN=<%name%>," + BaseDn,
            Properties = new Dictionary<string, PropertyDefinition>
            {
                ["sAMAccountName"] = new PropertyDefinition { Value = "<%name%>", PrimaryKey = true },
                ["objectClass"] = new PropertyDefinition { Value = "group", Immutable = true },
                ["description"] = new PropertyDefinition { Value = "<%description%>" },
                ["info"] = new PropertyDefinition { Value = "Managed: <%owner%>" }
            }
        };
    }

    private static Configuration CreateMemberConfiguration(bool delta = false)
    {
        return new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "dc01.example.com",
            LdapFilter = "(objectClass=group)",
            Delta = delta,
            Thresholds = new Dictionary<string, int> { ["DeletePercent"] = 50 },
            Properties = new Dictionary<string, PropertyDefinition>
            {
                ["sAMAccountName"] = new PropertyDefinition { Value = "<%group%>", PrimaryKey = true },
                ["member"] = new PropertyDefinition { Value = "<%member%>", PrimaryKey = true, Array = true }
            }
        };
    }

    private static Entity Group(string name, string? description = null, string? owner = null, EntityState state = EntityState.Created)
    {
        Entity entity = new Entity(name) { State = state };
        entity["name"] = name;
        entity["description"] = description;
        entity["owner"] = owner;

        return entity;
    }

    private static Entity Member(string group, string member, EntityState state = EntityState.Created)
    {
        Entity entity = new Entity($"{group}/{member}") { State = state };
        entity["group"] = group;
        entity["member"] = $"CN={member},{People}";

        return entity;
    }

    private static FakeDirectory CreateDirectory()
    {
        return new FakeDirectory()
            .Add($"CN=staff,{BaseDn}", ("objectClass", ["group"]), ("sAMAccountName", ["staff"]), ("description", ["Staff"]),
                ("member", [$"CN=alice,{People}", $"CN=bob,{People}"]))
            .Add($"CN=admins,{BaseDn}", ("objectClass", ["group"]), ("sAMAccountName", ["admins"]),
                ("member", [$"CN=carol,{People}", $"CN=dave,{People}"]));
    }

    private static async Task RunAsync(Consumer consumer, IProvider provider)
    {
        try
        {
            await consumer.SynchronizeAsync(provider);
        }
        finally
        {
            await consumer.FinalizeAsync(provider);
        }
    }

    [Test]
    public async Task SynchronizeAsync_PrimaryKeysShortFormAndScopedValues_AreReadLikeProperties()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "dc01.example.com",
            LdapFilter = "(objectClass=group)",
            ObjectNamespace = "Tests.Groups",
            DistinguishedName = "CN=<%name%>-managed," + BaseDn,
            PrimaryKeys = new Dictionary<string, string?> { ["sAMAccountName"] = "<%name%>-managed" },
            Properties = new Dictionary<string, PropertyDefinition>
            {
                ["objectClass"] = new PropertyDefinition { Value = "group", Immutable = true },
                ["description"] = new PropertyDefinition { Value = "<%details.title%> of <%Source:TenantId%>" },
                ["info"] = new PropertyDefinition { Value = "<%Job:ObjectNamespace%>" }
            }
        };
        await using Consumer consumer = CreateConsumer(directory, configuration);
        Entity entity = Group("sales");
        entity["details"] = "{\"title\":\"Sales\"}";
        entity["Source:TenantId"] = "contoso";
        StubProvider provider = new StubProvider(entity);

        //Act
        await RunAsync(consumer, provider);

        //Assert
        string created = $"CN=sales-managed,{BaseDn}";
        Assert.That(directory.Added, Is.EqualTo(new[] { created }));
        Assert.That(directory.GetValues(created, "sAMAccountName"), Is.EqualTo(new[] { "sales-managed" }));
        Assert.That(directory.GetValues(created, "description"), Is.EqualTo(new[] { "Sales of contoso" }));
        Assert.That(directory.GetValues(created, "info"), Is.EqualTo(new[] { "Tests.Groups" }));
        Assert.That(provider.Requested, Is.EquivalentTo(new[] { "name", "details", "Source:TenantId" }));
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task SynchronizeAsync_ObjectMissing_IsCreatedWithEveryRenderedAttribute()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("sales", "Sales team", "eve")));

        //Assert
        string created = $"CN=sales,{BaseDn}";
        Assert.That(directory.Added, Is.EqualTo(new[] { created }));
        Assert.That(directory.GetValues(created, "sAMAccountName"), Is.EqualTo(new[] { "sales" }));
        Assert.That(directory.GetValues(created, "objectClass"), Is.EqualTo(new[] { "group" }));
        Assert.That(directory.GetValues(created, "description"), Is.EqualTo(new[] { "Sales team" }));
        Assert.That(directory.GetValues(created, "info"), Is.EqualTo(new[] { "Managed: eve" }));
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task SynchronizeAsync_AttributeDiffers_IsReplacedAndNothingElseIsTouched()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "All staff")));

        //Assert
        Assert.That(directory.Added, Is.Empty);
        Assert.That(directory.Modified, Has.Count.EqualTo(1));
        Assert.That(directory.Modified[0].Change.Name, Is.EqualTo("description"));
        Assert.That(directory.Modified[0].Change.Operation, Is.EqualTo(AttributeOperation.Replace));
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "description"), Is.EqualTo(new[] { "All staff" }));
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "objectClass"), Is.EqualTo(new[] { "group" }));
    }

    [Test]
    public async Task SynchronizeAsync_ObjectAlreadyInLine_WritesNothing()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Staff")));

        //Assert
        Assert.That(directory.Added, Is.Empty);
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.Deleted, Is.Empty);
    }

    [Test]
    public async Task SynchronizeAsync_SourceHoldsNoValue_LeavesAttributeAlone()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff")));

        //Assert
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "description"), Is.EqualTo(new[] { "Staff" }));
    }

    [Test]
    public async Task SynchronizeAsync_UpdateDisabled_CreatesButDoesNotModify()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateObjectConfiguration();
        configuration.Update = false;
        await using Consumer consumer = CreateConsumer(directory, configuration);

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Changed"), Group("sales", "Sales")));

        //Assert
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.Added, Is.EqualTo(new[] { $"CN=sales,{BaseDn}" }));
    }

    [Test]
    public async Task SynchronizeAsync_FilterMatchesTwoObjects_WritesNothingAndRecordsError()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory()
            .Add($"CN=staff2,{BaseDn}", ("objectClass", ["group"]), ("sAMAccountName", ["staff"]));
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Changed")));

        //Assert
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.Added, Is.Empty);
        Assert.That(consumer.HadErrors, Is.True);
    }

    [Test]
    public async Task SynchronizeAsync_PrimaryKeyWithFilterCharacters_IsEscapedAndCreatesOnce()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("a(b)*c", "First"), Group("a(b)*c", "First")));

        //Assert
        Assert.That(directory.Added, Has.Count.EqualTo(1));
        Assert.That(directory.Searches.Any(search => search.Filter.Contains(@"(sAMAccountName=a\28b\29\2ac)")), Is.True);
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task SynchronizeAsync_DeletedEntity_IsOnlyDeletedWhenObjectDeletionIsEnabled()
    {
        //Arrange
        FakeDirectory keeping = CreateDirectory();
        FakeDirectory deleting = CreateDirectory();
        Configuration enabled = CreateObjectConfiguration();
        enabled.DeleteObjects = true;
        enabled.Delta = true;
        Configuration disabled = CreateObjectConfiguration();
        disabled.Delta = true;

        await using Consumer keeper = CreateConsumer(keeping, disabled);
        await using Consumer deleter = CreateConsumer(deleting, enabled);

        //Act
        await RunAsync(keeper, new StubProvider(Group("staff", state: EntityState.Deleted)));
        await RunAsync(deleter, new StubProvider(Group("staff", state: EntityState.Deleted)));

        //Assert
        Assert.That(keeping.Deleted, Is.Empty);
        Assert.That(deleting.Deleted, Is.EqualTo(new[] { $"CN=staff,{BaseDn}" }));
    }

    [Test]
    public async Task FinalizeAsync_FullObjectSyncWithDeletion_DeletesUndeliveredObjectsWithinThreshold()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateObjectConfiguration();
        configuration.DeleteObjects = true;
        configuration.Thresholds = new Dictionary<string, int> { ["DeletePercent"] = 50 };
        await using Consumer consumer = CreateConsumer(directory, configuration);

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Staff")));

        //Assert
        Assert.That(directory.Deleted, Is.EqualTo(new[] { $"CN=admins,{BaseDn}" }));
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task FinalizeAsync_FullObjectSyncWithoutDeletion_DeletesNothing()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateObjectConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Staff")));

        //Assert
        Assert.That(directory.Deleted, Is.Empty);
    }

    [Test]
    public async Task FinalizeAsync_FullMemberSync_AddsMissingAndRemovesSurplusValues()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        directory.MaxValRange = 1;
        await using Consumer consumer = CreateConsumer(directory, CreateMemberConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(
            Member("staff", "alice"), Member("staff", "erin"),
            Member("admins", "carol"), Member("admins", "dave")));

        //Assert
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Is.EquivalentTo(new[] { $"CN=alice,{People}", $"CN=erin,{People}" }));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Is.EquivalentTo(new[] { $"CN=carol,{People}", $"CN=dave,{People}" }));
        Assert.That(directory.Added, Is.Empty);
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task FinalizeAsync_RemovalExceedsThreshold_AddsButRemovesNothingAndRecordsError()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateMemberConfiguration());

        //Act
        await RunAsync(consumer, new StubProvider(Member("staff", "erin")));

        //Assert
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Is.EquivalentTo(new[] { $"CN=alice,{People}", $"CN=bob,{People}", $"CN=erin,{People}" }));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(consumer.HadErrors, Is.True);
    }

    [Test]
    public async Task FinalizeAsync_DeleteCountStricterThanDeletePercent_RefusesAllRemovals()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateMemberConfiguration();
        configuration.Thresholds = new Dictionary<string, int> { ["DeletePercent"] = 100, ["DeleteCount"] = 1 };
        await using Consumer consumer = CreateConsumer(directory, configuration);

        //Act
        await RunAsync(consumer, new StubProvider(Member("staff", "alice")));

        //Assert
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(consumer.HadErrors, Is.True);
    }

    [Test]
    public async Task FinalizeAsync_SourceStreamFails_ReconcilesNothing()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateMemberConfiguration();
        configuration.Thresholds = new Dictionary<string, int> { ["DeletePercent"] = 100 };
        await using Consumer consumer = CreateConsumer(directory, configuration);
        StubProvider provider = new StubProvider(Member("staff", "alice")) { Failure = new InvalidOperationException("source failed") };

        //Act
        InvalidOperationException? failure = null;

        try
        {
            await RunAsync(consumer, provider);
        }
        catch (InvalidOperationException ex)
        {
            failure = ex;
        }

        //Assert
        Assert.That(failure, Is.Not.Null);
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(consumer.HadErrors, Is.True);
    }

    [Test]
    public async Task FinalizeAsync_ProviderCompletedWithErrors_ReconcilesNothing()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateMemberConfiguration();
        configuration.Thresholds = new Dictionary<string, int> { ["DeletePercent"] = 100 };
        await using Consumer consumer = CreateConsumer(directory, configuration);
        StubProvider provider = new StubProvider(Member("staff", "alice")) { HadErrors = true };

        //Act
        await RunAsync(consumer, provider);

        //Assert
        Assert.That(directory.Modified, Is.Empty);
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Has.Length.EqualTo(2));
    }

    [Test]
    public async Task SynchronizeAsync_DeltaMemberSync_AddsAndRemovesAsEntitiesArrive()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateMemberConfiguration(delta: true));

        //Act
        await RunAsync(consumer, new StubProvider(
            Member("staff", "erin"),
            Member("staff", "bob", EntityState.Deleted),
            Member("staff", "alice"),
            Member("staff", "zed", EntityState.Deleted)));

        //Assert
        Assert.That(directory.GetValues($"CN=staff,{BaseDn}", "member"), Is.EquivalentTo(new[] { $"CN=alice,{People}", $"CN=erin,{People}" }));
        Assert.That(directory.GetValues($"CN=admins,{BaseDn}", "member"), Has.Length.EqualTo(2));
        Assert.That(consumer.HadErrors, Is.False);
    }

    [Test]
    public async Task SynchronizeAsync_MemberOfUnknownGroup_CreatesNothing()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        await using Consumer consumer = CreateConsumer(directory, CreateMemberConfiguration(delta: true));

        //Act
        await RunAsync(consumer, new StubProvider(Member("unknown", "alice")));

        //Assert
        Assert.That(directory.Added, Is.Empty);
        Assert.That(directory.Modified, Is.Empty);
    }

    [Test]
    public async Task SynchronizeAsync_GuidPrimaryKey_IsSearchedAndWrittenInBinaryForm()
    {
        //Arrange
        Guid guid = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = new Configuration
        {
            BaseDN = BaseDn,
            ServerName = "dc01.example.com",
            LdapFilter = "(objectClass=group)",
            DistinguishedName = "CN=<%name%>," + BaseDn,
            Properties = new Dictionary<string, PropertyDefinition>
            {
                ["msDS-AzObjectGuid"] = new PropertyDefinition { Value = "<%id%>", PrimaryKey = true, Guid = true, Immutable = true },
                ["objectClass"] = new PropertyDefinition { Value = "group", Immutable = true }
            }
        };

        Entity entity = new Entity("cloud") { State = EntityState.Created };
        entity["id"] = guid.ToString();
        entity["name"] = "cloud";

        await using Consumer consumer = CreateConsumer(directory, configuration);

        //Act
        await RunAsync(consumer, new StubProvider(entity, entity));

        //Assert
        Assert.That(directory.Added, Is.EqualTo(new[] { $"CN=cloud,{BaseDn}" }));
        Assert.That(
            directory.Searches.Any(search => search.Filter.Contains(
                "(msDS-AzObjectGuid=" + string.Concat(guid.ToByteArray().Select(value => $@"\{value:x2}")) + ")")),
            Is.True);
    }

    [Test]
    public async Task SynchronizeAsync_NoSingleValuedPrimaryKey_RefusesToRun()
    {
        //Arrange
        FakeDirectory directory = CreateDirectory();
        Configuration configuration = CreateObjectConfiguration();
        configuration.Properties!["sAMAccountName"].PrimaryKey = false;
        await using Consumer consumer = CreateConsumer(directory, configuration);

        //Act
        await RunAsync(consumer, new StubProvider(Group("staff", "Changed")));

        //Assert
        Assert.That(consumer.HadErrors, Is.True);
        Assert.That(directory.Searches, Is.Empty);
    }

    [Test]
    [TestCase("plain", "plain")]
    [TestCase("a*b", @"a\2ab")]
    [TestCase("(x)", @"\28x\29")]
    [TestCase(@"a\b", @"a\5cb")]
    public void EscapeFilterValue_EscapesFilterCharacters(string value, string expected)
    {
        //Act
        string escaped = Consumer.EscapeFilterValue(value);

        //Assert
        Assert.That(escaped, Is.EqualTo(expected));
    }

    [Test]
    public void RenderTemplate_PlaceholderWithoutValue_ReturnsNull()
    {
        //Arrange
        Entity entity = new Entity("x");
        entity["name"] = "staff";

        //Act
        string? rendered = Consumer.RenderTemplate("CN=<%name%>,OU=<%missing%>", entity);
        string? complete = Consumer.RenderTemplate("CN=<%name%>,OU=Groups", entity);

        //Assert
        Assert.That(rendered, Is.Null);
        Assert.That(complete, Is.EqualTo("CN=staff,OU=Groups"));
    }

    #endregion

    #region Nested Types

    private sealed class StubProvider(params IEntity[] entities) : IProvider
    {
        #region Properties

        public byte[]? Metadata => null;

        public bool HadErrors { get; set; }

        public Exception? Failure { get; set; }

        public List<string> Requested { get; private set; } = [];

        #endregion

        #region Methods

        public async IAsyncEnumerable<IEntity> RetrieveAsync(
            IEnumerable<string> properties,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            Requested = properties.ToList();

            foreach (IEntity entity in entities)
            {
                await Task.Yield();
                yield return entity;
            }

            if (Failure is not null)
            {
                throw Failure;
            }
        }

        #endregion
    }

    #endregion
}
