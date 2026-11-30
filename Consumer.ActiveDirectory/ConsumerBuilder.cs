using System.DirectoryServices.Protocols;
using Microsoft.Extensions.Logging;
using PenguinConverters.Keyra;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.Core.Target;
using PenguinConverters.Syntra.Consumer.ActiveDirectory.Target;

namespace PenguinConverters.Syntra.Consumer.ActiveDirectory;

/// <summary>
/// Builds an Active Directory <see cref="IConsumer"/> instance with LDAP connection
/// configuration, credentials, and property mapping for write-back operations.
/// </summary>
public class ConsumerBuilder : IConsumerBuilder
{
    #region Fields

    private readonly Consumer _consumer = new();
    private Func<byte[], Type, object>? _deserializer;
    private Decryptor? _decryptor;
    private ILogger? _logger;
    private byte[]? _configuration;
    private byte[]? _metadata;

    #endregion

    #region Methods

    /// <inheritdoc />
    public void AddConfiguration(byte[] configuration) => _configuration = configuration;

    /// <inheritdoc />
    public void AddMetadata(byte[]? metadata) => _metadata = metadata;

    /// <inheritdoc />
    public void AddDeserializer(Func<byte[], Type, object> deserializer) => _deserializer = deserializer;

    /// <inheritdoc />
    public void AddLogger(ILogger logger) => _logger = logger;

    /// <inheritdoc />
    public void AddDecryptor(Decryptor decryptor) => _decryptor = decryptor;

    /// <inheritdoc />
    public IConsumer Build()
    {
        if (_deserializer is not null) _consumer.SetDeserializer(_deserializer);
        if (_decryptor is not null) _consumer.SetDecryptor(_decryptor);
        if (_logger is not null) _consumer.SetLogger(_logger);

        if (_configuration is not null)
        {
            _consumer.SetConfiguration(_configuration);
            _consumer.DeserializeAndApplyConfiguration();
        }

        if (_metadata is not null)
            _consumer.SetMetadata(_metadata);

        // Build LDAP connection using configuration and credentials
        BuildConnection();

        return _consumer;
    }

    /// <summary>
    /// Builds the LDAP connection from the consumer configuration and credentials. The connection
    /// is opened by the consumer on its first request.
    /// </summary>
    private void BuildConnection()
    {
        Configuration? config = _consumer.Configuration;
        if (config is null) return;

        if (string.IsNullOrWhiteSpace(config.ServerName) || string.IsNullOrWhiteSpace(config.BaseDN))
        {
            _logger?.LogError("An LDAP connection requires both ServerName and BaseDN to be configured.");
            return;
        }

        _logger?.LogTrace(
            "Building LDAP connection to {Server}:{Port} with BaseDN '{BaseDN}'.",
            config.ServerName, config.Port, config.BaseDN);

        ConnectionBuilder builder = _logger is null
            ? new ConnectionBuilder()
            : new ConnectionBuilder(_logger);

        builder
            .AddDomainController(config.ServerName.Trim())
            .AddBaseDN(config.BaseDN.Trim())
            .AddPort(config.Port)
            .SetSecureSocketLayer(config.SecureSocketLayer)
            .SetPageSize(config.PageSize)
            .SetTimeout(TimeSpan.FromSeconds(config.TimeoutSeconds > 0 ? config.TimeoutSeconds : Connection.DefaultTimeoutSeconds))
            .SetVendor(ParseOrDefault(config.LdapClientVendor, LdapClientVendor.Auto))
            .AddAuthType(ParseOrDefault(config.AuthType, AuthType.Negotiate))
            .SetSearchScope(ParseOrDefault(config.SearchScope, SearchScope.Subtree));

        if (config.Username is not null && config.Password is not null)
        {
            builder.AddCredentials(config.Username, config.Password);

            if (_decryptor is not null)
                builder.AddDecryptor(_decryptor);
        }

        _consumer.Connection = builder.Build();
    }

    /// <summary>
    /// Parses a configured enum name, falling back to the supplied default when the value is
    /// absent or not recognised.
    /// </summary>
    /// <typeparam name="T">The enum type to parse into.</typeparam>
    /// <param name="value">The configured value.</param>
    /// <param name="fallback">The value to use when parsing fails.</param>
    /// <returns>The parsed enum value, or <paramref name="fallback"/>.</returns>
    private static T ParseOrDefault<T>(string? value, T fallback) where T : struct, Enum
    {
        return Enum.TryParse(value, ignoreCase: true, out T parsed) ? parsed : fallback;
    }

    #endregion
}
