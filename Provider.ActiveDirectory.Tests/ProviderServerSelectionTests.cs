using System.Text.Json;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Settings;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Source;

namespace PenguinConverters.Syntra.Provider.ActiveDirectory.Tests;

/// <summary>
/// Verifies which domain controller the provider selects for a first run and for a run that
/// continues a previous one.
/// </summary>
[TestFixture]
public class ProviderServerSelectionTests
{
    #region Constants

    private const string BaseDn = "DC=example,DC=com";
    private const string Domain = "example.com";
    private const string Alias = "ldap.example.com";
    private const string First = "dc01.example.com";
    private const string Second = "dc02.example.com";
    private const string Third = "dc03.example.com";

    #endregion

    #region Fields

    private Dictionary<string, FakeDirectory?> _servers = [];
    private FakeResolver _resolver = new FakeResolver();

    #endregion

    #region Methods

    [SetUp]
    public void CreateForest()
    {
        _servers = new Dictionary<string, FakeDirectory?>(StringComparer.OrdinalIgnoreCase);
        _resolver = new FakeResolver();
    }

    private FakeDirectory AddDomainController(string host, string site, string? clientSite, long highestCommittedUsn = 5000)
    {
        string name = host.Split('.')[0].ToUpperInvariant();

        FakeDirectory directory = new FakeDirectory(
                $"CN={name},CN=Servers,CN={site},CN=Sites,CN=Configuration,{BaseDn}", host, highestCommittedUsn, Guid.NewGuid())
            .AddDefaultSchema()
            .SetSites(site, clientSite)
            .Add($"CN=alice,OU=People,{BaseDn}",
                ("objectClass", ["user"]), ("sAMAccountName", ["alice"]), ("uSNCreated", ["100"]), ("uSNChanged", ["4000"]))
            .Add($"CN=bob,OU=People,{BaseDn}",
                ("objectClass", ["user"]), ("sAMAccountName", ["bob"]), ("uSNCreated", ["200"]), ("uSNChanged", ["300"]));

        _servers[host] = directory;

        return directory;
    }

    private Provider CreateProvider(string serverName, State? state = null, int? failoverHours = null)
    {
        Configuration configuration = new Configuration { BaseDN = BaseDn, ServerName = serverName, LdapFilter = "(objectClass=user)" };

        if (failoverHours is not null)
        {
            configuration.DomainControllerFailoverHours = failoverHours.Value;
        }

        Provider provider = new Provider
        {
            Configuration = configuration,
            DomainNameResolver = _resolver,
            UseOperatingSystemLocator = false,
            Connection = new ConnectionBuilder()
                .AddDomainController(serverName)
                .AddBaseDN(BaseDn)
                .SetClientFactory(_ => new RoutingClient(_servers))
                .Build()
        };

        if (state is not null)
        {
            provider.State = state;
        }

        return provider;
    }

    private static State CreateState(FakeDirectory directory, string server, double hoursAgo)
    {
        return new State
        {
            HighestCommittedUSN = 3500,
            Server = server,
            ServerObjectGuid = directory.ServerObjectGuid.ToString(),
            DateTime = DateTime.UtcNow.AddHours(-hoursAgo)
        };
    }

    private static async Task<List<IEntity>> RetrieveAsync(Provider provider)
    {
        List<IEntity> entities = [];

        await foreach (IEntity entity in provider.RetrieveAsync(["sAMAccountName"]))
        {
            entities.Add(entity);
        }

        return entities;
    }

    private static string ReadServer(Provider provider)
    {
        using JsonDocument state = JsonDocument.Parse(provider.Metadata!);
        return state.RootElement.GetProperty("Server").GetString()!;
    }

    private static bool Searched(FakeDirectory directory)
    {
        return directory.Searches.Any(search => search.Filter.Contains("objectClass=user", StringComparison.Ordinal));
    }

    [Test]
    public async Task FirstRun_Domain_SelectsADomainControllerOfTheSiteOfThisHost()
    {
        //Arrange
        AddDomainController(First, "Headquarters", "Branch");
        FakeDirectory branch = AddDomainController(Second, "Branch", "Branch");
        _resolver.Domains[Domain] = [First, Second];
        _resolver.Domains[$"Branch|{Domain}"] = [Second];

        await using Provider provider = CreateProvider(Domain);

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(ReadServer(provider), Is.EqualTo(Second));
        Assert.That(Searched(branch), Is.True);
        Assert.That(Searched(_servers[First]!), Is.False);
    }

    [Test]
    public async Task FirstRun_Domain_FirstAnsweringDomainControllerAlreadyInTheSite_IsKept()
    {
        //Arrange
        AddDomainController(First, "Branch", "Branch");
        AddDomainController(Second, "Branch", "Branch");
        _resolver.Domains[Domain] = [First, Second];
        _resolver.Domains[$"Branch|{Domain}"] = [Second, First];

        await using Provider provider = CreateProvider(Domain);

        //Act
        await RetrieveAsync(provider);

        //Assert
        Assert.That(ReadServer(provider), Is.EqualTo(First));
    }

    [Test]
    public async Task FirstRun_Domain_NoDomainControllerOfTheSiteAnswers_UsesTheFirstThatAnswered()
    {
        //Arrange
        AddDomainController(First, "Headquarters", "Branch");
        _servers[Second] = null;
        _resolver.Domains[Domain] = [First, Second];
        _resolver.Domains[$"Branch|{Domain}"] = [Second];

        await using Provider provider = CreateProvider(Domain);

        //Act
        await RetrieveAsync(provider);

        //Assert
        Assert.That(ReadServer(provider), Is.EqualTo(First));
    }

    [Test]
    public async Task FirstRun_Domain_HostWithoutSite_UsesTheFirstThatAnswers()
    {
        //Arrange
        _servers[First] = null;
        AddDomainController(Second, "Headquarters", null);
        AddDomainController(Third, "Branch", null);
        _resolver.Domains[Domain] = [First, Second, Third];

        await using Provider provider = CreateProvider(Domain);

        //Act
        await RetrieveAsync(provider);

        //Assert
        Assert.That(ReadServer(provider), Is.EqualTo(Second));
    }

    [Test]
    public async Task FirstRun_Alias_SelectsTheFirstHostThatAnswers()
    {
        //Arrange
        _servers[First] = null;
        AddDomainController(Second, "Headquarters", "Branch");
        AddDomainController(Third, "Branch", "Branch");
        _resolver.Aliases[Alias] = [First, Second, Third];

        await using Provider provider = CreateProvider(Alias);

        //Act
        await RetrieveAsync(provider);

        //Assert
        Assert.That(ReadServer(provider), Is.EqualTo(Second));
    }

    [Test]
    public async Task FirstRun_RecordsTheTimeOfTheSynchronization()
    {
        //Arrange
        AddDomainController(First, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First];
        DateTime before = DateTime.UtcNow.AddSeconds(-1);

        await using Provider provider = CreateProvider(Domain);

        //Act
        await RetrieveAsync(provider);

        //Assert
        State recorded = JsonSerializer.Deserialize<State>(provider.Metadata!)!;
        Assert.That(recorded.DateTime, Is.Not.Null);
        Assert.That(recorded.DateTime!.Value.ToUniversalTime(), Is.GreaterThan(before));
    }

    [Test]
    public async Task NextRun_Domain_ContinuesOnTheDomainControllerOfThePreviousRunWhateverTheSite()
    {
        //Arrange
        FakeDirectory previous = AddDomainController(First, "Headquarters", "Branch");
        FakeDirectory nearest = AddDomainController(Second, "Branch", "Branch");
        _resolver.Domains[Domain] = [Second, First];
        _resolver.Domains[$"Branch|{Domain}"] = [Second];

        await using Provider provider = CreateProvider(Domain, CreateState(previous, First, 1));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(1));
        Assert.That(ReadServer(provider), Is.EqualTo(First));
        Assert.That(previous.Searches.Any(search => search.Filter.Contains("uSNChanged>=3500")), Is.True);
        Assert.That(Searched(nearest), Is.False);
    }

    [Test]
    public async Task NextRun_Domain_DomainControllerRenamed_IsRecognisedByItsObjectGuid()
    {
        //Arrange
        FakeDirectory previous = AddDomainController(Third, "Headquarters", "Headquarters");
        AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [Second, Third];

        await using Provider provider = CreateProvider(Domain, CreateState(previous, First, 1));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(1));
        Assert.That(ReadServer(provider), Is.EqualTo(Third));
    }

    [Test]
    public void NextRun_Domain_PreviousDomainControllerDownAndStateRecent_FailsAndReadsNoOtherDomainController()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        _servers[First] = null;
        FakeDirectory other = AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First, Second];

        Provider provider = CreateProvider(Domain, CreateState(previous, First, 47));

        //Assert
        Assert.That(
            async () => await RetrieveAsync(provider),
            Throws.InvalidOperationException.With.Message.Contains("48 hours"));
        Assert.That(provider.HadErrors, Is.True);
        Assert.That(provider.Metadata, Is.Null);
        Assert.That(Searched(other), Is.False);
    }

    [Test]
    public void NextRun_Domain_PreviousDomainControllerDownAndStateRecent_LeavesTheStateAsItWasHanded()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        _servers[First] = null;
        AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First, Second];

        State state = CreateState(previous, First, 5);
        byte[] handed = JsonSerializer.SerializeToUtf8Bytes(state);

        Provider provider = CreateProvider(Domain, state);
        provider.SetMetadata(handed);

        //Assert
        Assert.That(async () => await RetrieveAsync(provider), Throws.InvalidOperationException);
        Assert.That(provider.Metadata, Is.EqualTo(handed));
    }

    [Test]
    public void NextRun_Domain_SameNameButAnotherObjectGuidAndStateRecent_Fails()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        FakeDirectory rebuilt = AddDomainController(First, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First];

        Provider provider = CreateProvider(Domain, CreateState(previous, First, 2));

        //Assert
        Assert.That(async () => await RetrieveAsync(provider), Throws.InvalidOperationException);
        Assert.That(Searched(rebuilt), Is.False);
    }

    [Test]
    public async Task NextRun_Domain_PreviousDomainControllerDownAndStateOld_SelectsAnewAndPerformsFullPass()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        _servers[First] = null;
        FakeDirectory other = AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First, Second];

        await using Provider provider = CreateProvider(Domain, CreateState(previous, First, 49));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(entities.Select(entity => entity.State), Is.All.EqualTo(EntityState.Created));
        Assert.That(other.Searches.Any(search => search.Filter.Contains("uSNChanged>=")), Is.False);

        State recorded = JsonSerializer.Deserialize<State>(provider.Metadata!)!;
        Assert.That(recorded.Server, Is.EqualTo(Second));
        Assert.That(recorded.ServerObjectGuid, Is.EqualTo(other.ServerObjectGuid.ToString()));
        Assert.That(recorded.HighestCommittedUSN, Is.EqualTo(5000));
    }

    [Test]
    public async Task NextRun_Alias_PreviousDomainControllerDown_FollowsTheConfiguredHours()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        _servers[First] = null;
        AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Aliases[Alias] = [First, Second];

        Provider waiting = CreateProvider(Alias, CreateState(previous, First, 3), failoverHours: 4);
        await using Provider due = CreateProvider(Alias, CreateState(previous, First, 3), failoverHours: 2);

        //Act
        List<IEntity> entities = await RetrieveAsync(due);

        //Assert
        Assert.That(async () => await RetrieveAsync(waiting), Throws.InvalidOperationException.With.Message.Contains("4 hours"));
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(ReadServer(due), Is.EqualTo(Second));
    }

    [Test]
    public async Task NextRun_Domain_StateWithoutTime_SelectsAnew()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        _servers[First] = null;
        AddDomainController(Second, "Headquarters", "Headquarters");
        _resolver.Domains[Domain] = [First, Second];

        State state = CreateState(previous, First, 0);
        state.DateTime = null;

        await using Provider provider = CreateProvider(Domain, state);

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(ReadServer(provider), Is.EqualTo(Second));
    }

    [Test]
    public async Task NextRun_Host_AnotherDomainControllerConfigured_IsAdoptedAtOnceWithFullPass()
    {
        //Arrange
        FakeDirectory previous = new FakeDirectory(dnsHostName: First, serverObjectGuid: Guid.NewGuid());
        FakeDirectory configured = AddDomainController(Second, "Headquarters", "Headquarters");

        await using Provider provider = CreateProvider(Second, CreateState(previous, First, 1));

        //Act
        List<IEntity> entities = await RetrieveAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(ReadServer(provider), Is.EqualTo(Second));
        Assert.That(configured.Searches.Any(search => search.Filter.Contains("uSNChanged>=")), Is.False);
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// A resolver answering from what a test registered.
    /// </summary>
    private sealed class FakeResolver : IDomainNameResolver
    {
        #region Properties

        /// <summary>
        /// Gets the domain controllers by domain, or by <c>site|domain</c>.
        /// </summary>
        public Dictionary<string, string[]> Domains { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the hosts by alias.
        /// </summary>
        public Dictionary<string, string[]> Aliases { get; } = new(StringComparer.OrdinalIgnoreCase);

        #endregion

        #region Methods

        /// <inheritdoc />
        public Task<IReadOnlyList<string>> GetDomainControllersAsync(string domainName, string? siteName, CancellationToken cancellationToken)
        {
            string key = siteName is null ? domainName : $"{siteName}|{domainName}";

            return Task.FromResult<IReadOnlyList<string>>(Domains.TryGetValue(key, out string[]? hosts) ? hosts : []);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<string>> GetHostNamesAsync(string name, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<string>>(Aliases.TryGetValue(name, out string[]? hosts) ? hosts : [name]);
        }

        #endregion
    }

    /// <summary>
    /// A client whose session is served by the directory registered for the host it connects to.
    /// </summary>
    /// <param name="servers">The directories by host name; <c>null</c> for a host that is down.</param>
    private sealed class RoutingClient(Dictionary<string, FakeDirectory?> servers) : ILdapClient
    {
        #region Fields

        private ILdapClient? _inner;

        #endregion

        #region Methods

        /// <inheritdoc />
        public Task ConnectAsync(LdapClientSettings settings, System.Net.NetworkCredential? credential, CancellationToken cancellationToken)
        {
            if (!servers.TryGetValue(settings.Server, out FakeDirectory? directory) || directory is null)
            {
                throw new DirectoryRequestException("The LDAP server is unavailable.", 81);
            }

            _inner = directory.CreateClient();

            return _inner.ConnectAsync(settings, credential, cancellationToken);
        }

        /// <inheritdoc />
        public Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
        {
            return _inner!.SearchAsync(query, cookie, cancellationToken);
        }

        /// <inheritdoc />
        public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
        {
            return _inner!.AddAsync(distinguishedName, attributes, cancellationToken);
        }

        /// <inheritdoc />
        public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
        {
            return _inner!.ModifyAsync(distinguishedName, changes, cancellationToken);
        }

        /// <inheritdoc />
        public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
        {
            return _inner!.DeleteAsync(distinguishedName, cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask DisposeAsync()
        {
            return _inner?.DisposeAsync() ?? ValueTask.CompletedTask;
        }

        #endregion
    }

    #endregion
}
