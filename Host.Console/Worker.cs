using System.Text;
using Microsoft.Extensions.Logging;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using PenguinConverters.Keyra;
using PenguinConverters.Syntra.Core.Settings;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Core.Target;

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

    /// <summary>
    /// The folder beside the executable that holds the metadata each synchronization leaves for the next run.
    /// </summary>
    private const string DataDirectoryName = "Data";

    /// <summary>
    /// The extension of a data file. The file is named after the configuration file it belongs to.
    /// </summary>
    private const string DataExtension = ".data";

    #endregion

    #region Fields

    private readonly string _configurationPath;
    private readonly bool _schemaMode;
    private readonly ILogger _logger;
    private readonly IReadOnlyDictionary<string, string?> _schemaSettings;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Worker"/> class.
    /// </summary>
    /// <param name="configurationPath">The path to the YAML configuration file.</param>
    /// <param name="schemaMode">Whether to run in SchemaDesigner mode.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="schemaSettings">
    /// The settings the command line gives the schema designer, by the name the designer reads
    /// them under; <c>null</c> for none.
    /// </param>
    public Worker(string configurationPath, bool schemaMode, ILogger logger, IReadOnlyDictionary<string, string?>? schemaSettings = null)
    {
        _schemaSettings = schemaSettings ?? new Dictionary<string, string?>();
        _configurationPath = configurationPath ?? throw new ArgumentNullException(nameof(configurationPath));
        _schemaMode = schemaMode;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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

        // The data file belongs to the configuration file, under the same name. A full synchronization
        // starts from nothing and a delta one resumes from the data file. Schema mode reads the source
        // in full and writes nothing, so it neither resumes nor stores.
        string dataPath = Path.Combine(
            AppContext.BaseDirectory,
            DataDirectoryName,
            ToFileName(Path.GetFileNameWithoutExtension(_configurationPath)) + DataExtension);

        bool resume = !_schemaMode && configuration?.Delta == true;
        byte[]? previousMetadata = resume ? await LoadMetadataAsync(dataPath, cancellationToken).ConfigureAwait(false) : null;

        if (!_schemaMode && !resume)
        {
            _logger.LogInformation("Full synchronization: the stored data is not used.");
        }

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

        if (consumer.HadErrors || provider.HadErrors)
        {
            _logger.LogWarning("Synchronization completed with errors");

            // A run with errors keeps the metadata it started from, so the next run repeats the
            // changes this one did not finish.
            if (!_schemaMode)
            {
                _logger.LogWarning("Data not saved to {Path}; the next run starts from the previous state.", dataPath);
            }
        }
        else
        {
            _logger.LogInformation("Synchronization completed successfully");

            if (!_schemaMode)
            {
                await SaveMetadataAsync(dataPath, provider.Metadata, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Reads the metadata a previous synchronization stored for this configuration.
    /// </summary>
    /// <param name="path">The path of the metadata file.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The stored bytes, or <c>null</c> when no run has stored any yet.</returns>
    private async Task<byte[]?> LoadMetadataAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            _logger.LogInformation("No stored data at {Path}; this run starts from nothing.", path);
            return null;
        }

        byte[] metadata = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Loaded data from {Path}", path);
        return metadata;
    }

    /// <summary>
    /// Stores the metadata a successful synchronization leaves for the next run. The file is written
    /// under a temporary name and moved into place, so an interrupted write leaves the previous file.
    /// </summary>
    /// <param name="path">The path of the metadata file.</param>
    /// <param name="metadata">The metadata the provider reports after the run.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the metadata has been stored.</returns>
    private async Task SaveMetadataAsync(string path, byte[]? metadata, CancellationToken cancellationToken)
    {
        if (metadata is null)
        {
            _logger.LogWarning("The provider reported no data; nothing was stored in {Path}.", path);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        string temporaryPath = path + ".tmp";
        await File.WriteAllBytesAsync(temporaryPath, metadata, cancellationToken).ConfigureAwait(false);
        File.Move(temporaryPath, path, overwrite: true);

        _logger.LogInformation("Saved data to {Path}", path);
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
