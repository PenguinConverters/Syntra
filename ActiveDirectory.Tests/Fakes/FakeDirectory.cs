using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

/// <summary>
/// An in-memory directory that answers the requests of an <see cref="ILdapClient"/>: paged
/// searches, range retrieval, and the write operations, all against one set of entries.
/// </summary>
/// <remarks>
/// A search filter is evaluated as the conjunction of its leaf terms - equality, presence and
/// greater-or-equal - which is what the connectors compose. Disjunction and negation are not
/// modelled.
/// </remarks>
public sealed partial class FakeDirectory
{
    #region Constants

    /// <summary>
    /// The distinguished name of the schema partition of the fake directory.
    /// </summary>
    public const string SchemaNamingContext = "CN=Schema,CN=Configuration,DC=example,DC=com";

    /// <summary>
    /// The distinguished name of the configuration partition of the fake directory.
    /// </summary>
    public const string ConfigurationNamingContext = "CN=Configuration,DC=example,DC=com";

    #endregion

    #region Fields

    private readonly Dictionary<string, Dictionary<string, List<byte[]>>> _entries = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _order = [];

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FakeDirectory"/> class with a RootDSE.
    /// </summary>
    /// <param name="serverName">The distinguished name of the server object the RootDSE names.</param>
    /// <param name="dnsHostName">The DNS host name of the domain controller.</param>
    /// <param name="highestCommittedUsn">The highest committed USN the RootDSE reports.</param>
    /// <param name="serverObjectGuid">The objectGUID of the server object.</param>
    public FakeDirectory(
        string serverName = "CN=DC01,CN=Servers,CN=Site,CN=Sites,CN=Configuration,DC=example,DC=com",
        string dnsHostName = "dc01.example.com",
        long highestCommittedUsn = 5000,
        Guid? serverObjectGuid = null)
    {
        ServerObjectGuid = serverObjectGuid ?? Guid.Parse("11111111-2222-3333-4444-555555555555");

        Add(string.Empty,
            ("serverName", [serverName]),
            ("dnsHostName", [dnsHostName]),
            ("highestCommittedUSN", [highestCommittedUsn.ToString(CultureInfo.InvariantCulture)]),
            ("schemaNamingContext", [SchemaNamingContext]),
            ("configurationNamingContext", [ConfigurationNamingContext]));

        Add(serverName, ("dNSHostName", [dnsHostName]));
        _entries[serverName]["objectGUID"] = [ServerObjectGuid.ToByteArray()];
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the objectGUID of the server object.
    /// </summary>
    public Guid ServerObjectGuid { get; }

    /// <summary>
    /// Gets or sets the largest number of values returned for one attribute in one response;
    /// <c>0</c> returns every value.
    /// </summary>
    public int MaxValRange { get; set; }

    /// <summary>
    /// Gets or sets the exception thrown by the next search that is not base-scoped, once
    /// <see cref="FailAfterEntries"/> entries have been returned.
    /// </summary>
    public Exception? SearchFailure { get; set; }

    /// <summary>
    /// Gets or sets the text a search filter must contain for <see cref="SearchFailure"/> to be thrown;
    /// <c>null</c> fails any search that is not base-scoped.
    /// </summary>
    public string? SearchFailureFilter { get; set; }

    /// <summary>
    /// Gets or sets the number of entries returned before <see cref="SearchFailure"/> is thrown.
    /// </summary>
    public int FailAfterEntries { get; set; }

    /// <summary>
    /// Gets the searches the directory received, in order.
    /// </summary>
    public List<SearchQuery> Searches { get; } = [];

    /// <summary>
    /// Gets the distinguished names of the entries created through a client, in order.
    /// </summary>
    public List<string> Added { get; } = [];

    /// <summary>
    /// Gets the modifications received through a client, in order.
    /// </summary>
    public List<(string DistinguishedName, AttributeChange Change)> Modified { get; } = [];

    /// <summary>
    /// Gets the distinguished names of the entries deleted through a client, in order.
    /// </summary>
    public List<string> Deleted { get; } = [];

    /// <summary>
    /// Gets the settings and credentials of every session opened, in order.
    /// </summary>
    public List<(LdapClientSettings Settings, NetworkCredential? Credential)> Connections { get; } = [];

    #endregion

    #region Methods

    /// <summary>
    /// Adds an entry with text attributes.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="attributes">The attributes and their values.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory Add(string distinguishedName, params (string Name, string[] Values)[] attributes)
    {
        Dictionary<string, List<byte[]>> entry = new Dictionary<string, List<byte[]>>(StringComparer.OrdinalIgnoreCase);

        foreach ((string name, string[] values) in attributes)
        {
            entry[name] = values.Select(value => Encoding.UTF8.GetBytes(value)).ToList();
        }

        if (distinguishedName.Length > 0)
        {
            entry.TryAdd("distinguishedName", [Encoding.UTF8.GetBytes(distinguishedName)]);
        }

        if (!_entries.ContainsKey(distinguishedName))
        {
            _order.Add(distinguishedName);
        }

        _entries[distinguishedName] = entry;

        return this;
    }

    /// <summary>
    /// Sets one attribute of an existing entry to binary values.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="attributeName">The attribute.</param>
    /// <param name="values">The values.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory SetBytes(string distinguishedName, string attributeName, params byte[][] values)
    {
        _entries[distinguishedName][attributeName] = values.ToList();

        return this;
    }

    /// <summary>
    /// Makes the directory answer an LDAP ping with the site it serves from and the site it
    /// assigns to the client.
    /// </summary>
    /// <param name="domainControllerSite">The site of the domain controller.</param>
    /// <param name="clientSite">The site of the client, or <c>null</c> when it has none.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory SetSites(string domainControllerSite, string? clientSite)
    {
        List<byte> response = [23, 0, 0, 0, 0xFC, 0xF1, 0x07, 0x00, .. Guid.NewGuid().ToByteArray()];

        void AppendName(string? name)
        {
            foreach (string label in (name ?? string.Empty).Split('.', StringSplitOptions.RemoveEmptyEntries))
            {
                response.Add((byte)label.Length);
                response.AddRange(Encoding.UTF8.GetBytes(label));
            }

            response.Add(0);
        }

        AppendName("example.com");
        response.AddRange([0xC0, 24]);
        response.AddRange([4, (byte)'d', (byte)'c', (byte)'0', (byte)'1', 0xC0, 24]);
        AppendName("EXAMPLE");
        AppendName("DC01");
        AppendName(null);

        int siteOffset = response.Count;
        AppendName(domainControllerSite);

        if (string.Equals(clientSite, domainControllerSite, StringComparison.Ordinal))
        {
            response.AddRange([0xC0, (byte)siteOffset]);
        }
        else
        {
            AppendName(clientSite);
        }

        response.AddRange([5, 0, 0, 0, 0xFF, 0xFF, 0xFF, 0xFF]);

        return SetBytes(string.Empty, "netlogon", response.ToArray());
    }

    /// <summary>
    /// Adds an attribute definition to the schema partition.
    /// </summary>
    /// <param name="name">The LDAP display name.</param>
    /// <param name="attributeSyntax">The attribute syntax object identifier.</param>
    /// <param name="omSyntax">The oMSyntax number.</param>
    /// <param name="singleValued">Whether the attribute is single-valued.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory AddSchemaAttribute(string name, string attributeSyntax, int omSyntax, bool singleValued)
    {
        return Add(
            $"CN={name},{SchemaNamingContext}",
            ("objectClass", ["top", "attributeSchema"]),
            ("lDAPDisplayName", [name]),
            ("attributeSyntax", [attributeSyntax]),
            ("oMSyntax", [omSyntax.ToString(CultureInfo.InvariantCulture)]),
            ("isSingleValued", [singleValued ? "TRUE" : "FALSE"]));
    }

    /// <summary>
    /// Adds the attribute definitions the connectors rely on.
    /// </summary>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory AddDefaultSchema()
    {
        return AddSchemaAttribute("distinguishedName", "2.5.5.1", 127, true)
            .AddSchemaAttribute("objectGUID", "2.5.5.10", 4, true)
            .AddSchemaAttribute("objectSid", "2.5.5.17", 4, true)
            .AddSchemaAttribute("uSNChanged", "2.5.5.16", 65, true)
            .AddSchemaAttribute("uSNCreated", "2.5.5.16", 65, true)
            .AddSchemaAttribute("sAMAccountName", "2.5.5.12", 64, true)
            .AddSchemaAttribute("description", "2.5.5.12", 64, false)
            .AddSchemaAttribute("member", "2.5.5.1", 127, false)
            .AddSchemaAttribute("userAccountControl", "2.5.5.9", 2, true)
            .AddSchemaAttribute("whenChanged", "2.5.5.11", 24, true)
            .AddSchemaAttribute("isDeleted", "2.5.5.8", 1, true)
            .AddSchemaAttribute("lastKnownParent", "2.5.5.1", 127, true)
            .AddSchemaAttribute("lastLogonTimestamp", "2.5.5.16", 65, true);
    }

    /// <summary>
    /// Adds a class definition to the schema partition, named by the GUID access control entries
    /// refer to it by.
    /// </summary>
    /// <param name="name">The LDAP display name.</param>
    /// <param name="schemaIdGuid">The schemaIDGUID.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory AddSchemaClass(string name, Guid schemaIdGuid)
    {
        string distinguishedName = $"CN={name},{SchemaNamingContext}";

        Add(distinguishedName, ("objectClass", ["top", "classSchema"]), ("lDAPDisplayName", [name]));

        return SetBytes(distinguishedName, "schemaIDGUID", schemaIdGuid.ToByteArray());
    }

    /// <summary>
    /// Adds an extended right to the extended rights container of the configuration partition.
    /// </summary>
    /// <param name="name">The common name.</param>
    /// <param name="rightsGuid">The rightsGuid.</param>
    /// <returns>This directory for chaining.</returns>
    public FakeDirectory AddExtendedRight(string name, Guid rightsGuid)
    {
        return Add(
            $"CN={name},CN=Extended-Rights,{ConfigurationNamingContext}",
            ("objectClass", ["top", "controlAccessRight"]),
            ("cn", [name]),
            ("rightsGuid", [rightsGuid.ToString()]));
    }

    /// <summary>
    /// Returns the text values an entry holds for an attribute.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="attributeName">The attribute.</param>
    /// <returns>The values, empty when the entry or the attribute does not exist.</returns>
    public string[] GetValues(string distinguishedName, string attributeName)
    {
        return _entries.TryGetValue(distinguishedName, out Dictionary<string, List<byte[]>>? entry)
            && entry.TryGetValue(attributeName, out List<byte[]>? values)
            ? values.Select(value => Encoding.UTF8.GetString(value)).ToArray()
            : [];
    }

    /// <summary>
    /// Determines whether an entry exists.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <returns><c>true</c> when the entry exists.</returns>
    public bool Contains(string distinguishedName)
    {
        return _entries.ContainsKey(distinguishedName);
    }

    /// <summary>
    /// Creates a client whose session is served by this directory.
    /// </summary>
    /// <returns>The client.</returns>
    public ILdapClient CreateClient()
    {
        return new Client(this);
    }

    /// <summary>
    /// Answers one page of a search.
    /// </summary>
    /// <param name="query">The search.</param>
    /// <param name="cookie">The cookie of the previous page.</param>
    /// <returns>The page.</returns>
    private SearchPage Search(SearchQuery query, byte[]? cookie)
    {
        Searches.Add(query);

        if (query.Scope == SearchScope.Base)
        {
            string baseDn = ResolveBase(query.BaseDn);

            if (!_entries.TryGetValue(baseDn, out Dictionary<string, List<byte[]>>? entry))
            {
                throw new DirectoryRequestException($"No such object: {baseDn}", DirectoryRequestException.NoSuchObject);
            }

            return new SearchPage([Project(baseDn, entry, query.Attributes)], null);
        }

        string container = ResolveBase(query.BaseDn);

        List<string> matches = _order
            .Where(distinguishedName => distinguishedName.Length > 0
                && IsBelow(distinguishedName, container, query.Scope)
                && Matches(_entries[distinguishedName], query.Filter)
                && (query.ShowDeleted || !_entries[distinguishedName].ContainsKey("isDeleted")))
            .ToList();

        bool failing = SearchFailure is not null
            && (SearchFailureFilter is null || query.Filter.Contains(SearchFailureFilter, StringComparison.OrdinalIgnoreCase));

        int offset = cookie is null ? 0 : BitConverter.ToInt32(cookie);
        int pageSize = query.PageSize > 0 ? query.PageSize : int.MaxValue;

        if (failing && offset >= FailAfterEntries)
        {
            Exception failure = SearchFailure!;
            SearchFailure = null;
            throw failure;
        }

        List<SearchEntry> entries = [];

        foreach (string distinguishedName in matches.Skip(offset).Take(pageSize))
        {
            entries.Add(Project(distinguishedName, _entries[distinguishedName], query.Attributes));
        }

        int next = offset + entries.Count;

        return new SearchPage(entries, next < matches.Count ? BitConverter.GetBytes(next) : null);
    }

    /// <summary>
    /// Resolves a search base, including the well-known GUID form addressing a deleted objects container.
    /// </summary>
    /// <param name="baseDn">The search base as requested.</param>
    /// <returns>The distinguished name the base addresses.</returns>
    private static string ResolveBase(string baseDn)
    {
        Match wellKnown = WellKnownPattern().Match(baseDn);

        return wellKnown.Success ? $"CN=Deleted Objects,{wellKnown.Groups[1].Value}" : baseDn;
    }

    /// <summary>
    /// Determines whether an entry lies below a container within a scope.
    /// </summary>
    /// <param name="distinguishedName">The entry.</param>
    /// <param name="container">The container.</param>
    /// <param name="scope">The scope.</param>
    /// <returns><c>true</c> when the entry is in scope.</returns>
    private static bool IsBelow(string distinguishedName, string container, SearchScope scope)
    {
        if (string.Equals(distinguishedName, container, StringComparison.OrdinalIgnoreCase))
        {
            return scope == SearchScope.Subtree;
        }

        if (!distinguishedName.EndsWith("," + container, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (scope == SearchScope.Subtree)
        {
            return true;
        }

        string relative = distinguishedName[..^(container.Length + 1)];

        return !relative.Replace("\\,", string.Empty).Contains(',');
    }

    /// <summary>
    /// Evaluates the leaf terms of a filter against an entry as a conjunction.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <param name="filter">The filter.</param>
    /// <returns><c>true</c> when every leaf term holds.</returns>
    private static bool Matches(Dictionary<string, List<byte[]>> entry, string filter)
    {
        foreach (Match term in TermPattern().Matches(filter))
        {
            string name = term.Groups[1].Value;
            string comparison = term.Groups[2].Value;
            string expected = UnescapePattern().Replace(
                term.Groups[3].Value,
                escape => ((char)Convert.ToInt32(escape.Groups[1].Value, 16)).ToString());

            entry.TryGetValue(name, out List<byte[]>? values);

            if (comparison == ">=")
            {
                if (values is null || !values.Any(value =>
                    long.Parse(Encoding.UTF8.GetString(value), CultureInfo.InvariantCulture) >= long.Parse(expected, CultureInfo.InvariantCulture)))
                {
                    return false;
                }
            }
            else if (term.Groups[3].Value == "*")
            {
                if (values is null || values.Count == 0)
                {
                    return false;
                }
            }
            else if (values is null || !values.Any(value =>
                string.Equals(Encoding.Latin1.GetString(value), expected, StringComparison.OrdinalIgnoreCase)
                || string.Equals(Encoding.UTF8.GetString(value), expected, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Projects an entry onto the requested attributes, honouring range options and the value range limit.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="attributes">The requested attributes.</param>
    /// <returns>The entry as returned to the client.</returns>
    private SearchEntry Project(string distinguishedName, Dictionary<string, List<byte[]>> entry, IReadOnlyList<string>? attributes)
    {
        Dictionary<string, byte[][]> result = new Dictionary<string, byte[][]>(StringComparer.OrdinalIgnoreCase);

        IEnumerable<string> requested = attributes is null || attributes.Count == 0 ? entry.Keys : attributes;

        foreach (string attribute in requested)
        {
            Match range = RangePattern().Match(attribute);
            string name = range.Success ? range.Groups[1].Value : attribute;

            if (!entry.TryGetValue(name, out List<byte[]>? values))
            {
                continue;
            }

            int start = range.Success ? int.Parse(range.Groups[2].Value, CultureInfo.InvariantCulture) : 0;
            int limit = MaxValRange > 0 ? MaxValRange : int.MaxValue;

            if (!range.Success && values.Count <= limit)
            {
                result[name] = values.ToArray();
                continue;
            }

            if (start >= values.Count)
            {
                continue;
            }

            List<byte[]> slice = values.Skip(start).Take(limit).ToList();
            bool last = start + slice.Count >= values.Count;

            if (!range.Success)
            {
                result[name] = [];
            }

            result[$"{name};range={start}-{(last ? "*" : (start + slice.Count - 1).ToString(CultureInfo.InvariantCulture))}"] = slice.ToArray();
        }

        return new SearchEntry(distinguishedName, result);
    }

    /// <summary>
    /// Converts the values of a change to bytes.
    /// </summary>
    /// <param name="values">The values, text or bytes.</param>
    /// <returns>The values as bytes.</returns>
    private static List<byte[]> ToBytes(IReadOnlyList<object> values)
    {
        return values.Select(value => value as byte[] ?? Encoding.UTF8.GetBytes((string)value)).ToList();
    }

    /// <summary>
    /// Matches one leaf term of a filter.
    /// </summary>
    /// <returns>The pattern.</returns>
    [GeneratedRegex(@"\(([\w\-;.]+)(>=|=)([^()]*)\)")]
    private static partial Regex TermPattern();

    /// <summary>
    /// Matches one escaped character of a filter value.
    /// </summary>
    /// <returns>The pattern.</returns>
    [GeneratedRegex(@"\\([0-9a-fA-F]{2})")]
    private static partial Regex UnescapePattern();

    /// <summary>
    /// Matches an attribute description carrying a range option.
    /// </summary>
    /// <returns>The pattern.</returns>
    [GeneratedRegex(@"^(.+);range=(\d+)-(\*|\d+)$", RegexOptions.IgnoreCase)]
    private static partial Regex RangePattern();

    /// <summary>
    /// Matches a search base in well-known GUID form.
    /// </summary>
    /// <returns>The pattern.</returns>
    [GeneratedRegex(@"^<WKGUID=[0-9A-Fa-f]{32},(.+)>$")]
    private static partial Regex WellKnownPattern();

    #endregion

    #region Nested Types

    /// <summary>
    /// A client session served by a <see cref="FakeDirectory"/>.
    /// </summary>
    /// <param name="directory">The directory serving the session.</param>
    private sealed class Client(FakeDirectory directory) : ILdapClient
    {
        #region Methods

        /// <inheritdoc />
        public Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken)
        {
            directory.Connections.Add((settings, credential));

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(directory.Search(query, cookie));
        }

        /// <inheritdoc />
        public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
        {
            if (directory._entries.ContainsKey(distinguishedName))
            {
                throw new DirectoryRequestException(
                    $"Entry exists: {distinguishedName}", DirectoryRequestException.EntryAlreadyExists);
            }

            Dictionary<string, List<byte[]>> entry = new Dictionary<string, List<byte[]>>(StringComparer.OrdinalIgnoreCase)
            {
                ["distinguishedName"] = [Encoding.UTF8.GetBytes(distinguishedName)]
            };

            foreach (AttributeChange attribute in attributes)
            {
                entry[attribute.Name] = ToBytes(attribute.Values);
            }

            directory._entries[distinguishedName] = entry;
            directory._order.Add(distinguishedName);
            directory.Added.Add(distinguishedName);

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
        {
            if (!directory._entries.TryGetValue(distinguishedName, out Dictionary<string, List<byte[]>>? entry))
            {
                throw new DirectoryRequestException(
                    $"No such object: {distinguishedName}", DirectoryRequestException.NoSuchObject);
            }

            foreach (AttributeChange change in changes)
            {
                List<byte[]> values = ToBytes(change.Values);
                entry.TryGetValue(change.Name, out List<byte[]>? current);
                current ??= [];

                switch (change.Operation)
                {
                    case AttributeOperation.Replace:
                        current = values;
                        break;

                    case AttributeOperation.Add:
                        if (values.Any(value => current.Any(existing => existing.AsSpan().SequenceEqual(value))))
                        {
                            throw new DirectoryRequestException(
                                "Value exists.", DirectoryRequestException.EntryAlreadyExists);
                        }

                        current = [.. current, .. values];
                        break;

                    default:
                        if (values.Any(value => !current.Any(existing => existing.AsSpan().SequenceEqual(value))))
                        {
                            throw new DirectoryRequestException("Value absent.", 53);
                        }

                        current = current.Where(existing => !values.Any(value => existing.AsSpan().SequenceEqual(value))).ToList();
                        break;
                }

                entry[change.Name] = current;
                directory.Modified.Add((distinguishedName, change));
            }

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
        {
            if (!directory._entries.Remove(distinguishedName))
            {
                throw new DirectoryRequestException(
                    $"No such object: {distinguishedName}", DirectoryRequestException.NoSuchObject);
            }

            directory._order.Remove(distinguishedName);
            directory.Deleted.Add(distinguishedName);

            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }

        #endregion
    }

    #endregion
}
