# PenguinConverters.Syntra.Logging.File.FileLoggerOptions class

Namespace: [PenguinConverters.Syntra.Logging.File](README.md)  
Assembly: [PenguinConverters.Syntra.Logging.File](../assemblies/PenguinConverters.Syntra.Logging.File.md)  
Source: [Logging.File/FileLoggerOptions.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L9)

Options of the file logger, bound from the `Logging:File` section of the configuration.

```csharp
public sealed class FileLoggerOptions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FileLoggerOptions  

## Fields

| Name | Description |
|---|---|
| [DefaultFolder](#defaultfolder) | The default folder, relative to the executable, that log files are written to. |
| [DefaultFormatterName](#defaultformattername) | The formatter that writes one fixed-width line per entry, with a header line per file. |
| [DefaultTimestampFormatter](#defaulttimestampformatter) | The default timestamp format used in log file names. |
| [JsonFormatterName](#jsonformattername) | The formatter that writes each entry as a JSON object. |

<a id="defaultfolder"></a>

### DefaultFolder

The default folder, relative to the executable, that log files are written to.

```csharp
public const string DefaultFolder = "Logs"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L26)

<a id="defaultformattername"></a>

### DefaultFormatterName

The formatter that writes one fixed-width line per entry, with a header line per file.

```csharp
public const string DefaultFormatterName = "default"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L16)

<a id="defaulttimestampformatter"></a>

### DefaultTimestampFormatter

The default timestamp format used in log file names.

```csharp
public const string DefaultTimestampFormatter = "yyyyMMdd-HHmm"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L31)

<a id="jsonformattername"></a>

### JsonFormatterName

The formatter that writes each entry as a JSON object.

```csharp
public const string JsonFormatterName = "json"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L21)

## Properties

| Name | Description |
|---|---|
| [CustomInfo](#custominfo) | Gets or sets additional key-value pairs written with every entry. |
| [Folder](#folder) | Gets or sets the folder log files are written to. A relative path is resolved against the folder of the executable. Defaults to `Logs`. |
| [FormatterName](#formattername) | Gets or sets the formatter: `default` for fixed-width lines or `json` for JSON objects. |
| [FormatterOptions](#formatteroptions) | Gets or sets the options of the JSON formatter. |
| [MaxFileSizeInMB](#maxfilesizeinmb) | Gets or sets the size, in megabytes, a log file may reach before the next one is started. Must be at least 1. |
| [QueueCapacity](#queuecapacity) | Gets or sets the number of entries that may wait for the writer. When the queue is full, the caller waits until the writer has taken an entry, so a slow disk slows the application and does not grow memory. |
| [RetainPolicyFileCount](#retainpolicyfilecount) | Gets or sets the number of log files kept in the folder; the oldest are deleted beyond it. Must be at least 1. |
| [TimestampFormatter](#timestampformatter) | Gets or sets the format of the timestamp in log file names. |
| [TimestampInUtc](#timestampinutc) | Gets or sets whether timestamps in log file names and in the entries are UTC; otherwise local time. |

<a id="custominfo"></a>

### CustomInfo

Gets or sets additional key-value pairs written with every entry.

```csharp
public Dictionary<string, object> CustomInfo { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;

Source: [Logging.File/FileLoggerOptions.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L66)

<a id="folder"></a>

### Folder

Gets or sets the folder log files are written to. A relative path is resolved against the folder of the executable. Defaults to `Logs`.

```csharp
public string? Folder { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Logging.File/FileLoggerOptions.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L41)

<a id="formattername"></a>

### FormatterName

Gets or sets the formatter: `default` for fixed-width lines or `json` for JSON objects.

```csharp
public string FormatterName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L56)

<a id="formatteroptions"></a>

### FormatterOptions

Gets or sets the options of the JSON formatter.

```csharp
public FileLoggerFormatterOptions FormatterOptions { get; set; }
```

**Type:** [FileLoggerFormatterOptions](FileLoggerFormatterOptions.md "PenguinConverters.Syntra.Logging.File.FileLoggerFormatterOptions")

Source: [Logging.File/FileLoggerOptions.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L61)

<a id="maxfilesizeinmb"></a>

### MaxFileSizeInMB

Gets or sets the size, in megabytes, a log file may reach before the next one is started. Must be at least 1.

```csharp
public int MaxFileSizeInMB { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Logging.File/FileLoggerOptions.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L46)

<a id="queuecapacity"></a>

### QueueCapacity

Gets or sets the number of entries that may wait for the writer. When the queue is full, the caller waits until the writer has taken an entry, so a slow disk slows the application and does not grow memory.

```csharp
public int QueueCapacity { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Logging.File/FileLoggerOptions.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L82)

<a id="retainpolicyfilecount"></a>

### RetainPolicyFileCount

Gets or sets the number of log files kept in the folder; the oldest are deleted beyond it. Must be at least 1.

```csharp
public int RetainPolicyFileCount { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Logging.File/FileLoggerOptions.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L51)

<a id="timestampformatter"></a>

### TimestampFormatter

Gets or sets the format of the timestamp in log file names.

```csharp
public string TimestampFormatter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerOptions.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L76)

<a id="timestampinutc"></a>

### TimestampInUtc

Gets or sets whether timestamps in log file names and in the entries are UTC; otherwise local time.

```csharp
public bool TimestampInUtc { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Logging.File/FileLoggerOptions.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L71)

## Methods

| Name | Description |
|---|---|
| [FromConfiguration(IConfiguration)](#fromconfiguration-microsoft-extensions-configuration-iconfiguration) | Binds the options from a configuration section, normally `Logging:File`. |
| [IsJson()](#isjson) | Gets a value indicating whether the JSON formatter is selected. |
| [ResolveFolder()](#resolvefolder) | Gets the absolute folder log files are written to. |
| [Validate()](#validate) | Checks that the options describe a working logger. |

<a id="fromconfiguration-microsoft-extensions-configuration-iconfiguration"></a>

### FromConfiguration(IConfiguration)

Binds the options from a configuration section, normally `Logging:File`.

```csharp
public static FileLoggerOptions FromConfiguration(IConfiguration section)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `section` | [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration "Microsoft.Extensions.Configuration.IConfiguration") | The section the options are bound from. |

**Returns:** [FileLoggerOptions](FileLoggerOptions.md "PenguinConverters.Syntra.Logging.File.FileLoggerOptions") - The bound options.

Source: [Logging.File/FileLoggerOptions.cs line 128](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L128)

<a id="isjson"></a>

### IsJson()

Gets a value indicating whether the JSON formatter is selected.

```csharp
public bool IsJson()
```

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the formatter is `json`.

Source: [Logging.File/FileLoggerOptions.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L141)

<a id="resolvefolder"></a>

### ResolveFolder()

Gets the absolute folder log files are written to.

```csharp
public string ResolveFolder()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The absolute folder path.

Source: [Logging.File/FileLoggerOptions.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L92)

<a id="validate"></a>

### Validate()

Checks that the options describe a working logger.

```csharp
public void Validate()
```

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when an option is out of range or unknown. |

Source: [Logging.File/FileLoggerOptions.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerOptions.cs#L101)
