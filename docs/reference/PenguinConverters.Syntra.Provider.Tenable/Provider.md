# PenguinConverters.Syntra.Provider.Tenable.Provider class

Namespace: [PenguinConverters.Syntra.Provider.Tenable](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Provider.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L38)

Tenable source provider, reading a scan report export.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Two things set a Tenable read apart from a plain JSON API, and each is one of the seams [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md) offers rather than a reimplementation of the retrieval:

- A report downloads as a delimited export, so the response body is read by [`DelimitedReader`](../PenguinConverters.Syntra.Provider.Tenable.Source/DelimitedReader.md) instead of being parsed as JSON.
- A report's identifier changes every time it runs, so an endpoint may name the report instead - `rest/report/<%ReportId(Weekly Scan)%>/download` - and the identifier is looked up when the retrieval starts.

The composite API key header, the transport and the retry pipeline all come from the base.

Setting [`Configuration.Plugin`](../PenguinConverters.Syntra.Provider.Tenable.Source/Configuration.md#plugin) to [`Plugin.Nessus`](../PenguinConverters.Syntra.Provider.Tenable.Source/Plugin.md#nessus) additionally expands each exported row into the observations its plugin output describes - one record per certificate, cipher suite, SSH algorithm or SSH version - so that what the scan printed as text becomes queryable. That expansion is [`NessusContentReader`](../PenguinConverters.Syntra.Provider.Tenable.Nessus/NessusContentReader.md), built as the content-reader delegate the base provider calls; assigning [`Provider.ContentReader`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#contentreader) replaces it with another.

## Fields

| Name | Description |
|---|---|
| [LegacyReportIdFunction](#legacyreportidfunction) | Name the legacy connector used for the same call, accepted so that an endpoint carried over from it keeps working. |
| [ReportIdFunction](#reportidfunction) | Name of the call that resolves a report's identifier from its name. |

<a id="legacyreportidfunction"></a>

### LegacyReportIdFunction

Name the legacy connector used for the same call, accepted so that an endpoint carried over from it keeps working.

```csharp
public const string LegacyReportIdFunction = "GETReportMaxId"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Provider.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L51)

<a id="reportidfunction"></a>

### ReportIdFunction

Name of the call that resolves a report's identifier from its name.

```csharp
public const string ReportIdFunction = "ReportId"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Provider.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L45)

## Properties

| Name | Description |
|---|---|
| [ReadsContent](#readscontent) | Gets a value indicating whether response bodies are read by [`Provider.ReadContent`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) rather than parsed as JSON. A connector for an API that never answers with JSON overrides this to `true` so that its reader applies without a delegate being assigned. |

<a id="readscontent"></a>

### ReadsContent

Gets a value indicating whether response bodies are read by [`Provider.ReadContent`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) rather than parsed as JSON. A connector for an API that never answers with JSON overrides this to `true` so that its reader applies without a delegate being assigned.

```csharp
protected override bool ReadsContent { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Overrides: [`Provider.ReadsContent`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readscontent)

**Remarks**

A Tenable report answers with a delimited export, never with JSON, so the body is always read rather than parsed. The report listing is read directly and does not come through here.

Source: [Provider.Tenable/Provider.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L76)

## Methods

| Name | Description |
|---|---|
| [ReadConfiguration()](#readconfiguration) | Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it. |
| [ReadContent(Stream, Configuration, CancellationToken)](#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken) | Reads a response body that is not JSON. |
| [ResolveEndPointAsync(Configuration, string, CancellationToken)](#resolveendpointasync-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-threading-cancellationtoken) | Resolves an endpoint whose address is not known until the run starts. The parent placeholders have already been substituted by the time it is called. |

<a id="readconfiguration"></a>

### ReadConfiguration()

Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it.

```csharp
protected override Configuration? ReadConfiguration()
```

**Returns:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")? - The configuration, or `null` when none could be deserialized.

Overrides: [`Provider.ReadConfiguration`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readconfiguration)

Source: [Provider.Tenable/Provider.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L65)

<a id="readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken"></a>

### ReadContent(Stream, Configuration, CancellationToken)

Reads a response body that is not JSON.

```csharp
protected override IAsyncEnumerable<QuickDictionary> ReadContent(Stream content, Configuration configuration, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `content` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream") | The response body. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint it came from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the read. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per record.

Overrides: [`Provider.ReadContent`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readcontent-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken)

Source: [Provider.Tenable/Provider.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L79)

<a id="resolveendpointasync-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-threading-cancellationtoken"></a>

### ResolveEndPointAsync(Configuration, string, CancellationToken)

Resolves an endpoint whose address is not known until the run starts. The parent placeholders have already been substituted by the time it is called.

```csharp
protected override ValueTask<string> ResolveEndPointAsync(Configuration configuration, string endPoint, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint configuration. |
| `endPoint` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The endpoint as configuration and placeholders left it. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1 "System.Threading.Tasks.ValueTask<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The endpoint to read.

Overrides: [`Provider.ResolveEndPointAsync`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#resolveendpointasync-penguinconverters-syntra-provider-restful-source-configuration-system-string-system-threading-cancellationtoken)

Source: [Provider.Tenable/Provider.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Provider.cs#L105)
