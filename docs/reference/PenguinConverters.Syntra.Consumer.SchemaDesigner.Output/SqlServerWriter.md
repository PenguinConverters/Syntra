# PenguinConverters.Syntra.Consumer.SchemaDesigner.Output.SqlServerWriter class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Output](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Output/SqlServerWriter.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Output/SqlServerWriter.cs#L12)

Writes a proposal as a Microsoft SQL Server table definition a person takes over and adapts: the table with the standard columns of a synchronized table, its internal primary key, the unique constraint on the anchor, the trigger that keeps its update stamp, and the target section that fills it.

```csharp
public static class SqlServerWriter
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlServerWriter  

## Methods

| Name | Description |
|---|---|
| [GetType(ColumnProposal)](#gettype-penguinconverters-syntra-consumer-schemadesigner-design-columnproposal) | Renders the SQL Server type of a column. |
| [Write(TableProposal, string, TextWriter)](#write-penguinconverters-syntra-consumer-schemadesigner-design-tableproposal-system-string-system-io-textwriter) | Writes the table definition. |

<a id="gettype-penguinconverters-syntra-consumer-schemadesigner-design-columnproposal"></a>

### GetType(ColumnProposal)

Renders the SQL Server type of a column.

```csharp
public static string GetType(ColumnProposal column)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `column` | [ColumnProposal](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Design/ColumnProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.ColumnProposal") | The column. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The type declaration.

Source: [Consumer.SchemaDesigner/Output/SqlServerWriter.cs line 127](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Output/SqlServerWriter.cs#L127)

<a id="write-penguinconverters-syntra-consumer-schemadesigner-design-tableproposal-system-string-system-io-textwriter"></a>

### Write(TableProposal, string, TextWriter)

Writes the table definition.

```csharp
public static void Write(TableProposal proposal, string defaultSchema, TextWriter writer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `proposal` | [TableProposal](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Design/TableProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.TableProposal") | The proposal. |
| `defaultSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The schema of the table when the table name states none. |
| `writer` | [TextWriter](https://learn.microsoft.com/dotnet/api/system.io.textwriter "System.IO.TextWriter") | Where to write. |

Source: [Consumer.SchemaDesigner/Output/SqlServerWriter.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Output/SqlServerWriter.cs#L50)
