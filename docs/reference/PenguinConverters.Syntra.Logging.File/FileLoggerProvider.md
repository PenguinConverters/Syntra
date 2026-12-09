# PenguinConverters.Syntra.Logging.File.FileLoggerProvider class

Namespace: [PenguinConverters.Syntra.Logging.File](README.md)  
Assembly: [PenguinConverters.Syntra.Logging.File](../assemblies/PenguinConverters.Syntra.Logging.File.md)  
Source: [Logging.File/FileLoggerProvider.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L10)

Provides loggers that write their entries to log files. Registered as `File`, so its levels are configured under `Logging:File:LogLevel`.

```csharp
public sealed class FileLoggerProvider : ILoggerProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FileLoggerProvider  
Implements: [ILoggerProvider](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerprovider "Microsoft.Extensions.Logging.ILoggerProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Constructors

| Name | Description |
|---|---|
| [FileLoggerProvider(FileLoggerOptions)](#ctor-penguinconverters-syntra-logging-file-fileloggeroptions) | Initializes a new instance of the [`FileLoggerProvider`](FileLoggerProvider.md) class and opens the first log file. |

<a id="ctor-penguinconverters-syntra-logging-file-fileloggeroptions"></a>

### FileLoggerProvider(FileLoggerOptions)

Initializes a new instance of the [`FileLoggerProvider`](FileLoggerProvider.md) class and opens the first log file.

```csharp
public FileLoggerProvider(FileLoggerOptions options)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [FileLoggerOptions](FileLoggerOptions.md "PenguinConverters.Syntra.Logging.File.FileLoggerOptions") | The options of the logger. |

Source: [Logging.File/FileLoggerProvider.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L26)

## Properties

| Name | Description |
|---|---|
| [CurrentFilePath](#currentfilepath) | Gets the absolute path of the log file entries are currently written to. |
| [Folder](#folder) | Gets the absolute folder log files are written to. |
| [WriteFailures](#writefailures) | Gets the number of entries that could not be written to a file. |

<a id="currentfilepath"></a>

### CurrentFilePath

Gets the absolute path of the log file entries are currently written to.

```csharp
public string? CurrentFilePath { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Logging.File/FileLoggerProvider.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L38)

<a id="folder"></a>

### Folder

Gets the absolute folder log files are written to.

```csharp
public string Folder { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Logging.File/FileLoggerProvider.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L43)

<a id="writefailures"></a>

### WriteFailures

Gets the number of entries that could not be written to a file.

```csharp
public long WriteFailures { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Logging.File/FileLoggerProvider.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L48)

## Methods

| Name | Description |
|---|---|
| [CreateLogger(string)](#createlogger-system-string) | Creates a logger for a category. |
| [Dispose()](#dispose) | Stops the writer after the entries queued so far have been written. |

<a id="createlogger-system-string"></a>

### CreateLogger(string)

Creates a logger for a category.

```csharp
public ILogger CreateLogger(string categoryName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `categoryName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The category the logger writes under. |

**Returns:** [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") - A logger that queues its entries for the log files.

Implements: [`ILoggerProvider.CreateLogger`](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerprovider.createlogger)

Source: [Logging.File/FileLoggerProvider.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L59)

<a id="dispose"></a>

### Dispose()

Stops the writer after the entries queued so far have been written.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Logging.File/FileLoggerProvider.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Logging.File/FileLoggerProvider.cs#L105)
