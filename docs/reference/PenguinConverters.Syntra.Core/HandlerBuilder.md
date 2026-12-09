# PenguinConverters.Syntra.Core.HandlerBuilder class

Namespace: [PenguinConverters.Syntra.Core](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/HandlerBuilder.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L11)

Builds a [`Handler`](Handler.md) instance with all required dependencies.

```csharp
public class HandlerBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → HandlerBuilder  

## Methods

| Name | Description |
|---|---|
| [Build()](#build) | Builds and returns a fully configured [`Handler`](Handler.md) instance. |
| [WithConfiguration(Configuration)](#withconfiguration-penguinconverters-syntra-core-settings-configuration) | Sets the synchronization configuration. |
| [WithDecryptor(Decryptor)](#withdecryptor-penguinconverters-keyra-decryptor) | Sets the Keyra decryptor used to disclose protected configuration values. |
| [WithDeserializer(Func&lt;byte\[\], Type, object&gt;)](#withdeserializer-system-func-system-byte-system-type-system-object) | Sets the deserializer function for configuration and metadata objects. |
| [WithLogger(ILogger)](#withlogger-microsoft-extensions-logging-ilogger) | Sets the logger instance. |
| [WithPublicKey(byte\[\])](#withpublickey-system-byte) | Sets the expected public key for assembly signature validation. |
| [WithSourceMetadata(byte\[\])](#withsourcemetadata-system-byte) | Sets the source metadata for delta synchronization. |
| [WithTargetMetadata(byte\[\])](#withtargetmetadata-system-byte) | Sets the target metadata for delta synchronization. |

<a id="build"></a>

### Build()

Builds and returns a fully configured [`Handler`](Handler.md) instance.

```csharp
public Handler Build()
```

**Returns:** [Handler](Handler.md "PenguinConverters.Syntra.Core.Handler") - A handler ready to execute synchronization.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when required configuration is missing. |

Source: [Core/HandlerBuilder.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L114)

<a id="withconfiguration-penguinconverters-syntra-core-settings-configuration"></a>

### WithConfiguration(Configuration)

Sets the synchronization configuration.

```csharp
public HandlerBuilder WithConfiguration(Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Core.Settings/Configuration.md "PenguinConverters.Syntra.Core.Settings.Configuration") | The root configuration. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L32)

<a id="withdecryptor-penguinconverters-keyra-decryptor"></a>

### WithDecryptor(Decryptor)

Sets the Keyra decryptor used to disclose protected configuration values.

```csharp
public HandlerBuilder WithDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

**Remarks**

Supply a decryptor to share one vault key across several handlers; the caller keeps ownership and disposes it. When none is supplied, the handler builds one for the run from [`Configuration.Keyra`](../PenguinConverters.Syntra.Core.Settings/Configuration.md#keyra) and disposes it when the run ends.

Source: [Core/HandlerBuilder.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L81)

<a id="withdeserializer-system-func-system-byte-system-type-system-object"></a>

### WithDeserializer(Func&lt;byte\[\], Type, object&gt;)

Sets the deserializer function for configuration and metadata objects.

```csharp
public HandlerBuilder WithDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | The deserializer function. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L65)

<a id="withlogger-microsoft-extensions-logging-ilogger"></a>

### WithLogger(ILogger)

Sets the logger instance.

```csharp
public HandlerBuilder WithLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L92)

<a id="withpublickey-system-byte"></a>

### WithPublicKey(byte\[\])

Sets the expected public key for assembly signature validation.

```csharp
public HandlerBuilder WithPublicKey(byte[] publicKey)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `publicKey` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The expected public key bytes. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 103](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L103)

<a id="withsourcemetadata-system-byte"></a>

### WithSourceMetadata(byte\[\])

Sets the source metadata for delta synchronization.

```csharp
public HandlerBuilder WithSourceMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The source metadata bytes, or `null` for full sync. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L43)

<a id="withtargetmetadata-system-byte"></a>

### WithTargetMetadata(byte\[\])

Sets the target metadata for delta synchronization.

```csharp
public HandlerBuilder WithTargetMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The target metadata bytes, or `null` for full sync. |

**Returns:** [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") - This builder instance for fluent chaining.

Source: [Core/HandlerBuilder.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/HandlerBuilder.cs#L54)
