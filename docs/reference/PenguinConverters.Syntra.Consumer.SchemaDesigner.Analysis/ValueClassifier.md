# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueClassifier class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Analysis/ValueClassifier.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/ValueClassifier.cs#L18)

Tells what a property value holds. A string is read for what it carries - a number, a date, an identifier - because most sources deliver every value as text.

```csharp
public static class ValueClassifier
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ValueClassifier  

## Remarks

A string counts as a typed value only in the one spelling that every consumer converts without guessing: ISO 8601 for dates, a plain decimal point for numbers, the hyphenated form for a GUID. Anything else stays text, so a recommendation never rests on a value that might be read differently by the target.

## Methods

| Name | Description |
|---|---|
| [Classify(object)](#classify-system-object) | Classifies one property value. |

<a id="classify-system-object"></a>

### Classify(object)

Classifies one property value.

```csharp
public static Observation Classify(object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value as the provider delivered it. |

**Returns:** [Observation](Observation.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.Observation") - What the value holds.

Source: [Consumer.SchemaDesigner/Analysis/ValueClassifier.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/ValueClassifier.cs#L46)
