using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Security;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Mapping;
using PenguinConverters.Syntra.Core.Types;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Settings;
using PenguinConverters.Syntra.Provider.ActiveDirectory.Source;

namespace PenguinConverters.Syntra.Provider.ActiveDirectory;

/// <summary>
/// Active Directory source provider that retrieves entities via LDAP.
/// Supports full synchronization with configurable search filters and
/// delta synchronization using USN change tracking: a stored watermark, and nothing else,
/// decides whether a run is a delta or a full pass.
/// When a level below the objects is configured, the provider streams the values of that
/// attribute instead of the objects, sourcing their changes from value-level replication metadata.
/// </summary>
/// <remarks>
/// Attribute values are cast to the type and shape the directory schema declares: an attribute
/// the schema declares single-valued is surfaced as a scalar, one it declares multi-valued as an
/// array. <see cref="Source.Configuration.Attributes"/> and <see cref="AddAttributeDecoder"/>
/// override the schema per attribute.
/// A retrieval that cannot be completed throws. It never ends as though the result were complete,
/// because a consumer reconciling deletions would take every object it was not shown for deleted.
/// </remarks>
public class Provider : Core.Source.Provider, IAsyncDisposable
{
    #region Constants

    /// <summary>
    /// LDAP filter pattern for delta sync using uSNChanged attribute.
    /// </summary>
    public const string LdapFilterPatternChanged = "(&({0})(uSNChanged>={1}))";

    /// <summary>
    /// LDAP filter pattern restricting a filter to deleted objects.
    /// </summary>
    public const string LdapFilterPatternDeleted = "(&({0})(isDeleted=*))";

    /// <summary>
    /// The distinguishedName attribute used as the bind attribute.
    /// </summary>
    public const string LdapBindAttribute = "distinguishedName";

    /// <summary>
    /// The uSNChanged attribute name.
    /// </summary>
    public const string LdapUsnChangedAttribute = "uSNChanged";

    /// <summary>
    /// The uSNCreated attribute name.
    /// </summary>
    public const string LdapUsnCreatedAttribute = "uSNCreated";

    /// <summary>
    /// LDAP filter used for base-scoped lookups of a single object.
    /// </summary>
    public const string LdapFilterPatternObject = "(objectClass=*)";

    /// <summary>
    /// The RootDSE attribute holding the distinguished name of the server object
    /// of the domain controller answering the query.
    /// </summary>
    public const string LdapServerNameAttribute = "serverName";

    /// <summary>
    /// The RootDSE attribute holding the highest USN committed on the domain controller.
    /// </summary>
    public const string LdapHighestCommittedUsnAttribute = "highestCommittedUSN";

    /// <summary>
    /// The dNSHostName attribute of a domain controller.
    /// </summary>
    public const string LdapDnsHostNameAttribute = "dNSHostName";

    /// <summary>
    /// The objectGUID attribute used to identify a domain controller across sync runs.
    /// </summary>
    public const string LdapObjectGuidAttribute = "objectGUID";

    /// <summary>
    /// The attribute a tombstone keeps to name the container the object was deleted from.
    /// </summary>
    public const string LdapLastKnownParentAttribute = "lastKnownParent";

    /// <summary>
    /// The attribute marking an object as deleted.
    /// </summary>
    public const string LdapIsDeletedAttribute = "isDeleted";

    /// <summary>
    /// The pattern addressing the deleted objects container of a naming context by its
    /// well-known GUID.
    /// </summary>
    public const string LdapDeletedObjectsContainerPattern = "<WKGUID=18E2EA80684F11D2B9AA00C04F79F805,{0}>";

    /// <summary>
    /// The longest a request may take while domain controllers are probed, in seconds.
    /// </summary>
    public const int ProbeTimeoutSeconds = 30;

    /// <summary>
    /// The name, within the source scope, of the domain controller the run selected.
    /// </summary>
    public const string SourceFactDomainController = "DomainController";

    /// <summary>
    /// The property naming the attribute of security descriptor syntax a right was read from.
    /// </summary>
    public const string PermissionSecurityAttribute = "securityAttribute";

    /// <summary>
    /// The property holding the security identifier a right is given to.
    /// </summary>
    public const string PermissionTrusteeSid = "trusteeSid";

    /// <summary>
    /// The property stating whether a right is granted or denied: <c>Allow</c> or <c>Deny</c>.
    /// </summary>
    public const string PermissionAccessControlType = "accessControlType";

    /// <summary>
    /// The property holding the name of a right: one access right, <c>GenericAll</c> or <c>Owner</c>.
    /// </summary>
    public const string PermissionAccessRight = "accessRight";

    /// <summary>
    /// The property holding the GUID a right is limited to, all zeros when it is not limited.
    /// </summary>
    public const string PermissionObjectType = "objectType";

    /// <summary>
    /// The property holding the name of the GUID a right is limited to, <c>null</c> when it is not limited or unknown.
    /// </summary>
    public const string PermissionObjectTypeName = "objectTypeName";

    /// <summary>
    /// The property holding the GUID of the class of the objects below a right applies to, all zeros for every class.
    /// </summary>
    public const string PermissionInheritedObjectType = "inheritedObjectType";

    /// <summary>
    /// The property holding the name of the class of the objects below a right applies to, <c>null</c> for every class or unknown.
    /// </summary>
    public const string PermissionInheritedObjectTypeName = "inheritedObjectTypeName";

    /// <summary>
    /// The property naming the objects a right applies to: <c>None</c>, <c>All</c>, <c>Descendents</c>, <c>SelfAndChildren</c> or <c>Children</c>.
    /// </summary>
    public const string PermissionInheritanceType = "inheritanceType";

    /// <summary>
    /// The property stating whether a right was inherited from an object above.
    /// </summary>
    public const string PermissionIsInherited = "isInherited";

    #endregion

    #region Fields

    private readonly Dictionary<string, Func<byte[][], object?>> _attributeDecoders = new(StringComparer.OrdinalIgnoreCase);
    private Configuration? _configuration;
    private State _state = new();
    private Connection? _connection;
    private ServerInfo? _server;
    private long _highestObservedUsn;
    private bool _initialized;
    private Dictionary<string, object?> _requestedSettings = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, AttributeSchema> _schema = new Dictionary<string, AttributeSchema>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<Guid, string> _objectTypeNames = [];

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the provider configuration.
    /// </summary>
    internal Configuration? Configuration
    {
        get => _configuration;
        set => _configuration = value;
    }

    /// <summary>
    /// Gets or sets the LDAP connection used for directory searches.
    /// Assigned by <see cref="ProviderBuilder"/> during construction.
    /// </summary>
    internal Connection? Connection
    {
        get => _connection;
        set => _connection = value;
    }

    /// <summary>
    /// Gets or sets the synchronization state.
    /// </summary>
    /// <inheritdoc />
    protected override object? SourceSettings => _configuration;

    internal State State
    {
        get => _state;
        set => _state = value;
    }

    /// <summary>
    /// Gets or sets the resolver asked what the configured server name is and which domain
    /// controllers stand behind it. <c>null</c> takes every configured name for a host.
    /// </summary>
    internal IDomainNameResolver? DomainNameResolver { get; set; } = new DomainNameResolver();

    /// <summary>
    /// Gets or sets a value indicating whether the domain controller locator of the operating
    /// system selects the domain controller of a domain where it is available.
    /// </summary>
    internal bool UseOperatingSystemLocator { get; set; } = true;

    #endregion

    #region Methods

    /// <summary>
    /// Registers the decoder of one attribute. It takes precedence over the directory schema and
    /// over <see cref="Source.Configuration.Attributes"/>.
    /// </summary>
    /// <param name="attributeName">The attribute name.</param>
    /// <param name="decoder">
    /// The decoder. It receives every value of the attribute as the bytes the server sent and
    /// returns what is surfaced for it.
    /// </param>
    /// <returns>This provider for chaining.</returns>
    public Provider AddAttributeDecoder(string attributeName, Func<byte[][], object?> decoder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        ArgumentNullException.ThrowIfNull(decoder);

        _attributeDecoders[attributeName] = decoder;

        if (_initialized && _connection is not null)
        {
            _connection.DecodersByName[attributeName] = decoder;
        }

        return this;
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">
    /// Thrown when the provider has no configuration or connection, when no domain controller
    /// answers, or when an attribute override is invalid.
    /// </exception>
    /// <exception cref="DirectoryRequestException">Thrown when the directory fails a request.</exception>
    public override async IAsyncEnumerable<IEntity> RetrieveAsync(
        IEnumerable<string> properties,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken).ConfigureAwait(false);

        string[] requested = properties as string[] ?? properties?.ToArray() ?? [];
        List<Child> children = GetChildren();
        bool links = children.Count > 0;

        _requestedSettings = ResolveSourceProperties(requested);

        HashSet<string> requestedProperties = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            LdapBindAttribute,
            LdapUsnChangedAttribute,
            LdapUsnCreatedAttribute
        };

        if (_configuration!.PropertiesToLoad is not null)
        {
            requestedProperties.UnionWith(_configuration.PropertiesToLoad);
        }
        else
        {
            HashSet<string> declaredNames = new HashSet<string>(
                (_configuration.Properties?.Keys ?? Enumerable.Empty<string>())
                    .Concat(children.SelectMany(child => child.Properties?.Keys ?? Enumerable.Empty<string>())),
                StringComparer.OrdinalIgnoreCase);

            if (!links)
            {
                requestedProperties.UnionWith(requested.Where(name => !Template.IsScoped(name) && !declaredNames.Contains(name)));
            }

            requestedProperties.UnionWith(Template.GetReferencedProperties(_configuration.Properties));
        }

        List<Child> securityDescriptors = children.Where(IsSecurityDescriptor).ToList();

        requestedProperties.UnionWith(securityDescriptors.Select(child => child.Property!));

        string[] propertyList = requestedProperties.ToArray();
        string configuredFilter = _configuration.LdapFilter!;

        long watermark = _state.HighestCommittedUSN;
        _highestObservedUsn = watermark;

        Logger.LogInformation(
            "Starting {SyncType} retrieval of {Shape} from {BaseDN} with filter '{Filter}'.",
            watermark > 0 ? "delta" : "full",
            links ? "attribute values" : "objects",
            _configuration.BaseDN,
            configuredFilter);

        string ldapFilter = watermark > 0
            ? string.Format(
                CultureInfo.InvariantCulture,
                LdapFilterPatternChanged,
                TrimFilterParentheses(configuredFilter),
                watermark)
            : configuredFilter;

        if (watermark > 0 && securityDescriptors.Count > 0)
        {
            Logger.LogWarning(
                "A delta pass returns the current rights of the objects changed since USN {Watermark} from {Attributes}. " +
                "A right removed since then is reconciled by a full pass only.",
                watermark,
                string.Join(", ", securityDescriptors.Select(child => child.Property)));
        }

        Logger.LogTrace(
            "Executing LDAP search with filter: {Filter} requesting {AttributeCount} attributes: {Attributes}",
            ldapFilter, propertyList.Length, string.Join(", ", propertyList));

        await foreach (IEntity entity in GuardAsync(
            SearchAsync(ldapFilter, propertyList, watermark, cancellationToken), ldapFilter, cancellationToken)
            .ConfigureAwait(false))
        {
            yield return entity;
        }

        if (_configuration.DeltaDeletions && watermark > 0 && !links)
        {
            await foreach (IEntity entity in GuardAsync(
                SearchDeletedAsync(propertyList, watermark, cancellationToken), _configuration.LdapFilterDeleted, cancellationToken)
                .ConfigureAwait(false))
            {
                yield return entity;
            }
        }

        _state.HighestCommittedUSN = _server!.HighestCommittedUsn > 0
            ? _server.HighestCommittedUsn
            : _highestObservedUsn;
        _state.Server = _server.DnsHostName;
        _state.ServerObjectGuid = _server.ObjectGuid;
        _state.DateTime = DateTime.UtcNow;

        RawMetadata = SerializeState();

        Logger.LogInformation(
            "Synchronization state updated successfully. USN watermark {Previous} -> {Current}.",
            watermark, _state.HighestCommittedUSN);
    }

    /// <summary>
    /// Asynchronously closes the LDAP connection.
    /// </summary>
    /// <returns>A task that completes when the connection is closed.</returns>
    public async ValueTask DisposeAsync()
    {
        Connection? connection = _connection;
        _connection = null;

        if (connection is not null)
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Prepares the provider for retrieval once: selects the domain controller the watermark
    /// belongs to, and installs the attribute decoders.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the provider is ready to search.</returns>
    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (_initialized)
        {
            return;
        }

        try
        {
            if (_configuration is null)
            {
                throw new InvalidOperationException("Active Directory provider configuration is not set.");
            }

            if (_connection is null)
            {
                throw new InvalidOperationException(
                    "Active Directory provider LDAP connection is not established. " +
                    "Both ServerName and BaseDN must be configured.");
            }

            ValidateConfiguration();

            await SelectServerAsync(cancellationToken).ConfigureAwait(false);
            await InstallDecodersAsync(cancellationToken).ConfigureAwait(false);

            _initialized = true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            RecordFailure(ex, "Active Directory provider could not be initialized.");
            throw;
        }
    }

    /// <summary>
    /// Passes a stream of entities through, recording the failure of the stream before it propagates.
    /// </summary>
    /// <param name="source">The stream to pass through.</param>
    /// <param name="ldapFilter">The filter of the search producing the stream, named in the log.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The entities of <paramref name="source"/>.</returns>
    private async IAsyncEnumerable<IEntity> GuardAsync(
        IAsyncEnumerable<IEntity> source,
        string ldapFilter,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using IAsyncEnumerator<IEntity> entities = source.GetAsyncEnumerator(cancellationToken);

        while (true)
        {
            try
            {
                if (!await entities.MoveNextAsync().ConfigureAwait(false))
                {
                    break;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                RecordFailure(ex, $"LDAP search failed for filter '{ldapFilter}'.");
                throw;
            }

            yield return entities.Current;
        }
    }

    /// <summary>
    /// Records that the retrieval failed. The synchronization state stays the one the run was
    /// handed: it is written by a run that completes and by no other, so its time is that of the
    /// last successful synchronization.
    /// </summary>
    /// <param name="exception">The failure.</param>
    /// <param name="message">The description logged with it.</param>
    private void RecordFailure(Exception exception, string message)
    {
        HadErrors = true;

        Logger.LogError(exception, "{Message} The synchronization state is not updated.", message);
    }

    /// <summary>
    /// Streams the results of a single paged LDAP search as entities, or as the link entities of
    /// each object when a level below the objects is configured.
    /// </summary>
    /// <param name="ldapFilter">The LDAP search filter to execute.</param>
    /// <param name="propertyList">The attributes to request for each entry.</param>
    /// <param name="watermark">The USN watermark of the previous run.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the search.</param>
    /// <returns>An asynchronous stream of entities.</returns>
    private async IAsyncEnumerable<IEntity> SearchAsync(
        string ldapFilter,
        string[] propertyList,
        long watermark,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        List<Child> children = GetChildren();

        await foreach (IDictionary<string, object?> attributes in _connection!
            .RetrieveAsync(ldapFilter, propertyList, _configuration!.BaseDN, false, cancellationToken)
            .ConfigureAwait(false))
        {
            Entity entity = CreateEntity(attributes);
            Dictionary<string, object?> declared = Declare(_configuration.Properties, attributes, null);

            if (children.Count == 0)
            {
                yield return Compose(entity, declared);
                continue;
            }

            if (entity.Identifier is null)
            {
                continue;
            }

            foreach (Child child in children)
            {
                List<IEntity> values = IsSecurityDescriptor(child)
                    ? CreatePermissionEntities(entity, attributes, child, declared)
                    : await RetrieveValuesAsync(entity.Identifier, child, declared, watermark, cancellationToken)
                        .ConfigureAwait(false);

                foreach (IEntity value in values)
                {
                    yield return value;
                }
            }
        }
    }
    /// <summary>
    /// Streams the objects deleted since the previous run, read from the deleted objects
    /// container of the domain the base DN lies in.
    /// </summary>
    /// <remarks>
    /// A tombstone no longer sits below the container it was deleted from, so the configured base
    /// DN cannot scope the search. Its <c>lastKnownParent</c> does that instead: a tombstone whose
    /// last known parent lies outside the base DN is passed over.
    /// </remarks>
    /// <param name="propertyList">The attributes to request for each entry.</param>
    /// <param name="watermark">The USN watermark of the previous run.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the search.</param>
    /// <returns>An asynchronous stream of entities in the <see cref="EntityState.Deleted"/> state.</returns>
    private async IAsyncEnumerable<IEntity> SearchDeletedAsync(
        string[] propertyList,
        long watermark,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string baseDn = _configuration!.BaseDN!;
        string? domainDn = GetDomainDistinguishedName(baseDn);

        if (domainDn is null)
        {
            throw new InvalidOperationException(
                $"The base DN '{baseDn}' names no domain, so its deleted objects container cannot be addressed.");
        }

        string deletedFilter = _configuration.LdapFilterDeleted.Contains(LdapIsDeletedAttribute, StringComparison.OrdinalIgnoreCase)
            ? _configuration.LdapFilterDeleted
            : string.Format(
                CultureInfo.InvariantCulture,
                LdapFilterPatternDeleted,
                TrimFilterParentheses(_configuration.LdapFilterDeleted));

        string ldapFilter = string.Format(
            CultureInfo.InvariantCulture, LdapFilterPatternChanged, TrimFilterParentheses(deletedFilter), watermark);

        HashSet<string> requested = new HashSet<string>(propertyList, StringComparer.OrdinalIgnoreCase)
        {
            LdapIsDeletedAttribute,
            LdapLastKnownParentAttribute,
            LdapObjectGuidAttribute
        };

        string container = string.Format(CultureInfo.InvariantCulture, LdapDeletedObjectsContainerPattern, domainDn);

        Logger.LogTrace("Searching deleted objects in {Container} with filter: {Filter}", container, ldapFilter);

        int deleted = 0;

        await foreach (IDictionary<string, object?> attributes in _connection!
            .RetrieveAsync(ldapFilter, requested.ToArray(), container, SearchScope.OneLevel, true, cancellationToken)
            .ConfigureAwait(false))
        {
            if (attributes.TryGetValue(LdapLastKnownParentAttribute, out object? lastKnownParent)
                && lastKnownParent is string parent
                && !IsWithin(parent, baseDn))
            {
                continue;
            }

            Entity entity = CreateEntity(attributes);
            entity.State = EntityState.Deleted;
            deleted++;

            yield return Compose(entity, Declare(_configuration.Properties, attributes, null));
        }

        Logger.LogInformation("Reported {Count} object(s) deleted since USN {Watermark}.", deleted, watermark);
    }

    /// <summary>
    /// Projects a raw LDAP entry onto an <see cref="Entity"/>, classifies it against the
    /// watermark of the previous run, and advances the watermark of the current one.
    /// </summary>
    /// <remarks>
    /// An object created at or after the previous watermark is new to the consumer; anything
    /// older it has seen before. On a full pass the watermark is zero, which classifies the whole
    /// result set as created.
    /// </remarks>
    /// <param name="attributes">The decoded attributes of a single directory entry.</param>
    /// <returns>The entity representing the directory entry.</returns>
    private Entity CreateEntity(IDictionary<string, object?> attributes)
    {
        attributes.TryGetValue(LdapBindAttribute, out object? distinguishedName);

        Entity entity = new Entity(distinguishedName?.ToString(), attributes);

        long usnChanged = ReadUsn(attributes, LdapUsnChangedAttribute);
        long usnCreated = ReadUsn(attributes, LdapUsnCreatedAttribute);

        if (usnChanged > _highestObservedUsn)
        {
            _highestObservedUsn = usnChanged;
        }

        entity.State = usnCreated >= _state.HighestCommittedUSN
            ? EntityState.Created
            : EntityState.Updated;

        return entity;
    }

    /// <summary>
    /// Reads the values one attribute of an object holds as the entities of a level below it.
    /// </summary>
    /// <remarks>
    /// A delta pass reads <c>msDS-ReplValueMetaData</c> rather than the attribute itself. The
    /// attribute only lists the values that are currently present, so a value removed since the
    /// last run leaves no trace in it; the value metadata keeps one entry per value ever written,
    /// each carrying the local USN of its last change and a version that is odd while the value
    /// is present and even once it has been removed. That is what makes a removed membership
    /// observable without diffing against previously stored state.
    /// Both reads go through range retrieval, because a group can hold far more members than a
    /// single LDAP response returns.
    /// </remarks>
    /// <param name="distinguishedName">The distinguished name of the object holding the attribute.</param>
    /// <param name="child">The level naming the attribute.</param>
    /// <param name="declared">What the object declared.</param>
    /// <param name="watermark">The USN watermark of the previous run.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>One entity per value.</returns>
    private async Task<List<IEntity>> RetrieveValuesAsync(
        string distinguishedName,
        Child child,
        Dictionary<string, object?> declared,
        long watermark,
        CancellationToken cancellationToken)
    {
        List<IEntity> entities = [];
        string attribute = child.Property!;

        if (_configuration!.Delta)
        {
            List<byte[]> values = await _connection!
                .RetrieveCollectionBytesAsync(distinguishedName, ReplValueMetaData.Attribute, cancellationToken)
                .ConfigureAwait(false);

            foreach (byte[] value in values)
            {
                if (!ReplValueMetaData.TryParse(Encoding.UTF8.GetString(value), out ReplValueMetaData? metaData))
                {
                    continue;
                }

                if (!string.Equals(metaData!.AttributeName, attribute, StringComparison.OrdinalIgnoreCase)
                    || metaData.LocalChangeUsn <= watermark)
                {
                    continue;
                }

                entities.Add(CreateValueEntity(
                    distinguishedName,
                    child,
                    metaData.ObjectDn,
                    declared,
                    metaData.Version % 2 != 0 ? EntityState.Created : EntityState.Deleted));
            }
        }
        else
        {
            List<byte[]> values = await _connection!
                .RetrieveCollectionBytesAsync(distinguishedName, attribute, cancellationToken)
                .ConfigureAwait(false);

            foreach (byte[] value in values)
            {
                entities.Add(CreateValueEntity(
                    distinguishedName, child, Encoding.UTF8.GetString(value), declared, EntityState.Created));
            }
        }

        Logger.LogTrace(
            "Read {Count} '{Attribute}' value(s) of '{Identifier}'.", entities.Count, attribute, distinguishedName);

        return entities;
    }

    /// <summary>
    /// Creates the entity representing one value of an attribute of an object: the value under
    /// the name of the attribute, with what the object and the level itself declare. The
    /// identifier joins the distinguished name of the object and the value with a slash, which
    /// cannot appear unescaped in a distinguished name.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the object holding the attribute.</param>
    /// <param name="child">The level naming the attribute.</param>
    /// <param name="value">The value.</param>
    /// <param name="inherited">What the object declared.</param>
    /// <param name="state">The synchronization state of the value.</param>
    /// <returns>The entity.</returns>
    private Entity CreateValueEntity(
        string distinguishedName,
        Child child,
        string? value,
        Dictionary<string, object?> inherited,
        EntityState state)
    {
        QuickDictionary properties = new QuickDictionary(StringComparer.OrdinalIgnoreCase)
        {
            { child.Property!, value }
        };

        Entity entity = new Entity(string.Concat(distinguishedName, "/", value), properties)
        {
            State = state
        };

        return Compose(entity, Declare(child.Properties, properties, inherited));
    }

    /// <summary>
    /// Determines whether a level names an attribute of security descriptor syntax, whose rights
    /// are the objects of the level rather than its values.
    /// </summary>
    /// <param name="child">The level.</param>
    /// <returns>
    /// <c>true</c> when the directory schema declares the attribute of security descriptor syntax,
    /// or when it is <c>nTSecurityDescriptor</c>.
    /// </returns>
    private bool IsSecurityDescriptor(Child child)
    {
        string? attribute = child.Property;

        if (string.IsNullOrEmpty(attribute))
        {
            return false;
        }

        return _schema.TryGetValue(attribute, out AttributeSchema? declared)
            ? string.Equals(declared.AttributeSyntax, SecurityDescriptor.AttributeSyntax, StringComparison.Ordinal)
            : string.Equals(attribute, SecurityDescriptor.AttributeName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Creates one entity per right the security descriptor of an attribute of an object gives:
    /// the owner, then every right of the discretionary access control list, set on the object
    /// itself or, when the level asks for them, inherited.
    /// </summary>
    /// <remarks>
    /// The descriptor is the one the search returned with the object. An object returned without
    /// it, because the account may not read it or the attribute is empty, has no rights to report.
    /// The identifier joins the distinguished name of the object, the attribute and the right with
    /// slashes.
    /// </remarks>
    /// <param name="entity">The object.</param>
    /// <param name="attributes">The attributes the search returned for the object.</param>
    /// <param name="child">The level naming the attribute.</param>
    /// <param name="declared">What the object declared.</param>
    /// <returns>One entity per right.</returns>
    private List<IEntity> CreatePermissionEntities(
        Entity entity,
        IDictionary<string, object?> attributes,
        Child child,
        Dictionary<string, object?> declared)
    {
        List<IEntity> entities = [];
        string attribute = child.Property!;

        attributes.TryGetValue(attribute, out object? value);

        List<SecurityDescriptor> descriptors = [];

        try
        {
            foreach (byte[] bytes in ReadBinaryValues(value))
            {
                descriptors.Add(SecurityDescriptor.Parse(bytes));
            }
        }
        catch (FormatException ex)
        {
            Logger.LogWarning(
                "The '{Attribute}' value of '{Identifier}' is not a well-formed security descriptor and is skipped: {Reason}",
                attribute, entity.Identifier, ex.Message);
        }

        foreach (SecurityDescriptor descriptor in descriptors)
        {
            foreach (Permission permission in descriptor.GetPermissions(child.Inherited))
            {
                entities.Add(CreatePermissionEntity(entity, attribute, permission, child, declared));
            }
        }

        Logger.LogTrace(
            "Read {Count} right(s) from '{Attribute}' of '{Identifier}'.", entities.Count, attribute, entity.Identifier);

        return entities;
    }

    /// <summary>
    /// Creates the entity representing one right of a security descriptor.
    /// </summary>
    /// <param name="entity">The object holding the security descriptor.</param>
    /// <param name="attribute">The attribute holding the security descriptor.</param>
    /// <param name="permission">The right.</param>
    /// <param name="child">The level naming the attribute.</param>
    /// <param name="declared">What the object declared.</param>
    /// <returns>The entity, in the synchronization state of the object.</returns>
    private Entity CreatePermissionEntity(
        Entity entity,
        string attribute,
        Permission permission,
        Child child,
        Dictionary<string, object?> declared)
    {
        string objectType = permission.ObjectType.ToString();
        string inheritedObjectType = permission.InheritedObjectType.ToString();
        string accessControlType = permission.Type.ToString();
        string inheritanceType = permission.Inheritance.ToString();

        QuickDictionary properties = new QuickDictionary(StringComparer.OrdinalIgnoreCase)
        {
            { PermissionSecurityAttribute, attribute },
            { PermissionTrusteeSid, permission.TrusteeSid },
            { PermissionAccessControlType, accessControlType },
            { PermissionAccessRight, permission.Right },
            { PermissionObjectType, objectType },
            { PermissionObjectTypeName, GetObjectTypeName(permission.ObjectType) },
            { PermissionInheritedObjectType, inheritedObjectType },
            { PermissionInheritedObjectTypeName, GetObjectTypeName(permission.InheritedObjectType) },
            { PermissionInheritanceType, inheritanceType },
            { PermissionIsInherited, permission.IsInherited }
        };

        string identifier = string.Join(
            "/",
            entity.Identifier,
            attribute,
            permission.TrusteeSid,
            accessControlType,
            permission.Right,
            objectType,
            inheritedObjectType,
            inheritanceType);

        Entity right = new Entity(identifier, properties)
        {
            State = entity.State
        };

        return Compose(right, Declare(child.Properties, properties, declared));
    }

    /// <summary>
    /// Returns the name of a GUID an access control entry limits its rights by: the name the
    /// directory gives it, else the one <see cref="WellKnownObjectTypes"/> holds for it.
    /// </summary>
    /// <param name="objectType">The GUID.</param>
    /// <returns>The name, or <c>null</c> for <see cref="Guid.Empty"/> and for a GUID neither names.</returns>
    private string? GetObjectTypeName(Guid objectType)
    {
        if (objectType == Guid.Empty)
        {
            return null;
        }

        if (_objectTypeNames.TryGetValue(objectType, out string? name) || WellKnownObjectTypes.TryGetName(objectType, out name))
        {
            return name;
        }

        return null;
    }

    /// <summary>
    /// Returns the bytes of the values of an attribute as its decoder surfaced them: Base64 text,
    /// bytes, or an array of either.
    /// </summary>
    /// <param name="value">The decoded attribute.</param>
    /// <returns>The bytes of each value.</returns>
    private static IEnumerable<byte[]> ReadBinaryValues(object? value)
    {
        switch (value)
        {
            case null:
                yield break;

            case byte[] bytes:
                yield return bytes;
                yield break;

            case string text:
                yield return Convert.FromBase64String(text);
                yield break;

            case object?[] values:
                foreach (object? element in values)
                {
                    foreach (byte[] bytes in ReadBinaryValues(element))
                    {
                        yield return bytes;
                    }
                }

                yield break;
        }
    }

    /// <summary>
    /// Evaluates what a level declares for one of its objects, on top of what the level above
    /// declared. A placeholder is resolved against the object itself first, then against what was
    /// declared above, then against the settings of the connector.
    /// </summary>
    /// <param name="declarations">The declarations of the level, or <c>null</c>.</param>
    /// <param name="attributes">The object.</param>
    /// <param name="inherited">What the level above declared, or <c>null</c>.</param>
    /// <returns>Everything declared down to and including this level.</returns>
    private Dictionary<string, object?> Declare(
        SortedList<string, object>? declarations,
        IDictionary<string, object?> attributes,
        Dictionary<string, object?>? inherited)
    {
        Dictionary<string, object?> declared = inherited is null
            ? new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, object?>(inherited, StringComparer.OrdinalIgnoreCase);

        Template.Declare(
            declarations,
            (string name, out object? value) =>
                Template.TryResolve(attributes, name, out value)
                || declared.TryGetValue(name, out value)
                || (Template.TryReadScope(name, Template.SourceScope, out string scoped) && TryResolveSource(scoped, out value)),
            declared);

        return declared;
    }

    /// <summary>
    /// Completes an entity that is about to be streamed with what was declared for it and above
    /// it, and with the settings of the connector the consumer asked for. A property the entity
    /// carries itself is left as it is.
    /// </summary>
    /// <param name="entity">The entity.</param>
    /// <param name="declared">Everything declared down to and including its level.</param>
    /// <returns>The entity.</returns>
    private Entity Compose(Entity entity, Dictionary<string, object?> declared)
    {
        foreach (KeyValuePair<string, object?> property in declared)
        {
            if (!entity.Properties.ContainsKey(property.Key))
            {
                entity[property.Key] = property.Value;
            }
        }

        foreach (KeyValuePair<string, object?> setting in _requestedSettings)
        {
            entity[setting.Key] = setting.Value;
        }

        return entity;
    }

    /// <summary>
    /// Returns the configured levels below the objects of the search.
    /// </summary>
    /// <returns>The levels; empty when the objects themselves are streamed.</returns>
    private List<Child> GetChildren()
    {
        return _configuration?.Children ?? [];
    }

    /// <summary>
    /// Checks what cannot be defaulted: the search filter, the attribute each level below the
    /// objects reads, and every setting of the connector a placeholder names.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when the configuration is incomplete.</exception>
    private void ValidateConfiguration()
    {
        if (string.IsNullOrWhiteSpace(_configuration!.LdapFilter))
        {
            throw new InvalidOperationException(
                "The Active Directory provider needs an LdapFilter. Without one a search would read every object below the base DN.");
        }

        foreach (Child child in GetChildren())
        {
            if (string.IsNullOrWhiteSpace(child.Property))
            {
                throw new InvalidOperationException(
                    "A child level of the Active Directory provider names the attribute to read under Property.");
            }
        }

        IEnumerable<KeyValuePair<string, object>> declarations = (_configuration.Properties ?? [])
            .Concat(GetChildren().SelectMany(child => child.Properties ?? []));

        ResolveSourceProperties(declarations.SelectMany(declaration => Template.GetPlaceholders(declaration.Value as string)));
    }

    /// <inheritdoc />
    protected override bool TryGetSourceFact(string name, out object? value)
    {
        if (_server is not null && string.Equals(name, SourceFactDomainController, StringComparison.OrdinalIgnoreCase))
        {
            value = _server.DnsHostName;
            return true;
        }

        value = null;

        return false;
    }

    /// <summary>
    /// Installs the attribute decoders on the connection: those derived from the directory
    /// schema, then the configured overrides, then the decoders registered in code.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the schema query.</param>
    /// <returns>A task that completes when the decoders have been installed.</returns>
    private async Task InstallDecodersAsync(CancellationToken cancellationToken)
    {
        SchemaProvider schemaProvider = new SchemaProvider(_connection!, Logger);

        Dictionary<string, AttributeSchema> schema =
            await schemaProvider.GetAttributesAsync(cancellationToken).ConfigureAwait(false);

        _schema = schema;

        if (GetChildren().Any(IsSecurityDescriptor))
        {
            _objectTypeNames = await schemaProvider.GetObjectTypeNamesAsync(cancellationToken).ConfigureAwait(false);
        }

        foreach (KeyValuePair<string, Func<byte[][], object?>> decoder in SchemaProvider.CreateDecoders(schema.Values))
        {
            _connection!.DecodersByName[decoder.Key] = decoder.Value;
        }

        _connection!.DecodersByName[LdapObjectGuidAttribute] = SchemaProvider.Scalar(SchemaProvider.DecoderObjectGUID);

        if (_configuration!.Attributes is not null)
        {
            foreach (KeyValuePair<string, AttributeOverride> attribute in _configuration.Attributes)
            {
                if (attribute.Value is null)
                {
                    continue;
                }

                schema.TryGetValue(attribute.Key, out AttributeSchema? declared);

                try
                {
                    _connection.DecodersByName[attribute.Key] = SchemaProvider.CreateDecoder(declared, attribute.Value);
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidOperationException(
                        $"The override of attribute '{attribute.Key}' is invalid: {ex.Message}", ex);
                }
            }
        }

        foreach (KeyValuePair<string, Func<byte[][], object?>> decoder in _attributeDecoders)
        {
            _connection.DecodersByName[decoder.Key] = decoder.Value;
        }

        Logger.LogTrace(
            "Installed {Count} attribute decoder(s): {Schema} from the directory schema, {Configured} configured override(s), {Registered} registered in code.",
            _connection.DecodersByName.Count,
            schema.Count,
            _configuration.Attributes?.Count ?? 0,
            _attributeDecoders.Count);
    }

    /// <summary>
    /// Selects the domain controller to search and pins the connection to it.
    /// </summary>
    /// <remarks>
    /// A run that continues a previous one searches only the domain controller that issued its
    /// watermark, recognised by the objectGUID of its server object and not by its name: a USN is
    /// meaningful on that domain controller alone. While it cannot be found among the domain
    /// controllers behind the configured name, the run fails and the state is kept, until the last
    /// successful synchronization is older than
    /// <see cref="Source.Configuration.DomainControllerFailoverHours"/>. The state is then
    /// discarded and a domain controller is selected as for a first run, which makes the
    /// retrieval a full pass.
    /// A first run selects by what the configured name is. For a domain it takes the domain
    /// controller the directory recommends for the site of this host. For a name of several hosts
    /// it takes the first that answers. A name of one host is that domain controller; when it is
    /// not the one of the previous run, it is adopted at once and the retrieval is a full pass.
    /// </remarks>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the connection addresses the selected domain controller.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no domain controller answers, or when the domain controller of the previous run
    /// cannot be found and is still waited for.
    /// </exception>
    private async Task SelectServerAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, ServerInfo?> probed = new Dictionary<string, ServerInfo?>(StringComparer.OrdinalIgnoreCase);
        ServerTopology topology = await ResolveTopologyAsync(cancellationToken).ConfigureAwait(false);
        string? previousObjectGuid = _state.ServerObjectGuid;
        ServerInfo? selected;

        if (previousObjectGuid is not null)
        {
            selected = await FindPreviousServerAsync(topology, previousObjectGuid, probed, cancellationToken).ConfigureAwait(false);

            if (selected is not null)
            {
                Pin(selected);

                Logger.LogInformation(
                    "Domain controller '{Server}' is the one of the previous run (objectGUID '{Guid}'); DC affinity preserved.",
                    selected.DnsHostName, selected.ObjectGuid);

                return;
            }

            if (topology.Kind == ServerNameKind.Host)
            {
                Logger.LogWarning(
                    "The configured domain controller '{Server}' is not the one of the previous run ('{Previous}', objectGUID '{Guid}').",
                    topology.Candidates.FirstOrDefault(), _state.Server, previousObjectGuid);
            }
            else
            {
                EnsureFailoverIsDue(previousObjectGuid);
            }
        }

        selected = topology.Kind == ServerNameKind.Domain
            ? await LocateAsync(topology, probed, cancellationToken).ConfigureAwait(false)
            : await FirstRespondingAsync(topology.Candidates, null, probed, cancellationToken).ConfigureAwait(false);

        if (selected is null && CanUseOperatingSystemLocator())
        {
            foreach (string configured in _connection!.DomainControllers.ToList())
            {
                Logger.LogInformation(
                    "No address of '{Server}' answered as a domain controller. Locating a domain controller of that domain.",
                    configured);

                selected = await ReadServerInfoAsync(configured, null, cancellationToken, false).ConfigureAwait(false);

                if (selected is not null)
                {
                    break;
                }
            }
        }

        if (selected is null)
        {
            throw new InvalidOperationException(
                $"None of the domain controllers ({string.Join(", ", topology.Candidates)}) answered the RootDSE query.");
        }

        if (previousObjectGuid is not null
            && string.Equals(selected.ObjectGuid, previousObjectGuid, StringComparison.OrdinalIgnoreCase))
        {
            Pin(selected);

            Logger.LogInformation(
                "Domain controller '{Server}' is the one of the previous run; DC affinity preserved.",
                selected.DnsHostName);

            return;
        }

        Pin(selected);

        bool hadWatermark = _state.HighestCommittedUSN > 0;

        _state = new State
        {
            HighestCommittedUSN = 0,
            Server = selected.DnsHostName,
            ServerObjectGuid = selected.ObjectGuid
        };

        if (hadWatermark)
        {
            Logger.LogWarning(
                "Selected domain controller '{Server}' in place of the one of the previous run. Its USN sequence " +
                "is a different one, so this retrieval performs a full pass.",
                selected.DnsHostName);
        }
        else
        {
            Logger.LogInformation(
                "Selected domain controller '{Server}' (site '{Site}').", selected.DnsHostName, selected.SiteName);
        }
    }

    /// <summary>
    /// Pins the connection to a domain controller.
    /// </summary>
    /// <param name="server">The domain controller.</param>
    private void Pin(ServerInfo server)
    {
        _server = server;
        _connection!.DomainControllers.Clear();
        _connection.DomainControllers.Add(server.DnsHostName);
    }

    /// <summary>
    /// Determines whether the domain controller locator of the operating system is available to
    /// the session.
    /// </summary>
    /// <returns><c>true</c> on Windows with the Microsoft client, unless switched off.</returns>
    private bool CanUseOperatingSystemLocator()
    {
        return UseOperatingSystemLocator
            && OperatingSystem.IsWindows()
            && PenguinConverters.Syntra.ActiveDirectory.Connection.ResolveVendor(_connection!.Vendor) == LdapClientVendor.Microsoft;
    }

    /// <summary>
    /// Fails the run while the domain controller of the previous run is still waited for.
    /// </summary>
    /// <param name="previousObjectGuid">The objectGUID of the domain controller that was not found.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the last successful synchronization is younger than
    /// <see cref="Source.Configuration.DomainControllerFailoverHours"/>.
    /// </exception>
    private void EnsureFailoverIsDue(string previousObjectGuid)
    {
        int hours = _configuration!.DomainControllerFailoverHours;
        DateTime? last = _state.DateTime;

        if (hours > 0 && last is not null)
        {
            TimeSpan age = DateTime.UtcNow - last.Value.ToUniversalTime();

            if (age < TimeSpan.FromHours(hours))
            {
                throw new InvalidOperationException(string.Format(
                    CultureInfo.InvariantCulture,
                    "The domain controller of the previous run, '{0}' (objectGUID '{1}'), cannot be found. The last " +
                    "successful synchronization was {2:F1} hours ago; another domain controller is selected, with a " +
                    "full pass, once that is more than {3} hours.",
                    _state.Server, previousObjectGuid, age.TotalHours, hours));
            }
        }

        Logger.LogWarning(
            "The domain controller of the previous run, '{Server}' (objectGUID '{Guid}'), cannot be found and the last " +
            "successful synchronization ({Last}) is older than {Hours} hours. The state is discarded and a domain " +
            "controller is selected anew.",
            _state.Server, previousObjectGuid, last?.ToString("u", CultureInfo.InvariantCulture) ?? "unknown", hours);
    }

    /// <summary>
    /// Determines what the configured server name is: a domain, a name of several hosts, or one
    /// host, and which domain controllers stand behind it.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The kind of name and the domain controllers behind it.</returns>
    private async Task<ServerTopology> ResolveTopologyAsync(CancellationToken cancellationToken)
    {
        List<string> configured = _connection!.DomainControllers.ToList();
        IDomainNameResolver? resolver = DomainNameResolver;
        ServerTopology topology;

        if (resolver is null)
        {
            topology = new ServerTopology(
                configured.Count > 1 ? ServerNameKind.Alias : ServerNameKind.Host, null, configured);
        }
        else
        {
            topology = await ResolveTopologyAsync(configured, resolver, cancellationToken).ConfigureAwait(false);
        }

        Logger.LogTrace(
            "'{Servers}' is a {Kind} with {Count} domain controller(s): {DomainControllers}",
            string.Join(", ", configured), topology.Kind, topology.Candidates.Count, string.Join(", ", topology.Candidates));

        return topology;
    }

    /// <summary>
    /// Asks the domain name system what the configured server names are.
    /// </summary>
    /// <param name="configured">The configured server names.</param>
    /// <param name="resolver">The resolver to ask.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The kind of name and the domain controllers behind it.</returns>
    private static async Task<ServerTopology> ResolveTopologyAsync(
        List<string> configured, IDomainNameResolver resolver, CancellationToken cancellationToken)
    {
        foreach (string name in configured)
        {
            IReadOnlyList<string> domainControllers = await resolver
                .GetDomainControllersAsync(name, null, cancellationToken)
                .ConfigureAwait(false);

            if (domainControllers.Count > 0)
            {
                return new ServerTopology(ServerNameKind.Domain, name, domainControllers);
            }
        }

        List<string> hosts = [];

        foreach (string name in configured)
        {
            foreach (string host in await resolver.GetHostNamesAsync(name, cancellationToken).ConfigureAwait(false))
            {
                if (!hosts.Contains(host, StringComparer.OrdinalIgnoreCase))
                {
                    hosts.Add(host);
                }
            }
        }

        return new ServerTopology(hosts.Count > 1 ? ServerNameKind.Alias : ServerNameKind.Host, null, hosts);
    }

    /// <summary>
    /// Looks for the domain controller of the previous run among the domain controllers behind
    /// the configured name, trying the name it had first.
    /// </summary>
    /// <param name="topology">The domain controllers behind the configured name.</param>
    /// <param name="previousObjectGuid">The objectGUID of the server object of the previous run.</param>
    /// <param name="probed">The domain controllers probed so far.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The domain controller, or <c>null</c> when none carries that objectGUID.</returns>
    private async Task<ServerInfo?> FindPreviousServerAsync(
        ServerTopology topology,
        string previousObjectGuid,
        Dictionary<string, ServerInfo?> probed,
        CancellationToken cancellationToken)
    {
        Logger.LogTrace("Looking for the domain controller with objectGUID '{Guid}'.", previousObjectGuid);

        IEnumerable<string> ordered = topology.Candidates
            .OrderBy(candidate => string.Equals(candidate, _state.Server, StringComparison.OrdinalIgnoreCase) ? 0 : 1);

        foreach (string domainController in ordered)
        {
            ServerInfo? candidate = await ProbeAsync(domainController, topology.DomainName, probed, cancellationToken)
                .ConfigureAwait(false);

            if (candidate is null)
            {
                continue;
            }

            if (string.Equals(candidate.ObjectGuid, previousObjectGuid, StringComparison.OrdinalIgnoreCase))
            {
                return candidate;
            }

            Logger.LogTrace(
                "Domain controller '{Server}' has objectGUID '{Guid}' and is not the one of the previous run.",
                domainController, candidate.ObjectGuid);
        }

        return null;
    }

    /// <summary>
    /// Selects the domain controller of a domain the directory recommends for this host: one
    /// serving the site the directory assigns to the address of this host.
    /// </summary>
    /// <remarks>
    /// On Windows with the Microsoft client the domain controller locator of the operating system
    /// decides. Elsewhere the same steps are taken here: the domain controllers the domain
    /// registers are tried in the order of their service records, the first that answers names
    /// the site of this host, and the domain controllers registered for that site are tried next.
    /// When the directory assigns no site, or no domain controller of the site answers, the first
    /// that answered is used.
    /// </remarks>
    /// <param name="topology">The domain and its domain controllers.</param>
    /// <param name="probed">The domain controllers probed so far.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The domain controller, or <c>null</c> when none answers.</returns>
    private async Task<ServerInfo?> LocateAsync(
        ServerTopology topology,
        Dictionary<string, ServerInfo?> probed,
        CancellationToken cancellationToken)
    {
        string domainName = topology.DomainName!;

        if (CanUseOperatingSystemLocator())
        {
            ServerInfo? located = await ReadServerInfoAsync(domainName, domainName, cancellationToken, false).ConfigureAwait(false);

            if (located is not null)
            {
                Logger.LogInformation(
                    "The domain controller locator selected '{Server}' (site '{Site}') for domain '{Domain}'.",
                    located.DnsHostName, located.SiteName, domainName);

                return located;
            }
        }

        ServerInfo? first = await FirstRespondingAsync(topology.Candidates, domainName, probed, cancellationToken).ConfigureAwait(false);

        if (first is null)
        {
            return null;
        }

        if (first.ClientSiteName is null)
        {
            Logger.LogInformation(
                "The directory assigns no site to this host. Using '{Server}', the first domain controller of '{Domain}' that answered.",
                first.DnsHostName, domainName);

            return first;
        }

        if (string.Equals(first.SiteName, first.ClientSiteName, StringComparison.OrdinalIgnoreCase))
        {
            Logger.LogInformation(
                "Domain controller '{Server}' serves site '{Site}', the site of this host.",
                first.DnsHostName, first.ClientSiteName);

            return first;
        }

        IReadOnlyList<string> siteDomainControllers = await DomainNameResolver!
            .GetDomainControllersAsync(domainName, first.ClientSiteName, cancellationToken)
            .ConfigureAwait(false);

        ServerInfo? nearest = await FirstRespondingAsync(siteDomainControllers, domainName, probed, cancellationToken).ConfigureAwait(false);

        if (nearest is not null)
        {
            Logger.LogInformation(
                "Domain controller '{Server}' serves site '{Site}', the site of this host.",
                nearest.DnsHostName, first.ClientSiteName);

            return nearest;
        }

        Logger.LogWarning(
            "No domain controller of site '{Site}' answered. Using '{Server}' of site '{ServerSite}'.",
            first.ClientSiteName, first.DnsHostName, first.SiteName);

        return first;
    }

    /// <summary>
    /// Probes domain controllers in order and returns the first that answers.
    /// </summary>
    /// <param name="domainControllers">The host names to probe.</param>
    /// <param name="domainName">The domain to ask each for its sites, or <c>null</c> not to ask.</param>
    /// <param name="probed">The domain controllers probed so far.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The first domain controller that answered, or <c>null</c> when none did.</returns>
    private async Task<ServerInfo?> FirstRespondingAsync(
        IReadOnlyList<string> domainControllers,
        string? domainName,
        Dictionary<string, ServerInfo?> probed,
        CancellationToken cancellationToken)
    {
        foreach (string domainController in domainControllers)
        {
            ServerInfo? candidate = await ProbeAsync(domainController, domainName, probed, cancellationToken).ConfigureAwait(false);

            if (candidate is not null)
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Probes a domain controller once per selection.
    /// </summary>
    /// <param name="domainController">The host name of the domain controller.</param>
    /// <param name="domainName">The domain to ask it for its sites, or <c>null</c> not to ask.</param>
    /// <param name="probed">The domain controllers probed so far.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The server metadata, or <c>null</c> when the domain controller did not answer.</returns>
    private async Task<ServerInfo?> ProbeAsync(
        string domainController,
        string? domainName,
        Dictionary<string, ServerInfo?> probed,
        CancellationToken cancellationToken)
    {
        if (probed.TryGetValue(domainController, out ServerInfo? known))
        {
            return known;
        }

        ServerInfo? server = await ReadServerInfoAsync(domainController, domainName, cancellationToken).ConfigureAwait(false);
        probed[domainController] = server;

        return server;
    }

    /// <summary>
    /// Reads the RootDSE of a single domain controller and the objectGUID of the server object it
    /// names, producing the metadata that identifies that DC.
    /// </summary>
    /// <param name="domainController">The host name of the domain controller to probe.</param>
    /// <param name="domainName">
    /// The domain to ask the domain controller for its site and the site of this host, or
    /// <c>null</c> not to ask.
    /// </param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <param name="fullyQualifiedDnsHostName">
    /// <c>false</c> to treat <paramref name="domainController"/> as a domain name and let the
    /// client locate one of its domain controllers.
    /// </param>
    /// <returns>
    /// The server metadata, or <c>null</c> when the domain controller did not answer.
    /// </returns>
    private async Task<ServerInfo?> ReadServerInfoAsync(
        string domainController,
        string? domainName,
        CancellationToken cancellationToken,
        bool fullyQualifiedDnsHostName = true)
    {
        Connection probe = _connection!.Clone();

        probe.DomainControllers.Clear();
        probe.DomainControllers.Add(domainController);
        probe.FullyQualifiedDnsHostName = fullyQualifiedDnsHostName;

        if (probe.Timeout > TimeSpan.FromSeconds(ProbeTimeoutSeconds))
        {
            probe.Timeout = TimeSpan.FromSeconds(ProbeTimeoutSeconds);
        }

        try
        {
            SearchEntry? rootDse = null;

            await foreach (SearchEntry entry in probe
                .SearchAsync(
                    string.Empty,
                    LdapFilterPatternObject,
                    SearchScope.Base,
                    [LdapServerNameAttribute, LdapHighestCommittedUsnAttribute, LdapDnsHostNameAttribute],
                    false,
                    cancellationToken)
                .ConfigureAwait(false))
            {
                rootDse = entry;
            }

            if (rootDse is null)
            {
                Logger.LogWarning("Domain controller '{Server}' returned no RootDSE.", domainController);
                return null;
            }

            string? serverName = ReadText(rootDse, LdapServerNameAttribute);
            string? dnsHostName = ReadText(rootDse, LdapDnsHostNameAttribute);
            string? objectGuid = null;

            long.TryParse(
                ReadText(rootDse, LdapHighestCommittedUsnAttribute),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out long highestCommittedUsn);

            if (serverName is not null)
            {
                await foreach (SearchEntry serverEntry in probe
                    .SearchAsync(
                        serverName,
                        LdapFilterPatternObject,
                        SearchScope.Base,
                        [LdapObjectGuidAttribute, LdapDnsHostNameAttribute],
                        false,
                        cancellationToken)
                    .ConfigureAwait(false))
                {
                    if (serverEntry.Attributes.TryGetValue(LdapObjectGuidAttribute, out byte[][]? guidValues)
                        && guidValues.Length > 0
                        && guidValues[0].Length == 16)
                    {
                        objectGuid = new Guid(guidValues[0]).ToString();
                    }

                    dnsHostName ??= ReadText(serverEntry, LdapDnsHostNameAttribute);
                }
            }

            NetlogonResponse? sites = domainName is null
                ? null
                : await ReadSitesAsync(probe, domainName, cancellationToken).ConfigureAwait(false);

            ServerInfo server = new ServerInfo(
                dnsHostName ?? domainController,
                objectGuid,
                highestCommittedUsn,
                sites?.DomainControllerSiteName,
                sites?.ClientSiteName);

            Logger.LogTrace(
                "Probed domain controller '{Server}': objectGUID '{Guid}', highestCommittedUSN {Usn}, site '{Site}', site of this host '{ClientSite}'.",
                server.DnsHostName, server.ObjectGuid, server.HighestCommittedUsn, server.SiteName, server.ClientSiteName);

            return server;
        }
        catch (DirectoryRequestException ex)
        {
            Logger.LogWarning("Domain controller '{Server}' could not be probed: {Reason}", domainController, ex.Message);
            return null;
        }
        finally
        {
            await probe.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Asks a domain controller, through an LDAP ping, for the site it serves from and the site
    /// the directory assigns to the address of this host.
    /// </summary>
    /// <param name="probe">The session with the domain controller.</param>
    /// <param name="domainName">The DNS name of the domain.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The answer, or <c>null</c> when the domain controller gave none.</returns>
    private async Task<NetlogonResponse?> ReadSitesAsync(
        Connection probe, string domainName, CancellationToken cancellationToken)
    {
        if (!domainName.All(character => char.IsAsciiLetterOrDigit(character) || character is '.' or '-' or '_'))
        {
            return null;
        }

        try
        {
            await foreach (SearchEntry entry in probe
                .SearchAsync(
                    string.Empty,
                    string.Format(CultureInfo.InvariantCulture, NetlogonResponse.FilterPattern, domainName),
                    SearchScope.Base,
                    [NetlogonResponse.AttributeName],
                    false,
                    cancellationToken)
                .ConfigureAwait(false))
            {
                if (entry.Attributes.TryGetValue(NetlogonResponse.AttributeName, out byte[][]? values)
                    && values.Length > 0
                    && NetlogonResponse.TryParse(values[0], out NetlogonResponse? response))
                {
                    return response;
                }
            }
        }
        catch (DirectoryRequestException ex)
        {
            Logger.LogTrace("Domain controller did not answer the LDAP ping for '{Domain}': {Reason}", domainName, ex.Message);
        }

        return null;
    }

    /// <summary>
    /// Reads the first value of an attribute of a search entry as text.
    /// </summary>
    /// <param name="entry">The entry to read from.</param>
    /// <param name="attributeName">The attribute to read.</param>
    /// <returns>The text, or <c>null</c> when the attribute is absent or empty.</returns>
    private static string? ReadText(SearchEntry entry, string attributeName)
    {
        return entry.Attributes.TryGetValue(attributeName, out byte[][]? values) && values.Length > 0
            ? Encoding.UTF8.GetString(values[0])
            : null;
    }

    /// <summary>
    /// Returns the distinguished name of the domain a distinguished name lies in: its suffix
    /// starting at the first domain component.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name.</param>
    /// <returns>The domain distinguished name, or <c>null</c> when there is no domain component.</returns>
    internal static string? GetDomainDistinguishedName(string distinguishedName)
    {
        if (distinguishedName.StartsWith("DC=", StringComparison.OrdinalIgnoreCase))
        {
            return distinguishedName;
        }

        int index = distinguishedName.IndexOf(",DC=", StringComparison.OrdinalIgnoreCase);

        return index < 0 ? null : distinguishedName[(index + 1)..];
    }

    /// <summary>
    /// Determines whether a distinguished name is a container or lies within it.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name to test.</param>
    /// <param name="container">The distinguished name of the container.</param>
    /// <returns><c>true</c> when the name equals the container or ends with it as a suffix of whole components.</returns>
    internal static bool IsWithin(string distinguishedName, string container)
    {
        if (string.Equals(distinguishedName, container, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return distinguishedName.EndsWith("," + container, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Removes one enclosing pair of parentheses from an LDAP filter, so that a filter written
    /// as a complete expression can be embedded into a composing pattern.
    /// </summary>
    /// <param name="ldapFilter">The configured filter.</param>
    /// <returns>The filter without its outermost parentheses.</returns>
    internal static string TrimFilterParentheses(string ldapFilter)
    {
        string trimmed = ldapFilter.Trim();

        return trimmed.Length > 1 && trimmed[0] == '(' && trimmed[^1] == ')'
            ? trimmed[1..^1]
            : trimmed;
    }

    /// <summary>
    /// Reads a USN attribute from a directory entry.
    /// </summary>
    /// <param name="attributes">The attributes of the directory entry.</param>
    /// <param name="attributeName">The name of the USN attribute to read.</param>
    /// <returns>The USN value, or <c>0</c> when the attribute is absent or unparsable.</returns>
    private static long ReadUsn(IDictionary<string, object?> attributes, string attributeName)
    {
        if (!attributes.TryGetValue(attributeName, out object? value) || value is null)
        {
            return 0;
        }

        return value switch
        {
            long number => number,
            int number => number,
            _ => long.TryParse(value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed) ? parsed : 0
        };
    }

    /// <summary>
    /// Deserializes the raw configuration bytes and applies them to this provider.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when deserialization fails.</exception>
    internal void DeserializeAndApplyConfiguration()
    {
        _configuration = DeserializeConfiguration<Configuration>()
            ?? throw new InvalidOperationException("Failed to deserialize Active Directory provider configuration.");
    }

    /// <summary>
    /// Initializes the synchronization state from the raw metadata bytes.
    /// </summary>
    internal void InitializeState()
    {
        _state = RawMetadata is not null && Deserializer is not null
            ? DeserializeMetadata<State>() ?? new State()
            : new State();
    }

    /// <summary>
    /// Serializes the current synchronization state to a byte array.
    /// </summary>
    /// <returns>The state as UTF-8 encoded JSON.</returns>
    private byte[] SerializeState()
    {
        return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_state));
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// Identifies one domain controller and the point its USN sequence had reached when it was probed.
    /// </summary>
    /// <param name="DnsHostName">The DNS host name of the domain controller.</param>
    /// <param name="ObjectGuid">The objectGUID of its server object, or <c>null</c> when it could not be read.</param>
    /// <param name="HighestCommittedUsn">The highest USN committed, or <c>0</c> when it could not be read.</param>
    /// <param name="SiteName">The site it serves from, or <c>null</c> when it was not asked or did not say.</param>
    /// <param name="ClientSiteName">The site the directory assigns to this host, or <c>null</c> when there is none.</param>
    private sealed record ServerInfo(
        string DnsHostName, string? ObjectGuid, long HighestCommittedUsn, string? SiteName, string? ClientSiteName);

    /// <summary>
    /// What a configured server name is.
    /// </summary>
    private enum ServerNameKind
    {
        /// <summary>
        /// The name of one host.
        /// </summary>
        Host,

        /// <summary>
        /// A name of several hosts.
        /// </summary>
        Alias,

        /// <summary>
        /// The name of a domain, which registers its domain controllers as service records.
        /// </summary>
        Domain
    }

    /// <summary>
    /// The domain controllers behind the configured server name.
    /// </summary>
    /// <param name="Kind">What the configured name is.</param>
    /// <param name="DomainName">The DNS name of the domain, or <c>null</c> when the name is not a domain.</param>
    /// <param name="Candidates">The host names of the domain controllers, in the order to try them.</param>
    private sealed record ServerTopology(ServerNameKind Kind, string? DomainName, IReadOnlyList<string> Candidates);

    #endregion
}
