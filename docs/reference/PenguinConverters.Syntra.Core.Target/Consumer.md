# PenguinConverters.Syntra.Core.Target.Consumer class

Namespace: [PenguinConverters.Syntra.Core.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Target/Consumer.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L13)

Abstract base implementation of [`IConsumer`](IConsumer.md) providing common functionality for configuration deserialization, logging, and credential disclosure.

```csharp
public abstract class Consumer : IConsumer
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Consumer  
Implements: [IConsumer](IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer")  
Derived: [PenguinConverters.Syntra.Consumer.ActiveDirectory.Consumer](../PenguinConverters.Syntra.Consumer.ActiveDirectory/Consumer.md), [PenguinConverters.Syntra.Consumer.AzureSQL.Consumer](../PenguinConverters.Syntra.Consumer.AzureSQL/Consumer.md), [PenguinConverters.Syntra.Consumer.SchemaDesigner.Consumer](../PenguinConverters.Syntra.Consumer.SchemaDesigner/Consumer.md)  

## Properties

| Name | Description |
|---|---|
| [Decryptor](#decryptor) | Gets the Keyra decryptor used to disclose protected configuration values. Owned by the synchronization pipeline; never disposed here. |
| [Deserializer](#deserializer) | Gets the deserializer function for converting byte arrays to typed objects. |
| [HadErrors](#haderrors) | Gets a value indicating whether errors occurred during synchronization. |
| [Logger](#logger) | Gets the logger instance for diagnostic output. |
| [RawConfiguration](#rawconfiguration) | Gets or sets the raw configuration bytes. |
| [RawMetadata](#rawmetadata) | Gets or sets the raw metadata bytes for delta synchronization. |

<a id="decryptor"></a>

### Decryptor

Gets the Keyra decryptor used to disclose protected configuration values. Owned by the synchronization pipeline; never disposed here.

```csharp
protected Decryptor? Decryptor { get; private set; }
```

**Type:** [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor")?

Source: [Core/Target/Consumer.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L31)

<a id="deserializer"></a>

### Deserializer

Gets the deserializer function for converting byte arrays to typed objects.

```csharp
protected Func<byte[], Type, object>? Deserializer { get; private set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

Source: [Core/Target/Consumer.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L25)

<a id="haderrors"></a>

### HadErrors

Gets a value indicating whether errors occurred during synchronization.

```csharp
public virtual bool HadErrors { get; protected set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Implements: [`IConsumer.HadErrors`](IConsumer.md#haderrors)

Source: [Core/Target/Consumer.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L44)

<a id="logger"></a>

### Logger

Gets the logger instance for diagnostic output.

```csharp
protected ILogger Logger { get; private set; }
```

**Type:** [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")

Source: [Core/Target/Consumer.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L20)

<a id="rawconfiguration"></a>

### RawConfiguration

Gets or sets the raw configuration bytes.

```csharp
protected byte[]? RawConfiguration { get; set; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Target/Consumer.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L36)

<a id="rawmetadata"></a>

### RawMetadata

Gets or sets the raw metadata bytes for delta synchronization.

```csharp
protected byte[]? RawMetadata { get; set; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Target/Consumer.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L41)

## Methods

| Name | Description |
|---|---|
| [DeserializeConfiguration&lt;T&gt;()](#deserializeconfiguration-1) | Deserializes the raw configuration bytes to a typed configuration object. |
| [DeserializeMetadata&lt;T&gt;()](#deserializemetadata-1) | Deserializes the raw metadata bytes to a typed metadata object. |
| [FinalizeAsync(IProvider, CancellationToken)](#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously finalizes the synchronization, performing any cleanup or post-processing. |
| [SetConfiguration(byte\[\])](#setconfiguration-system-byte) | Sets the raw configuration bytes. |
| [SetDecryptor(Decryptor)](#setdecryptor-penguinconverters-keyra-decryptor) | Sets the Keyra decryptor used to disclose protected configuration values. |
| [SetDeserializer(Func&lt;byte\[\], Type, object&gt;)](#setdeserializer-system-func-system-byte-system-type-system-object) | Sets the deserializer function. |
| [SetLogger(ILogger)](#setlogger-microsoft-extensions-logging-ilogger) | Sets the logger instance. |
| [SetMetadata(byte\[\])](#setmetadata-system-byte) | Sets the raw metadata bytes. |
| [SynchronizeAsync(IProvider, CancellationToken)](#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously synchronizes entities from the given provider to the target system. |
| [TryDisclose(Secret, out char\[\])](#trydisclose-penguinconverters-keyra-settings-secret-system-char) | Discloses a configuration secret, whether it is stored as plaintext or Keyra ciphertext. |

<a id="deserializeconfiguration-1"></a>

### DeserializeConfiguration&lt;T&gt;()

Deserializes the raw configuration bytes to a typed configuration object.

```csharp
protected T? DeserializeConfiguration<T>() where T : class
```

**Type parameters**

| Name | Description |
|---|---|
| `T` | The configuration type. |

**Returns:** T? - The deserialized configuration, or the default value if no configuration or deserializer is set.

Source: [Core/Target/Consumer.cs line 138](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L138)

<a id="deserializemetadata-1"></a>

### DeserializeMetadata&lt;T&gt;()

Deserializes the raw metadata bytes to a typed metadata object.

```csharp
protected T? DeserializeMetadata<T>() where T : class
```

**Type parameters**

| Name | Description |
|---|---|
| `T` | The metadata type. |

**Returns:** T? - The deserialized metadata, or the default value if no metadata or deserializer is set.

Source: [Core/Target/Consumer.cs line 151](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L151)

<a id="finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### FinalizeAsync(IProvider, CancellationToken)

Asynchronously finalizes the synchronization, performing any cleanup or post-processing.

```csharp
public abstract Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider used during synchronization. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the finalization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when finalization has finished.

Implements: [`IConsumer.FinalizeAsync`](IConsumer.md#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Core/Target/Consumer.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L54)

<a id="setconfiguration-system-byte"></a>

### SetConfiguration(byte\[\])

Sets the raw configuration bytes.

```csharp
public void SetConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The configuration bytes. |

Source: [Core/Target/Consumer.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L119)

<a id="setdecryptor-penguinconverters-keyra-decryptor"></a>

### SetDecryptor(Decryptor)

Sets the Keyra decryptor used to disclose protected configuration values.

```csharp
public void SetDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. |

Source: [Core/Target/Consumer.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L78)

<a id="setdeserializer-system-func-system-byte-system-type-system-object"></a>

### SetDeserializer(Func&lt;byte\[\], Type, object&gt;)

Sets the deserializer function.

```csharp
public void SetDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | The deserializer function. |

Source: [Core/Target/Consumer.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L69)

<a id="setlogger-microsoft-extensions-logging-ilogger"></a>

### SetLogger(ILogger)

Sets the logger instance.

```csharp
public void SetLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

Source: [Core/Target/Consumer.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L60)

<a id="setmetadata-system-byte"></a>

### SetMetadata(byte\[\])

Sets the raw metadata bytes.

```csharp
public void SetMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The metadata bytes. |

Source: [Core/Target/Consumer.cs line 128](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L128)

<a id="synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### SynchronizeAsync(IProvider, CancellationToken)

Asynchronously synchronizes entities from the given provider to the target system.

```csharp
public abstract Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider to read entities from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the synchronization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when synchronization has finished.

Implements: [`IConsumer.SynchronizeAsync`](IConsumer.md#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Core/Target/Consumer.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L51)

<a id="trydisclose-penguinconverters-keyra-settings-secret-system-char"></a>

### TryDisclose(Secret, out char\[\])

Discloses a configuration secret, whether it is stored as plaintext or Keyra ciphertext.

```csharp
protected bool TryDisclose(Secret? secret, out char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secret` | [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")? | The configured secret, or `null` if the setting was omitted. |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | When this method returns `true`, the disclosed characters. The caller owns the array and should clear it once the credential has been used. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value was disclosed; otherwise, `false`.

Source: [Core/Target/Consumer.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/Consumer.cs#L92)
