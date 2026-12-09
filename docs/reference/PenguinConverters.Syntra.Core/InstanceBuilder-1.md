# PenguinConverters.Syntra.Core.InstanceBuilder&lt;T&gt; class

Namespace: [PenguinConverters.Syntra.Core](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/InstanceBuilder.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L16)

Dynamically loads connector assemblies and creates provider/consumer instances via reflection. Uses the Builder pattern to configure dependencies before building.

```csharp
public class InstanceBuilder<T> where T : class
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → InstanceBuilder&lt;T&gt;  

**Type parameters**

| Name | Description |
|---|---|
| `T` | The builder interface type: [`IProviderBuilder`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md) or [`IConsumerBuilder`](../PenguinConverters.Syntra.Core.Target/IConsumerBuilder.md). |

## Constructors

| Name | Description |
|---|---|
| [InstanceBuilder(string)](#ctor-system-string) | Initializes a new instance of the [`InstanceBuilder<T>`](InstanceBuilder-1.md) class. |

<a id="ctor-system-string"></a>

### InstanceBuilder(string)

Initializes a new instance of the [`InstanceBuilder<T>`](InstanceBuilder-1.md) class.

```csharp
public InstanceBuilder(string assemblyName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `assemblyName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the assembly containing the connector implementation. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `assemblyName` is null or empty. |

Source: [Core/InstanceBuilder.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L48)

## Fields

| Name | Description |
|---|---|
| [ConnectorDirectoryName](#connectordirectoryname) | Directory beneath the application a connector deployed as a file may be placed in, so that what an operator has added stays visibly apart from what shipped. |

<a id="connectordirectoryname"></a>

### ConnectorDirectoryName

Directory beneath the application a connector deployed as a file may be placed in, so that what an operator has added stays visibly apart from what shipped.

```csharp
public const string ConnectorDirectoryName = "connectors"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/InstanceBuilder.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L24)

## Methods

| Name | Description |
|---|---|
| [Build()](#build) | Loads the assembly, discovers the builder implementation, configures it, and builds the provider or consumer instance. |
| [WithConfiguration(byte\[\])](#withconfiguration-system-byte) | Sets the serialized configuration bytes. |
| [WithDecryptor(Decryptor)](#withdecryptor-penguinconverters-keyra-decryptor) | Sets the Keyra decryptor used to disclose protected configuration values. |
| [WithDeserializer(Func&lt;byte\[\], Type, object&gt;)](#withdeserializer-system-func-system-byte-system-type-system-object) | Sets the deserializer function. |
| [WithLogger(ILogger)](#withlogger-microsoft-extensions-logging-ilogger) | Sets the logger instance. |
| [WithMetadata(byte\[\])](#withmetadata-system-byte) | Sets the serialized metadata bytes for delta synchronization. |
| [WithPublicKey(byte\[\])](#withpublickey-system-byte) | Sets the expected public key for assembly signature validation. |
| [WithPublisher(string)](#withpublisher-system-string) | Sets the publisher a connector's Authenticode signature is expected to name. |

<a id="build"></a>

### Build()

Loads the assembly, discovers the builder implementation, configures it, and builds the provider or consumer instance.

```csharp
public object Build()
```

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") - The built provider or consumer instance.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the assembly cannot be loaded, no implementation is found, or signature validation fails. |

Source: [Core/InstanceBuilder.cs line 152](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L152)

<a id="withconfiguration-system-byte"></a>

### WithConfiguration(byte\[\])

Sets the serialized configuration bytes.

```csharp
public InstanceBuilder<T> WithConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The configuration bytes. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L65)

<a id="withdecryptor-penguinconverters-keyra-decryptor"></a>

### WithDecryptor(Decryptor)

Sets the Keyra decryptor used to disclose protected configuration values.

```csharp
public InstanceBuilder<T> WithDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 98](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L98)

<a id="withdeserializer-system-func-system-byte-system-type-system-object"></a>

### WithDeserializer(Func&lt;byte\[\], Type, object&gt;)

Sets the deserializer function.

```csharp
public InstanceBuilder<T> WithDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | The deserializer function. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L87)

<a id="withlogger-microsoft-extensions-logging-ilogger"></a>

### WithLogger(ILogger)

Sets the logger instance.

```csharp
public InstanceBuilder<T> WithLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 109](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L109)

<a id="withmetadata-system-byte"></a>

### WithMetadata(byte\[\])

Sets the serialized metadata bytes for delta synchronization.

```csharp
public InstanceBuilder<T> WithMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The metadata bytes, or `null` for full sync. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L76)

<a id="withpublickey-system-byte"></a>

### WithPublicKey(byte\[\])

Sets the expected public key for assembly signature validation.

```csharp
public InstanceBuilder<T> WithPublicKey(byte[] publicKey)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `publicKey` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The expected public key bytes. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

Source: [Core/InstanceBuilder.cs line 120](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L120)

<a id="withpublisher-system-string"></a>

### WithPublisher(string)

Sets the publisher a connector's Authenticode signature is expected to name.

```csharp
public InstanceBuilder<T> WithPublisher(string publisher)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `publisher` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The common name of the expected signing certificate. |

**Returns:** [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; - This builder instance for fluent chaining.

**Remarks**

Defaults to the publisher of the assembly this type lives in, so a connector is expected to come from whoever produced the framework it plugs into. A mismatch is reported and does not stop the connector loading: an operator's own build is a legitimate thing to run, and this records what was run rather than deciding it.

Source: [Core/InstanceBuilder.cs line 137](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/InstanceBuilder.cs#L137)
