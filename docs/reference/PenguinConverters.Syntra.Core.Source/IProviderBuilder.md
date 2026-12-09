# PenguinConverters.Syntra.Core.Source.IProviderBuilder interface

Namespace: [PenguinConverters.Syntra.Core.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Source/IProviderBuilder.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L10)

Builds an [`IProvider`](IProvider.md) instance with the required dependencies. Each connector assembly implements this interface to provide its own builder.

```csharp
public interface IProviderBuilder
```

Implemented by: [PenguinConverters.Syntra.Provider.ActiveDirectory.ProviderBuilder](../PenguinConverters.Syntra.Provider.ActiveDirectory/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.AzureSQL.ProviderBuilder](../PenguinConverters.Syntra.Provider.AzureSQL/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.DevOps.ProviderBuilder](../PenguinConverters.Syntra.Provider.DevOps/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.EntraID.ProviderBuilder](../PenguinConverters.Syntra.Provider.EntraID/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Exchange.ProviderBuilder](../PenguinConverters.Syntra.Provider.Exchange/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Oracle.ProviderBuilder](../PenguinConverters.Syntra.Provider.Oracle/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.RESTful.ProviderBuilder](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.ServiceNow.ProviderBuilder](../PenguinConverters.Syntra.Provider.ServiceNow/ProviderBuilder.md)  

## Methods

| Name | Description |
|---|---|
| [AddConfiguration(byte\[\])](#addconfiguration-system-byte) | Adds the serialized configuration for the provider. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Adds the Keyra decryptor used to disclose protected configuration values. |
| [AddDeserializer(Func&lt;byte\[\], Type, object&gt;)](#adddeserializer-system-func-system-byte-system-type-system-object) | Adds a deserializer function for converting byte arrays to typed configuration objects. |
| [AddLogger(ILogger)](#addlogger-microsoft-extensions-logging-ilogger) | Adds a logger instance for diagnostic output. |
| [AddMetadata(byte\[\])](#addmetadata-system-byte) | Adds the serialized metadata for delta synchronization. |
| [Build()](#build) | Builds and returns the configured [`IProvider`](IProvider.md) instance. |

<a id="addconfiguration-system-byte"></a>

### AddConfiguration(byte\[\])

Adds the serialized configuration for the provider.

```csharp
void AddConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The serialized configuration bytes (JSON or YAML). |

Source: [Core/Source/IProviderBuilder.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L18)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Adds the Keyra decryptor used to disclose protected configuration values.

```csharp
void AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. It is owned by the caller and outlives the provider, so the provider must not dispose it. |

Source: [Core/Source/IProviderBuilder.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L45)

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

Source: [Core/Source/IProviderBuilder.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L30)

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

Source: [Core/Source/IProviderBuilder.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L36)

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

Source: [Core/Source/IProviderBuilder.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L24)

<a id="build"></a>

### Build()

Builds and returns the configured [`IProvider`](IProvider.md) instance.

```csharp
IProvider Build()
```

**Returns:** [IProvider](IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") - A fully configured provider ready for use.

Source: [Core/Source/IProviderBuilder.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProviderBuilder.cs#L51)
