using System.Net.NetworkInformation;
using System.Text.Json;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Source;

namespace PenguinConverters.Syntra.Provider.ActiveDirectory.Tests;

/// <summary>
/// Runs the provider against the Active Directory domain the machine belongs to and verifies what
/// it returns. Every test only reads, so any account that is a member of the domain is sufficient.
/// The fixture is ignored when no domain controller is reachable.
/// </summary>
/// <remarks>
/// The domain is taken from the machine and read as the account the tests run under. Environment
/// variables replace what is discovered: <c>SYNTRA_TEST_AD_SERVER</c>,
/// <c>SYNTRA_TEST_AD_BASEDN</c>, <c>SYNTRA_TEST_AD_PORT</c>, <c>SYNTRA_TEST_AD_USERNAME</c> and
/// <c>SYNTRA_TEST_AD_PASSWORD</c>. A user name and password are required by the tests of the
/// Novell client, which cannot bind as the account of the process.
/// </remarks>
[TestFixture]
[Category("Integration")]
public class ProviderIntegrationTests
{
    #region Constants

    /// <summary>
    /// Environment variable naming the domain or domain controller to read.
    /// </summary>
    private const string ServerVariable = "SYNTRA_TEST_AD_SERVER";

    /// <summary>
    /// Environment variable holding the base distinguished name to search below.
    /// </summary>
    private const string BaseDnVariable = "SYNTRA_TEST_AD_BASEDN";

    /// <summary>
    /// Environment variable holding the LDAP port; <c>636</c> selects LDAPS.
    /// </summary>
    private const string PortVariable = "SYNTRA_TEST_AD_PORT";

    /// <summary>
    /// Environment variable holding the user name to bind with.
    /// </summary>
    private const string UsernameVariable = "SYNTRA_TEST_AD_USERNAME";

    /// <summary>
    /// Environment variable holding the password to bind with.
    /// </summary>
    private const string PasswordVariable = "SYNTRA_TEST_AD_PASSWORD";

    /// <summary>
    /// Port used when none is configured.
    /// </summary>
    private const int DefaultPort = 389;

    /// <summary>
    /// Port on which a domain controller serves LDAPS.
    /// </summary>
    private const int SecurePort = 636;

    /// <summary>
    /// Filter selecting user accounts.
    /// </summary>
    private const string UserFilter = "(&(objectCategory=person)(objectClass=user))";

    /// <summary>
    /// Filter selecting groups.
    /// </summary>
    private const string GroupFilter = "(&(objectCategory=group)(objectClass=group))";

    #endregion

    #region Fields

    /// <summary>
    /// Domain or domain controller the fixture reads.
    /// </summary>
    private string _server = string.Empty;

    /// <summary>
    /// Base distinguished name the fixture searches below.
    /// </summary>
    private string _baseDn = string.Empty;

    /// <summary>
    /// LDAP port the fixture connects to.
    /// </summary>
    private int _port = DefaultPort;

    /// <summary>
    /// User name to bind with, or <c>null</c> to bind as the account of the process.
    /// </summary>
    private string? _username;

    /// <summary>
    /// Password to bind with, or <c>null</c> to bind as the account of the process.
    /// </summary>
    private string? _password;

    #endregion

    #region Methods

    /// <summary>
    /// Determines the domain to read and ignores the fixture when it cannot be reached.
    /// </summary>
    [OneTimeSetUp]
    public async Task FindDirectory()
    {
        _server = Read(ServerVariable) ?? DiscoverDomainName();

        if (string.IsNullOrWhiteSpace(_server))
        {
            Assert.Ignore("The machine is not a member of a domain.");
        }

        _baseDn = Read(BaseDnVariable) ?? ToDistinguishedName(_server);
        _port = int.TryParse(Read(PortVariable), out int port) ? port : DefaultPort;
        _username = Read(UsernameVariable);
        _password = Read(PasswordVariable);

        Configuration configuration = CreateConfiguration("(objectClass=*)");
        configuration.SearchScope = "Base";

        try
        {
            await RetrieveAsync(configuration, null, "distinguishedName");
        }
        catch (Exception ex)
        {
            Assert.Ignore($"No domain controller of '{_server}' is reachable: {ex.Message}");
        }
    }

    /// <summary>
    /// Reads an environment variable, treating an empty value as absent.
    /// </summary>
    /// <param name="variable">The variable name.</param>
    /// <returns>The value, or <c>null</c> when it is not set.</returns>
    private static string? Read(string variable)
    {
        string? value = Environment.GetEnvironmentVariable(variable);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>
    /// Returns the DNS name of the domain the machine belongs to.
    /// </summary>
    /// <returns>The domain name, or an empty string when the machine has none.</returns>
    private static string DiscoverDomainName()
    {
        try
        {
            return IPGlobalProperties.GetIPGlobalProperties().DomainName;
        }
        catch (NetworkInformationException)
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// Converts a DNS domain name into the distinguished name of its domain naming context.
    /// </summary>
    /// <param name="domainName">The DNS domain name.</param>
    /// <returns>The distinguished name.</returns>
    private static string ToDistinguishedName(string domainName)
    {
        return string.Join(",", domainName.Split('.', StringSplitOptions.RemoveEmptyEntries).Select(label => $"DC={label}"));
    }

    /// <summary>
    /// Creates a provider configuration for the directory of the fixture.
    /// </summary>
    /// <param name="filter">The LDAP filter selecting the objects to read.</param>
    /// <param name="vendor">The LDAP client library.</param>
    /// <returns>The configuration.</returns>
    private Configuration CreateConfiguration(string filter, LdapClientVendor vendor = LdapClientVendor.Auto)
    {
        Configuration configuration = new Configuration
        {
            ServerName = _server,
            BaseDN = _baseDn,
            Port = _port,
            SecureSocketLayer = _port == SecurePort,
            LdapFilter = filter,
            LdapClientVendor = vendor.ToString(),
            PageSize = 50
        };

        if (_username is not null && _password is not null)
        {
            configuration.Username = new Secret { Value = _username, Protected = false };
            configuration.Password = new Secret { Value = _password, Protected = false };
        }

        return configuration;
    }

    /// <summary>
    /// Builds a provider the way a host does and reads everything it returns.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="metadata">The state of a previous run, or <c>null</c> for a full pass.</param>
    /// <param name="properties">The attributes to read.</param>
    /// <returns>The entities returned and the state the run left behind.</returns>
    private static Task<(List<IEntity> Entities, byte[]? Metadata)> RetrieveAsync(
        Configuration configuration, byte[]? metadata, params string[] properties)
    {
        return RetrieveAsync(configuration, metadata, true, properties);
    }

    /// <summary>
    /// Builds a provider the way a host does and reads everything it returns.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="metadata">The state of a previous run, or <c>null</c> for a full pass.</param>
    /// <param name="useOperatingSystemLocator">
    /// <c>false</c> to have the provider select the domain controller of a domain itself.
    /// </param>
    /// <param name="properties">The attributes to read.</param>
    /// <returns>The entities returned and the state the run left behind.</returns>
    private static async Task<(List<IEntity> Entities, byte[]? Metadata)> RetrieveAsync(
        Configuration configuration, byte[]? metadata, bool useOperatingSystemLocator, params string[] properties)
    {
        ProviderBuilder builder = new ProviderBuilder();
        builder.AddConfiguration([]);
        builder.AddMetadata(metadata);
        builder.AddDeserializer((bytes, type) => type == typeof(Configuration)
            ? configuration
            : JsonSerializer.Deserialize(bytes, type)!);

        IProvider provider = builder.Build();
        ((Provider)provider).UseOperatingSystemLocator = useOperatingSystemLocator;
        List<IEntity> entities = [];

        try
        {
            await foreach (IEntity entity in provider.RetrieveAsync(properties))
            {
                entities.Add(entity);
            }
        }
        finally
        {
            await ((IAsyncDisposable)provider).DisposeAsync();
        }

        return (entities, provider.Metadata);
    }

    /// <summary>
    /// Reads one property of the state a run left behind.
    /// </summary>
    /// <param name="metadata">The serialized state.</param>
    /// <param name="property">The property name.</param>
    /// <returns>The property value.</returns>
    private static JsonElement ReadState(byte[]? metadata, string property)
    {
        Assert.That(metadata, Is.Not.Null);

        using JsonDocument document = JsonDocument.Parse(metadata!);
        return document.RootElement.GetProperty(property).Clone();
    }

    [Test]
    public async Task RetrieveAsync_Users_CastsAttributesBySchemaAndRecordsState()
    {
        //Arrange
        Configuration configuration = CreateConfiguration(UserFilter);

        //Act
        (List<IEntity> entities, byte[]? metadata) = await RetrieveAsync(
            configuration, null, "sAMAccountName", "objectGUID", "whenCreated", "userAccountControl", "uSNChanged", "memberOf");

        //Assert
        Assert.That(entities, Is.Not.Empty);
        Assert.That(entities.Select(entity => entity.State), Is.All.EqualTo(EntityState.Created));
        Assert.That(entities.Select(entity => entity["sAMAccountName"]), Is.All.InstanceOf<string>());
        Assert.That(entities.Select(entity => Guid.TryParse(entity["objectGUID"] as string, out _)), Is.All.True);
        Assert.That(entities.Select(entity => entity["whenCreated"]), Is.All.InstanceOf<DateTime>());
        Assert.That(entities.Select(entity => entity["userAccountControl"]), Is.All.InstanceOf<int>());
        Assert.That(entities.Select(entity => entity["uSNChanged"]), Is.All.InstanceOf<long>());
        Assert.That(entities.Select(entity => entity["memberOf"]), Is.All.Null.Or.InstanceOf<object?[]>());
        Assert.That(ReadState(metadata, "HighestCommittedUSN").GetInt64(), Is.GreaterThan(0));
        Assert.That(Guid.TryParse(ReadState(metadata, "ServerObjectGuid").GetString(), out _), Is.True);
    }

    [Test]
    public async Task RetrieveAsync_DomainName_SelectsADomainControllerTheDomainRegisters()
    {
        //Arrange
        IReadOnlyList<string> registered = await new DomainNameResolver()
            .GetDomainControllersAsync(_server, null, CancellationToken.None);

        if (registered.Count == 0)
        {
            Assert.Ignore($"'{_server}' is not a domain name.");
        }

        Configuration configuration = CreateConfiguration(UserFilter);

        //Act
        (_, byte[]? located) = await RetrieveAsync(configuration, null, true, "sAMAccountName");
        (_, byte[]? selected) = await RetrieveAsync(configuration, null, false, "sAMAccountName");

        //Assert
        Assert.That(registered, Does.Contain(ReadState(located, "Server").GetString()).IgnoreCase);
        Assert.That(registered, Does.Contain(ReadState(selected, "Server").GetString()).IgnoreCase);
        Assert.That(ReadState(selected, "DateTime").GetDateTime(), Is.GreaterThan(DateTime.UtcNow.AddMinutes(-10)));
    }

    [Test]
    public async Task RetrieveAsync_AttributeOverride_SurfacesMultiValuedAttributeAsScalar()
    {
        //Arrange
        Configuration configuration = CreateConfiguration(UserFilter);
        configuration.Attributes = new Dictionary<string, PenguinConverters.Syntra.ActiveDirectory.AttributeOverride>
        {
            ["objectClass"] = new PenguinConverters.Syntra.ActiveDirectory.AttributeOverride { MultiValue = false }
        };

        //Act
        (List<IEntity> entities, _) = await RetrieveAsync(configuration, null, "objectClass");

        //Assert
        Assert.That(entities, Is.Not.Empty);
        Assert.That(entities.Select(entity => entity["objectClass"]), Is.All.EqualTo("top"));
    }

    [Test]
    public async Task RetrieveAsync_DeltaFromOwnWatermark_StaysOnTheSameDomainControllerAndReturnsNoMoreThanAFullPass()
    {
        //Arrange
        Configuration configuration = CreateConfiguration(UserFilter);
        (List<IEntity> full, byte[]? first) = await RetrieveAsync(configuration, null, "sAMAccountName");

        //Act
        (List<IEntity> delta, byte[]? second) = await RetrieveAsync(configuration, first, "sAMAccountName");

        //Assert
        Assert.That(delta, Has.Count.LessThanOrEqualTo(full.Count));
        Assert.That(
            ReadState(second, "ServerObjectGuid").GetString(),
            Is.EqualTo(ReadState(first, "ServerObjectGuid").GetString()));
        Assert.That(
            ReadState(second, "HighestCommittedUSN").GetInt64(),
            Is.GreaterThanOrEqualTo(ReadState(first, "HighestCommittedUSN").GetInt64()));
    }

    [Test]
    public async Task RetrieveAsync_GroupMembers_ReturnsOneLinkPerMember()
    {
        //Arrange
        Configuration configuration = CreateConfiguration(GroupFilter);
        configuration.Properties = new SortedList<string, object> { { "group", "<%distinguishedName%>" } };
        configuration.Children = [new Child { Property = "member" }];

        //Act
        (List<IEntity> links, _) = await RetrieveAsync(configuration, null, "group", "member");

        //Assert
        Assert.That(links, Is.Not.Empty);
        Assert.That(links.Select(link => link["group"] as string), Is.All.Not.Null.And.Not.Empty);
        Assert.That(links.Select(link => link["member"] as string), Is.All.Not.Null.And.Not.Empty);
        Assert.That(links.Select(link => link.Identifier), Is.Unique);
    }

    [Test]
    public async Task RetrieveAsync_GroupMembersDelta_ReadsReplicationMetadataWithoutError()
    {
        //Arrange
        Configuration configuration = CreateConfiguration(GroupFilter);
        configuration.Delta = true;
        configuration.Properties = new SortedList<string, object> { { "group", "<%distinguishedName%>" } };
        configuration.Children = [new Child { Property = "member" }];
        (_, byte[]? first) = await RetrieveAsync(CreateConfiguration(UserFilter), null, "sAMAccountName");

        //Act
        (List<IEntity> links, byte[]? second) = await RetrieveAsync(configuration, first, "group", "member");

        //Assert
        Assert.That(links.Select(link => link.State), Is.All.EqualTo(EntityState.Created).Or.EqualTo(EntityState.Deleted));
        Assert.That(second, Is.Not.Null);
    }

    [Test]
    public async Task RetrieveAsync_NovellClient_ReturnsTheSameUsersAsTheMicrosoftClient()
    {
        //Arrange
        if (_username is null || _password is null)
        {
            Assert.Ignore($"The Novell client needs {UsernameVariable} and {PasswordVariable}.");
        }

        Configuration novell = CreateConfiguration(UserFilter, LdapClientVendor.Novell);

        //Act
        (List<IEntity> novellUsers, byte[]? metadata) = await RetrieveAsync(
            novell, null, "sAMAccountName", "objectGUID", "whenCreated", "userAccountControl");

        //Assert
        Assert.That(novellUsers, Is.Not.Empty);
        Assert.That(novellUsers.Select(entity => Guid.TryParse(entity["objectGUID"] as string, out _)), Is.All.True);
        Assert.That(novellUsers.Select(entity => entity["whenCreated"]), Is.All.InstanceOf<DateTime>());
        Assert.That(novellUsers.Select(entity => entity["userAccountControl"]), Is.All.InstanceOf<int>());
        Assert.That(ReadState(metadata, "HighestCommittedUSN").GetInt64(), Is.GreaterThan(0));

        if (OperatingSystem.IsWindows())
        {
            (List<IEntity> microsoftUsers, _) = await RetrieveAsync(
                CreateConfiguration(UserFilter, LdapClientVendor.Microsoft), null, "sAMAccountName", "objectGUID");

            Assert.That(
                novellUsers.Select(entity => entity["objectGUID"]),
                Is.EquivalentTo(microsoftUsers.Select(entity => entity["objectGUID"])));
        }
    }

    #endregion
}
