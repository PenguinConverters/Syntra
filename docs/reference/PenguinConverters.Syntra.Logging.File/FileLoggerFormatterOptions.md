# PenguinConverters.Syntra.Logging.File.FileLoggerFormatterOptions class

Namespace: [PenguinConverters.Syntra.Logging.File](README.md)  
Assembly: [PenguinConverters.Syntra.Logging.File](../assemblies/PenguinConverters.Syntra.Logging.File.md)  
Source: [Logging.File/FileLoggerOptions.cs line 152](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerOptions.cs#L152)

Options of the JSON formatter.

```csharp
public sealed class FileLoggerFormatterOptions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FileLoggerFormatterOptions  

## Properties

| Name | Description |
|---|---|
| [JsonSerializerOptions](#jsonserializeroptions) | Gets or sets the options the entries are serialized with. `WriteIndented` places each entry over several lines. |

<a id="jsonserializeroptions"></a>

### JsonSerializerOptions

Gets or sets the options the entries are serialized with. `WriteIndented` places each entry over several lines.

```csharp
public JsonSerializerOptions JsonSerializerOptions { get; set; }
```

**Type:** [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions "System.Text.Json.JsonSerializerOptions")

Source: [Logging.File/FileLoggerOptions.cs line 159](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Logging.File/FileLoggerOptions.cs#L159)
