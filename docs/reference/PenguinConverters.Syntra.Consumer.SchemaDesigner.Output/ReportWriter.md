# PenguinConverters.Syntra.Consumer.SchemaDesigner.Output.ReportWriter class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Output](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Output/ReportWriter.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Output/ReportWriter.cs#L11)

Writes a proposal as a report for a person: what the source delivered, property by property, and the type recommended for each, named without reference to any target system.

```csharp
public static class ReportWriter
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReportWriter  

## Methods

| Name | Description |
|---|---|
| [Write(TableProposal, TextWriter)](#write-penguinconverters-syntra-consumer-schemadesigner-design-tableproposal-system-io-textwriter) | Writes the report. |

<a id="write-penguinconverters-syntra-consumer-schemadesigner-design-tableproposal-system-io-textwriter"></a>

### Write(TableProposal, TextWriter)

Writes the report.

```csharp
public static void Write(TableProposal proposal, TextWriter writer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `proposal` | [TableProposal](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Design/TableProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.TableProposal") | The proposal. |
| `writer` | [TextWriter](https://learn.microsoft.com/dotnet/api/system.io.textwriter "System.IO.TextWriter") | Where to write. |

Source: [Consumer.SchemaDesigner/Output/ReportWriter.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Output/ReportWriter.cs#L29)
