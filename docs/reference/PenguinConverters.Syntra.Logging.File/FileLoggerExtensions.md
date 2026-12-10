# PenguinConverters.Syntra.Logging.File.FileLoggerExtensions class

Namespace: [PenguinConverters.Syntra.Logging.File](README.md)  
Assembly: [PenguinConverters.Syntra.Logging.File](../assemblies/PenguinConverters.Syntra.Logging.File.md)  
Source: [Logging.File/FileLoggerExtensions.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerExtensions.cs#L9)

Adds the file logger to a logging builder.

```csharp
public static class FileLoggerExtensions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FileLoggerExtensions  

## Methods

| Name | Description |
|---|---|
| [AddFileLogger(ILoggingBuilder)](#addfilelogger-microsoft-extensions-logging-iloggingbuilder) | Adds the file logger with default options. |
| [AddFileLogger(ILoggingBuilder, IConfiguration)](#addfilelogger-microsoft-extensions-logging-iloggingbuilder-microsoft-extensions-configuration-iconfiguration) | Adds the file logger with options bound from a configuration section, normally `Logging:File`. |
| [AddFileLogger(ILoggingBuilder, Action&lt;FileLoggerOptions&gt;)](#addfilelogger-microsoft-extensions-logging-iloggingbuilder-system-action-penguinconverters-syntra-logging-file-fileloggeroptions) | Adds the file logger with options set in code. |

<a id="addfilelogger-microsoft-extensions-logging-iloggingbuilder"></a>

### AddFileLogger(ILoggingBuilder)

Adds the file logger with default options.

```csharp
public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `builder` | [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") | The logging builder. |

**Returns:** [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") - The logging builder, for chaining.

Source: [Logging.File/FileLoggerExtensions.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerExtensions.cs#L18)

<a id="addfilelogger-microsoft-extensions-logging-iloggingbuilder-microsoft-extensions-configuration-iconfiguration"></a>

### AddFileLogger(ILoggingBuilder, IConfiguration)

Adds the file logger with options bound from a configuration section, normally `Logging:File`.

```csharp
public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder, IConfiguration section)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `builder` | [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") | The logging builder. |
| `section` | [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration "Microsoft.Extensions.Configuration.IConfiguration") | The section the options are bound from. |

**Returns:** [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") - The logging builder, for chaining.

Source: [Logging.File/FileLoggerExtensions.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerExtensions.cs#L44)

<a id="addfilelogger-microsoft-extensions-logging-iloggingbuilder-system-action-penguinconverters-syntra-logging-file-fileloggeroptions"></a>

### AddFileLogger(ILoggingBuilder, Action&lt;FileLoggerOptions&gt;)

Adds the file logger with options set in code.

```csharp
public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder, Action<FileLoggerOptions> configure)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `builder` | [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") | The logging builder. |
| `configure` | [Action](https://learn.microsoft.com/dotnet/api/system.action-1 "System.Action<T>")&lt;[FileLoggerOptions](FileLoggerOptions.md "PenguinConverters.Syntra.Logging.File.FileLoggerOptions")&gt; | The action that sets the options. |

**Returns:** [ILoggingBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggingbuilder "Microsoft.Extensions.Logging.ILoggingBuilder") - The logging builder, for chaining.

Source: [Logging.File/FileLoggerExtensions.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerExtensions.cs#L29)
