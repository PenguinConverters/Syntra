using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.Consumer.ActiveDirectory.Target;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Mapping;
using PenguinConverters.Syntra.Core.Source;

namespace PenguinConverters.Syntra.Consumer.ActiveDirectory;

/// <summary>
/// Active Directory consumer that writes source entities to the directory via LDAP.
/// </summary>
/// <remarks>
/// Each entity is matched to one directory object through the single-valued primary key
/// attributes, combined with the configured filter below the configured base DN. A missing object
/// is created, an existing one has its attributes brought in line, and an object the source
/// reports as deleted is removed when object deletion is enabled.
/// When a multi-valued attribute is a primary key, each entity is one value of that attribute on
/// the matched object - one member of a group. A delta run adds or removes that value as the
/// entity arrives. A full run collects the values the source delivers and reconciles them when
/// the stream has ended: missing values are added, surplus values are removed, and the removal is
/// refused as a whole when it exceeds the threshold.
/// Nothing is reconciled unless the source stream ended without an error, because an incomplete
/// stream makes everything it did not deliver look surplus.
/// </remarks>
public partial class Consumer : Core.Target.Consumer, Core.Target.ISynchronizable, IAsyncDisposable
{
    #region Constants

    /// <summary>
    /// The distinguishedName attribute constant.
    /// </summary>
    public const string DistinguishedNameAttribute = "distinguishedName";

    /// <summary>
    /// The largest number of values sent in one modification.
    /// </summary>
    private const int ModificationBatchSize = 500;

    /// <summary>
    /// The LDAP result code Active Directory reports when a value being removed is not present.
    /// </summary>
    private const int UnwillingToPerform = 53;

    #endregion

    #region Fields

    private readonly Dictionary<string, string?> _filtersFound = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, HashSet<string>> _desiredValues = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _seenObjects = new(StringComparer.OrdinalIgnoreCase);
    private Configuration? _configuration;
    private Connection? _connection;
    private bool _streamCompleted;
    private int _created;
    private int _updated;
    private int _deleted;
    private int _valuesAdded;
    private int _valuesRemoved;
    private int _skipped;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the consumer configuration.
    /// </summary>
    internal Configuration? Configuration
    {
        get => _configuration;
        set => _configuration = value;
    }

    /// <summary>
    /// Gets or sets the LDAP connection the consumer writes through.
    /// Assigned by <see cref="ConsumerBuilder"/> during construction.
    /// </summary>
    internal Connection? Connection
    {
        get => _connection;
        set => _connection = value;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Deserializes the raw configuration bytes and applies them to this consumer.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when deserialization fails.</exception>
    internal void DeserializeAndApplyConfiguration()
    {
        _configuration = DeserializeConfiguration<Configuration>()
            ?? throw new InvalidOperationException("Failed to deserialize Active Directory consumer configuration.");
    }

    /// <inheritdoc />
    public override async Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);

        if (!ValidateConfiguration())
        {
            return;
        }

        Logger.LogInformation(
            "Starting Active Directory {SyncType} synchronization to BaseDN '{BaseDN}' with filter '{Filter}'.",
            _configuration!.Delta ? "delta" : "full",
            _configuration.BaseDN,
            _configuration.LdapFilter);

        try
        {
            await foreach (IEntity entity in provider
                .RetrieveAsync(GetSourceProperties(), cancellationToken)
                .ConfigureAwait(false))
            {
                await UpdateEntityAsync(entity, cancellationToken).ConfigureAwait(false);
            }

            _streamCompleted = true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            HadErrors = true;
            Logger.LogError(ex, "Active Directory synchronization to '{BaseDN}' failed.", _configuration.BaseDN);
            throw;
        }

        Logger.LogInformation(
            "Active Directory synchronization completed: {Created} object(s) created, {Updated} updated, {Deleted} deleted, " +
            "{Added} value(s) added, {Removed} value(s) removed, {Skipped} entity(ies) skipped.",
            _created, _updated, _deleted, _valuesAdded, _valuesRemoved, _skipped);
    }

    /// <summary>
    /// Asynchronously writes a single entity to Active Directory: finds the object the entity
    /// identifies, creates it when it is missing, brings its attributes in line when it exists,
    /// and applies or records the value of a multi-valued primary key.
    /// </summary>
    /// <remarks>
    /// A failure of the directory to accept the write is logged and recorded on
    /// <see cref="Core.Target.Consumer.HadErrors"/>; the remaining entities are still processed.
    /// </remarks>
    /// <param name="entity">The entity to synchronize to Active Directory.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the update.</param>
    /// <returns>A task that completes when the entity has been written to the directory.</returns>
    public async ValueTask UpdateEntityAsync(IEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (_configuration?.Properties is null || _connection is null)
        {
            return;
        }

        try
        {
            await WriteEntityAsync(entity, cancellationToken).ConfigureAwait(false);
        }
        catch (DirectoryRequestException ex)
        {
            HadErrors = true;
            Logger.LogError(ex, "Failed to write entity '{Identifier}' to Active Directory.", entity.Identifier);
        }
    }

    /// <inheritdoc />
    public override async Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default)
    {
        if (_configuration is null || _connection is null)
        {
            return;
        }

        bool reconcile = _configuration.KeepCompositeKeys ?? !_configuration.Delta;

        if (!reconcile || _configuration.Delta)
        {
            return;
        }

        if (!_streamCompleted || HadErrors || provider.HadErrors)
        {
            Logger.LogWarning(
                "Reconciliation of '{BaseDN}' was skipped because the synchronization did not complete without errors.",
                _configuration.BaseDN);

            return;
        }

        try
        {
            KeyValuePair<string, PropertyDefinition>? arrayKey = GetArrayKey();

            if (arrayKey.HasValue)
            {
                await ReconcileValuesAsync(GetAttributeName(arrayKey.Value), cancellationToken).ConfigureAwait(false);
            }
            else if (_configuration.DeleteObjects)
            {
                await ReconcileObjectsAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (DirectoryRequestException ex)
        {
            HadErrors = true;
            Logger.LogError(ex, "Reconciliation of '{BaseDN}' failed.", _configuration.BaseDN);
        }

        Logger.LogInformation(
            "Active Directory finalization completed for '{BaseDN}': {Added} value(s) added, {Removed} value(s) removed, {Deleted} object(s) deleted in total.",
            _configuration.BaseDN, _valuesAdded, _valuesRemoved, _deleted);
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
    /// Escapes a value for use in an LDAP search filter.
    /// </summary>
    /// <param name="value">The value to escape.</param>
    /// <returns>The value with every character that has a meaning in a filter escaped.</returns>
    internal static string EscapeFilterValue(string value)
    {
        StringBuilder builder = new StringBuilder(value.Length + 8);

        foreach (char character in value)
        {
            switch (character)
            {
                case '\\':
                    builder.Append(@"\5c");
                    break;
                case '*':
                    builder.Append(@"\2a");
                    break;
                case '(':
                    builder.Append(@"\28");
                    break;
                case ')':
                    builder.Append(@"\29");
                    break;
                case '\0':
                    builder.Append(@"\00");
                    break;
                default:
                    builder.Append(character);
                    break;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Renders a value template against an entity by replacing each <c>&lt;%property%&gt;</c>
    /// placeholder with the value of that property.
    /// </summary>
    /// <param name="template">The template.</param>
    /// <param name="entity">The entity supplying the values.</param>
    /// <param name="objectNamespace">The name of the synchronization, which <c>&lt;%Job:ObjectNamespace%&gt;</c> stands for.</param>
    /// <returns>
    /// The rendered text, or <c>null</c> when a placeholder names a property the entity lacks or
    /// holds no value for.
    /// </returns>
    internal static string? RenderTemplate(string template, IEntity entity, string? objectNamespace = null)
    {
        bool unresolved = false;

        string rendered = PlaceholderPattern().Replace(template, match =>
        {
            string? text = TryReadValue(entity, match.Groups[1].Value.Trim(), objectNamespace, out object? value)
                ? ToText(value is object?[] array ? array.FirstOrDefault() : value)
                : null;

            if (string.IsNullOrEmpty(text))
            {
                unresolved = true;
                return string.Empty;
            }

            return text;
        });

        return unresolved || rendered.Length == 0 ? null : rendered;
    }

    /// <summary>
    /// Reads the value a placeholder name stands for: a property of the entity, a path into a
    /// nested object of it, or the name of the synchronization.
    /// </summary>
    /// <param name="entity">The entity supplying the values.</param>
    /// <param name="name">The placeholder name.</param>
    /// <param name="objectNamespace">The name of the synchronization.</param>
    /// <param name="value">When this method returns <c>true</c>, the value.</param>
    /// <returns><c>true</c> when the name could be resolved.</returns>
    private static bool TryReadValue(IEntity entity, string name, string? objectNamespace, out object? value)
    {
        if (Template.TryReadScope(name, Template.JobScope, out string scoped))
        {
            value = objectNamespace;

            return string.Equals(scoped, nameof(Configuration.ObjectNamespace), StringComparison.OrdinalIgnoreCase);
        }

        return Template.TryResolve(entity.Properties, name, out value);
    }

    /// <summary>
    /// Matches one <c>&lt;%property%&gt;</c> placeholder of a value template.
    /// </summary>
    /// <returns>The placeholder pattern.</returns>
    [GeneratedRegex("<%(.+?)%>")]
    private static partial Regex PlaceholderPattern();

    /// <summary>
    /// Checks that the configuration carries everything a run needs.
    /// </summary>
    /// <returns><c>true</c> when the run can start; otherwise <c>false</c>, with the reason logged.</returns>
    private bool ValidateConfiguration()
    {
        string? problem = null;

        _configuration?.ApplyPrimaryKeys();

        if (_configuration is null)
            problem = "Active Directory consumer configuration is not set.";
        else if (_connection is null)
            problem = "Active Directory consumer requires both ServerName and BaseDN to be configured.";
        else if (_configuration.Properties is null || _configuration.Properties.Count == 0)
            problem = "Active Directory consumer requires at least one property definition.";
        else if (!_configuration.Properties.Any(property => property.Value is not null && property.Value.PrimaryKey && !property.Value.Array))
            problem = "Active Directory consumer requires at least one single-valued primary key property to find objects by.";
        else if (_configuration.Properties.Count(property => property.Value is not null && property.Value.PrimaryKey && property.Value.Array) > 1)
            problem = "Active Directory consumer supports one multi-valued primary key property only.";

        if (problem is null)
            return true;

        Logger.LogError("{Problem}", problem);
        HadErrors = true;
        return false;
    }

    /// <summary>
    /// Collects the source properties the configured value templates refer to.
    /// </summary>
    /// <returns>The source property names.</returns>
    private HashSet<string> GetSourceProperties()
    {
        HashSet<string> properties = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration!.Properties!)
        {
            string? template = property.Value?.Value;

            if (string.IsNullOrEmpty(template))
            {
                properties.Add(property.Key);
                continue;
            }

            foreach (Match match in PlaceholderPattern().Matches(template))
            {
                properties.Add(Template.GetRootProperty(match.Groups[1].Value.Trim()));
            }
        }

        if (!string.IsNullOrEmpty(_configuration.DistinguishedName))
        {
            foreach (Match match in PlaceholderPattern().Matches(_configuration.DistinguishedName))
            {
                properties.Add(Template.GetRootProperty(match.Groups[1].Value.Trim()));
            }
        }

        properties.RemoveWhere(name => Template.TryReadScope(name, Template.JobScope, out _));

        return properties;
    }

    /// <summary>
    /// Returns the multi-valued primary key property, if one is configured.
    /// </summary>
    /// <returns>The property, or <c>null</c> when every primary key is single-valued.</returns>
    private KeyValuePair<string, PropertyDefinition>? GetArrayKey()
    {
        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration!.Properties!)
        {
            if (property.Value is not null && property.Value.PrimaryKey && property.Value.Array)
            {
                return property;
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the directory attribute a property definition writes to.
    /// </summary>
    /// <param name="property">The configured property.</param>
    /// <returns>The attribute name.</returns>
    private static string GetAttributeName(KeyValuePair<string, PropertyDefinition> property)
    {
        return string.IsNullOrWhiteSpace(property.Value.Name) ? property.Key : property.Value.Name;
    }

    /// <summary>
    /// Renders the values a property definition yields for an entity.
    /// </summary>
    /// <param name="property">The configured property.</param>
    /// <param name="entity">The entity supplying the values.</param>
    /// <returns>
    /// The values, each text or the 16 bytes of a GUID; empty when the entity holds nothing for the property.
    /// </returns>
    private List<object> RenderValues(KeyValuePair<string, PropertyDefinition> property, IEntity entity)
    {
        List<string> texts = [];
        string? template = property.Value.Value;

        Match whole = template is null ? Match.Empty : PlaceholderPattern().Match(template);
        string? sourceName = string.IsNullOrEmpty(template)
            ? property.Key
            : whole.Success && whole.Length == template.Length ? whole.Groups[1].Value : null;

        if (sourceName is not null)
        {
            TryReadValue(entity, sourceName.Trim(), _configuration!.ObjectNamespace, out object? value);

            if (value is object?[] array)
            {
                foreach (object? element in property.Value.Array ? array : array.Take(1))
                {
                    string? text = ToText(element);

                    if (!string.IsNullOrEmpty(text))
                    {
                        texts.Add(text);
                    }
                }
            }
            else
            {
                string? text = ToText(value);

                if (!string.IsNullOrEmpty(text))
                {
                    texts.Add(text);
                }
            }
        }
        else
        {
            string? rendered = RenderTemplate(template!, entity, _configuration!.ObjectNamespace);

            if (rendered is not null)
            {
                texts.Add(rendered);
            }
        }

        List<object> values = new List<object>(texts.Count);

        foreach (string text in texts)
        {
            if (!property.Value.Guid)
            {
                values.Add(text);
            }
            else if (System.Guid.TryParse(text, out Guid guid))
            {
                values.Add(guid.ToByteArray());
            }
            else
            {
                Logger.LogWarning(
                    "The value '{Value}' of property '{Property}' is not a GUID and is not written.", text, property.Key);
            }
        }

        return values;
    }

    /// <summary>
    /// Converts a source value to the text written to the directory.
    /// </summary>
    /// <param name="value">The source value.</param>
    /// <returns>The text, or <c>null</c> when there is no value.</returns>
    private static string? ToText(object? value)
    {
        return value switch
        {
            null => null,
            string text => text,
            bool flag => flag ? "TRUE" : "FALSE",
            DateTime dateTime => dateTime.ToUniversalTime().ToString("yyyyMMddHHmmss'.0Z'", CultureInfo.InvariantCulture),
            DateTimeOffset dateTimeOffset => dateTimeOffset.UtcDateTime.ToString("yyyyMMddHHmmss'.0Z'", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture)
        };
    }

    /// <summary>
    /// Writes one entity to the directory.
    /// </summary>
    /// <param name="entity">The entity to write.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the entity has been written.</returns>
    private async Task WriteEntityAsync(IEntity entity, CancellationToken cancellationToken)
    {
        Dictionary<string, List<object>> rendered = new Dictionary<string, List<object>>(StringComparer.OrdinalIgnoreCase);
        StringBuilder filterBuilder = new StringBuilder("(&").Append(WrapFilter(_configuration!.LdapFilter));

        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration.Properties!)
        {
            if (property.Value is null)
            {
                continue;
            }

            List<object> values = RenderValues(property, entity);
            rendered[property.Key] = values;

            if (!property.Value.PrimaryKey || property.Value.Array)
            {
                continue;
            }

            if (values.Count == 0)
            {
                _skipped++;
                Logger.LogWarning(
                    "Entity '{Identifier}' holds no value for the primary key '{Property}' and is skipped.",
                    entity.Identifier, property.Key);

                return;
            }

            filterBuilder
                .Append('(')
                .Append(GetAttributeName(property))
                .Append('=')
                .Append(values[0] is byte[] bytes
                    ? string.Concat(bytes.Select(value => $@"\{value:x2}"))
                    : EscapeFilterValue((string)values[0]))
                .Append(')');
        }

        string filter = filterBuilder.Append(')').ToString();
        KeyValuePair<string, PropertyDefinition>? arrayKey = GetArrayKey();

        SearchEntry? existing = null;

        if (!_filtersFound.TryGetValue(filter, out string? distinguishedName))
        {
            List<SearchEntry> found = await FindAsync(filter, cancellationToken).ConfigureAwait(false);

            if (found.Count > 1)
            {
                HadErrors = true;
                _skipped++;
                Logger.LogError(
                    "The filter {Filter} matches {Count} objects. Entity '{Identifier}' is not written, because which " +
                    "object it belongs to is ambiguous.",
                    filter, found.Count, entity.Identifier);

                return;
            }

            existing = found.Count == 1 ? found[0] : null;
            distinguishedName = existing?.DistinguishedName;

            if (distinguishedName is null && entity.State != EntityState.Deleted && !arrayKey.HasValue && _configuration.Create)
            {
                distinguishedName = await CreateObjectAsync(entity, rendered, cancellationToken).ConfigureAwait(false);

                if (distinguishedName is null)
                {
                    return;
                }
            }

            _filtersFound[filter] = distinguishedName;
        }

        if (distinguishedName is null)
        {
            if (arrayKey.HasValue && entity.State != EntityState.Deleted)
            {
                _skipped++;
                Logger.LogWarning(
                    "No object matches {Filter}; the value of entity '{Identifier}' has no object to be written to.",
                    filter, entity.Identifier);
            }

            return;
        }

        if (arrayKey.HasValue)
        {
            await WriteValueAsync(
                distinguishedName, arrayKey.Value, rendered[arrayKey.Value.Key], entity.State, cancellationToken)
                .ConfigureAwait(false);

            return;
        }

        if (entity.State == EntityState.Deleted)
        {
            if (_configuration.DeleteObjects)
            {
                await _connection!.DeleteAsync(distinguishedName, cancellationToken).ConfigureAwait(false);
                _filtersFound[filter] = null;
                _deleted++;
            }

            return;
        }

        _seenObjects.Add(distinguishedName);

        if (existing is not null && _configuration.Update)
        {
            await UpdateObjectAsync(existing, rendered, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Searches for the objects a filter matches below the configured base DN.
    /// </summary>
    /// <param name="filter">The LDAP search filter.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>At most two matching entries, with the configured attributes as the server sent them.</returns>
    private async Task<List<SearchEntry>> FindAsync(string filter, CancellationToken cancellationToken)
    {
        HashSet<string> attributes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { DistinguishedNameAttribute };

        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration!.Properties!)
        {
            if (property.Value is not null && !(property.Value.PrimaryKey && property.Value.Array))
            {
                attributes.Add(GetAttributeName(property));
            }
        }

        if (_configuration.PropertiesToLoad is not null)
        {
            attributes.UnionWith(_configuration.PropertiesToLoad);
        }

        List<SearchEntry> found = new List<SearchEntry>(2);

        await foreach (SearchEntry entry in _connection!
            .SearchAsync(_configuration.BaseDN!, filter, _connection.SearchScope, attributes.ToArray(), false, cancellationToken)
            .ConfigureAwait(false))
        {
            found.Add(entry);

            if (found.Count > 1)
            {
                break;
            }
        }

        return found;
    }

    /// <summary>
    /// Creates the object an entity describes.
    /// </summary>
    /// <param name="entity">The entity.</param>
    /// <param name="rendered">The rendered values of every configured property.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The distinguished name of the new object, or <c>null</c> when it cannot be named.</returns>
    private async Task<string?> CreateObjectAsync(
        IEntity entity,
        Dictionary<string, List<object>> rendered,
        CancellationToken cancellationToken)
    {
        string? distinguishedName = null;

        if (!string.IsNullOrWhiteSpace(_configuration!.DistinguishedName))
        {
            distinguishedName = RenderTemplate(_configuration.DistinguishedName, entity);
        }
        else if (rendered.TryGetValue(DistinguishedNameAttribute, out List<object>? names) && names.Count > 0)
        {
            distinguishedName = names[0] as string;
        }

        if (string.IsNullOrWhiteSpace(distinguishedName))
        {
            HadErrors = true;
            _skipped++;
            Logger.LogError(
                "Entity '{Identifier}' matches no object and cannot be created: configure DistinguishedName with a " +
                "template the entity can fill.",
                entity.Identifier);

            return null;
        }

        List<AttributeChange> attributes = [];

        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration.Properties!)
        {
            if (property.Value is null
                || string.Equals(GetAttributeName(property), DistinguishedNameAttribute, StringComparison.OrdinalIgnoreCase)
                || rendered[property.Key].Count == 0)
            {
                continue;
            }

            attributes.Add(new AttributeChange(GetAttributeName(property), AttributeOperation.Add, rendered[property.Key]));
        }

        await _connection!.AddAsync(distinguishedName, attributes, cancellationToken).ConfigureAwait(false);
        _created++;

        return distinguishedName;
    }

    /// <summary>
    /// Replaces the attributes of an existing object whose values differ from what the entity renders.
    /// Primary keys, immutable attributes and attributes the entity holds no value for are left alone.
    /// </summary>
    /// <param name="existing">The object as the directory holds it.</param>
    /// <param name="rendered">The rendered values of every configured property.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the object is in line with the entity.</returns>
    private async Task UpdateObjectAsync(
        SearchEntry existing,
        Dictionary<string, List<object>> rendered,
        CancellationToken cancellationToken)
    {
        List<AttributeChange> changes = [];

        foreach (KeyValuePair<string, PropertyDefinition> property in _configuration!.Properties!)
        {
            if (property.Value is null || property.Value.PrimaryKey || property.Value.Immutable)
            {
                continue;
            }

            string attributeName = GetAttributeName(property);
            List<object> desired = rendered[property.Key];

            if (desired.Count == 0
                || string.Equals(attributeName, DistinguishedNameAttribute, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            existing.Attributes.TryGetValue(attributeName, out byte[][]? current);

            if (!SameValues(desired, current ?? []))
            {
                changes.Add(new AttributeChange(attributeName, AttributeOperation.Replace, desired));
            }
        }

        if (changes.Count == 0)
        {
            return;
        }

        await _connection!.ModifyAsync(existing.DistinguishedName, changes, cancellationToken).ConfigureAwait(false);
        _updated++;
    }

    /// <summary>
    /// Determines whether the values to write equal the values the directory holds, in any order.
    /// </summary>
    /// <param name="desired">The values to write, each text or bytes.</param>
    /// <param name="current">The values the directory holds, as bytes.</param>
    /// <returns><c>true</c> when both hold the same values.</returns>
    private static bool SameValues(List<object> desired, byte[][] current)
    {
        if (desired.Count != current.Length)
        {
            return false;
        }

        HashSet<string> currentValues = new HashSet<string>(StringComparer.Ordinal);

        foreach (byte[] value in current)
        {
            currentValues.Add(Convert.ToBase64String(value));
        }

        foreach (object value in desired)
        {
            byte[] bytes = value as byte[] ?? Encoding.UTF8.GetBytes((string)value);

            if (!currentValues.Contains(Convert.ToBase64String(bytes)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Applies the value an entity carries for the multi-valued primary key: a delta run adds or
    /// removes it at once, a full run records it for reconciliation.
    /// </summary>
    /// <param name="distinguishedName">The object holding the attribute.</param>
    /// <param name="arrayKey">The multi-valued primary key property.</param>
    /// <param name="values">The rendered values.</param>
    /// <param name="state">The state of the entity.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the value is applied or recorded.</returns>
    private async Task WriteValueAsync(
        string distinguishedName,
        KeyValuePair<string, PropertyDefinition> arrayKey,
        List<object> values,
        EntityState state,
        CancellationToken cancellationToken)
    {
        if (values.Count == 0)
        {
            _skipped++;
            Logger.LogWarning(
                "An entity for '{DN}' holds no value for '{Property}' and is skipped.", distinguishedName, arrayKey.Key);

            return;
        }

        string attributeName = GetAttributeName(arrayKey);

        if (!_configuration!.Delta)
        {
            if (!_desiredValues.TryGetValue(distinguishedName, out HashSet<string>? desired))
            {
                desired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                _desiredValues[distinguishedName] = desired;
            }

            if (state != EntityState.Deleted)
            {
                foreach (object value in values)
                {
                    desired.Add(ToKey(value));
                }
            }

            return;
        }

        if (state == EntityState.Deleted)
        {
            _valuesRemoved += await ModifyValuesAsync(
                distinguishedName, attributeName, values, AttributeOperation.Delete, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _valuesAdded += await ModifyValuesAsync(
                distinguishedName, attributeName, values, AttributeOperation.Add, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Returns the text a value of the multi-valued primary key is compared by.
    /// </summary>
    /// <param name="value">The value, text or bytes.</param>
    /// <returns>The text itself, or the Base64 form of bytes.</returns>
    private static string ToKey(object value)
    {
        return value as string ?? Convert.ToBase64String((byte[])value);
    }

    /// <summary>
    /// Adds values to or removes values from one attribute, in batches. A batch the directory
    /// refuses is repeated value by value, so that one value which is already present, or already
    /// gone, does not keep the others from being written.
    /// </summary>
    /// <param name="distinguishedName">The object holding the attribute.</param>
    /// <param name="attributeName">The attribute.</param>
    /// <param name="values">The values to add or remove.</param>
    /// <param name="operation">Whether the values are added or removed.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The number of values the directory accepted.</returns>
    private async Task<int> ModifyValuesAsync(
        string distinguishedName,
        string attributeName,
        IReadOnlyList<object> values,
        AttributeOperation operation,
        CancellationToken cancellationToken)
    {
        int applied = 0;

        for (int offset = 0; offset < values.Count; offset += ModificationBatchSize)
        {
            List<object> batch = values.Skip(offset).Take(ModificationBatchSize).ToList();

            try
            {
                await _connection!
                    .ModifyAsync(distinguishedName, [new AttributeChange(attributeName, operation, batch)], cancellationToken)
                    .ConfigureAwait(false);

                applied += batch.Count;
                continue;
            }
            catch (DirectoryRequestException) when (batch.Count > 1)
            {
                Logger.LogDebug(
                    "A batch of {Count} '{Attribute}' value(s) was refused for '{DN}'; repeating value by value.",
                    batch.Count, attributeName, distinguishedName);
            }
            catch (DirectoryRequestException ex) when (IsAlreadyInPlace(ex, operation))
            {
                continue;
            }

            foreach (object value in batch)
            {
                try
                {
                    await _connection!
                        .ModifyAsync(distinguishedName, [new AttributeChange(attributeName, operation, [value])], cancellationToken)
                        .ConfigureAwait(false);

                    applied++;
                }
                catch (DirectoryRequestException ex) when (IsAlreadyInPlace(ex, operation))
                {
                    Logger.LogTrace(
                        "The '{Attribute}' value '{Value}' of '{DN}' needs no {Operation}.",
                        attributeName, ToKey(value), distinguishedName, operation);
                }
                catch (DirectoryRequestException ex)
                {
                    HadErrors = true;
                    Logger.LogError(
                        ex, "Failed to {Operation} the '{Attribute}' value '{Value}' on '{DN}'.",
                        operation, attributeName, ToKey(value), distinguishedName);
                }
            }
        }

        return applied;
    }

    /// <summary>
    /// Determines whether the directory refused a change because the state it asks for is the
    /// state the directory is already in.
    /// </summary>
    /// <param name="exception">The refusal.</param>
    /// <param name="operation">The operation that was refused.</param>
    /// <returns><c>true</c> when a value being added is present or a value being removed is absent.</returns>
    private static bool IsAlreadyInPlace(DirectoryRequestException exception, AttributeOperation operation)
    {
        return operation switch
        {
            AttributeOperation.Add => exception.ResultCode is DirectoryRequestException.AttributeOrValueExists
                or DirectoryRequestException.EntryAlreadyExists,
            AttributeOperation.Delete => exception.ResultCode is DirectoryRequestException.NoSuchAttribute
                or UnwillingToPerform,
            _ => false
        };
    }

    /// <summary>
    /// Reconciles the multi-valued primary key attribute of every object in scope with the values
    /// the source delivered: missing values are added, then surplus values are removed unless
    /// their share exceeds the threshold.
    /// </summary>
    /// <param name="attributeName">The multi-valued attribute.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the attribute is reconciled.</returns>
    private async Task ReconcileValuesAsync(string attributeName, CancellationToken cancellationToken)
    {
        Logger.LogTrace("Reconciling '{Attribute}' below '{BaseDN}'...", attributeName, _configuration!.BaseDN);

        List<string> objects = [];

        await foreach (SearchEntry entry in _connection!
            .SearchAsync(
                _configuration.BaseDN!,
                WrapFilter(_configuration.LdapFilter),
                _connection.SearchScope,
                [DistinguishedNameAttribute],
                false,
                cancellationToken)
            .ConfigureAwait(false))
        {
            objects.Add(entry.DistinguishedName);
        }

        List<(string DistinguishedName, List<object> Values)> additions = [];
        List<(string DistinguishedName, List<object> Values)> removals = [];
        int existingCount = 0;
        int removalCount = 0;

        foreach (string distinguishedName in objects)
        {
            List<byte[]> current = await _connection
                .RetrieveCollectionBytesAsync(distinguishedName, attributeName, cancellationToken)
                .ConfigureAwait(false);

            HashSet<string> existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (byte[] value in current)
            {
                existing.Add(Encoding.UTF8.GetString(value));
            }

            existingCount += existing.Count;

            _desiredValues.TryGetValue(distinguishedName, out HashSet<string>? desired);
            desired ??= [];

            List<object> missing = desired.Where(value => !existing.Contains(value)).Cast<object>().ToList();
            List<object> surplus = existing.Where(value => !desired.Contains(value)).Cast<object>().ToList();

            if (missing.Count > 0)
            {
                additions.Add((distinguishedName, missing));
            }

            if (surplus.Count > 0)
            {
                removals.Add((distinguishedName, surplus));
                removalCount += surplus.Count;
            }
        }

        foreach ((string distinguishedName, List<object> values) in additions)
        {
            _valuesAdded += await ModifyValuesAsync(
                distinguishedName, attributeName, values, AttributeOperation.Add, cancellationToken).ConfigureAwait(false);
        }

        if (removalCount == 0 || !WithinThreshold(removalCount, existingCount, $"'{attributeName}' value(s)"))
        {
            return;
        }

        foreach ((string distinguishedName, List<object> values) in removals)
        {
            _valuesRemoved += await ModifyValuesAsync(
                distinguishedName, attributeName, values, AttributeOperation.Delete, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Deletes every object in scope that the source did not deliver, unless their share exceeds
    /// the threshold.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the objects are reconciled.</returns>
    private async Task ReconcileObjectsAsync(CancellationToken cancellationToken)
    {
        Logger.LogTrace("Reconciling objects below '{BaseDN}'...", _configuration!.BaseDN);

        List<string> surplus = [];
        int existingCount = 0;

        await foreach (SearchEntry entry in _connection!
            .SearchAsync(
                _configuration.BaseDN!,
                WrapFilter(_configuration.LdapFilter),
                _connection.SearchScope,
                [DistinguishedNameAttribute],
                false,
                cancellationToken)
            .ConfigureAwait(false))
        {
            existingCount++;

            if (!_seenObjects.Contains(entry.DistinguishedName))
            {
                surplus.Add(entry.DistinguishedName);
            }
        }

        if (surplus.Count == 0 || !WithinThreshold(surplus.Count, existingCount, "object(s)"))
        {
            return;
        }

        foreach (string distinguishedName in surplus)
        {
            try
            {
                await _connection.DeleteAsync(distinguishedName, cancellationToken).ConfigureAwait(false);
                _deleted++;
            }
            catch (DirectoryRequestException ex)
            {
                HadErrors = true;
                Logger.LogError(ex, "Failed to delete '{DN}'.", distinguishedName);
            }
        }
    }

    /// <summary>
    /// Checks a removal against the configured threshold, and records the run as failed when it
    /// would remove a larger share than allowed.
    /// </summary>
    /// <param name="removals">The number of values or objects to remove.</param>
    /// <param name="existing">The number of values or objects in scope.</param>
    /// <param name="what">What is being removed, named in the log.</param>
    /// <returns><c>true</c> when the removal may proceed.</returns>
    private bool WithinThreshold(int removals, int existing, string what)
    {
        int threshold = _configuration!.Thresholds?
            .FirstOrDefault(definition => string.Equals(
                definition.Operation, Configuration.DeleteOperation, StringComparison.OrdinalIgnoreCase))?.Percentage
            ?? _configuration.Threshold
            ?? Configuration.DefaultThreshold;

        double share = existing == 0 ? 100.0 : removals * 100.0 / existing;

        if (share <= threshold)
        {
            return true;
        }

        HadErrors = true;

        Logger.LogError(
            "Reconciliation of '{BaseDN}' was refused: {Removals} of {Existing} {What} in scope ({Share:F2}%) were not " +
            "delivered by the source, which exceeds the threshold of {Threshold}%. Nothing was removed.",
            _configuration.BaseDN, removals, existing, what, share, threshold);

        return false;
    }

    /// <summary>
    /// Encloses an LDAP filter in parentheses unless it already is a complete expression.
    /// </summary>
    /// <param name="ldapFilter">The configured filter.</param>
    /// <returns>The filter as a complete expression.</returns>
    private static string WrapFilter(string ldapFilter)
    {
        string trimmed = ldapFilter.Trim();

        return trimmed.StartsWith('(') ? trimmed : $"({trimmed})";
    }

    #endregion
}
