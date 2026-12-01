using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Keyra;
using PenguinConverters.Syntra.Core.Extensions;
using PenguinConverters.Syntra.Core.Settings;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Core.Target;

namespace PenguinConverters.Syntra.Core;

/// <summary>
/// Orchestrates the synchronization pipeline between a source provider and a target consumer.
/// Use <see cref="HandlerBuilder"/> to create an instance.
/// </summary>
public class Handler
{
    #region Fields

    private readonly Configuration _configuration;
    private readonly byte[]? _sourceMetadata;
    private readonly byte[]? _targetMetadata;
    private readonly Func<byte[], Type, object>? _deserializer;
    private readonly Decryptor? _decryptor;
    private readonly ILogger _logger;
    private readonly byte[]? _publicKey;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Handler"/> class.
    /// Use <see cref="HandlerBuilder"/> instead of calling this constructor directly.
    /// </summary>
    internal Handler(
        Configuration configuration,
        byte[]? sourceMetadata,
        byte[]? targetMetadata,
        Func<byte[], Type, object>? deserializer,
        Decryptor? decryptor,
        ILogger logger,
        byte[]? publicKey)
    {
        _configuration = configuration;
        _sourceMetadata = sourceMetadata;
        _targetMetadata = targetMetadata;
        _deserializer = deserializer;
        _decryptor = decryptor;
        _logger = logger ?? NullLogger.Instance;
        _publicKey = publicKey;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the source provider metadata after synchronization completes.
    /// Used to persist delta tokens for subsequent runs.
    /// </summary>
    public byte[]? SourceMetadata { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the provider or the consumer reported errors during synchronization.
    /// </summary>
    public bool HadErrors { get; private set; }

    #endregion

    #region Methods

    /// <summary>
    /// Asynchronously executes the full synchronization pipeline:
    /// builds the provider and consumer, runs synchronization, and finalizes.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the pipeline.</param>
    /// <returns>A task that completes when the pipeline has finished.</returns>
    public async Task SynchronizeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting synchronization. Source: {Source}, Target: {Target}, Delta: {Delta}",
            _configuration.Source.Type, _configuration.Target.Type, _configuration.Delta);

        // A decryptor supplied through the builder belongs to the caller; one opened from the
        // configuration belongs to this run and is disposed with it.
        Decryptor? ownedDecryptor = _decryptor is null && _configuration.Keyra is not null
            ? OpenDecryptor(_configuration.Keyra)
            : null;

        try
        {
            Decryptor? decryptor = _decryptor ?? ownedDecryptor;

            IProvider provider = BuildProvider(decryptor);
            IConsumer consumer = BuildConsumer(decryptor);

            try
            {
                _logger.LogInformation("Running synchronization pipeline.");
                await consumer.SynchronizeAsync(provider, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during synchronization pipeline.");
                HadErrors = true;
                throw;
            }
            finally
            {
                try
                {
                    _logger.LogInformation("Finalizing synchronization pipeline.");
                    await consumer.FinalizeAsync(provider, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during finalization.");
                    HadErrors = true;
                }

                SourceMetadata = provider.Metadata;
                HadErrors = HadErrors || consumer.HadErrors || provider.HadErrors;

                // A connector may hold a connection pool, an open directory binding or a session
                // it negotiated with the source. Reading the metadata is the last thing asked of
                // it, so anything it holds is released here rather than left for a collection
                // that a long-running host may not reach for hours.
                await ReleaseAsync(provider).ConfigureAwait(false);
                await ReleaseAsync(consumer).ConfigureAwait(false);
            }
        }
        finally
        {
            ownedDecryptor?.Dispose();
        }

        _logger.LogInformation("Synchronization completed. HadErrors: {HadErrors}", HadErrors);
    }

    /// <summary>
    /// Releases a connector that holds resources, whichever disposal contract it implements.
    /// </summary>
    /// <remarks>
    /// Neither <see cref="IProvider"/> nor <see cref="IConsumer"/> requires disposal, because most
    /// connectors hold nothing. One that does opts in by implementing a disposal interface, and
    /// this is where that is honoured. A failure to release is logged rather than propagated: the
    /// synchronization has already finished, and its outcome is not in question.
    /// </remarks>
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

    private Decryptor OpenDecryptor(KeyraSettings keyra)
    {
        Decryptor decryptor = keyra.CreateDecryptor();
        _logger.LogDebug("Opened Keyra key '{KeyId}' for credential disclosure.", decryptor.KeyId);
        return decryptor;
    }

    private IProvider BuildProvider(Decryptor? decryptor)
    {
        _logger.LogDebug("Building provider from assembly '{Assembly}'.", _configuration.Source.Type);

        byte[]? sourceConfigBytes = SerializeSourceConfiguration();

        InstanceBuilder<IProviderBuilder> builder = new InstanceBuilder<IProviderBuilder>(_configuration.Source.Type)
            .WithLogger(_logger)
            .WithMetadata(_configuration.Delta ? _sourceMetadata : null);

        if (sourceConfigBytes is not null)
            builder.WithConfiguration(sourceConfigBytes);

        if (_deserializer is not null)
            builder.WithDeserializer(_deserializer);

        if (decryptor is not null)
            builder.WithDecryptor(decryptor);

        if (_publicKey is not null)
            builder.WithPublicKey(_publicKey);

        return (IProvider)builder.Build();
    }

    private IConsumer BuildConsumer(Decryptor? decryptor)
    {
        _logger.LogDebug("Building consumer from assembly '{Assembly}'.", _configuration.Target.Type);

        byte[]? targetConfigBytes = SerializeTargetConfiguration();

        InstanceBuilder<IConsumerBuilder> builder = new InstanceBuilder<IConsumerBuilder>(_configuration.Target.Type)
            .WithLogger(_logger)
            .WithMetadata(_configuration.Delta ? _targetMetadata : null);

        if (targetConfigBytes is not null)
            builder.WithConfiguration(targetConfigBytes);

        if (_deserializer is not null)
            builder.WithDeserializer(_deserializer);

        if (decryptor is not null)
            builder.WithDecryptor(decryptor);

        if (_publicKey is not null)
            builder.WithPublicKey(_publicKey);

        return (IConsumer)builder.Build();
    }

    private byte[]? SerializeSourceConfiguration()
    {
        try
        {
            return JsonSerializerExtensions.Serialize(_configuration.Source);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to serialize source configuration.");
            return null;
        }
    }

    /// <summary>
    /// Serializes the target section for the consumer, carrying whether the run is a delta
    /// synchronization and, when the section does not set one itself, the name of the synchronization.
    /// </summary>
    /// <returns>The serialized target configuration, or <c>null</c> when it cannot be serialized.</returns>
    private byte[]? SerializeTargetConfiguration()
    {
        if (string.IsNullOrWhiteSpace(_configuration.Target.ObjectNamespace))
            _configuration.Target.ObjectNamespace = _configuration.ObjectNamespace;

        _configuration.Target.Delta = _configuration.Delta;

        try
        {
            return JsonSerializerExtensions.Serialize(_configuration.Target);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to serialize target configuration.");
            return null;
        }
    }

    #endregion
}
