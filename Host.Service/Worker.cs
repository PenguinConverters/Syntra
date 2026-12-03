using System.Text;
using NCrontab;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using PenguinConverters.Keyra;
using PenguinConverters.Syntra.Core.Settings;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Core.Target;

namespace PenguinConverters.Syntra.Host.Service;

/// <summary>
/// Background service that loads synchronization configurations from the Configuration/ directory,
/// schedules them via cron expressions, and runs them on timer-based intervals.
/// Uses lease file locking to prevent concurrent execution of the same configuration.
/// </summary>
public class Worker : IHostedService, IDisposable
{
    #region Constants

    /// <summary>
    /// The folder beside the executable that holds the data each run leaves for the next one.
    /// </summary>
    private const string DataDirectoryName = "Data";

    /// <summary>
    /// The extension of a data file. The file is named after the configuration file it belongs to.
    /// </summary>
    private const string DataExtension = ".data";

    #endregion

    #region Fields

    private readonly ILogger<Worker> _logger;
    private readonly List<ScheduledJob> _jobs = [];
    private readonly string _configurationDirectory;
    private readonly CancellationTokenSource _stoppingTokenSource = new();
    private bool _disposed;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Worker"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public Worker(ILogger<Worker> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configurationDirectory = Path.Combine(AppContext.BaseDirectory, "Configuration");
    }

    #endregion

    #region Methods

    /// <summary>
    /// Starts the hosted service by loading all configuration files and scheduling their timers.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A completed task once initialization is finished.</returns>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Syntra Service starting");

        InitializeComponent();

        foreach (ScheduledJob job in _jobs)
        {
            ScheduleNextRun(job);
        }

        _logger.LogInformation("Syntra Service started with {Count} scheduled job(s)", _jobs.Count);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Stops the hosted service and disposes all timers.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A completed task once shutdown is finished.</returns>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Syntra Service stopping");

        foreach (ScheduledJob job in _jobs)
        {
            job.Timer?.Change(Timeout.Infinite, Timeout.Infinite);
        }

        _stoppingTokenSource.Cancel();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Loads all YAML and JSON configuration files from the Configuration/ directory.
    /// </summary>
    private void InitializeComponent()
    {
        if (!Directory.Exists(_configurationDirectory))
        {
            _logger.LogWarning("Configuration directory not found: {Directory}", _configurationDirectory);
            return;
        }

        IEnumerable<string> configFiles = Directory.GetFiles(_configurationDirectory, "*.yaml")
            .Concat(Directory.GetFiles(_configurationDirectory, "*.yml"))
            .Concat(Directory.GetFiles(_configurationDirectory, "*.json"));

        foreach (string configFile in configFiles)
        {
            try
            {
                _logger.LogInformation("Loading configuration: {File}", configFile);

                string content = File.ReadAllText(configFile);
                // The naming convention establishes camelCase as the form the documentation uses,
                // and case-insensitive matching lets a configuration written in any other casing
                // bind to the same properties - PascalCase being what a JSON job file carries,
                // and this directory is loaded for .json as readily as for .yaml.
                IDeserializer deserializer = new DeserializerBuilder()
                    .WithNamingConvention(CamelCaseNamingConvention.Instance)
                    .WithCaseInsensitivePropertyMatching()
                    .IgnoreUnmatchedProperties()
                    .Build();

                ServiceSyncConfiguration config = deserializer.Deserialize<ServiceSyncConfiguration>(content);

                if (string.IsNullOrWhiteSpace(config?.Schedule))
                {
                    _logger.LogWarning("Configuration file {File} has no cron schedule, skipping", configFile);
                    continue;
                }

                CrontabSchedule schedule = CrontabSchedule.Parse(config.Schedule);

                // The configured name identifies the job across every host that runs it, so it is
                // what the lease is taken on. Only when a configuration names nothing does the
                // file it was loaded from stand in.
                string name = string.IsNullOrWhiteSpace(config.ObjectNamespace)
                    ? Path.GetFileNameWithoutExtension(configFile)
                    : config.ObjectNamespace;

                _jobs.Add(new ScheduledJob
                {
                    Name = name,
                    ConfigurationPath = configFile,
                    Configuration = config,
                    Source = ConnectorSection.Read(content, "source"),
                    Target = ConnectorSection.Read(content, "target", name),
                    CronSchedule = schedule,
                    LeaseFilePath = Path.Combine(_configurationDirectory, $".{ToFileName(name)}.lease")
                });

                _logger.LogInformation("Loaded job '{Name}' with schedule '{Schedule}'", name, config.Schedule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load configuration file: {File}", configFile);
            }
        }
    }

    /// <summary>
    /// Calculates the next run time for the job and sets the timer accordingly.
    /// </summary>
    /// <param name="job">The scheduled job to configure.</param>
    private void ScheduleNextRun(ScheduledJob job)
    {
        DateTime now = DateTime.UtcNow;
        DateTime nextRun = job.CronSchedule.GetNextOccurrence(now);
        TimeSpan delay = nextRun - now;

        if (delay < TimeSpan.Zero)
        {
            delay = TimeSpan.Zero;
        }

        _logger.LogInformation("Job '{Name}' next run at {NextRun:O} (in {Delay})", job.Name, nextRun, delay);

        job.Timer?.Dispose();
        job.Timer = new Timer(OnTimerElapsed!, job, delay, Timeout.InfiniteTimeSpan);
    }

    /// <summary>
    /// Handles the timer elapsed event. Disables the timer, acquires a lease, runs synchronization,
    /// and schedules the next execution.
    /// </summary>
    /// <param name="state">The <see cref="ScheduledJob"/> associated with the timer.</param>
    private async void OnTimerElapsed(object state)
    {
        ScheduledJob job = (ScheduledJob)state;

        // Disable the timer to prevent re-entry
        job.Timer?.Change(Timeout.Infinite, Timeout.Infinite);

        bool leaseAcquired = false;

        try
        {
            // Lease file locking to prevent concurrent execution
            if (!TryAcquireLease(job))
            {
                _logger.LogWarning("Job '{Name}' is already running (lease held), skipping execution", job.Name);
                return;
            }

            leaseAcquired = true;

            _logger.LogInformation("Job '{Name}' starting synchronization", job.Name);

            await ExecuteSynchronizationAsync(job, _stoppingTokenSource.Token).ConfigureAwait(false);

            _logger.LogInformation("Job '{Name}' synchronization completed", job.Name);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Job '{Name}' was cancelled during synchronization", job.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Job '{Name}' failed during synchronization", job.Name);
        }
        finally
        {
            if (leaseAcquired)
            {
                ReleaseLease(job);
            }

            if (!_stoppingTokenSource.IsCancellationRequested)
            {
                ScheduleNextRun(job);
            }
        }
    }

    /// <summary>
    /// Asynchronously executes the synchronization workflow for a given job.
    /// </summary>
    /// <param name="job">The job to execute.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the workflow.</param>
    /// <returns>A task that completes when the workflow has finished.</returns>
    private async Task ExecuteSynchronizationAsync(ScheduledJob job, CancellationToken cancellationToken)
    {
        Func<byte[], Type, object> yamlDeserializerFunc = (bytes, type) =>
        {
            string yaml = Encoding.UTF8.GetString(bytes);
            IDeserializer deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .WithCaseInsensitivePropertyMatching()
                .IgnoreUnmatchedProperties()
                .Build();
            return deserializer.Deserialize(yaml, type)!;
        };

        ServiceSyncConfiguration config = job.Configuration;

        if (job.Source is null)
        {
            _logger.LogError("Job '{Name}' has no source configuration", job.Name);
            return;
        }

        if (job.Target is null)
        {
            _logger.LogError("Job '{Name}' has no target configuration", job.Name);
            return;
        }

        using Decryptor? decryptor = config.Keyra?.CreateDecryptor();

        // The data file belongs to the configuration file, under the same name. A full synchronization
        // starts from nothing and a delta one resumes from the data file.
        string dataPath = Path.Combine(
            AppContext.BaseDirectory,
            DataDirectoryName,
            ToFileName(Path.GetFileNameWithoutExtension(job.ConfigurationPath)) + DataExtension);

        bool resume = config.Delta;
        byte[]? previousMetadata = resume ? await LoadDataAsync(dataPath, cancellationToken).ConfigureAwait(false) : null;

        if (!resume)
        {
            _logger.LogInformation("Job '{Name}' runs a full synchronization; the stored data is not used.", job.Name);
        }

        IProvider provider = BuildProvider(job.Source, yamlDeserializerFunc, decryptor, previousMetadata);
        IConsumer consumer = BuildConsumer(job.Target, yamlDeserializerFunc, decryptor);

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
            _logger.LogWarning("Job '{Name}' completed with errors; the stored data is kept", job.Name);
        }
        else
        {
            await SaveDataAsync(dataPath, provider.Metadata, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Reads the data a previous run stored for a configuration.
    /// </summary>
    /// <param name="path">The path of the data file.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The stored bytes, or <c>null</c> when no run has stored any yet.</returns>
    private async Task<byte[]?> LoadDataAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            _logger.LogInformation("No stored data at {Path}; the run starts from nothing.", path);
            return null;
        }

        byte[] data = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Loaded data from {Path}", path);
        return data;
    }

    /// <summary>
    /// Stores the data a successful run leaves for the next one. The file is written under a
    /// temporary name and moved into place, so an interrupted write leaves the previous file.
    /// </summary>
    /// <param name="path">The path of the data file.</param>
    /// <param name="metadata">The metadata the provider reports after the run.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the data has been stored.</returns>
    private async Task SaveDataAsync(string path, byte[]? metadata, CancellationToken cancellationToken)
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
    /// <param name="metadata">The data the previous run stored, or <c>null</c> for a full synchronization.</param>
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

    /// <summary>
    /// Reduces a job name to something that can be used as a file name.
    /// </summary>
    /// <remarks>
    /// A configured name is free text - the workflow or pipeline that owns the job names it, and
    /// those names carry punctuation a file name cannot. Every offending character is replaced by
    /// an underscore, which keeps the mapping stable across runs so the same job always lands on
    /// the same lease.
    /// </remarks>
    /// <param name="name">The job name.</param>
    /// <returns>The file name to lease under.</returns>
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
    /// Attempts to acquire a lease file lock to prevent concurrent execution.
    /// </summary>
    /// <param name="job">The job to acquire the lease for.</param>
    /// <returns><c>true</c> if the lease was acquired; <c>false</c> if it is already held.</returns>
    private bool TryAcquireLease(ScheduledJob job)
    {
        try
        {
            if (File.Exists(job.LeaseFilePath))
            {
                string leaseContent = File.ReadAllText(job.LeaseFilePath);

                // A lease older than 1 hour is considered stale and may be taken over.
                if (DateTime.TryParse(leaseContent, out DateTime leaseTime)
                    && DateTime.UtcNow - leaseTime < TimeSpan.FromHours(1))
                {
                    return false;
                }
            }

            File.WriteAllText(job.LeaseFilePath, DateTime.UtcNow.ToString("O"));
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// <summary>
    /// Releases the lease file lock.
    /// </summary>
    /// <param name="job">The job to release the lease for.</param>
    private void ReleaseLease(ScheduledJob job)
    {
        try
        {
            if (File.Exists(job.LeaseFilePath))
            {
                File.Delete(job.LeaseFilePath);
            }
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "Failed to release lease file for job '{Name}'", job.Name);
        }
    }

    /// <summary>
    /// Releases all resources used by the worker.
    /// </summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            foreach (ScheduledJob job in _jobs)
            {
                job.Timer?.Dispose();
            }

            _stoppingTokenSource.Dispose();
            _disposed = true;
        }
    }

    #endregion
}

/// <summary>
/// Represents a scheduled synchronization job loaded from a configuration file.
/// </summary>
internal class ScheduledJob
{
    #region Properties

    /// <summary>
    /// Gets or sets the display name of the job.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the full path to the configuration file.
    /// </summary>
    public string ConfigurationPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the parsed synchronization configuration.
    /// </summary>
    public ServiceSyncConfiguration Configuration { get; set; } = new();

    /// <summary>
    /// Gets or sets the source section of the configuration, or <c>null</c> when the file has none.
    /// </summary>
    public ConnectorSection? Source { get; set; }

    /// <summary>
    /// Gets or sets the target section of the configuration, or <c>null</c> when the file has none.
    /// </summary>
    public ConnectorSection? Target { get; set; }

    /// <summary>
    /// Gets or sets the parsed cron schedule.
    /// </summary>
    public CrontabSchedule CronSchedule { get; set; } = null!;

    /// <summary>
    /// Gets or sets the timer used to trigger the next execution.
    /// </summary>
    public Timer? Timer { get; set; }

    /// <summary>
    /// Gets or sets the path to the lease file used for concurrency control.
    /// </summary>
    public string LeaseFilePath { get; set; } = string.Empty;

    #endregion
}

/// <summary>
/// Configuration model for the service host, extending the sync configuration with a cron schedule.
/// </summary>
internal class ServiceSyncConfiguration
{
    #region Properties

    /// <summary>
    /// Gets or sets the name identifying this job, and with it the lease that keeps two runs of
    /// it from overlapping. Falls back to the configuration file name when unset.
    /// </summary>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the cron expression defining when the synchronization runs.
    /// </summary>
    public string? Schedule { get; set; }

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
