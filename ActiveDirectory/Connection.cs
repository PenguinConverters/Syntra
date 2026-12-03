using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Keyra;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Security;
using PenguinConverters.Syntra.Core.Types;

namespace PenguinConverters.Syntra.ActiveDirectory;

/// <summary>
/// Provides LDAP connectivity to Active Directory: paged search, range retrieval of large
/// attributes, object creation, attribute modification, deletion and credential validation.
/// </summary>
/// <remarks>
/// The session is carried by an <see cref="ILdapClient"/>. <see cref="LdapClientVendor.Auto"/>
/// selects the Microsoft client on Windows and the Novell client everywhere else, so a host on
/// Linux or Unix reaches the directory over LDAPS without a native LDAP library.
/// One session is opened on first use and reused for every operation until the connection is disposed.
/// </remarks>
public class Connection : IAsyncDisposable, IDisposable
{
    #region Constants

    /// <summary>
    /// The default longest duration of a single request, in seconds.
    /// </summary>
    public const int DefaultTimeoutSeconds = 600;

    /// <summary>
    /// The filter matching any object, used for base-scoped reads of one entry.
    /// </summary>
    private const string AnyObjectFilter = "(objectClass=*)";

    /// <summary>
    /// The attribute option that marks a partial set of values.
    /// </summary>
    private const string RangeOption = ";range=";

    #endregion

    #region Fields

    private readonly ILogger _logger;
    private readonly SemaphoreSlim _openLock = new SemaphoreSlim(1, 1);
    private ILdapClient? _client;
    private bool _disposed;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Connection"/> class.
    /// </summary>
    public Connection()
    {
        _logger = NullLogger.Instance;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Connection"/> class with a logger.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public Connection(ILogger logger)
    {
        _logger = logger ?? NullLogger.Instance;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the base distinguished name for LDAP searches.
    /// </summary>
    public string BaseSearchDn { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the list of domain controllers. The session is opened against the first.
    /// </summary>
    public List<string> DomainControllers { get; set; } = [];

    /// <summary>
    /// Gets or sets the LDAP port number. Defaults to 636 (LDAPS).
    /// </summary>
    public int Port { get; set; } = 636;

    /// <summary>
    /// Gets or sets the page size for paged LDAP search results; <c>0</c> disables paging.
    /// </summary>
    public int PageSize { get; set; } = 1000;

    /// <summary>
    /// Gets or sets a value indicating whether to use SSL for the LDAP connection.
    /// </summary>
    public bool SecureSocketLayer { get; set; } = true;

    /// <summary>
    /// Gets or sets the authentication type for the LDAP connection. The Novell client binds with
    /// a user name and password whatever this is set to.
    /// </summary>
    public AuthType AuthenticationType { get; set; } = AuthType.Negotiate;

    /// <summary>
    /// Gets or sets the search scope for LDAP queries.
    /// </summary>
    public SearchScope SearchScope { get; set; } = SearchScope.Subtree;

    /// <summary>
    /// Gets or sets the referral chasing behavior.
    /// </summary>
    public ReferralChasingOptions ReferralChasingOptions { get; set; } = ReferralChasingOptions.None;

    /// <summary>
    /// Gets or sets the longest a single request may take.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

    /// <summary>
    /// Gets or sets a value indicating whether the first domain controller names one host.
    /// <c>false</c> lets the Microsoft client on Windows treat the name as a domain and locate one
    /// of its domain controllers; the Novell client always connects to the name as given.
    /// </summary>
    public bool FullyQualifiedDnsHostName { get; set; } = true;

    /// <summary>
    /// Gets or sets the LDAP client library the session is carried by.
    /// </summary>
    public LdapClientVendor Vendor { get; set; } = LdapClientVendor.Auto;

    /// <summary>
    /// Gets or sets the function that creates the LDAP client for a vendor. <c>null</c> creates the
    /// built-in client of the vendor.
    /// </summary>
    public Func<LdapClientVendor, ILdapClient>? ClientFactory { get; set; }

    /// <summary>
    /// Gets or sets the username credential as a <see cref="Secret"/>.
    /// </summary>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the password credential as a <see cref="Secret"/>.
    /// </summary>
    public Secret? Password { get; set; }

    /// <summary>
    /// Gets or sets the Keyra decryptor used to disclose protected credentials.
    /// Owned by the synchronization pipeline; never disposed here.
    /// </summary>
    public Decryptor? Decryptor { get; set; }

    /// <summary>
    /// Gets the decoders keyed by attribute name. A decoder receives every value of the attribute
    /// as the bytes the server sent and returns what is surfaced for it.
    /// </summary>
    public Dictionary<string, Func<byte[][], object?>> DecodersByName { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets or sets the decoder applied to an attribute that has none registered by name.
    /// </summary>
    public Func<byte[][], object?> DefaultDecoder { get; set; } = SchemaProvider.DecodeDefault;

    /// <summary>
    /// Gets or sets the parts of <c>nTSecurityDescriptor</c> requested whenever a search asks for
    /// that attribute. Defaults to <see cref="SecurityDescriptor.ReadableParts"/>, which any
    /// account that may read an object is given.
    /// </summary>
    public SecurityMasks SecurityDescriptorParts { get; set; } = SecurityDescriptor.ReadableParts;

    #endregion

    #region Methods

    /// <summary>
    /// Resolves <see cref="LdapClientVendor.Auto"/> to the client used on the current operating system.
    /// </summary>
    /// <param name="vendor">The configured vendor.</param>
    /// <returns>
    /// <paramref name="vendor"/> itself when it names a client; otherwise
    /// <see cref="LdapClientVendor.Microsoft"/> on Windows and <see cref="LdapClientVendor.Novell"/> elsewhere.
    /// </returns>
    public static LdapClientVendor ResolveVendor(LdapClientVendor vendor)
    {
        if (vendor != LdapClientVendor.Auto)
        {
            return vendor;
        }

        return OperatingSystem.IsWindows() ? LdapClientVendor.Microsoft : LdapClientVendor.Novell;
    }

    /// <summary>
    /// Adds or replaces the decoder of one attribute.
    /// </summary>
    /// <param name="attributeName">The attribute name.</param>
    /// <param name="decoder">The decoder receiving every value of the attribute.</param>
    /// <returns>This connection for chaining.</returns>
    public Connection AddDecoder(string attributeName, Func<byte[][], object?> decoder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attributeName);
        ArgumentNullException.ThrowIfNull(decoder);

        DecodersByName[attributeName] = decoder;

        return this;
    }

    /// <summary>
    /// Asynchronously opens the session against the first domain controller and binds, unless it
    /// is open already.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the session is bound.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no domain controller is configured or a protected credential cannot be disclosed.
    /// </exception>
    /// <exception cref="DirectoryRequestException">Thrown when the server refuses the connection or the bind.</exception>
    public async Task OpenAsync(CancellationToken cancellationToken = default)
    {
        await GetClientAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Asynchronously streams the entries matching a search exactly as the server returned them,
    /// with every attribute value as bytes. The search is paged by <see cref="PageSize"/>; each
    /// page is requested when the previous one has been consumed. When
    /// <paramref name="attributesToLoad"/> names <c>nTSecurityDescriptor</c>, the search carries the
    /// security descriptor flags control requesting <see cref="SecurityDescriptorParts"/>.
    /// </summary>
    /// <param name="baseDn">The distinguished name the search starts at; empty addresses the RootDSE.</param>
    /// <param name="ldapFilter">The LDAP search filter.</param>
    /// <param name="scope">How far below <paramref name="baseDn"/> the search reaches.</param>
    /// <param name="attributesToLoad">The attributes to return; <c>null</c> or empty returns every user attribute.</param>
    /// <param name="showDeleted">If <c>true</c>, includes tombstone (deleted) objects in the results.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the search.</param>
    /// <returns>An asynchronous stream of entries.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server fails the search.</exception>
    public async IAsyncEnumerable<SearchEntry> SearchAsync(
        string baseDn,
        string ldapFilter,
        SearchScope scope,
        IReadOnlyList<string>? attributesToLoad,
        bool showDeleted = false,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ILdapClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        int pageSize = scope == SearchScope.Base ? 0 : PageSize;
        SearchQuery query = new SearchQuery(
            baseDn ?? string.Empty,
            ldapFilter,
            scope,
            attributesToLoad,
            pageSize,
            showDeleted,
            SecurityDescriptor.GetSearchFlags(attributesToLoad, SecurityDescriptorParts));

        byte[]? cookie = null;

        do
        {
            SearchPage page = await client.SearchAsync(query, cookie, cancellationToken).ConfigureAwait(false);

            foreach (SearchEntry entry in page.Entries)
            {
                yield return entry;
            }

            cookie = page.Cookie;
        }
        while (cookie is not null);
    }

    /// <summary>
    /// Asynchronously streams directory entries matching the specified LDAP filter, with every
    /// attribute decoded by the decoder registered for it. An attribute whose values the server
    /// returned only in part is completed by range retrieval.
    /// </summary>
    /// <param name="ldapFilter">The LDAP search filter expression.</param>
    /// <param name="attributesToLoad">The attributes to retrieve for each entry.</param>
    /// <param name="baseDn">
    /// The base DN for the search. If <c>null</c>, <see cref="BaseSearchDn"/> is used.
    /// </param>
    /// <param name="showDeleted">
    /// If <c>true</c>, includes tombstone (deleted) objects in the results.
    /// </param>
    /// <param name="cancellationToken">A token to signal cancellation of the search.</param>
    /// <returns>
    /// An asynchronous stream of dictionaries, each representing a directory entry with its attributes.
    /// </returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server fails the search.</exception>
    public IAsyncEnumerable<IDictionary<string, object?>> RetrieveAsync(
        string ldapFilter,
        string[] attributesToLoad,
        string? baseDn = null,
        bool showDeleted = false,
        CancellationToken cancellationToken = default)
    {
        return RetrieveAsync(ldapFilter, attributesToLoad, baseDn ?? BaseSearchDn, SearchScope, showDeleted, cancellationToken);
    }

    /// <summary>
    /// Asynchronously streams directory entries matching the specified LDAP filter within an
    /// explicit scope, with every attribute decoded by the decoder registered for it.
    /// </summary>
    /// <param name="ldapFilter">The LDAP search filter expression.</param>
    /// <param name="attributesToLoad">The attributes to retrieve for each entry.</param>
    /// <param name="baseDn">The base DN for the search.</param>
    /// <param name="scope">How far below <paramref name="baseDn"/> the search reaches.</param>
    /// <param name="showDeleted">If <c>true</c>, includes tombstone (deleted) objects in the results.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the search.</param>
    /// <returns>
    /// An asynchronous stream of dictionaries, each representing a directory entry with its attributes.
    /// </returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server fails the search.</exception>
    public async IAsyncEnumerable<IDictionary<string, object?>> RetrieveAsync(
        string ldapFilter,
        string[]? attributesToLoad,
        string baseDn,
        SearchScope scope,
        bool showDeleted = false,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (SearchEntry entry in SearchAsync(baseDn, ldapFilter, scope, attributesToLoad, showDeleted, cancellationToken)
            .ConfigureAwait(false))
        {
            QuickDictionary result = new QuickDictionary(entry.Attributes.Count, StringComparer.OrdinalIgnoreCase);
            List<string>? partialAttributes = null;

            foreach (KeyValuePair<string, byte[][]> attribute in entry.Attributes)
            {
                int rangeIndex = attribute.Key.IndexOf(RangeOption, StringComparison.OrdinalIgnoreCase);

                if (rangeIndex > 0)
                {
                    partialAttributes ??= [];
                    partialAttributes.Add(attribute.Key[..rangeIndex]);
                    continue;
                }

                if (attribute.Value.Length == 0 && partialAttributes is not null && partialAttributes.Contains(attribute.Key, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                result[attribute.Key] = Decode(attribute.Key, attribute.Value);
            }

            if (partialAttributes is not null)
            {
                foreach (string attributeName in partialAttributes)
                {
                    List<byte[]> values = await RetrieveCollectionBytesAsync(entry.DistinguishedName, attributeName, cancellationToken)
                        .ConfigureAwait(false);

                    result[attributeName] = Decode(attributeName, values.ToArray());
                }
            }

            yield return result;
        }
    }

    /// <summary>
    /// Asynchronously retrieves every value of a multi-valued attribute using range retrieval,
    /// however many values the server returns per request.
    /// </summary>
    /// <param name="baseDn">The distinguished name of the object.</param>
    /// <param name="attribute">The attribute name to retrieve.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>A list with one decoded element per value.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server fails a request.</exception>
    public async Task<List<object?>> RetrieveCollectionAttributeAsync(
        string baseDn,
        string attribute,
        CancellationToken cancellationToken = default)
    {
        List<byte[]> values = await RetrieveCollectionBytesAsync(baseDn, attribute, cancellationToken).ConfigureAwait(false);
        List<object?> results = new List<object?>(values.Count);

        foreach (byte[] value in values)
        {
            object? decoded = Decode(attribute, [value]);

            results.Add(decoded is object?[] { Length: 1 } single ? single[0] : decoded);
        }

        return results;
    }

    /// <summary>
    /// Asynchronously retrieves every value of a multi-valued attribute as bytes using range retrieval.
    /// </summary>
    /// <param name="baseDn">The distinguished name of the object.</param>
    /// <param name="attribute">The attribute name to retrieve.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>The values in the order the server returned them.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server fails a request.</exception>
    public async Task<List<byte[]>> RetrieveCollectionBytesAsync(
        string baseDn,
        string attribute,
        CancellationToken cancellationToken = default)
    {
        ILdapClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);
        List<byte[]> results = new List<byte[]>();

        bool moreData = true;

        while (moreData)
        {
            string rangeAttribute = string.Create(
                CultureInfo.InvariantCulture, $"{attribute}{RangeOption}{results.Count}-*");

            SearchQuery query = new SearchQuery(
                baseDn,
                AnyObjectFilter,
                SearchScope.Base,
                [rangeAttribute],
                0,
                false,
                SecurityDescriptor.GetSearchFlags([attribute], SecurityDescriptorParts));
            SearchPage page = await client.SearchAsync(query, null, cancellationToken).ConfigureAwait(false);

            moreData = false;

            if (page.Entries.Count == 0)
            {
                break;
            }

            foreach (KeyValuePair<string, byte[][]> returned in page.Entries[0].Attributes)
            {
                if (returned.Value.Length == 0)
                {
                    continue;
                }

                results.AddRange(returned.Value);

                int rangeIndex = returned.Key.IndexOf(RangeOption, StringComparison.OrdinalIgnoreCase);

                moreData = rangeIndex > 0 && !returned.Key.EndsWith('*');
            }
        }

        return results;
    }

    /// <summary>
    /// Asynchronously applies changes to the attributes of one object as a single operation.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to modify.</param>
    /// <param name="changes">The changes to apply.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the modification.</param>
    /// <returns>A task that completes when the changes are applied.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server refuses the modification.</exception>
    public async Task ModifyAsync(
        string distinguishedName,
        IReadOnlyList<AttributeChange> changes,
        CancellationToken cancellationToken = default)
    {
        ILdapClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        await client.ModifyAsync(distinguishedName, changes, cancellationToken).ConfigureAwait(false);

        _logger.LogDebug(
            "Modified {Count} attribute(s) on {DN}: {Attributes}",
            changes.Count, distinguishedName, string.Join(", ", changes.Select(change => $"{change.Name} ({change.Operation})")));
    }

    /// <summary>
    /// Asynchronously creates a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the new object.</param>
    /// <param name="attributes">The attributes of the new object.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the creation.</param>
    /// <returns>A task that completes when the object exists.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server refuses the creation.</exception>
    public async Task AddAsync(
        string distinguishedName,
        IReadOnlyList<AttributeChange> attributes,
        CancellationToken cancellationToken = default)
    {
        ILdapClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        await client.AddAsync(distinguishedName, attributes, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Created object: {DN}", distinguishedName);
    }

    /// <summary>
    /// Asynchronously deletes a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to delete.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the deletion.</param>
    /// <returns>A task that completes when the object is deleted.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the server refuses the deletion.</exception>
    public async Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken = default)
    {
        ILdapClient client = await GetClientAsync(cancellationToken).ConfigureAwait(false);

        await client.DeleteAsync(distinguishedName, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Deleted object: {DN}", distinguishedName);
    }

    /// <summary>
    /// Asynchronously attempts to replace the values of an attribute on a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to modify.</param>
    /// <param name="attributeName">The name of the attribute to replace.</param>
    /// <param name="value">The new value, or a sequence of values, each text or bytes.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the modification.</param>
    /// <returns><c>true</c> if the modification succeeded; otherwise, <c>false</c>.</returns>
    public Task<bool> TryAttributeModificationReplaceAsync(
        string distinguishedName,
        string attributeName,
        object value,
        CancellationToken cancellationToken = default)
    {
        return TryModifyAttributeAsync(
            distinguishedName, attributeName, value, AttributeOperation.Replace, cancellationToken);
    }

    /// <summary>
    /// Asynchronously attempts to add a value to an attribute on a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to modify.</param>
    /// <param name="attributeName">The name of the attribute to add to.</param>
    /// <param name="value">The value to add, or a sequence of values, each text or bytes.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the modification.</param>
    /// <returns><c>true</c> if the modification succeeded; otherwise, <c>false</c>.</returns>
    public Task<bool> TryAttributeModificationAddAsync(
        string distinguishedName,
        string attributeName,
        object value,
        CancellationToken cancellationToken = default)
    {
        return TryModifyAttributeAsync(
            distinguishedName, attributeName, value, AttributeOperation.Add, cancellationToken);
    }

    /// <summary>
    /// Asynchronously attempts to delete a value from an attribute on a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to modify.</param>
    /// <param name="attributeName">The name of the attribute to delete from.</param>
    /// <param name="value">The value to remove, or a sequence of values, each text or bytes.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the modification.</param>
    /// <returns><c>true</c> if the modification succeeded; otherwise, <c>false</c>.</returns>
    public Task<bool> TryAttributeModificationDeleteAsync(
        string distinguishedName,
        string attributeName,
        object value,
        CancellationToken cancellationToken = default)
    {
        return TryModifyAttributeAsync(
            distinguishedName, attributeName, value, AttributeOperation.Delete, cancellationToken);
    }

    /// <summary>
    /// Asynchronously attempts to create a new directory object with the specified attributes.
    /// </summary>
    /// <param name="distinguishedName">The DN of the new object.</param>
    /// <param name="attributes">
    /// The attributes to set on the new object; each value is text, bytes, or a sequence of those.
    /// </param>
    /// <param name="cancellationToken">A token to signal cancellation of the creation.</param>
    /// <returns><c>true</c> if the object was created successfully; otherwise, <c>false</c>.</returns>
    public async Task<bool> TryAddRequestAsync(
        string distinguishedName,
        IDictionary<string, object> attributes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        try
        {
            List<AttributeChange> changes = new List<AttributeChange>(attributes.Count);

            foreach (KeyValuePair<string, object> attribute in attributes)
            {
                changes.Add(new AttributeChange(attribute.Key, AttributeOperation.Add, ToValues(attribute.Value)));
            }

            await AddAsync(distinguishedName, changes, cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (DirectoryRequestException ex)
        {
            _logger.LogError(ex, "Failed to create object: {DN}", distinguishedName);
            return false;
        }
    }

    /// <summary>
    /// Asynchronously validates whether the supplied credentials are accepted by the directory, by
    /// binding a separate session with them.
    /// </summary>
    /// <param name="username">The username to validate.</param>
    /// <param name="password">The password to validate.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns><c>true</c> if the credentials are valid; otherwise, <c>false</c>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no domain controller is configured.</exception>
    public async Task<bool> IsValidCredentialAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        ILdapClient client = CreateClient();

        try
        {
            await client
                .ConnectAsync(CreateSettings(), new NetworkCredential(username, password), cancellationToken)
                .ConfigureAwait(false);

            return true;
        }
        catch (DirectoryRequestException)
        {
            return false;
        }
        finally
        {
            await client.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Creates a copy of this <see cref="Connection"/> with the same configuration and decoders
    /// and a session of its own.
    /// </summary>
    /// <returns>A new <see cref="Connection"/> instance with identical settings.</returns>
    public Connection Clone()
    {
        Connection clone = new Connection(_logger)
        {
            BaseSearchDn = BaseSearchDn,
            Port = Port,
            PageSize = PageSize,
            SecureSocketLayer = SecureSocketLayer,
            AuthenticationType = AuthenticationType,
            SearchScope = SearchScope,
            ReferralChasingOptions = ReferralChasingOptions,
            Timeout = Timeout,
            FullyQualifiedDnsHostName = FullyQualifiedDnsHostName,
            Vendor = Vendor,
            ClientFactory = ClientFactory,
            Username = Username,
            Password = Password,
            Decryptor = Decryptor,
            DefaultDecoder = DefaultDecoder,
            SecurityDescriptorParts = SecurityDescriptorParts
        };

        clone.DomainControllers.AddRange(DomainControllers);

        foreach (KeyValuePair<string, Func<byte[][], object?>> decoder in DecodersByName)
        {
            clone.DecodersByName[decoder.Key] = decoder.Value;
        }

        return clone;
    }

    /// <summary>
    /// Decodes every value of an attribute with the decoder registered for it, or with
    /// <see cref="DefaultDecoder"/> when none is.
    /// </summary>
    /// <param name="attributeName">The attribute name.</param>
    /// <param name="values">Every value of the attribute.</param>
    /// <returns>What is surfaced for the attribute, or <c>null</c> when it holds no value.</returns>
    public object? Decode(string attributeName, byte[][] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
        {
            return null;
        }

        return DecodersByName.TryGetValue(attributeName, out Func<byte[][], object?>? decoder)
            ? decoder(values)
            : DefaultDecoder(values);
    }

    /// <summary>
    /// Asynchronously closes the session.
    /// </summary>
    /// <returns>A task that completes when the session is closed.</returns>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        ILdapClient? client = _client;
        _client = null;

        if (client is not null)
        {
            await client.DisposeAsync().ConfigureAwait(false);
        }

        _openLock.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Closes the session.
    /// </summary>
    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    /// <summary>
    /// Returns the open session, opening it against the first domain controller when needed.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The bound LDAP client.</returns>
    private async Task<ILdapClient> GetClientAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_client is not null)
        {
            return _client;
        }

        await _openLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            if (_client is not null)
            {
                return _client;
            }

            LdapClientSettings settings = CreateSettings();
            LdapClientVendor vendor = ResolveVendor(Vendor);

            if (vendor == LdapClientVendor.Novell && !SecureSocketLayer)
            {
                _logger.LogWarning(
                    "The Novell LDAP client binds to {Server}:{Port} with a password over a connection that is not " +
                    "protected by TLS. Enable SecureSocketLayer.",
                    settings.Server, settings.Port);
            }

            ILdapClient client = CreateClient();

            try
            {
                await client.ConnectAsync(settings, DiscloseCredential(), cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await client.DisposeAsync().ConfigureAwait(false);
                throw;
            }

            _client = client;

            _logger.LogInformation(
                "LDAP connection established to {Server}:{Port} using the {Vendor} client.",
                settings.Server, settings.Port, vendor);

            return client;
        }
        finally
        {
            _openLock.Release();
        }
    }

    /// <summary>
    /// Creates the LDAP client for the configured vendor.
    /// </summary>
    /// <returns>A client that is not yet connected.</returns>
    private ILdapClient CreateClient()
    {
        LdapClientVendor vendor = ResolveVendor(Vendor);

        if (ClientFactory is not null)
        {
            return ClientFactory(vendor);
        }

        return vendor == LdapClientVendor.Novell ? new NovellLdapClient() : new MicrosoftLdapClient();
    }

    /// <summary>
    /// Builds the client settings addressing the first configured domain controller.
    /// </summary>
    /// <returns>The client settings.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no domain controller is configured.</exception>
    private LdapClientSettings CreateSettings()
    {
        string server = DomainControllers.FirstOrDefault()
            ?? throw new InvalidOperationException("No domain controllers configured.");

        return new LdapClientSettings(
            server, Port, SecureSocketLayer, AuthenticationType, ReferralChasingOptions, Timeout, FullyQualifiedDnsHostName);
    }

    /// <summary>
    /// Discloses the configured credential, held as plaintext or as Keyra ciphertext.
    /// </summary>
    /// <returns>The credential, or <c>null</c> when no user name and password are configured.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a credential is protected and no usable key is available.
    /// </exception>
    private NetworkCredential? DiscloseCredential()
    {
        if (Username is null || Password is null)
        {
            return null;
        }

        char[] usernameChars = Disclose(Username, "username");
        char[] passwordChars = Disclose(Password, "password");

        try
        {
            return new NetworkCredential(new string(usernameChars), new string(passwordChars));
        }
        finally
        {
            System.Array.Clear(usernameChars, 0, usernameChars.Length);
            System.Array.Clear(passwordChars, 0, passwordChars.Length);
        }
    }

    /// <summary>
    /// Discloses a credential held as plaintext or as Keyra ciphertext.
    /// </summary>
    /// <param name="secret">The configured credential.</param>
    /// <param name="name">The credential's name, used in the failure message.</param>
    /// <returns>The disclosed characters. The caller clears them once the bind has been attempted.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the credential is protected and no usable key is available.
    /// </exception>
    private char[] Disclose(Secret secret, string name)
    {
        Func<string, char[]>? decrypt = Decryptor is null ? null : Decryptor.Decrypt;

        if (!secret.TryGetValue(decrypt!, out char[] plaintext) || plaintext is null)
        {
            throw new InvalidOperationException(
                $"The LDAP {name} could not be disclosed. Check that the Keyra key is configured, and " +
                "that it is the key the credential was protected with.");
        }

        return plaintext;
    }

    /// <summary>
    /// Asynchronously attempts one change to one attribute of a directory object.
    /// </summary>
    /// <param name="distinguishedName">The DN of the object to modify.</param>
    /// <param name="attributeName">The attribute to change.</param>
    /// <param name="value">The value, or a sequence of values, each text or bytes.</param>
    /// <param name="operation">What the change does to the attribute.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the modification.</param>
    /// <returns><c>true</c> if the modification succeeded; otherwise, <c>false</c>.</returns>
    private async Task<bool> TryModifyAttributeAsync(
        string distinguishedName,
        string attributeName,
        object value,
        AttributeOperation operation,
        CancellationToken cancellationToken)
    {
        try
        {
            await ModifyAsync(
                distinguishedName,
                [new AttributeChange(attributeName, operation, ToValues(value))],
                cancellationToken).ConfigureAwait(false);

            return true;
        }
        catch (DirectoryRequestException ex)
        {
            _logger.LogError(ex, "Failed to modify attribute '{Attribute}' on {DN} ({Operation})",
                attributeName, distinguishedName, operation);
            return false;
        }
    }

    /// <summary>
    /// Normalizes a value handed to a write operation into the list of values sent to the server.
    /// </summary>
    /// <param name="value">Text, bytes, or a sequence of those.</param>
    /// <returns>The values, each a <see cref="string"/> or a <see cref="T:byte[]"/>.</returns>
    private static IReadOnlyList<object> ToValues(object? value)
    {
        switch (value)
        {
            case null:
                return [];

            case string text:
                return [text];

            case char[] characters:
                return [new string(characters)];

            case byte[] bytes:
                return [bytes];

            case System.Collections.IEnumerable sequence:
                List<object> values = [];

                foreach (object? element in sequence)
                {
                    if (element is null)
                    {
                        continue;
                    }

                    values.Add(element is byte[] or string
                        ? element
                        : Convert.ToString(element, CultureInfo.InvariantCulture) ?? string.Empty);
                }

                return values;

            default:
                return [Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty];
        }
    }

    #endregion
}
