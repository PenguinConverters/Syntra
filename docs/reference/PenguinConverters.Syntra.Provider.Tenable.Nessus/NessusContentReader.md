# PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusContentReader class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/NessusContentReader.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusContentReader.cs#L20)

Builds the content-reader delegate that reads a Nessus export and expands each of its rows into the observations its plugin output describes.

```csharp
public static class NessusContentReader
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NessusContentReader  

## Remarks

This is the seam `RESTful.Provider.ContentReader` exposes: the retrieval loop, the paging, the credentials and the transport are the base provider's, and everything Nessus- specific is this one delegate. A host that wants a different expansion assigns its own delegate in place of this one; nothing else about the connector changes.

## Methods

| Name | Description |
|---|---|
| [Create(Configuration, ILogger)](#create-penguinconverters-syntra-provider-tenable-source-configuration-microsoft-extensions-logging-ilogger) | Builds a delegate that reads a delimited export and expands every row, taking the delimiter and the encoding from a configuration. |
| [Create(char, Encoding, ILogger)](#create-system-char-system-text-encoding-microsoft-extensions-logging-ilogger) | Builds a delegate that reads a delimited export and expands every row. |
| [ReadAsync(Stream, char, Encoding, ILogger, CancellationToken)](#readasync-system-io-stream-system-char-system-text-encoding-microsoft-extensions-logging-ilogger-system-threading-cancellationtoken) | Reads a delimited export and expands every row. |

<a id="create-penguinconverters-syntra-provider-tenable-source-configuration-microsoft-extensions-logging-ilogger"></a>

### Create(Configuration, ILogger)

Builds a delegate that reads a delimited export and expands every row, taking the delimiter and the encoding from a configuration.

```csharp
public static Func<Stream, Configuration, CancellationToken, IAsyncEnumerable<QuickDictionary>> Create(Configuration configuration, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.Tenable.Source/Configuration.md "PenguinConverters.Syntra.Provider.Tenable.Source.Configuration") | The endpoint configuration. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable plugin output to. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-4 "System.Func<T1, T2, T3, TResult>")&lt;[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken"), [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt;&gt; - The delegate.

Source: [Provider.Tenable/Nessus/NessusContentReader.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusContentReader.cs#L49)

<a id="create-system-char-system-text-encoding-microsoft-extensions-logging-ilogger"></a>

### Create(char, Encoding, ILogger)

Builds a delegate that reads a delimited export and expands every row.

```csharp
public static Func<Stream, Configuration, CancellationToken, IAsyncEnumerable<QuickDictionary>> Create(char delimiter, Encoding encoding, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `delimiter` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char") | The character separating fields. |
| `encoding` | [Encoding](https://learn.microsoft.com/dotnet/api/system.text.encoding "System.Text.Encoding") | The encoding the export is written in. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable plugin output to. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-4 "System.Func<T1, T2, T3, TResult>")&lt;[Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream"), [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken"), [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt;&gt; - The delegate.

Source: [Provider.Tenable/Nessus/NessusContentReader.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusContentReader.cs#L31)

<a id="readasync-system-io-stream-system-char-system-text-encoding-microsoft-extensions-logging-ilogger-system-threading-cancellationtoken"></a>

### ReadAsync(Stream, char, Encoding, ILogger, CancellationToken)

Reads a delimited export and expands every row.

```csharp
public static IAsyncEnumerable<QuickDictionary> ReadAsync(Stream content, char delimiter, Encoding encoding, ILogger logger, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `content` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream") | The response body. |
| `delimiter` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char") | The character separating fields. |
| `encoding` | [Encoding](https://learn.microsoft.com/dotnet/api/system.text.encoding "System.Text.Encoding") | The encoding the export is written in. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to report an unreadable plugin output to. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the read. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per observation.

Source: [Provider.Tenable/Nessus/NessusContentReader.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusContentReader.cs#L67)
