# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.TableProposal class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L8)

The schema recommended for the entities of one source.

```csharp
public class TableProposal
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → TableProposal  

## Constructors

| Name | Description |
|---|---|
| [TableProposal(string, SourceProfile)](#ctor-system-string-penguinconverters-syntra-consumer-schemadesigner-analysis-sourceprofile) | Initializes a new instance of the [`TableProposal`](TableProposal.md) class. |

<a id="ctor-system-string-penguinconverters-syntra-consumer-schemadesigner-analysis-sourceprofile"></a>

### TableProposal(string, SourceProfile)

Initializes a new instance of the [`TableProposal`](TableProposal.md) class.

```csharp
public TableProposal(string name, SourceProfile profile)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the table or object the entities are meant for. |
| `profile` | [SourceProfile](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis/SourceProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.SourceProfile") | The profile the recommendation rests on. |

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L17)

## Properties

| Name | Description |
|---|---|
| [Columns](#columns) | Gets the recommended columns: the properties in the order the source delivered them, followed by the columns only the job configuration states. |
| [Key](#key) | Gets the columns of the key, in the order they were stated, which is the order an index on the key takes them in. |
| [KeyCandidates](#keycandidates) | Gets the names of the properties that each identified every entity on their own. |
| [KeyOrigin](#keyorigin) | Gets or sets where the key comes from. |
| [Name](#name) | Gets the name of the table or object the entities are meant for. |
| [Notes](#notes) | Gets what a reader should know about the proposal as a whole. |
| [Profile](#profile) | Gets the profile the recommendation rests on. |

<a id="columns"></a>

### Columns

Gets the recommended columns: the properties in the order the source delivered them, followed by the columns only the job configuration states.

```csharp
public List<ColumnProposal> Columns { get; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[ColumnProposal](ColumnProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.ColumnProposal")&gt;

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L41)

<a id="key"></a>

### Key

Gets the columns of the key, in the order they were stated, which is the order an index on the key takes them in.

```csharp
public List<ColumnProposal> Key { get; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[ColumnProposal](ColumnProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.ColumnProposal")&gt;

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L62)

<a id="keycandidates"></a>

### KeyCandidates

Gets the names of the properties that each identified every entity on their own.

```csharp
public List<string> KeyCandidates { get; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L51)

<a id="keyorigin"></a>

### KeyOrigin

Gets or sets where the key comes from.

```csharp
public KeyOrigin KeyOrigin { get; set; }
```

**Type:** [KeyOrigin](KeyOrigin.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.KeyOrigin")

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L46)

<a id="name"></a>

### Name

Gets the name of the table or object the entities are meant for.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L30)

<a id="notes"></a>

### Notes

Gets what a reader should know about the proposal as a whole.

```csharp
public List<string> Notes { get; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L56)

<a id="profile"></a>

### Profile

Gets the profile the recommendation rests on.

```csharp
public SourceProfile Profile { get; }
```

**Type:** [SourceProfile](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis/SourceProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.SourceProfile")

Source: [Consumer.SchemaDesigner/Design/TableProposal.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/TableProposal.cs#L35)
