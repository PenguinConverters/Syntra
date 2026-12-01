using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Keyra;
using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Mapping;

namespace PenguinConverters.Syntra.Core.Source;

/// <summary>
/// Abstract base implementation of <see cref="IProvider"/> providing common functionality
/// for configuration deserialization, logging, and credential disclosure.
/// </summary>
public abstract class Provider : IProvider
{
    #region Properties

    /// <summary>
    /// Gets the logger instance for diagnostic output.
    /// </summary>
    protected ILogger Logger { get; private set; } = NullLogger.Instance;

    /// <summary>
    /// Gets the deserializer function for converting byte arrays to typed objects.
    /// </summary>
    protected Func<byte[], Type, object>? Deserializer { get; private set; }

    /// <summary>
    /// Gets the Keyra decryptor used to disclose protected configuration values.
    /// Owned by the synchronization pipeline; never disposed here.
    /// </summary>
    protected Decryptor? Decryptor { get; private set; }

    /// <summary>
    /// Gets or sets the raw configuration bytes.
    /// </summary>
    protected byte[]? RawConfiguration { get; set; }

    /// <summary>
    /// Gets or sets the raw metadata bytes for delta synchronization.
    /// </summary>
    protected byte[]? RawMetadata { get; set; }

    /// <inheritdoc />
    public virtual byte[]? Metadata => RawMetadata;

    /// <inheritdoc />
    public virtual bool HadErrors { get; protected set; }

    /// <summary>
    /// Gets the configuration of this connector, whose settings a configuration may refer to as
    /// <c>&lt;%Source:Name%&gt;</c>. A setting holding a secret is never available that way.
    /// </summary>
    protected virtual object? SourceSettings => null;

    #endregion

    #region Methods

    /// <inheritdoc />
    public abstract IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the logger instance.
    /// </summary>
    /// <param name="logger">The logger to use.</param>
    public void SetLogger(ILogger logger)
    {
        Logger = logger ?? NullLogger.Instance;
    }

    /// <summary>
    /// Sets the deserializer function.
    /// </summary>
    /// <param name="deserializer">The deserializer function.</param>
    public void SetDeserializer(Func<byte[], Type, object> deserializer)
    {
        Deserializer = deserializer;
    }

    /// <summary>
    /// Sets the Keyra decryptor used to disclose protected configuration values.
    /// </summary>
    /// <param name="decryptor">The decryptor holding the vault key.</param>
    public void SetDecryptor(Decryptor decryptor)
    {
        Decryptor = decryptor;
    }

    /// <summary>
    /// Discloses a configuration secret, whether it is stored as plaintext or Keyra ciphertext.
    /// </summary>
    /// <param name="secret">The configured secret, or <c>null</c> if the setting was omitted.</param>
    /// <param name="plaintext">
    /// When this method returns <c>true</c>, the disclosed characters. The caller owns the array and
    /// should clear it once the credential has been used.
    /// </param>
    /// <returns><c>true</c> if the value was disclosed; otherwise, <c>false</c>.</returns>
    protected bool TryDisclose(Secret? secret, out char[] plaintext)
    {
        plaintext = [];

        if (secret is null)
            return false;

        // A protected value with no key available fails rather than yielding its ciphertext, so a
        // misconfigured vault surfaces here instead of as an authentication failure further on.
        Func<string, char[]>? decrypt = Decryptor is null ? null : Decryptor.Decrypt;

        if (!secret.TryGetValue(decrypt!, out plaintext) || plaintext is null)
        {
            Logger.LogError(
                "Failed to disclose a protected configuration value. Check that the Keyra key is " +
                "configured and that it is the one the value was protected with.");
            plaintext = [];
            return false;
        }

        return true;
    }

    /// <summary>
    /// Resolves a fact about the run that is only known while it runs, such as the server a
    /// connector selected. It takes precedence over a setting of the same name.
    /// </summary>
    /// <param name="name">The name within the source scope.</param>
    /// <param name="value">When this method returns <c>true</c>, the value.</param>
    /// <returns><c>true</c> when the connector knows the fact.</returns>
    protected virtual bool TryGetSourceFact(string name, out object? value)
    {
        value = null;

        return false;
    }

    /// <summary>
    /// Resolves a name of the source scope: a run-time fact, or a non-secret setting of
    /// <see cref="SourceSettings"/>.
    /// </summary>
    /// <param name="name">The name within the source scope, compared without regard to case.</param>
    /// <param name="value">When this method returns <c>true</c>, the value.</param>
    /// <returns><c>true</c> when the name is a fact or a setting holding a plain value.</returns>
    protected bool TryResolveSource(string name, out object? value)
    {
        if (TryGetSourceFact(name, out value))
        {
            return true;
        }

        value = null;

        object? settings = SourceSettings;

        if (settings is null)
        {
            return false;
        }

        PropertyInfo? property = settings.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(candidate => string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase));

        if (property is null || !property.CanRead)
        {
            return false;
        }

        Type type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

        if (!(type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)
            || type == typeof(Guid) || type == typeof(DateTime) || type == typeof(DateTimeOffset)))
        {
            return false;
        }

        value = property.GetValue(settings);

        return true;
    }

    /// <summary>
    /// Resolves every name of the source scope among a set of placeholder names.
    /// </summary>
    /// <param name="names">Placeholder names; those outside the source scope are passed over.</param>
    /// <returns>The values by their full name, such as <c>Source:TenantId</c>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a name of the source scope is neither a fact nor a setting holding a plain value.
    /// </exception>
    protected Dictionary<string, object?> ResolveSourceProperties(IEnumerable<string> names)
    {
        Dictionary<string, object?> resolved = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (string name in names)
        {
            if (!Template.TryReadScope(name, Template.SourceScope, out string scoped) || resolved.ContainsKey(name))
            {
                continue;
            }

            if (!TryResolveSource(scoped, out object? value))
            {
                throw new InvalidOperationException(
                    $"'{Template.Prefix}{name}{Template.Suffix}' names no setting of the source connector that holds a plain value.");
            }

            resolved[name] = value;
        }

        return resolved;
    }

    /// <summary>
    /// Sets the raw configuration bytes.
    /// </summary>
    /// <param name="configuration">The configuration bytes.</param>
    public void SetConfiguration(byte[] configuration)
    {
        RawConfiguration = configuration;
    }

    /// <summary>
    /// Sets the raw metadata bytes.
    /// </summary>
    /// <param name="metadata">The metadata bytes.</param>
    public void SetMetadata(byte[]? metadata)
    {
        RawMetadata = metadata;
    }

    /// <summary>
    /// Deserializes the raw configuration bytes to a typed configuration object.
    /// </summary>
    /// <typeparam name="T">The configuration type.</typeparam>
    /// <returns>The deserialized configuration, or the default value if no configuration or deserializer is set.</returns>
    protected T? DeserializeConfiguration<T>() where T : class
    {
        if (RawConfiguration is null || Deserializer is null)
            return default;

        return (T)Deserializer(RawConfiguration, typeof(T));
    }

    /// <summary>
    /// Deserializes the raw metadata bytes to a typed metadata object.
    /// </summary>
    /// <typeparam name="T">The metadata type.</typeparam>
    /// <returns>The deserialized metadata, or the default value if no metadata or deserializer is set.</returns>
    protected T? DeserializeMetadata<T>() where T : class
    {
        if (RawMetadata is null || Deserializer is null)
            return default;

        return (T)Deserializer(RawMetadata, typeof(T));
    }

    #endregion
}
