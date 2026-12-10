# PenguinConverters.Syntra.Api.Execution.JsonOutput class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/JsonOutput.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/JsonOutput.cs#L9)

How the API writes JSON.

```csharp
public static class JsonOutput
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → JsonOutput  

## Fields

| Name | Description |
|---|---|
| [WriterOptions](#writeroptions) | Options of every JSON writer of the API. A response is JSON and is never embedded in a page, so only the characters JSON itself requires are escaped; links and text stay readable. |

<a id="writeroptions"></a>

### WriterOptions

Options of every JSON writer of the API. A response is JSON and is never embedded in a page, so only the characters JSON itself requires are escaped; links and text stay readable.

```csharp
public static readonly JsonWriterOptions WriterOptions
```

**Type:** [JsonWriterOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonwriteroptions "System.Text.Json.JsonWriterOptions")

Source: [Api/Execution/JsonOutput.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/JsonOutput.cs#L18)
