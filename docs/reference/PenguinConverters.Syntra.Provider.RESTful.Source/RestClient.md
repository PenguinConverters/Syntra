# PenguinConverters.Syntra.Provider.RESTful.Source.RestClient class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/RestClient.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L21)

Reads a REST collection page by page over an [`HttpClient`](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) carrying the Kiota middleware pipeline.

```csharp
public sealed class RestClient : IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → RestClient  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Nothing here retries, backs off or inspects a status code for throttling: that is the retry handler in the pipeline, which honours a `Retry-After` header, and redirects are followed by the redirect handler. A response that still arrives here unsuccessful has exhausted those handlers, so it is surfaced as an exception carrying the error body.

## Constructors

| Name | Description |
|---|---|
| [RestClient(HttpClient, ILogger, IDisposable)](#ctor-system-net-http-httpclient-microsoft-extensions-logging-ilogger-system-idisposable) | Initializes a new instance of the [`RestClient`](RestClient.md) class. |

<a id="ctor-system-net-http-httpclient-microsoft-extensions-logging-ilogger-system-idisposable"></a>

### RestClient(HttpClient, ILogger, IDisposable)

Initializes a new instance of the [`RestClient`](RestClient.md) class.

```csharp
public RestClient(HttpClient httpClient, ILogger logger, IDisposable? owned = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient "System.Net.Http.HttpClient") | The client carrying the Kiota middleware pipeline. It is owned by this instance and disposed with it. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use for diagnostic output. |
| `owned` | [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")? | A further resource whose lifetime follows this client, such as the session the authentication provider holds open. Disposed after the client. |

Source: [Provider.RESTful/Source/RestClient.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L55)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. |
| [ParseEntries(string)](#parseentries-system-string) | Parses a JSON array of objects held as raw text, which is how a nested collection is carried once its parent object has been projected onto a property bag. |
| [ReadAsync(string, Configuration, Func&lt;Stream, Configuration, CancellationToken, IAsyncEnumerable&lt;QuickDictionary&gt;&gt;, CancellationToken)](#readasync-system-string-penguinconverters-syntra-provider-restful-source-configuration-system-func-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken-system-collections-generic-iasyncenumerable-penguinconverters-syntra-core-types-quickdictionary-system-threading-cancellationtoken) | Streams a REST collection, following the configured pagination until it is exhausted. Each page is yielded as it arrives, so a large result set is never held whole. |
| [ReadProperties(JsonElement)](#readproperties-system-text-json-jsonelement) | Projects a JSON object onto a case-insensitive property bag. |

<a id="dispose"></a>

### Dispose()

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Provider.RESTful/Source/RestClient.cs line 458](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L458)

<a id="parseentries-system-string"></a>

### ParseEntries(string)

Parses a JSON array of objects held as raw text, which is how a nested collection is carried once its parent object has been projected onto a property bag.

```csharp
public static List<QuickDictionary> ParseEntries(string? json)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The raw JSON text of the array, or of a single object. |

**Returns:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per element.

Source: [Provider.RESTful/Source/RestClient.cs line 166](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L166)

<a id="readasync-system-string-penguinconverters-syntra-provider-restful-source-configuration-system-func-system-io-stream-penguinconverters-syntra-provider-restful-source-configuration-system-threading-cancellationtoken-system-collections-generic-iasyncenumerable-penguinconverters-syntra-core-types-quickdictionary-system-threading-cancellationtoken"></a>

### ReadAsync(string, Configuration, Func&lt;Stream, Configuration, CancellationToken, IAsyncEnumerable&lt;QuickDictionary&gt;&gt;, CancellationToken)

Streams a REST collection, following the configured pagination until it is exhausted. Each page is yielded as it arrives, so a large result set is never held whole.

```csharp
public IAsyncEnumerable<RestPage> ReadAsync(string requestUri, Configuration configuration, Func<Stream, Configuration, CancellationToken, IAsyncEnumerable<QuickDictionary>>? contentReader, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `requestUri` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The absolute URL of the first page. |
| `configuration` | [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The endpoint configuration. |
| `contentReader` | [Func](https://learn.microsoft.com/dotnet/api/system.func-4 "System.Func<T1, T2, T3, TResult>")&lt;[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream"), [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken"), [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt;&gt;? | Reads a response body that is not JSON, or `null` to parse the body as JSON. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the read. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[RestPage](RestPage.md "PenguinConverters.Syntra.Provider.RESTful.Source.RestPage")&gt; - An asynchronous stream of pages.

Source: [Provider.RESTful/Source/RestClient.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L77)

<a id="readproperties-system-text-json-jsonelement"></a>

### ReadProperties(JsonElement)

Projects a JSON object onto a case-insensitive property bag.

```csharp
public static QuickDictionary ReadProperties(JsonElement element)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement "System.Text.Json.JsonElement") | The object to project. |

**Returns:** [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") - The property bag.

**Remarks**

A nested object or array keeps its raw JSON text rather than being flattened. A relational consumer stores that text in a single column, and a provider re-parses it in place when a nested collection is configured against it.

Source: [Provider.RESTful/Source/RestClient.cs line 193](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/RestClient.cs#L193)
