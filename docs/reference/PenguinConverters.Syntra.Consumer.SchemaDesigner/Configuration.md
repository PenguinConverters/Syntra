# PenguinConverters.Syntra.Consumer.SchemaDesigner.Configuration class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Configuration.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L8)

The settings of the schema designer. It reads the target section of a job configuration, so the table name and key a job already states are used, and takes its own settings from the command line of the host.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Fields

| Name | Description |
|---|---|
| [DialectSqlServer](#dialectsqlserver) | The dialect name that asks for a Microsoft SQL Server table definition. |

<a id="dialectsqlserver"></a>

### DialectSqlServer

The dialect name that asks for a Microsoft SQL Server table definition.

```csharp
public const string DialectSqlServer = "mssql"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Configuration.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L15)

## Properties

| Name | Description |
|---|---|
| [Dialect](#dialect) | Gets or sets the target system a table definition is written for, in addition to the report; `null` for the report alone. |
| [DistinctLimit](#distinctlimit) | Gets or sets the number of different values of a property counted before counting stops, which bounds the memory an analysis takes. |
| [Key](#key) | Gets or sets the properties that identify an entity, separated by commas, as given on the command line. Takes precedence over the key of the target section. |
| [LengthMargin](#lengthmargin) | Gets or sets the room, in percent, a recommended length leaves above the longest value seen. |
| [ObjectNamespace](#objectnamespace) | Gets or sets the name of the synchronization, which names the proposal when no table name is stated. |
| [PrimaryKeys](#primarykeys) | Gets or sets the key columns the target section states, each with the value it is filled with; an empty value stands for the property named like the column. |
| [Properties](#properties) | Gets or sets the columns the target section states whose value is not the property named like the column. |
| [SampleSize](#samplesize) | Gets or sets the number of entities analysed before the analysis stops; zero for all. |
| [Samples](#samples) | Gets or sets the number of values of each property a report shows; zero for none. |
| [Schema](#schema) | Gets or sets the schema a table definition is written for. |
| [TableName](#tablename) | Gets or sets the name of the table or object the entities are meant for. |

<a id="dialect"></a>

### Dialect

Gets or sets the target system a table definition is written for, in addition to the report; `null` for the report alone.

```csharp
public string? Dialect { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Configuration.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L54)

<a id="distinctlimit"></a>

### DistinctLimit

Gets or sets the number of different values of a property counted before counting stops, which bounds the memory an analysis takes.

```csharp
public int DistinctLimit { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Configuration.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L80)

<a id="key"></a>

### Key

Gets or sets the properties that identify an entity, separated by commas, as given on the command line. Takes precedence over the key of the target section.

```csharp
public string? Key { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Configuration.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L48)

<a id="lengthmargin"></a>

### LengthMargin

Gets or sets the room, in percent, a recommended length leaves above the longest value seen.

```csharp
public int LengthMargin { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Configuration.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L69)

<a id="objectnamespace"></a>

### ObjectNamespace

Gets or sets the name of the synchronization, which names the proposal when no table name is stated.

```csharp
public string? ObjectNamespace { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Configuration.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L30)

<a id="primarykeys"></a>

### PrimaryKeys

Gets or sets the key columns the target section states, each with the value it is filled with; an empty value stands for the property named like the column.

```csharp
public Dictionary<string, string?>? PrimaryKeys { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

Source: [Consumer.SchemaDesigner/Configuration.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L36)

<a id="properties"></a>

### Properties

Gets or sets the columns the target section states whose value is not the property named like the column.

```csharp
public Dictionary<string, StatedProperty?>? Properties { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [StatedProperty](StatedProperty.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.StatedProperty")?&gt;?

Source: [Consumer.SchemaDesigner/Configuration.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L42)

<a id="samplesize"></a>

### SampleSize

Gets or sets the number of entities analysed before the analysis stops; zero for all.

```csharp
public int SampleSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Configuration.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L64)

<a id="samples"></a>

### Samples

Gets or sets the number of values of each property a report shows; zero for none.

```csharp
public int Samples { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Configuration.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L74)

<a id="schema"></a>

### Schema

Gets or sets the schema a table definition is written for.

```csharp
public string Schema { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Configuration.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L59)

<a id="tablename"></a>

### TableName

Gets or sets the name of the table or object the entities are meant for.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Configuration.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Configuration.cs#L24)
