# PenguinConverters.Syntra.Logging.File.LogProblemCounter class

Namespace: [PenguinConverters.Syntra.Logging.File](README.md)  
Assembly: [PenguinConverters.Syntra.Logging.File](../assemblies/PenguinConverters.Syntra.Logging.File.md)  
Source: [Logging.File/LogProblemCounter.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/LogProblemCounter.cs#L10)

Counts the warnings and errors logged through the factory it is added to, so a host can report at the end of a run that it finished with problems, whatever its exit code.

```csharp
public sealed class LogProblemCounter : ILoggerProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → LogProblemCounter  
Implements: [ILoggerProvider](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerprovider "Microsoft.Extensions.Logging.ILoggerProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Errors](#errors) | Gets the number of errors and critical errors logged. |
| [Warnings](#warnings) | Gets the number of warnings logged. |

<a id="errors"></a>

### Errors

Gets the number of errors and critical errors logged.

```csharp
public long Errors { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Logging.File/LogProblemCounter.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/LogProblemCounter.cs#L29)

<a id="warnings"></a>

### Warnings

Gets the number of warnings logged.

```csharp
public long Warnings { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Logging.File/LogProblemCounter.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/LogProblemCounter.cs#L24)

## Methods

| Name | Description |
|---|---|
| [CreateLogger(string)](#createlogger-system-string) | Creates a logger that counts the messages of a category. |
| [Dispose()](#dispose) | Releases nothing; the counter holds no resources. |

<a id="createlogger-system-string"></a>

### CreateLogger(string)

Creates a logger that counts the messages of a category.

```csharp
public ILogger CreateLogger(string categoryName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `categoryName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The category the logger writes under. |

**Returns:** [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") - A logger that counts warnings and errors.

Implements: [`ILoggerProvider.CreateLogger`](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerprovider.createlogger)

Source: [Logging.File/LogProblemCounter.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/LogProblemCounter.cs#L40)

<a id="dispose"></a>

### Dispose()

Releases nothing; the counter holds no resources.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Logging.File/LogProblemCounter.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/LogProblemCounter.cs#L48)
