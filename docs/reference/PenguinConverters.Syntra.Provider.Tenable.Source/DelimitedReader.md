# PenguinConverters.Syntra.Provider.Tenable.Source.DelimitedReader class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Source/DelimitedReader.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/DelimitedReader.cs#L22)

Reads a delimited export - the format a Tenable report downloads as - into one property bag per row, streaming as the response arrives.

```csharp
public static class DelimitedReader
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DelimitedReader  

## Remarks

The BCL candidate for this is `Microsoft.VisualBasic.FileIO.TextFieldParser`, which is available on this target with no package reference and handles the same quoting rules. It is not used because it is synchronous only: it has no asynchronous read, so parsing a report through it would block a thread pool thread for as long as the download takes. A scan export runs to hundreds of megabytes, and this connector exists to stream one.

The rules implemented are RFC 4180: a field may be quoted, a quoted field may contain the delimiter and line breaks, and a quote inside a quoted field is written twice.

## Fields

| Name | Description |
|---|---|
| [DuplicateColumnFormat](#duplicatecolumnformat) | Format disambiguating a column name the header row repeats, where `{0}` is the name and `{1}` is how many times it has been seen. |
| [UnnamedColumnFormat](#unnamedcolumnformat) | Format naming a column the header row does not, where `{0}` is its position. |

<a id="duplicatecolumnformat"></a>

### DuplicateColumnFormat

Format disambiguating a column name the header row repeats, where `{0}` is the name and `{1}` is how many times it has been seen.

```csharp
public const string DuplicateColumnFormat = "{0} ({1})"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/DelimitedReader.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/DelimitedReader.cs#L40)

<a id="unnamedcolumnformat"></a>

### UnnamedColumnFormat

Format naming a column the header row does not, where `{0}` is its position.

```csharp
public const string UnnamedColumnFormat = "Column {0}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/DelimitedReader.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/DelimitedReader.cs#L34)

## Methods

| Name | Description |
|---|---|
| [ReadAsync(Stream, char, Encoding, CancellationToken)](#readasync-system-io-stream-system-char-system-text-encoding-system-threading-cancellationtoken) | Streams the rows of a delimited export, taking the first row as the column names. |

<a id="readasync-system-io-stream-system-char-system-text-encoding-system-threading-cancellationtoken"></a>

### ReadAsync(Stream, char, Encoding, CancellationToken)

Streams the rows of a delimited export, taking the first row as the column names.

```csharp
public static IAsyncEnumerable<QuickDictionary> ReadAsync(Stream content, char delimiter, Encoding encoding, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `content` | [Stream](https://learn.microsoft.com/dotnet/api/system.io.stream "System.IO.Stream") | The response body. |
| `delimiter` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char") | The character separating fields. |
| `encoding` | [Encoding](https://learn.microsoft.com/dotnet/api/system.text.encoding "System.Text.Encoding") | The encoding the body is written in. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the read. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per row.

Source: [Provider.Tenable/Source/DelimitedReader.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/DelimitedReader.cs#L54)
