# PenguinConverters.Syntra.Core.Source.Provider class

Namespace: [PenguinConverters.Syntra.Core.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Source/Provider.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L15)

Abstract base implementation of [`IProvider`](IProvider.md) providing common functionality for configuration deserialization, logging, and credential disclosure.

```csharp
public abstract class Provider : IProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Provider  
Implements: [IProvider](IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider")  
Derived: [PenguinConverters.Syntra.Provider.ActiveDirectory.Provider](../PenguinConverters.Syntra.Provider.ActiveDirectory/Provider.md), [PenguinConverters.Syntra.Provider.AzureSQL.Provider](../PenguinConverters.Syntra.Provider.AzureSQL/Provider.md), [PenguinConverters.Syntra.Provider.DevOps.Provider](../PenguinConverters.Syntra.Provider.DevOps/Provider.md), [PenguinConverters.Syntra.Provider.EntraID.Provider](../PenguinConverters.Syntra.Provider.EntraID/Provider.md), [PenguinConverters.Syntra.Provider.Exchange.Provider](../PenguinConverters.Syntra.Provider.Exchange/Provider.md), [PenguinConverters.Syntra.Provider.Oracle.Provider](../PenguinConverters.Syntra.Provider.Oracle/Provider.md), [PenguinConverters.Syntra.Provider.RESTful.Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md), [PenguinConverters.Syntra.Provider.ServiceNow.Provider](../PenguinConverters.Syntra.Provider.ServiceNow/Provider.md)  

## Properties

| Name | Description |
|---|---|
| [Decryptor](#decryptor) | Gets the Keyra decryptor used to disclose protected configuration values. Owned by the synchronization pipeline; never disposed here. |
| [Deserializer](#deserializer) | Gets the deserializer function for converting byte arrays to typed objects. |
| [HadErrors](#haderrors) | Gets a value indicating whether the retrieval left out anything it should have returned. A provider may complete its stream after a failure; a consumer reads this before it takes what the stream did not carry for deleted. |
| [Logger](#logger) | Gets the logger instance for diagnostic output. |
| [Metadata](#metadata) | Gets the serialized metadata used for delta synchronization (e.g., USN, delta token, timestamp). Returns `null` when no metadata is available (full sync). |
| [RawConfiguration](#rawconfiguration) | Gets or sets the raw configuration bytes. |
| [RawMetadata](#rawmetadata) | Gets or sets the raw metadata bytes for delta synchronization. |
| [SourceSettings](#sourcesettings) | Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way. |

<a id="decryptor"></a>

### Decryptor

Gets the Keyra decryptor used to disclose protected configuration values. Owned by the synchronization pipeline; never disposed here.

```csharp
protected Decryptor? Decryptor { get; private set; }
```

**Type:** [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor")?

Source: [Core/Source/Provider.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L33)

<a id="deserializer"></a>

### Deserializer

Gets the deserializer function for converting byte arrays to typed objects.

```csharp
protected Func<byte[], Type, object>? Deserializer { get; private set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

Source: [Core/Source/Provider.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L27)

<a id="haderrors"></a>

### HadErrors

Gets a value indicating whether the retrieval left out anything it should have returned. A provider may complete its stream after a failure; a consumer reads this before it takes what the stream did not carry for deleted.

```csharp
public virtual bool HadErrors { get; protected set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Implements: [`IProvider.HadErrors`](IProvider.md#haderrors)

Source: [Core/Source/Provider.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L49)

<a id="logger"></a>

### Logger

Gets the logger instance for diagnostic output.

```csharp
protected ILogger Logger { get; private set; }
```

**Type:** [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")

Source: [Core/Source/Provider.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L22)

<a id="metadata"></a>

### Metadata

Gets the serialized metadata used for delta synchronization (e.g., USN, delta token, timestamp). Returns `null` when no metadata is available (full sync).

```csharp
public virtual byte[]? Metadata { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Implements: [`IProvider.Metadata`](IProvider.md#metadata)

Source: [Core/Source/Provider.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L46)

<a id="rawconfiguration"></a>

### RawConfiguration

Gets or sets the raw configuration bytes.

```csharp
protected byte[]? RawConfiguration { get; set; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Source/Provider.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L38)

<a id="rawmetadata"></a>

### RawMetadata

Gets or sets the raw metadata bytes for delta synchronization.

```csharp
protected byte[]? RawMetadata { get; set; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Source/Provider.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L43)

<a id="sourcesettings"></a>

### SourceSettings

Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way.

```csharp
protected virtual object? SourceSettings { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Source: [Core/Source/Provider.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L55)

## Methods

| Name | Description |
|---|---|
| [DeserializeConfiguration&lt;T&gt;()](#deserializeconfiguration-1) | Deserializes the raw configuration bytes to a typed configuration object. |
| [DeserializeMetadata&lt;T&gt;()](#deserializemetadata-1) | Deserializes the raw metadata bytes to a typed metadata object. |
| [ResolveSourceProperties(IEnumerable&lt;string&gt;)](#resolvesourceproperties-system-collections-generic-ienumerable-system-string) | Resolves every name of the source scope among a set of placeholder names. |
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |
| [SetConfiguration(byte\[\])](#setconfiguration-system-byte) | Sets the raw configuration bytes. |
| [SetDecryptor(Decryptor)](#setdecryptor-penguinconverters-keyra-decryptor) | Sets the Keyra decryptor used to disclose protected configuration values. |
| [SetDeserializer(Func&lt;byte\[\], Type, object&gt;)](#setdeserializer-system-func-system-byte-system-type-system-object) | Sets the deserializer function. |
| [SetLogger(ILogger)](#setlogger-microsoft-extensions-logging-ilogger) | Sets the logger instance. |
| [SetMetadata(byte\[\])](#setmetadata-system-byte) | Sets the raw metadata bytes. |
| [TryDisclose(Secret, out char\[\])](#trydisclose-penguinconverters-keyra-settings-secret-system-char) | Discloses a configuration secret, whether it is stored as plaintext or Keyra ciphertext. |
| [TryGetSourceFact(string, out object)](#trygetsourcefact-system-string-system-object) | Resolves a fact about the run that is only known while it runs, such as the server a connector selected. It takes precedence over a setting of the same name. |
| [TryResolveSource(string, out object)](#tryresolvesource-system-string-system-object) | Resolves a name of the source scope: a run-time fact, or a non-secret setting of [`Provider.SourceSettings`](#sourcesettings). |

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

Source: [Core/Source/Provider.cs line 236](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L236)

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

Source: [Core/Source/Provider.cs line 249](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L249)

<a id="resolvesourceproperties-system-collections-generic-ienumerable-system-string"></a>

### ResolveSourceProperties(IEnumerable&lt;string&gt;)

Resolves every name of the source scope among a set of placeholder names.

```csharp
protected Dictionary<string, object?> ResolveSourceProperties(IEnumerable<string> names)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `names` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Placeholder names; those outside the source scope are passed over. |

**Returns:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - The values by their full name, such as `Source:TenantId`.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when a name of the source scope is neither a fact nor a setting holding a plain value. |

Source: [Core/Source/Provider.cs line 190](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L190)

<a id="retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken"></a>

### RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)

Asynchronously streams entities from the source system, projecting only the specified properties.

```csharp
public abstract IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The property names to retrieve for each entity. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")&gt; - An asynchronous stream of entities from the source.

Implements: [`IProvider.RetrieveAsync`](IProvider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Core/Source/Provider.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L62)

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

Source: [Core/Source/Provider.cs line 217](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L217)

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

Source: [Core/Source/Provider.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L86)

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

Source: [Core/Source/Provider.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L77)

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

Source: [Core/Source/Provider.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L68)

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

Source: [Core/Source/Provider.cs line 226](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L226)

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

Source: [Core/Source/Provider.cs line 100](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L100)

<a id="trygetsourcefact-system-string-system-object"></a>

### TryGetSourceFact(string, out object)

Resolves a fact about the run that is only known while it runs, such as the server a connector selected. It takes precedence over a setting of the same name.

```csharp
protected virtual bool TryGetSourceFact(string name, out object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name within the source scope. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When this method returns `true`, the value. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the connector knows the fact.

Source: [Core/Source/Provider.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L130)

<a id="tryresolvesource-system-string-system-object"></a>

### TryResolveSource(string, out object)

Resolves a name of the source scope: a run-time fact, or a non-secret setting of [`Provider.SourceSettings`](#sourcesettings).

```csharp
protected bool TryResolveSource(string name, out object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name within the source scope, compared without regard to case. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When this method returns `true`, the value. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name is a fact or a setting holding a plain value.

Source: [Core/Source/Provider.cs line 144](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/Provider.cs#L144)
