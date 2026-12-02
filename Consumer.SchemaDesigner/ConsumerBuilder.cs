using Microsoft.Extensions.Logging;
using PenguinConverters.Keyra;
using PenguinConverters.Syntra.Core.Target;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner;

/// <summary>
/// Builds the schema designer <see cref="IConsumer"/> from the target section of a job and the
/// settings a host adds to it.
/// </summary>
public class ConsumerBuilder : IConsumerBuilder
{
    #region Fields

    private readonly Consumer _consumer = new Consumer();
    private Func<byte[], Type, object>? _deserializer;
    private ILogger? _logger;
    private byte[]? _configuration;

    #endregion

    #region Methods

    /// <inheritdoc />
    public void AddConfiguration(byte[] configuration) => _configuration = configuration;

    /// <inheritdoc />
    public void AddMetadata(byte[]? metadata)
    {
    }

    /// <inheritdoc />
    public void AddDeserializer(Func<byte[], Type, object> deserializer) => _deserializer = deserializer;

    /// <inheritdoc />
    public void AddLogger(ILogger logger) => _logger = logger;

    /// <inheritdoc />
    public void AddDecryptor(Decryptor decryptor)
    {
    }

    /// <inheritdoc />
    public IConsumer Build()
    {
        if (_deserializer is not null) _consumer.SetDeserializer(_deserializer);
        if (_logger is not null) _consumer.SetLogger(_logger);

        if (_configuration is not null)
        {
            _consumer.SetConfiguration(_configuration);
            _consumer.DeserializeAndApplyConfiguration();
        }

        return _consumer;
    }

    #endregion
}
