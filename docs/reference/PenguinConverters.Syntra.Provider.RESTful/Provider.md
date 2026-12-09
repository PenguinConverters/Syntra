# PenguinConverters.Syntra.Provider.RESTful.Provider class

Namespace: [PenguinConverters.Syntra.Provider.RESTful](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Provider.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L51)

A source provider for a RESTful HTTP API, driven entirely by configuration.

```csharp
public class Provider : Provider, IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  
Derived: [PenguinConverters.Syntra.Provider.AzureResources.Provider](../PenguinConverters.Syntra.Provider.AzureResources/Provider.md), [PenguinConverters.Syntra.Provider.CMDB.Provider](../PenguinConverters.Syntra.Provider.CMDB/Provider.md), [PenguinConverters.Syntra.Provider.Ciphersuite.Provider](../PenguinConverters.Syntra.Provider.Ciphersuite/Provider.md), [PenguinConverters.Syntra.Provider.Infoblox.Provider](../PenguinConverters.Syntra.Provider.Infoblox/Provider.md), [PenguinConverters.Syntra.Provider.Tenable.Provider](../PenguinConverters.Syntra.Provider.Tenable/Provider.md), [PenguinConverters.Syntra.Provider.Tufin.Provider](../PenguinConverters.Syntra.Provider.Tufin/Provider.md)  

## Remarks

This is a working connector on its own: a configuration naming a service root, an endpoint, credentials and the shape of the response is enough, and the synchronization pipeline can load this assembly directly. [`Provider.RetrieveAsync`](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) is implemented here and is not meant to be replaced - an API that does something unusual is accommodated through the hooks below, each of which is a `protected virtual` method whose default implementation invokes an optional delegate. A derived connector overrides the method; a host wiring one up assigns the delegate; neither has to restate the retrieval loop.

- [`Provider.ValueHandlers`](#valuehandlers) and [`Provider.ValueHandler`](#valuehandler) - coerce a raw property value to the type a consumer should store, per property name or across the board.
- [`Provider.EntryTransform`](#entrytransform) - reshape, tag or drop a whole record before it becomes an entity.
- [`Provider.StateSelector`](#stateselector) and [`Provider.IdentitySelector`](#identityselector) - decide what an object's synchronization state and identity are when configuration cannot express it.
- [`Provider.ContentReader`](#contentreader) - read a response body that is not JSON.
- [`Provider.EndPointResolver`](#endpointresolver) - resolve an endpoint that has to be looked up before it can be read.

Authentication is the seam of [`ProviderBuilder`](ProviderBuilder.md) rather than of this type, because it is settled before the first request is made.

## Properties

| Name | Description |
|---|---|
| [Configuration](#configuration) | Gets or sets the endpoint configuration. Assigned by [`ProviderBuilder`](ProviderBuilder.md). |
| [ContentReader](#contentreader) | Gets or sets the reader for a response body that is not JSON, such as a CSV export. It streams one property bag per record. |
| [EndPointResolver](#endpointresolver) | Gets or sets the delegate resolving an endpoint that cannot be written down in full - one naming a report whose identifier has to be looked up first, for instance. It runs after the parent placeholders have been substituted. |
| [EntryTransform](#entrytransform) | Gets or sets the transform applied to a whole record once its values have been handled. Returning `null` drops the record; returning a different property bag replaces it. |
| [IdentitySelector](#identityselector) | Gets or sets the delegate deciding the identity of a record, for an API whose key is composite or derived. |
| [ReadsContent](#readscontent) | Gets a value indicating whether response bodies are read by [`Provider.ReadContent`](#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) rather than parsed as JSON. A connector for an API that never answers with JSON overrides this to `true` so that its reader applies without a delegate being assigned. |
| [RestClient](#restclient) | Gets or sets the reader the endpoints are read through. Assigned by [`ProviderBuilder`](ProviderBuilder.md), which owns its construction. |
| [SourceSettings](#sourcesettings) | Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way. |
| [State](#state) | Gets or sets the watermark this run resumes from and records. |
| [StateSelector](#stateselector) | Gets or sets the delegate deciding the synchronization state of a record, for an API whose deletion marker is more than a property equal to a value. |
| [ValueHandler](#valuehandler) | Gets or sets the handler applied to every property that has no entry in [`Provider.ValueHandlers`](#valuehandlers). It receives the property name and the value. |
| [ValueHandlers](#valuehandlers) | Gets the per-property value handlers, keyed by property name and compared case-insensitively. A handler receives the value as the response carried it - a string, a number, a boolean, or the raw JSON text of a nested object - and returns what the consumer should store. |

<a id="configuration"></a>

### Configuration

Gets or sets the endpoint configuration. Assigned by [`ProviderBuilder`](ProviderBuilder.md).

```csharp
public Configuration? Configuration { get; set; }
```

**Type:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")?

Source: [Provider.RESTful/Provider.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L92)

<a id="contentreader"></a>

### ContentReader

Gets or sets the reader for a response body that is not JSON, such as a CSV export. It streams one property bag per record.

```csharp
public Func<Stream, Configuration, CancellationToken, IAsyncEnumerable<QuickDictionary>>? ContentReader { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-4 "System.Func<T1, T2, T3, TResult>")&lt;[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken"), [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt;&gt;?

Source: [Provider.RESTful/Provider.cs line 156](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L156)

<a id="endpointresolver"></a>

### EndPointResolver

Gets or sets the delegate resolving an endpoint that cannot be written down in full - one naming a report whose identifier has to be looked up first, for instance. It runs after the parent placeholders have been substituted.

```csharp
public Func<Configuration, string, CancellationToken, ValueTask<string>>? EndPointResolver { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-4 "System.Func<T1, T2, T3, TResult>")&lt;[Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken"), [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1 "System.Threading.Tasks.ValueTask<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt;?

Source: [Provider.RESTful/Provider.cs line 163](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L163)

<a id="entrytransform"></a>

### EntryTransform

Gets or sets the transform applied to a whole record once its values have been handled. Returning `null` drops the record; returning a different property bag replaces it.

```csharp
public Func<QuickDictionary, Configuration, QuickDictionary?>? EntryTransform { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")?&gt;?

Source: [Provider.RESTful/Provider.cs line 138](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L138)

<a id="identityselector"></a>

### IdentitySelector

Gets or sets the delegate deciding the identity of a record, for an API whose key is composite or derived.

```csharp
public Func<QuickDictionary, Configuration, string?>? IdentitySelector { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

Source: [Provider.RESTful/Provider.cs line 150](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L150)

<a id="readscontent"></a>

### ReadsContent

Gets a value indicating whether response bodies are read by [`Provider.ReadContent`](#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) rather than parsed as JSON. A connector for an API that never answers with JSON overrides this to `true` so that its reader applies without a delegate being assigned.

```csharp
protected virtual bool ReadsContent { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Provider.RESTful/Provider.cs line 170](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L170)

<a id="restclient"></a>

### RestClient

Gets or sets the reader the endpoints are read through. Assigned by [`ProviderBuilder`](ProviderBuilder.md), which owns its construction.

```csharp
public RestClient? RestClient { get; set; }
```

**Type:** [RestClient](../PenguinConverters.Syntra.Provider.RESTful.Source/RestClient.md "PenguinConverters.Syntra.Provider.RESTful.Source.RestClient")?

Source: [Provider.RESTful/Provider.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L105)

<a id="sourcesettings"></a>

### SourceSettings

Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way.

```csharp
protected override object? SourceSettings { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Overrides: [`Provider.SourceSettings`](../PenguinConverters.Syntra.Core.Source/Provider.md#sourcesettings)

Source: [Provider.RESTful/Provider.cs line 99](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L99)

<a id="state"></a>

### State

Gets or sets the watermark this run resumes from and records.

```csharp
public State State { get; set; }
```

**Type:** [State](../PenguinConverters.Syntra.Provider.RESTful.Settings/State.md "PenguinConverters.Syntra.Provider.RESTful.Settings.State")

Source: [Provider.RESTful/Provider.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L114)

<a id="stateselector"></a>

### StateSelector

Gets or sets the delegate deciding the synchronization state of a record, for an API whose deletion marker is more than a property equal to a value.

```csharp
public Func<QuickDictionary, Configuration, EntityState>? StateSelector { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [EntityState](../PenguinConverters.Syntra.Core.Entities/EntityState.md "PenguinConverters.Syntra.Core.Entities.EntityState")&gt;?

Source: [Provider.RESTful/Provider.cs line 144](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L144)

<a id="valuehandler"></a>

### ValueHandler

Gets or sets the handler applied to every property that has no entry in [`Provider.ValueHandlers`](#valuehandlers). It receives the property name and the value.

```csharp
public Func<string, object?, object?>? ValueHandler { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?, [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;?

Source: [Provider.RESTful/Provider.cs line 132](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L132)

<a id="valuehandlers"></a>

### ValueHandlers

Gets the per-property value handlers, keyed by property name and compared case-insensitively. A handler receives the value as the response carried it - a string, a number, a boolean, or the raw JSON text of a nested object - and returns what the consumer should store.

```csharp
public IDictionary<string, Func<object?, object?>> ValueHandlers { get; }
```

**Type:** [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?, [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;

Source: [Provider.RESTful/Provider.cs line 126](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L126)

## Methods

| Name | Description |
|---|---|
| [AddValueHandler(string, Func&lt;object, object&gt;)](#addvaluehandler-system-string-system-func-system-object-system-object) | Registers a value handler for one property. |
| [ApplyConfiguration()](#applyconfiguration) | Deserializes the raw configuration bytes and applies them to this provider. |
| [Dispose()](#dispose) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. |
| [Dispose(bool)](#dispose-system-boolean) | Releases the resources held by this provider. |
| [InitializeState()](#initializestate) | Initializes the watermark from the raw metadata bytes. |
| [PrepareConfiguration(Configuration, string\[\], DateTime?)](#prepareconfiguration-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-nullable-system-datetime) | Prepares an endpoint and its children for retrieval by adding the property projection, the delta filter and the paging parameters to what was configured. |
| [ReadConfiguration()](#readconfiguration) | Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it. |
| [ReadContent(Stream, Configuration, CancellationToken)](#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) | Reads a response body that is not JSON. |
| [ResolveConfiguredState(QuickDictionary, Configuration)](#resolveconfiguredstate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) | Decides the synchronization state of a record from the configured deletion marker, which is what [`Provider.ResolveState`](#resolvestate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) does when no delegate is assigned. It stays available to a derived connector that wants to fall back to it. |
| [ResolveEndPointAsync(Configuration, string, CancellationToken)](#resolveendpointasync-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-threading-cancellationtoken) | Resolves an endpoint whose address is not known until the run starts. The parent placeholders have already been substituted by the time it is called. |
| [ResolveIdentity(QuickDictionary, Configuration)](#resolveidentity-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) | Decides the identity of a record. |
| [ResolveState(QuickDictionary, Configuration)](#resolvestate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) | Decides the synchronization state of a record. |
| [ResolveValue(string, object)](#resolvevalue-system-string-system-object) | Coerces one property value to what the consumer should store. |
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |
| [TransformEntry(QuickDictionary, Configuration)](#transformentry-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) | Reshapes a record once its values have been handled. |
| [TryDiscloseSecret(Secret, out char\[\])](#trydisclosesecret-penguinconverters-keyra-settings-secret-system-char) | Discloses a configured secret on behalf of [`ProviderBuilder`](ProviderBuilder.md), which assembles the credentials but has no access to the protected disclosure helper this provider inherits. |

<a id="addvaluehandler-system-string-system-func-system-object-system-object"></a>

### AddValueHandler(string, Func&lt;object, object&gt;)

Registers a value handler for one property.

```csharp
public Provider AddValueHandler(string propertyName, Func<object?, object?> handler)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `propertyName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The property the handler applies to. |
| `handler` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?, [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The handler. |

**Returns:** [Provider](Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") - This provider, so that registrations chain.

Source: [Provider.RESTful/Provider.cs line 326](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L326)

<a id="applyconfiguration"></a>

### ApplyConfiguration()

Deserializes the raw configuration bytes and applies them to this provider.

```csharp
public void ApplyConfiguration()
```

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when deserialization fails. |

Source: [Provider.RESTful/Provider.cs line 282](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L282)

<a id="dispose"></a>

### Dispose()

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Provider.RESTful/Provider.cs line 1334](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L1334)

<a id="dispose-system-boolean"></a>

### Dispose(bool)

Releases the resources held by this provider.

```csharp
protected virtual void Dispose(bool disposing)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `disposing` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` when called from [`Provider.Dispose`](#dispose); `false` from a finalizer. |

Source: [Provider.RESTful/Provider.cs line 1346](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L1346)

<a id="initializestate"></a>

### InitializeState()

Initializes the watermark from the raw metadata bytes.

```csharp
public void InitializeState()
```

Source: [Provider.RESTful/Provider.cs line 297](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L297)

<a id="prepareconfiguration-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-nullable-system-datetime"></a>

### PrepareConfiguration(Configuration, string\[\], DateTime?)

Prepares an endpoint and its children for retrieval by adding the property projection, the delta filter and the paging parameters to what was configured.

```csharp
protected virtual void PrepareConfiguration(Configuration configuration, string[] properties, DateTime? offset)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint configuration. |
| `properties` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | The property names the consumer asked for. |
| `offset` | [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")? | The watermark this run resumes from, or `null` for a full pass. |

Source: [Provider.RESTful/Provider.cs line 353](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L353)

<a id="readconfiguration"></a>

### ReadConfiguration()

Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it.

```csharp
protected virtual Configuration? ReadConfiguration()
```

**Returns:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")? - The configuration, or `null` when none could be deserialized.

Source: [Provider.RESTful/Provider.cs line 341](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L341)

<a id="readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken"></a>

### ReadContent(Stream, Configuration, CancellationToken)

Reads a response body that is not JSON.

```csharp
protected virtual IAsyncEnumerable<QuickDictionary> ReadContent(Stream content, Configuration configuration, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `content` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream") | The response body. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the read. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per record.

Source: [Provider.RESTful/Provider.cs line 486](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L486)

<a id="resolveconfiguredstate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration"></a>

### ResolveConfiguredState(QuickDictionary, Configuration)

Decides the synchronization state of a record from the configured deletion marker, which is what [`Provider.ResolveState`](#resolvestate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration) does when no delegate is assigned. It stays available to a derived connector that wants to fall back to it.

```csharp
protected EntityState ResolveConfiguredState(QuickDictionary properties, Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The record. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |

**Returns:** [EntityState](../PenguinConverters.Syntra.Core.Entities/EntityState.md "PenguinConverters.Syntra.Core.Entities.EntityState") - The state.

Source: [Provider.RESTful/Provider.cs line 423](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L423)

<a id="resolveendpointasync-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-threading-cancellationtoken"></a>

### ResolveEndPointAsync(Configuration, string, CancellationToken)

Resolves an endpoint whose address is not known until the run starts. The parent placeholders have already been substituted by the time it is called.

```csharp
protected virtual ValueTask<string> ResolveEndPointAsync(Configuration configuration, string endPoint, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint configuration. |
| `endPoint` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The endpoint as configuration and placeholders left it. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1 "System.Threading.Tasks.ValueTask<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The endpoint to read.

Source: [Provider.RESTful/Provider.cs line 469](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L469)

<a id="resolveidentity-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration"></a>

### ResolveIdentity(QuickDictionary, Configuration)

Decides the identity of a record.

```csharp
protected virtual string? ResolveIdentity(QuickDictionary properties, Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The record. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The identity, or `null` when the record carries none.

Source: [Provider.RESTful/Provider.cs line 447](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L447)

<a id="resolvestate-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration"></a>

### ResolveState(QuickDictionary, Configuration)

Decides the synchronization state of a record.

```csharp
protected virtual EntityState ResolveState(QuickDictionary properties, Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The record. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |

**Returns:** [EntityState](../PenguinConverters.Syntra.Core.Entities/EntityState.md "PenguinConverters.Syntra.Core.Entities.EntityState") - The state.

Source: [Provider.RESTful/Provider.cs line 408](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L408)

<a id="resolvevalue-system-string-system-object"></a>

### ResolveValue(string, object)

Coerces one property value to what the consumer should store.

```csharp
protected virtual object? ResolveValue(string propertyName, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `propertyName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The property name. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value as the response carried it. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The value to store.

Source: [Provider.RESTful/Provider.cs line 379](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L379)

<a id="retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken"></a>

### RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)

Asynchronously streams entities from the source system, projecting only the specified properties.

```csharp
public override IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The property names to retrieve for each entity. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")&gt; - An asynchronous stream of entities from the source.

Overrides: [`Provider.RetrieveAsync`](../PenguinConverters.Syntra.Core.Source/Provider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Provider.RESTful/Provider.cs line 177](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L177)

<a id="transformentry-penguinconverters-syntra-core-types-quickdictionary-penguinconverters-syntra-provider-restful-source-configuration"></a>

### TransformEntry(QuickDictionary, Configuration)

Reshapes a record once its values have been handled.

```csharp
protected virtual QuickDictionary? TransformEntry(QuickDictionary properties, Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The record. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |

**Returns:** [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")? - The record to carry forward, or `null` to drop it.

Source: [Provider.RESTful/Provider.cs line 397](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L397)

<a id="trydisclosesecret-penguinconverters-keyra-settings-secret-system-char"></a>

### TryDiscloseSecret(Secret, out char\[\])

Discloses a configured secret on behalf of [`ProviderBuilder`](ProviderBuilder.md), which assembles the credentials but has no access to the protected disclosure helper this provider inherits.

```csharp
public bool TryDiscloseSecret(Secret? secret, out char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secret` | [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")? | The configured secret, or `null` if the setting was omitted. |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | When this method returns `true`, the disclosed characters. The caller owns the array and should clear it once the credential has been used. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value was disclosed; otherwise, `false`.

Source: [Provider.RESTful/Provider.cs line 315](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Provider.cs#L315)
