using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Mapping;
using PenguinConverters.Syntra.Core.Types;
using PenguinConverters.Syntra.Provider.EntraID.Settings;
using PenguinConverters.Syntra.Provider.EntraID.Source;

namespace PenguinConverters.Syntra.Provider.EntraID;

/// <summary>
/// Entra ID (Azure AD) source provider that retrieves entities via the Microsoft Graph API.
/// Supports full synchronization by fetching all objects from the configured endpoint, and
/// delta synchronization using Graph delta tokens.
/// When a level below the endpoint is configured, the provider streams the objects of that level
/// - group members, application owners - instead of the objects the endpoint returns, each with
/// what the object it hangs off declared.
/// </summary>
public class Provider : Core.Source.Provider
{
    #region Constants

    /// <summary>
    /// The Graph property holding the unique identity of an object.
    /// </summary>
    public const string PropertyIdentity = "id";

    /// <summary>
    /// The OData annotation Graph sets on a delta response entry that has been removed.
    /// </summary>
    public const string PropertyRemoved = "@removed";

    /// <summary>
    /// The endpoint segment that turns a Graph query into a delta query.
    /// </summary>
    public const string DeltaSegment = "delta";

    /// <summary>
    /// The OData query parameter carrying the delta token of the previous run.
    /// </summary>
    public const string DeltaTokenParameter = "$deltatoken";

    /// <summary>
    /// The OData query parameter carrying the property projection.
    /// </summary>
    public const string SelectParameter = "$select";

    /// <summary>
    /// Number of entities buffered between the retrieval and the consumer reading them.
    /// </summary>
    private const int ChannelCapacity = 1024;

    #endregion

    #region Fields

    private Configuration? _configuration;
    private State _state = new();
    private Dictionary<string, object?> _requestedSettings = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
    private GraphClient? _graphClient;
    private string? _deltaLink;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the provider configuration.
    /// </summary>
    /// <inheritdoc />
    protected override object? SourceSettings => _configuration;

    internal Configuration? Configuration
    {
        get => _configuration;
        set => _configuration = value;
    }

    /// <summary>
    /// Gets or sets the Graph reader used for retrieval.
    /// Assigned by <see cref="ProviderBuilder"/> during construction.
    /// </summary>
    internal GraphClient? GraphClient
    {
        get => _graphClient;
        set => _graphClient = value;
    }

    /// <summary>
    /// Gets or sets the synchronization state.
    /// </summary>
    internal State State
    {
        get => _state;
        set => _state = value;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    public override async IAsyncEnumerable<IEntity> RetrieveAsync(
        IEnumerable<string> properties,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_configuration is null)
        {
            Logger.LogError("Entra ID provider configuration is not set.");
            yield break;
        }

        if (_graphClient is null)
        {
            HadErrors = true;
            Logger.LogError("Entra ID provider Graph client is not established.");
            yield break;
        }

        string endPoint = ResolveEndPoint(_configuration);
        string? deltaToken = ResolveDeltaToken(endPoint);

        string[] requestedProperties = properties as string[] ?? properties?.ToArray() ?? [];

        ValidateLevels();

        _requestedSettings = ResolveSourceProperties(requestedProperties);

        PrepareParameters(requestedProperties, deltaToken);

        Logger.LogInformation(
            "Starting {SyncType} retrieval of {Shape} from endpoint '{EndPoint}' for tenant '{TenantId}'.",
            _configuration.Delta ? "delta" : "full",
            _configuration.Children is { Length: > 0 } ? "nested objects" : "objects",
            endPoint,
            _configuration.TenantId);

        // Retrieval runs on its own task so that the levels below can be read concurrently
        // while the consumer drains what has already been resolved. The channel is bounded, so a
        // slow consumer throttles the retrieval instead of accumulating the whole result set.
        Channel<IEntity> channel = Channel.CreateBounded<IEntity>(
            new BoundedChannelOptions(ChannelCapacity)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.Wait
            });

        using CancellationTokenSource retrieval = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        Task producer = ProduceAsync(channel.Writer, retrieval.Token);

        try
        {
            await foreach (IEntity entity in channel.Reader
                .ReadAllAsync(cancellationToken)
                .ConfigureAwait(false))
            {
                yield return entity;
            }
        }
        finally
        {
            // A consumer that stops early leaves the retrieval blocked on a full channel;
            // cancelling releases it so the task can be awaited rather than abandoned.
            await retrieval.CancelAsync().ConfigureAwait(false);

            try
            {
                await producer.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        if (HadErrors)
        {
            RawMetadata = null;
            Logger.LogWarning("Errors occurred during retrieval; metadata not updated.");
            yield break;
        }

        // The delta link is issued on the last page of a delta response and carries the token
        // that scopes the next run. A full pass produces none, which resets the watermark.
        _state = new State
        {
            DeltaToken = ExtractDeltaToken(_deltaLink),
            EndPoint = endPoint
        };

        RawMetadata = SerializeState();

        Logger.LogInformation(
            "Entra ID retrieval completed. Delta token {State}.",
            _state.DeltaToken is null ? "not issued" : "stored");
    }

    /// <summary>
    /// Deserializes the raw configuration bytes and applies them to this provider.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when deserialization fails.</exception>
    internal void DeserializeAndApplyConfiguration()
    {
        _configuration = DeserializeConfiguration<Configuration>()
            ?? throw new InvalidOperationException("Failed to deserialize Entra ID provider configuration.");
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
    /// Discloses a configured secret on behalf of <see cref="ProviderBuilder"/>, which builds the
    /// Graph credential but has no access to the protected disclosure helper this provider
    /// inherits.
    /// </summary>
    /// <param name="secret">The configured secret, or <c>null</c> if the setting was omitted.</param>
    /// <param name="plaintext">
    /// When this method returns <c>true</c>, the disclosed characters. The caller owns the array
    /// and should clear it once the credential has been used.
    /// </param>
    /// <returns><c>true</c> if the value was disclosed; otherwise, <c>false</c>.</returns>
    internal bool TryDiscloseSecret(Secret? secret, out char[] plaintext)
    {
        return TryDisclose(secret, out plaintext);
    }

    /// <summary>
    /// Runs the retrieval, writing every entity it resolves into the channel.
    /// A failure aborts the retrieval but leaves the entities already produced valid: the error
    /// is recorded on <see cref="Core.Source.Provider.HadErrors"/> so the caller withholds the metadata update.
    /// </summary>
    /// <param name="writer">The channel the entities are written to.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>A task that completes when the channel has been closed.</returns>
    private async Task ProduceAsync(ChannelWriter<IEntity> writer, CancellationToken cancellationToken)
    {
        try
        {
            await EnumerateAsync(writer, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            HadErrors = true;
            Logger.LogError(ex, "Entra ID retrieval failed.");
        }
        finally
        {
            writer.Complete();
        }
    }

    /// <summary>
    /// Enumerates the configured endpoint and resolves each object into the entities the
    /// consumer receives: the object itself, or the objects of the levels configured below it.
    /// </summary>
    /// <param name="writer">The channel the entities are written to.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>A task that completes when the endpoint has been exhausted.</returns>
    private async Task EnumerateAsync(ChannelWriter<IEntity> writer, CancellationToken cancellationToken)
    {
        Configuration configuration = _configuration!;
        Configuration[] children = configuration.Children ?? [];

        using SemaphoreSlim throttle = new SemaphoreSlim(Math.Max(1, configuration.MaxDegreeOfParallelism));

        List<Task> pending = [];

        await foreach (GraphPage page in _graphClient!
            .ReadAsync(BuildRequestUri(configuration), configuration.HttpHeaders, cancellationToken)
            .ConfigureAwait(false))
        {
            if (page.DeltaLink is not null)
            {
                _deltaLink = page.DeltaLink;
            }

            foreach (IDictionary<string, object?> attributes in page.Entries)
            {
                Entity entity = CreateEntity(attributes);
                Dictionary<string, object?> declared = Declare(configuration.Properties, attributes, null);

                if (children.Length == 0)
                {
                    await writer.WriteAsync(Compose(entity, declared), cancellationToken).ConfigureAwait(false);
                    continue;
                }

                foreach (Configuration child in children)
                {
                    // The objects of the level ride along on the object itself, as "members@delta"
                    // does on a delta response, so there is nothing further to request.
                    if (!string.IsNullOrEmpty(child.Property))
                    {
                        foreach (Entity nested in ReadNestedProperty(entity, child.Property))
                        {
                            await writer
                                .WriteAsync(Compose(nested, Declare(child.Properties, nested.Properties, declared)), cancellationToken)
                                .ConfigureAwait(false);
                        }

                        continue;
                    }

                    if (configuration.Delta)
                    {
                        // A delta pass over a level that is requested rather than carried as a
                        // property observes only the disappearance of the object above it: Graph
                        // reports the object as removed, and everything hanging off it goes with
                        // it. Changes to single objects of the level need the property form.
                        if (entity.State == EntityState.Deleted)
                        {
                            await writer.WriteAsync(Compose(entity, declared), cancellationToken).ConfigureAwait(false);
                        }

                        continue;
                    }

                    // A full pass has to request the level for every object. Those reads are
                    // independent, so they overlap up to MaxDegreeOfParallelism rather than
                    // stalling the enumeration one object at a time. The gate is taken here rather
                    // than inside the read, so that the enumeration itself pauses once the reads
                    // are saturated instead of queueing a task per object ahead of them.
                    await throttle.WaitAsync(cancellationToken).ConfigureAwait(false);

                    pending.Add(ResolveChildAsync(entity, child, declared, throttle, writer, cancellationToken));
                }
            }

            // ResolveChildAsync reports its own failures, so a completed task holds nothing left
            // to observe and dropping it keeps the list from growing with the result set.
            pending.RemoveAll(task => task.IsCompleted);
        }

        await Task.WhenAll(pending).ConfigureAwait(false);
    }

    /// <summary>
    /// Requests one level below a single object and writes every object it returns to the
    /// channel, with what the object above and the level itself declare.
    /// </summary>
    /// <param name="parent">The object the level hangs off.</param>
    /// <param name="child">The level.</param>
    /// <param name="declared">What the object above declared, which is all the level may refer to.</param>
    /// <param name="throttle">
    /// The gate bounding how many of these reads run at once. It is entered by the caller and
    /// released here, so that the enumeration blocks rather than queueing reads ahead of it.
    /// </param>
    /// <param name="writer">The channel the entities are written to.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the read.</param>
    /// <returns>A task that completes when the level has been read.</returns>
    private async Task ResolveChildAsync(
        Entity parent,
        Configuration child,
        Dictionary<string, object?> declared,
        SemaphoreSlim throttle,
        ChannelWriter<IEntity> writer,
        CancellationToken cancellationToken)
    {
        try
        {
            string requestUri = BuildChildUri(_configuration!, child, declared);

            int resolved = 0;

            await foreach (GraphPage page in _graphClient!
                .ReadAsync(requestUri, child.HttpHeaders ?? _configuration!.HttpHeaders, cancellationToken)
                .ConfigureAwait(false))
            {
                foreach (IDictionary<string, object?> attributes in page.Entries)
                {
                    await writer
                        .WriteAsync(
                            Compose(CreateEntity(attributes), Declare(child.Properties, attributes, declared)),
                            cancellationToken)
                        .ConfigureAwait(false);

                    resolved++;
                }
            }

            Logger.LogTrace(
                "Read {Count} object(s) of '{EndPoint}' for '{Identifier}'.",
                resolved, child.EndPoint, parent.Identifier);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            // The retry handler has already exhausted its attempts by the time a failure reaches
            // here, so this object is given up on and the rest of the pass continues.
            HadErrors = true;
            Logger.LogError(
                ex,
                "Failed to read '{EndPoint}' for '{Identifier}'.",
                child.EndPoint, parent.Identifier);
        }
        finally
        {
            throttle.Release();
        }
    }

    /// <summary>
    /// Projects a Graph object onto an <see cref="Entity"/> and classifies it.
    /// </summary>
    /// <param name="attributes">The properties of a single Graph object.</param>
    /// <returns>The entity representing the object.</returns>
    private static Entity CreateEntity(IDictionary<string, object?> attributes)
    {
        attributes.TryGetValue(PropertyIdentity, out object? identity);

        // Consumers act on the state, so every entity leaves here classified. Graph annotates a
        // delta entry it has removed; everything else is an object that is present, which the
        // consumer reconciles against what it already holds.
        return new Entity(identity?.ToString(), attributes)
        {
            State = attributes.ContainsKey(PropertyRemoved) ? EntityState.Deleted : EntityState.Updated
        };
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
    /// Reads the objects carried by a multi-valued property of an object, which is how a delta
    /// response reports the changes of a relationship. A value that is not an object is held
    /// under the name of the property.
    /// </summary>
    /// <param name="entity">The object holding the property.</param>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>The objects the property carries.</returns>
    private static IEnumerable<Entity> ReadNestedProperty(Entity entity, string propertyName)
    {
        object? value = entity[propertyName];

        if (value is null)
        {
            yield break;
        }

        string text = value.ToString() ?? string.Empty;

        if (text.Length == 0 || (text[0] != '[' && text[0] != '{'))
        {
            yield return new Entity(null, new QuickDictionary(StringComparer.OrdinalIgnoreCase) { [propertyName] = value });
            yield break;
        }

        using JsonDocument document = JsonDocument.Parse(text);

        IEnumerable<JsonElement> elements = document.RootElement.ValueKind == JsonValueKind.Array
            ? document.RootElement.EnumerateArray().ToArray()
            : [document.RootElement];

        foreach (JsonElement element in elements)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (IDictionary<string, object?> attributes in GraphClient.ParseEntries(element.GetRawText()))
                {
                    yield return CreateEntity(attributes);
                }
            }
            else
            {
                yield return new Entity(null, new QuickDictionary(StringComparer.OrdinalIgnoreCase)
                {
                    [propertyName] = element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText()
                });
            }
        }
    }

    /// <summary>
    /// Checks the levels before anything is read: a level below the endpoint names where its
    /// objects come from, its address uses only what the endpoint declares, and every setting of
    /// the connector a placeholder names exists.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when a level is not configured consistently.</exception>
    private void ValidateLevels()
    {
        Configuration configuration = _configuration!;

        HashSet<string> declared = new HashSet<string>(
            configuration.Properties?.Keys ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

        IEnumerable<KeyValuePair<string, object>> declarations = configuration.Properties ?? [];

        foreach (Configuration child in configuration.Children ?? [])
        {
            if (string.IsNullOrEmpty(child.Property) && string.IsNullOrEmpty(child.EndPoint))
            {
                throw new InvalidOperationException("A child level names neither an EndPoint nor a Property to read its objects from.");
            }

            if (child.Children is { Length: > 0 })
            {
                throw new InvalidOperationException("The Entra ID provider reads one level below its endpoint; a child level cannot carry children of its own.");
            }

            IEnumerable<string?> address = [child.EndPoint];

            if (child.Parameters is not null)
            {
                address = address.Concat(child.Parameters.Values.Select(value => value as string));
            }

            foreach (string name in address.SelectMany(Template.GetPlaceholders))
            {
                if (!declared.Contains(name) && !Template.TryReadScope(name, Template.SourceScope, out _))
                {
                    throw new InvalidOperationException(
                        $"Placeholder '{Template.Prefix}{name}{Template.Suffix}' of level '{child.EndPoint}' names nothing the endpoint declared under Properties.");
                }
            }

            ResolveSourceProperties(address.SelectMany(Template.GetPlaceholders));

            declarations = declarations.Concat(child.Properties ?? []);
        }

        ResolveSourceProperties(declarations.SelectMany(declaration => Template.GetPlaceholders(declaration.Value as string)));
    }

    /// <summary>
    /// Applies the property projection and the delta token to the configured query parameters.
    /// </summary>
    /// <remarks>
    /// What a level loads follows from what refers to it. The level that is streamed loads what
    /// the consumer asked for; the endpoint above a child level is only passed through, so it
    /// loads what its declarations are made from and the properties its children read.
    /// <see cref="Configuration.PropertiesToLoad"/> replaces that list for the level it is set on.
    /// </remarks>
    /// <param name="properties">The property names the consumer asked for.</param>
    /// <param name="deltaToken">The delta token of the previous run, or <c>null</c>.</param>
    private void PrepareParameters(IEnumerable<string> properties, string? deltaToken)
    {
        Configuration configuration = _configuration!;
        Configuration[] children = configuration.Children ?? [];

        HashSet<string> declaredNames = new HashSet<string>(
            (configuration.Properties?.Keys ?? Enumerable.Empty<string>())
                .Concat(children.SelectMany(child => child.Properties?.Keys ?? Enumerable.Empty<string>())),
            StringComparer.OrdinalIgnoreCase);

        string[] requested = (properties as string[] ?? properties.ToArray())
            .Where(name => !Template.IsScoped(name) && !declaredNames.Contains(name) && !name.StartsWith('@') && name != PenguinConverters.Syntra.Core.Source.PropertySelection.All)
            .ToArray();

        string[] derived = (children.Length == 0 ? requested : [])
            .Concat(Template.GetReferencedProperties(configuration.Properties))
            .Concat(children
                .Where(child => !string.IsNullOrEmpty(child.Property))
                .Select(child => child.Property!.Split('@')[0]))
            .Where(name => name.Length > 0 && !name.StartsWith('@'))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        // The projection a delta query was opened with is encoded inside the delta token, so a
        // recurring delta query must carry the token alone: repeating $select is rejected.
        if (!string.IsNullOrEmpty(deltaToken))
        {
            configuration.AddParameter(DeltaTokenParameter, deltaToken);
            configuration.Parameters?.Remove(SelectParameter);
        }
        else if (configuration.Delta || configuration.PropertiesToLoad is not null || children.Length > 0)
        {
            string[] selected = SelectProperties(derived, configuration.PropertiesToLoad, configuration.PropertiesToIgnore);

            if (selected.Length > 0)
            {
                configuration.AddParameter(SelectParameter, string.Join(",", selected), false);
            }
        }

        foreach (Configuration child in children.Where(child => !string.IsNullOrEmpty(child.EndPoint)))
        {
            string[] selected = SelectProperties(
                requested.Concat(Template.GetReferencedProperties(child.Properties)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                child.PropertiesToLoad,
                child.PropertiesToIgnore);

            if (selected.Length > 0)
            {
                child.AddParameter(SelectParameter, string.Join(",", selected), false);
            }
        }

        Logger.LogTrace(
            "Retrieval parameters: {Parameters}",
            JsonSerializer.Serialize(configuration.Parameters));
    }

    /// <summary>
    /// Determines the property projection: the configured list when there is one, otherwise the
    /// properties the consumer asked for less those the configuration withholds.
    /// </summary>
    /// <param name="properties">The property names the consumer asked for.</param>
    /// <param name="propertiesToLoad">The configured projection, or <c>null</c>.</param>
    /// <param name="propertiesToIgnore">The properties to withhold, or <c>null</c>.</param>
    /// <returns>The properties to project.</returns>
    private static string[] SelectProperties(
        string[] properties,
        string[]? propertiesToLoad,
        string[]? propertiesToIgnore)
    {
        if (propertiesToLoad is not null)
        {
            return propertiesToLoad;
        }

        if (propertiesToIgnore is null)
        {
            return properties;
        }

        return properties
            .Where(property => !propertiesToIgnore.Contains(property, StringComparer.OrdinalIgnoreCase))
            .ToArray();
    }

    /// <summary>
    /// Builds the URL of the configured endpoint, appending the delta segment for a delta pass.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <returns>The absolute request URL.</returns>
    private static string BuildRequestUri(Configuration configuration)
    {
        StringBuilder builder = new StringBuilder()
            .Append(TrimSlashes(configuration.BaseUrl))
            .Append('/')
            .Append(TrimSlashes(ResolveEndPoint(configuration)));

        if (configuration.Delta)
        {
            builder.Append('/').Append(DeltaSegment);
        }

        return AppendQuery(builder, configuration.Parameters).ToString();
    }

    /// <summary>
    /// Builds the URL of a level requested for a single object: the endpoint of the level,
    /// relative to the service root, with its placeholders filled from what the object declared.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="child">The level.</param>
    /// <param name="declared">What the object above declared.</param>
    /// <returns>The absolute request URL.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a placeholder names nothing the object declared.
    /// </exception>
    private string BuildChildUri(Configuration configuration, Configuration child, Dictionary<string, object?> declared)
    {
        bool Resolve(string name, out object? value)
        {
            if (declared.TryGetValue(name, out value)
                || (Template.TryReadScope(name, Template.SourceScope, out string scoped) && TryResolveSource(scoped, out value)))
            {
                return true;
            }

            throw new InvalidOperationException(
                $"Placeholder '{Template.Prefix}{name}{Template.Suffix}' of level '{child.EndPoint}' names nothing the endpoint declared under Properties.");
        }

        StringBuilder builder = new StringBuilder()
            .Append(TrimSlashes(configuration.BaseUrl))
            .Append('/')
            .Append(TrimSlashes(Template.Render(child.EndPoint!, Resolve, Template.EncodePath)));

        if (child.Parameters is null)
        {
            return builder.ToString();
        }

        SortedList<string, object> parameters = new SortedList<string, object>(child.Parameters.Comparer);

        foreach (KeyValuePair<string, object> parameter in child.Parameters)
        {
            parameters.Add(parameter.Key, parameter.Value is string text ? Template.Render(text, Resolve) : parameter.Value);
        }

        return AppendQuery(builder, parameters).ToString();
    }

    /// <summary>
    /// Appends the OData query parameters to a URL under construction.
    /// </summary>
    /// <remarks>
    /// Names are escaped along with values, which turns a leading <c>$</c> into <c>%24</c>. The
    /// Kiota parameter-name decoding handler restores it on the way out, so a configuration is
    /// free to carry any parameter name without the escaping corrupting an OData system query
    /// option.
    /// </remarks>
    /// <param name="builder">The URL under construction.</param>
    /// <param name="parameters">The parameters to append, or <c>null</c>.</param>
    /// <returns>The URL under construction.</returns>
    private static StringBuilder AppendQuery(StringBuilder builder, SortedList<string, object>? parameters)
    {
        if (parameters is null || parameters.Count == 0)
        {
            return builder;
        }

        char separator = '?';

        foreach (KeyValuePair<string, object> parameter in parameters)
        {
            string? value = parameter.Value?.ToString();

            if (value is null)
            {
                continue;
            }

            builder
                .Append(separator)
                .Append(Uri.EscapeDataString(parameter.Key))
                .Append('=')
                .Append(Uri.EscapeDataString(value));

            separator = '&';
        }

        return builder;
    }

    /// <summary>
    /// Returns the configured endpoint, falling back to the directory object collection.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <returns>The endpoint path.</returns>
    private static string ResolveEndPoint(Configuration configuration)
    {
        return string.IsNullOrWhiteSpace(configuration.EndPoint)
            ? Source.Configuration.DefaultEndPoint
            : configuration.EndPoint;
    }

    /// <summary>
    /// Returns the delta token that scopes this run, or <c>null</c> when the run is a full pass.
    /// </summary>
    /// <remarks>
    /// A token belongs to the endpoint that issued it, so one recorded against a different
    /// endpoint is discarded rather than replayed: Graph would answer it with an error, whereas
    /// discarding it produces a full pass that re-establishes the watermark.
    /// </remarks>
    /// <param name="endPoint">The endpoint this run reads.</param>
    /// <returns>The delta token, or <c>null</c>.</returns>
    private string? ResolveDeltaToken(string endPoint)
    {
        if (!_configuration!.Delta || string.IsNullOrEmpty(_state.DeltaToken))
        {
            return null;
        }

        if (_state.EndPoint is not null
            && !string.Equals(_state.EndPoint, endPoint, StringComparison.OrdinalIgnoreCase))
        {
            Logger.LogInformation(
                "The stored delta token was issued for endpoint '{Previous}', not '{Current}'. "
                + "It does not carry over, so this retrieval performs a full pass.",
                _state.EndPoint, endPoint);

            return null;
        }

        return _state.DeltaToken;
    }

    /// <summary>
    /// Extracts the delta token from the <c>@odata.deltaLink</c> of a completed delta response.
    /// </summary>
    /// <param name="deltaLink">The delta link, or <c>null</c>.</param>
    /// <returns>The delta token, or <c>null</c> when the link carries none.</returns>
    private static string? ExtractDeltaToken(string? deltaLink)
    {
        if (string.IsNullOrEmpty(deltaLink))
        {
            return null;
        }

        int query = deltaLink.IndexOf('?');

        if (query < 0)
        {
            return null;
        }

        foreach (string parameter in deltaLink[(query + 1)..].Split('&'))
        {
            int assignment = parameter.IndexOf('=');

            if (assignment < 0)
            {
                continue;
            }

            if (string.Equals(
                Uri.UnescapeDataString(parameter[..assignment]),
                DeltaTokenParameter,
                StringComparison.OrdinalIgnoreCase))
            {
                return Uri.UnescapeDataString(parameter[(assignment + 1)..]);
            }
        }

        return null;
    }

    /// <summary>
    /// Removes leading and trailing slashes so that URL segments join without doubling them.
    /// </summary>
    /// <param name="segment">The segment to trim.</param>
    /// <returns>The trimmed segment.</returns>
    private static string TrimSlashes(string segment)
    {
        return segment.Trim('/');
    }

    /// <summary>
    /// Serializes the current synchronization state to a byte array.
    /// </summary>
    /// <returns>The serialized state.</returns>
    private byte[] SerializeState()
    {
        return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_state));
    }

    #endregion
}
