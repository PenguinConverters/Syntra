using System.Text;
using Microsoft.Extensions.Logging;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using PenguinConverters.Keyra;
using PenguinConverters.Syntra.Core.Settings;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Core.Target;
using PenguinConverters.Syntra.Lease;

namespace PenguinConverters.Syntra.Host.Console;

/// <summary>
/// Loads YAML configuration, creates provider and consumer instances, and runs synchronization.
/// Supports an optional SchemaDesigner mode for schema inference.
/// </summary>
public class Worker
{
    #region Constants

    /// <summary>
    /// The assembly name of the consumer that stands in for the target in schema designer mode.
    /// </summary>
    private const string SchemaDesignerType = "PenguinConverters.Syntra.Consumer.SchemaDesigner";

    #endregion

    #region Fields

    private readonly string _configurationPath;
    private readonly bool _schemaMode;
    private readonly ILogger _logger;
    private readonly IDataLeaseProvider _dataLeases;
    private readonly IReadOnlyDictionary<string, string?> _schemaSettings;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Worker"/> class.
    /// </summary>
    /// <param name="configurationPath">The path to the YAML configuration file.</param>
    /// <param name="schemaMode">Whether to run in SchemaDesigner mode.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="dataLeases">The store that holds the data each run leaves for the next one.</param>
    /// <param name="schemaSettings">
    /// The settings the command line gives the schema designer, by the name the designer reads
    /// them under; <c>null</c> for none.
    /// </param>
    public Worker(
        string configurationPath,
        bool schemaMode,
        ILogger logger,
        IDataLeaseProvider dataLeases,
        IReadOnlyDictionary<string, string?>? schemaSettings = null)
    {
        _schemaSettings = schemaSettings ?? new Dictionary<string, string?>();
        _configurationPath = configurationPath ?? throw new ArgumentNullException(nameof(configurationPath));
        _schemaMode = schemaMode;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dataLeases = dataLeases ?? throw new ArgumentNullException(nameof(dataLeases));
    }

    #endregion

    #region Methods

    /// <summary>
    /// Asynchronously executes the synchronization workflow: loads configuration,
    /// builds provider and consumer, and runs sync.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the workflow.</param>
    /// <returns>A task that completes when the workflow has finished.</returns>
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Loading configuration from {Path}", _configurationPath);

        if (!File.Exists(_configurationPath))
        {
            throw new FileNotFoundException($"Configuration file not found: {_configurationPath}", _configurationPath);
        }

        string yamlContent = await File.ReadAllTextAsync(_configurationPath, cancellationToken).ConfigureAwait(false);
        // The naming convention establishes camelCase as the form the documentation uses, and
        // case-insensitive matching lets a configuration written in any other casing bind to the
        // same properties - PascalCase being what a JSON job file carries, YAML being a superset
        // of JSON.
        IDeserializer deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .WithCaseInsensitivePropertyMatching()
            .IgnoreUnmatchedProperties()
            .Build();

        SyncConfiguration configuration = deserializer.Deserialize<SyncConfiguration>(yamlContent);

        string objectNamespace = string.IsNullOrWhiteSpace(configuration?.ObjectNamespace)
            ? Path.GetFileNameWithoutExtension(_configurationPath)
            : configuration.ObjectNamespace;

        ConnectorSection? source = ConnectorSection.Read(yamlContent, "source");
        ConnectorSection? target = ConnectorSection.Read(yamlContent, "target", objectNamespace);

        if (_schemaMode)
        {
            Dictionary<string, string?> settings = new Dictionary<string, string?>(_schemaSettings, StringComparer.OrdinalIgnoreCase);

            if (target is null)
                settings.TryAdd("objectNamespace", objectNamespace);

            target = (target ?? ConnectorSection.ForType(SchemaDesignerType)).Retarget(SchemaDesignerType, settings);
        }

        if (source is null)
        {
            throw new InvalidOperationException("Configuration must contain a 'source' section.");
        }

        if (target is null)
        {
            throw new InvalidOperationException("Configuration must contain a 'target' section unless running in --schema mode.");
        }

        _logger.LogInformation("Source type: {SourceType}", source.Type);
        _logger.LogInformation("Target type: {TargetType}", target.Type);

        Func<byte[], Type, object> yamlDeserializerFunc = (bytes, type) =>
        {
            string yaml = Encoding.UTF8.GetString(bytes);
            IDeserializer yamlDeserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .WithCaseInsensitivePropertyMatching()
                .IgnoreUnmatchedProperties()
                .Build();
            return yamlDeserializer.Deserialize(yaml, type)!;
        };

        // The key opens every protected value in this configuration, so it is held for the whole run
        // and disposed with it.
        using Decryptor? decryptor = configuration?.Keyra?.CreateDecryptor();

        if (decryptor is not null)
        {
            _logger.LogInformation("Opened Keyra key {KeyId} for credential disclosure", decryptor.KeyId);
        }

        if (_schemaMode)
        {
            _logger.LogInformation("Running in SchemaDesigner mode");
        }

        DataKey dataKey = new DataKey(ToFileName(Path.GetFileNameWithoutExtension(_configurationPath)), objectNamespace);
        await using IDataLease? lease = _schemaMode ? null : await AcquireDataAsync(dataKey, cancellationToken).ConfigureAwait(false);
        byte[]? previousMetadata = ResumeFrom(lease, configuration?.Delta == true);

        IProvider provider = BuildProvider(source, yamlDeserializerFunc, decryptor, previousMetadata);
        IConsumer consumer = BuildConsumer(target, yamlDeserializerFunc, decryptor);

        _logger.LogInformation("Starting synchronization");
        try
        {
            await consumer.SynchronizeAsync(provider, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            try
            {
                await consumer.FinalizeAsync(provider, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                await ReleaseAsync(provider).ConfigureAwait(false);
                await ReleaseAsync(consumer).ConfigureAwait(false);
            }
        }

        bool hadErrors = consumer.HadErrors || provider.HadErrors;

        if (hadErrors)
            _logger.LogWarning("Synchronization completed with errors");
        else
            _logger.LogInformation("Synchronization completed successfully");

        if (lease is not null)
            await StoreDataAsync(lease, hadErrors, target.SaveDeltaStateOnErrors, provider.Metadata, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Takes the exclusive hold on the data of this configuration for the length of the run.
    /// </summary>
    /// <param name="key">The names of the data: the configuration file name, and the object namespace.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The lease on the data.</returns>
    /// <exception cref="InvalidOperationException">Thrown when another run holds the data.</exception>
    private async Task<IDataLease> AcquireDataAsync(DataKey key, CancellationToken cancellationToken)
    {
        IDataLease? lease = await _dataLeases.TryAcquireAsync(key, cancellationToken).ConfigureAwait(false);

        if (lease is null)
        {
            throw new InvalidOperationException(
                $"Another run holds the data of '{key.ObjectNamespace}' at {_dataLeases.Describe(key)}; this run did not start.");
        }

        _logger.LogInformation("Holding the data at {Location} for this run", lease.Location);
        return lease;
    }

    /// <summary>
    /// Chooses the data the provider resumes from: the stored data for a delta synchronization, nothing for a
    /// full one or in schema mode.
    /// </summary>
    /// <param name="lease">The lease on the data, or <c>null</c> in schema mode.</param>
    /// <param name="delta">Whether the configuration asks for a delta synchronization.</param>
    /// <returns>The data to resume from, or <c>null</c> to start from nothing.</returns>
    private byte[]? ResumeFrom(IDataLease? lease, bool delta)
    {
        if (lease is null)
        {
            return null;
        }

        if (!delta)
        {
            _logger.LogInformation("Full synchronization: the stored data is not used.");
            return null;
        }

        if (lease.Content is null)
        {
            _logger.LogInformation("No stored data at {Location}; this run starts from nothing.", lease.Location);
            return null;
        }

        _logger.LogInformation("Loaded data from {Location}", lease.Location);
        return lease.Content;
    }

    /// <summary>
    /// Stores the data a run leaves for the next one, under the hold of the lease, when
    /// <see cref="DeltaState"/> allows it.
    /// </summary>
    /// <param name="lease">The lease on the data.</param>
    /// <param name="hadErrors">Whether the provider or the consumer reported an error.</param>
    /// <param name="saveOnErrors">Whether the target lets the data of a run with errors be stored.</param>
    /// <param name="metadata">The metadata the provider reports after the run.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the data is stored or kept.</returns>
    private async Task StoreDataAsync(
        IDataLease lease, bool hadErrors, bool saveOnErrors, byte[]? metadata, CancellationToken cancellationToken)
    {
        string? refusal = DeltaState.Refusal(hadErrors, saveOnErrors, metadata);

        if (refusal is not null)
        {
            _logger.LogWarning("Data not saved to {Location}, because {Reason}; the next run starts from the previous state.", lease.Location, refusal);
            return;
        }

        await lease.WriteAsync(metadata!, cancellationToken).ConfigureAwait(false);

        if (hadErrors)
            _logger.LogWarning("Saved data to {Location} despite the errors, because {Setting} is on.", lease.Location, DeltaState.SaveOnErrorsKey);
        else
            _logger.LogInformation("Saved data to {Location}", lease.Location);
    }

    /// <summary>
    /// Turns a name into a file name, replacing the characters the file system does not accept.
    /// </summary>
    /// <param name="name">The name to turn into a file name.</param>
    /// <returns>The file name.</returns>
    private static string ToFileName(string name)
    {
        char[] characters = name.ToCharArray();
        char[] invalid = Path.GetInvalidFileNameChars();

        for (int index = 0; index < characters.Length; index++)
        {
            if (Array.IndexOf(invalid, characters[index]) >= 0)
            {
                characters[index] = '_';
            }
        }

        return new string(characters);
    }

    /// <summary>
    /// Releases a connector that holds resources, whichever disposal contract it implements.
    /// </summary>
    /// <param name="connector">The connector to release.</param>
    /// <returns>A task that completes when the connector has been released.</returns>
    private async ValueTask ReleaseAsync(object connector)
    {
        try
        {
            switch (connector)
            {
                case IAsyncDisposable asyncDisposable:
                    await asyncDisposable.DisposeAsync().ConfigureAwait(false);
                    break;

                case IDisposable disposable:
                    disposable.Dispose();
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to release {Connector}.", connector.GetType().Name);
        }
    }

    /// <summary>
    /// Builds a provider instance by dynamically loading the connector assembly.
    /// </summary>
    /// <param name="section">The source section of the job configuration.</param>
    /// <param name="deserializer">The function the connector deserializes its configuration with.</param>
    /// <param name="decryptor">The decryptor for protected configuration values, if a key is configured.</param>
    /// <param name="metadata">The metadata the previous run stored, or <c>null</c> for a full synchronization.</param>
    /// <returns>The provider, configured from the complete section.</returns>
    private IProvider BuildProvider(
        ConnectorSection section, Func<byte[], Type, object> deserializer, Decryptor? decryptor, byte[]? metadata)
    {
        string assemblyName = section.Type;
        System.Reflection.Assembly assembly = System.Reflection.Assembly.Load(assemblyName);

        Type builderType = assembly.GetTypes()
            .FirstOrDefault(t => typeof(IProviderBuilder).IsAssignableFrom(t) && !t.IsAbstract)
            ?? throw new InvalidOperationException($"No IProviderBuilder found in assembly '{assemblyName}'.");

        IProviderBuilder providerBuilder = (IProviderBuilder)Activator.CreateInstance(builderType)!;

        providerBuilder.AddConfiguration(section.Content);
        providerBuilder.AddMetadata(metadata);
        providerBuilder.AddDeserializer(deserializer);
        providerBuilder.AddLogger(_logger);

        if (decryptor is not null)
            providerBuilder.AddDecryptor(decryptor);

        return providerBuilder.Build();
    }

    /// <summary>
    /// Builds a consumer instance by dynamically loading the connector assembly.
    /// </summary>
    /// <param name="section">The target section of the job configuration.</param>
    /// <param name="deserializer">The function the connector deserializes its configuration with.</param>
    /// <param name="decryptor">The decryptor for protected configuration values, if a key is configured.</param>
    /// <returns>The consumer, configured from the complete section.</returns>
    private IConsumer BuildConsumer(
        ConnectorSection section, Func<byte[], Type, object> deserializer, Decryptor? decryptor)
    {
        string assemblyName = section.Type;
        System.Reflection.Assembly assembly = System.Reflection.Assembly.Load(assemblyName);

        Type builderType = assembly.GetTypes()
            .FirstOrDefault(t => typeof(IConsumerBuilder).IsAssignableFrom(t) && !t.IsAbstract)
            ?? throw new InvalidOperationException($"No IConsumerBuilder found in assembly '{assemblyName}'.");

        IConsumerBuilder consumerBuilder = (IConsumerBuilder)Activator.CreateInstance(builderType)!;

        consumerBuilder.AddConfiguration(section.Content);
        consumerBuilder.AddMetadata(null);
        consumerBuilder.AddDeserializer(deserializer);
        consumerBuilder.AddLogger(_logger);

        if (decryptor is not null)
            consumerBuilder.AddDecryptor(decryptor);

        return consumerBuilder.Build();
    }

    #endregion
}

/// <summary>
/// Top-level synchronization configuration containing source and target sections.
/// </summary>
internal class SyncConfiguration
{
    #region Properties

    /// <summary>
    /// Gets or sets the name identifying this synchronization. The configuration file name
    /// stands in when it is not set.
    /// </summary>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the Keyra vault key location used to disclose protected configuration values.
    /// </summary>
    public KeyraSettings? Keyra { get; set; }

    /// <summary>
    /// Gets or sets whether a run resumes from the data file the previous run stored. A full
    /// synchronization, the default, ignores it.
    /// </summary>
    public bool Delta { get; set; }

    #endregion
}
