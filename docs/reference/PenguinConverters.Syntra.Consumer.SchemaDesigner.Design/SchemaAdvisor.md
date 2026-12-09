# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.SchemaAdvisor class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/SchemaAdvisor.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/SchemaAdvisor.cs#L17)

Turns the profile of a source into a recommendation: a type for every property, a key, and what in the data a reader should look at before taking either over.

```csharp
public static class SchemaAdvisor
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SchemaAdvisor  

## Remarks

The recommendation is made for the lifetime of a table, not for the sample it was made from. A whole number is never recommended below 32 bits, however small the values seen, and a length leaves room above the longest value: the cost of a few spare bytes is nothing against a synchronization that fails the day a larger value arrives.

## Methods

| Name | Description |
|---|---|
| [Propose(SourceProfile, Configuration)](#propose-penguinconverters-syntra-consumer-schemadesigner-analysis-sourceprofile-penguinconverters-syntra-consumer-schemadesigner-configuration) | Recommends a schema for the entities of a source. |
| [RoundLength(int, int)](#roundlength-system-int32-system-int32) | Rounds a length up to the next step, after leaving room above the longest value seen. |

<a id="propose-penguinconverters-syntra-consumer-schemadesigner-analysis-sourceprofile-penguinconverters-syntra-consumer-schemadesigner-configuration"></a>

### Propose(SourceProfile, Configuration)

Recommends a schema for the entities of a source.

```csharp
public static TableProposal Propose(SourceProfile profile, Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `profile` | [SourceProfile](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis/SourceProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.SourceProfile") | What the entities looked like. |
| `configuration` | [Configuration](../PenguinConverters.Syntra.Consumer.SchemaDesigner/Configuration.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Configuration") | The settings of the designer. |

**Returns:** [TableProposal](TableProposal.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.TableProposal") - The recommendation.

Source: [Consumer.SchemaDesigner/Design/SchemaAdvisor.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/SchemaAdvisor.cs#L61)

<a id="roundlength-system-int32-system-int32"></a>

### RoundLength(int, int)

Rounds a length up to the next step, after leaving room above the longest value seen.

```csharp
public static int? RoundLength(int longest, int marginPercent)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `longest` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The longest value seen. |
| `marginPercent` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The room to leave, in percent. |

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")? - The recommended length, or `null` when the value is longer than any bounded length.

Source: [Consumer.SchemaDesigner/Design/SchemaAdvisor.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/SchemaAdvisor.cs#L117)
