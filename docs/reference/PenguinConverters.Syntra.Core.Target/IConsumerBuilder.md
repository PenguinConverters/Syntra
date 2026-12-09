# PenguinConverters.Syntra.Core.Target.IConsumerBuilder interface

Namespace: [PenguinConverters.Syntra.Core.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Target/IConsumerBuilder.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L10)

Builds an [`IConsumer`](IConsumer.md) instance with the required dependencies. Each connector assembly implements this interface to provide its own builder.

```csharp
public interface IConsumerBuilder
```

Implemented by: [PenguinConverters.Syntra.Consumer.ActiveDirectory.ConsumerBuilder](../PenguinConverters.Syntra.Consumer.ActiveDirectory/ConsumerBuilder.md), [PenguinConverters.Syntra.Consumer.AzureSQL.ConsumerBuilder](../PenguinConverters.Syntra.Consumer.AzureSQL/ConsumerBuilder.md), [PenguinConverters.Syntra.Consumer.SchemaDesigner.ConsumerBuilder](../PenguinConverters.Syntra.Consumer.SchemaDesigner/ConsumerBuilder.md)  

## Methods

| Name | Description |
|---|---|
| [AddConfiguration(byte\[\])](#addconfiguration-system-byte) | Adds the serialized configuration for the consumer. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Adds the Keyra decryptor used to disclose protected configuration values. |
| [AddDeserializer(Func&lt;byte\[\], Type, object&gt;)](#adddeserializer-system-func-system-byte-system-type-system-object) | Adds a deserializer function for converting byte arrays to typed configuration objects. |
| [AddLogger(ILogger)](#addlogger-microsoft-extensions-logging-ilogger) | Adds a logger instance for diagnostic output. |
| [AddMetadata(byte\[\])](#addmetadata-system-byte) | Adds the serialized metadata for delta synchronization. |
| [Build()](#build) | Builds and returns the configured [`IConsumer`](IConsumer.md) instance. |

<a id="addconfiguration-system-byte"></a>

### AddConfiguration(byte\[\])

Adds the serialized configuration for the consumer.

```csharp
void AddConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The serialized configuration bytes (JSON or YAML). |

Source: [Core/Target/IConsumerBuilder.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L18)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Adds the Keyra decryptor used to disclose protected configuration values.

```csharp
void AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. It is owned by the caller and outlives the consumer, so the consumer must not dispose it. |

Source: [Core/Target/IConsumerBuilder.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L45)

<a id="adddeserializer-system-func-system-byte-system-type-system-object"></a>

### AddDeserializer(Func&lt;byte\[\], Type, object&gt;)

Adds a deserializer function for converting byte arrays to typed configuration objects.

```csharp
void AddDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | A function that deserializes a byte array to an object of the specified type. |

Source: [Core/Target/IConsumerBuilder.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L30)

<a id="addlogger-microsoft-extensions-logging-ilogger"></a>

### AddLogger(ILogger)

Adds a logger instance for diagnostic output.

```csharp
void AddLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

Source: [Core/Target/IConsumerBuilder.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L36)

<a id="addmetadata-system-byte"></a>

### AddMetadata(byte\[\])

Adds the serialized metadata for delta synchronization.

```csharp
void AddMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The metadata bytes from the previous sync, or `null` for full sync. |

Source: [Core/Target/IConsumerBuilder.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L24)

<a id="build"></a>

### Build()

Builds and returns the configured [`IConsumer`](IConsumer.md) instance.

```csharp
IConsumer Build()
```

**Returns:** [IConsumer](IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer") - A fully configured consumer ready for use.

Source: [Core/Target/IConsumerBuilder.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumerBuilder.cs#L51)
