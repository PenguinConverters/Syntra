# PenguinConverters.Syntra.Provider.EntraID.ProviderBuilder class

Namespace: [PenguinConverters.Syntra.Provider.EntraID](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md)  
Source: [Provider.EntraID/ProviderBuilder.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L20)

Builds an Entra ID [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance with a Microsoft Graph client, credentials, and delta token state.

```csharp
public class ProviderBuilder : IProviderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProviderBuilder  
Implements: [IProviderBuilder](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder")  

## Fields

| Name | Description |
|---|---|
| [DefaultScopeSuffix](#defaultscopesuffix) | The scope requested for the Graph service root, which grants the application permissions consented to the service principal. |

<a id="defaultscopesuffix"></a>

### DefaultScopeSuffix

The scope requested for the Graph service root, which grants the application permissions consented to the service principal.

```csharp
public const string DefaultScopeSuffix = "/.default"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/ProviderBuilder.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L28)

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

Source: [Provider.EntraID/ProviderBuilder.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L56)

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

Source: [Provider.EntraID/ProviderBuilder.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L80)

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

Source: [Provider.EntraID/ProviderBuilder.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L68)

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

Source: [Provider.EntraID/ProviderBuilder.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L74)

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

Source: [Provider.EntraID/ProviderBuilder.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L62)

<a id="build"></a>

### Build()

Builds and returns the configured [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance.

```csharp
public IProvider Build()
```

**Returns:** [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") - A fully configured provider ready for use.

Implements: [`IProviderBuilder.Build`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#build)

Source: [Provider.EntraID/ProviderBuilder.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/ProviderBuilder.cs#L86)
