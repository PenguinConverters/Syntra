# PenguinConverters.Syntra.Consumer.ActiveDirectory.ConsumerBuilder class

Namespace: [PenguinConverters.Syntra.Consumer.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Consumer.ActiveDirectory.md)  
Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L16)

Builds an Active Directory [`IConsumer`](../PenguinConverters.Syntra.Core.Target/IConsumer.md) instance with LDAP connection configuration, credentials, and property mapping for write-back operations.

```csharp
public class ConsumerBuilder : IConsumerBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ConsumerBuilder  
Implements: [IConsumerBuilder](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md "PenguinConverters.Syntra.Core.Target.IConsumerBuilder")  

## Methods

| Name | Description |
|---|---|
| [AddConfiguration(byte\[\])](#addconfiguration-system-byte) | Adds the serialized configuration for the consumer. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Adds the Keyra decryptor used to disclose protected configuration values. |
| [AddDeserializer(Func&lt;byte\[\], Type, object&gt;)](#adddeserializer-system-func-system-byte-system-type-system-object) | Adds a deserializer function for converting byte arrays to typed configuration objects. |
| [AddLogger(ILogger)](#addlogger-microsoft-extensions-logging-ilogger) | Adds a logger instance for diagnostic output. |
| [AddMetadata(byte\[\])](#addmetadata-system-byte) | Adds the serialized metadata for delta synchronization. |
| [Build()](#build) | Builds and returns the configured [`IConsumer`](../PenguinConverters.Syntra.Core.Target/IConsumer.md) instance. |

<a id="addconfiguration-system-byte"></a>

### AddConfiguration(byte\[\])

Adds the serialized configuration for the consumer.

```csharp
public void AddConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The serialized configuration bytes (JSON or YAML). |

Implements: [`IConsumerBuilder.AddConfiguration`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#addconfiguration-system-byte)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L32)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Adds the Keyra decryptor used to disclose protected configuration values.

```csharp
public void AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. It is owned by the caller and outlives the consumer, so the consumer must not dispose it. |

Implements: [`IConsumerBuilder.AddDecryptor`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#adddecryptor-penguinconverters-keyra-decryptor)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L44)

<a id="adddeserializer-system-func-system-byte-system-type-system-object"></a>

### AddDeserializer(Func&lt;byte\[\], Type, object&gt;)

Adds a deserializer function for converting byte arrays to typed configuration objects.

```csharp
public void AddDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | A function that deserializes a byte array to an object of the specified type. |

Implements: [`IConsumerBuilder.AddDeserializer`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#adddeserializer-system-func-system-byte-system-type-system-object)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L38)

<a id="addlogger-microsoft-extensions-logging-ilogger"></a>

### AddLogger(ILogger)

Adds a logger instance for diagnostic output.

```csharp
public void AddLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

Implements: [`IConsumerBuilder.AddLogger`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#addlogger-microsoft-extensions-logging-ilogger)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L41)

<a id="addmetadata-system-byte"></a>

### AddMetadata(byte\[\])

Adds the serialized metadata for delta synchronization.

```csharp
public void AddMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The metadata bytes from the previous sync, or `null` for full sync. |

Implements: [`IConsumerBuilder.AddMetadata`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#addmetadata-system-byte)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L35)

<a id="build"></a>

### Build()

Builds and returns the configured [`IConsumer`](../PenguinConverters.Syntra.Core.Target/IConsumer.md) instance.

```csharp
public IConsumer Build()
```

**Returns:** [IConsumer](../PenguinConverters.Syntra.Core.Target/IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer") - A fully configured consumer ready for use.

Implements: [`IConsumerBuilder.Build`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md#build)

Source: [Consumer.ActiveDirectory/ConsumerBuilder.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/ConsumerBuilder.cs#L47)
