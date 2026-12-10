# PenguinConverters.Syntra.Provider.Oracle.ProviderBuilder class

Namespace: [PenguinConverters.Syntra.Provider.Oracle](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md)  
Source: [Provider.Oracle/ProviderBuilder.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L11)

Builds an Oracle [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance from its configuration, credentials and the offset of the previous run.

```csharp
public class ProviderBuilder : IProviderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProviderBuilder  
Implements: [IProviderBuilder](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder")  

## Methods

| Name | Description |
|---|---|
| [AddConfiguration(byte\[\])](#addconfiguration-system-byte) | Adds the serialized configuration for the provider. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Adds the Keyra decryptor used to disclose protected configuration values. |
| [AddDeserializer(Func&lt;byte\[\], Type, object&gt;)](#adddeserializer-system-func-system-byte-system-type-system-object) | Adds a deserializer function for converting byte arrays to typed configuration objects. |
| [AddLogger(ILogger)](#addlogger-microsoft-extensions-logging-ilogger) | Adds a logger instance for diagnostic output. |
| [AddMetadata(byte\[\])](#addmetadata-system-byte) | Adds the serialized metadata for delta synchronization. |
| [Build()](#build) | Builds and returns the configured [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance. |

<a id="addconfiguration-system-byte"></a>

### AddConfiguration(byte\[\])

Adds the serialized configuration for the provider.

```csharp
public void AddConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The serialized configuration bytes (JSON or YAML). |

Implements: [`IProviderBuilder.AddConfiguration`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addconfiguration-system-byte)

Source: [Provider.Oracle/ProviderBuilder.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L27)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Adds the Keyra decryptor used to disclose protected configuration values.

```csharp
public void AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. It is owned by the caller and outlives the provider, so the provider must not dispose it. |

Implements: [`IProviderBuilder.AddDecryptor`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#adddecryptor-penguinconverters-keyra-decryptor)

Source: [Provider.Oracle/ProviderBuilder.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L51)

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

Implements: [`IProviderBuilder.AddDeserializer`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#adddeserializer-system-func-system-byte-system-type-system-object)

Source: [Provider.Oracle/ProviderBuilder.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L39)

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

Implements: [`IProviderBuilder.AddLogger`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addlogger-microsoft-extensions-logging-ilogger)

Source: [Provider.Oracle/ProviderBuilder.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L45)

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

Implements: [`IProviderBuilder.AddMetadata`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addmetadata-system-byte)

Source: [Provider.Oracle/ProviderBuilder.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L33)

<a id="build"></a>

### Build()

Builds and returns the configured [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance.

```csharp
public IProvider Build()
```

**Returns:** [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") - A fully configured provider ready for use.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the configuration cannot be deserialized. |

Implements: [`IProviderBuilder.Build`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#build)

Source: [Provider.Oracle/ProviderBuilder.cs line 58](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/ProviderBuilder.cs#L58)
