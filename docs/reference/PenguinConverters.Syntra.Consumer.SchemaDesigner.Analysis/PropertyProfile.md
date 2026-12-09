# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L6)

What every value of one property looked like across the entities analysed.

```csharp
public class PropertyProfile
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PropertyProfile  

## Constructors

| Name | Description |
|---|---|
| [PropertyProfile(string)](#ctor-system-string) | Initializes a new instance of the [`PropertyProfile`](PropertyProfile.md) class. |

<a id="ctor-system-string"></a>

### PropertyProfile(string)

Initializes a new instance of the [`PropertyProfile`](PropertyProfile.md) class.

```csharp
public PropertyProfile(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The property name as the source spells it. |

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L22)

## Properties

| Name | Description |
|---|---|
| [AnyOffset](#anyoffset) | Gets a value indicating whether a date stated an offset from UTC other than zero. |
| [DistinctCount](#distinctcount) | Gets the number of different values seen, or `null` when they were not all counted: values that are no candidate for a key, or more of them than the limit. |
| [Empties](#empties) | Gets the number of entities whose property was an empty string. |
| [FromText](#fromtext) | Gets the number of values the provider delivered as text, whatever the text held. |
| [HasDuplicates](#hasduplicates) | Gets a value indicating whether the same value was seen in two entities. |
| [Kinds](#kinds) | Gets the kinds of value seen, leaving out missing and empty ones. |
| [MaxBinaryLength](#maxbinarylength) | Gets the most bytes a binary value had. |
| [MaxElements](#maxelements) | Gets the most values a multi-valued property carried at once. |
| [MaxFractionDigits](#maxfractiondigits) | Gets the most digits a date had for the fraction of a second. |
| [MaxInstant](#maxinstant) | Gets the latest date seen. |
| [MaxIntegerDigits](#maxintegerdigits) | Gets the most digits a number had before the decimal point. |
| [MaxLength](#maxlength) | Gets the most characters a value took as text. |
| [MaxNumber](#maxnumber) | Gets the largest whole or decimal number seen. |
| [MaxReal](#maxreal) | Gets the largest floating-point number seen. |
| [MaxScale](#maxscale) | Gets the most digits a number had after the decimal point. |
| [MinInstant](#mininstant) | Gets the earliest date seen. |
| [MinLength](#minlength) | Gets the fewest characters a value took as text, or `null` when no value was seen. |
| [MinNumber](#minnumber) | Gets the smallest whole or decimal number seen. |
| [MinReal](#minreal) | Gets the smallest floating-point number seen. |
| [Name](#name) | Gets the property name as the source spells it. |
| [NonAscii](#nonascii) | Gets a value indicating whether a value held a character outside ASCII. |
| [Nulls](#nulls) | Gets the number of entities whose property had no value. |
| [Present](#present) | Gets the number of entities that carried the property, with or without a value. |
| [Samples](#samples) | Gets a few of the values seen, as short text. |
| [Values](#values) | Gets the number of entities whose property had a value. |
| [Wide](#wide) | Gets the number of whole numbers the provider delivered as 64-bit integers. |

<a id="anyoffset"></a>

### AnyOffset

Gets a value indicating whether a date stated an offset from UTC other than zero.

```csharp
public bool AnyOffset { get; private set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 133](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L133)

<a id="distinctcount"></a>

### DistinctCount

Gets the number of different values seen, or `null` when they were not all counted: values that are no candidate for a key, or more of them than the limit.

```csharp
public long? DistinctCount { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 164](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L164)

<a id="empties"></a>

### Empties

Gets the number of entities whose property was an empty string.

```csharp
public long Empties { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L49)

<a id="fromtext"></a>

### FromText

Gets the number of values the provider delivered as text, whatever the text held.

```csharp
public long FromText { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 143](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L143)

<a id="hasduplicates"></a>

### HasDuplicates

Gets a value indicating whether the same value was seen in two entities.

```csharp
public bool HasDuplicates { get; private set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 169](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L169)

<a id="kinds"></a>

### Kinds

Gets the kinds of value seen, leaving out missing and empty ones.

```csharp
public IReadOnlyList<ValueKind> Kinds { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[ValueKind](ValueKind.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueKind")&gt;

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L59)

<a id="maxbinarylength"></a>

### MaxBinaryLength

Gets the most bytes a binary value had.

```csharp
public int MaxBinaryLength { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 153](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L153)

<a id="maxelements"></a>

### MaxElements

Gets the most values a multi-valued property carried at once.

```csharp
public int MaxElements { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 158](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L158)

<a id="maxfractiondigits"></a>

### MaxFractionDigits

Gets the most digits a date had for the fraction of a second.

```csharp
public int MaxFractionDigits { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 138](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L138)

<a id="maxinstant"></a>

### MaxInstant

Gets the latest date seen.

```csharp
public DateTime? MaxInstant { get; private set; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 128](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L128)

<a id="maxintegerdigits"></a>

### MaxIntegerDigits

Gets the most digits a number had before the decimal point.

```csharp
public int MaxIntegerDigits { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 103](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L103)

<a id="maxlength"></a>

### MaxLength

Gets the most characters a value took as text.

```csharp
public int MaxLength { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L83)

<a id="maxnumber"></a>

### MaxNumber

Gets the largest whole or decimal number seen.

```csharp
public decimal? MaxNumber { get; private set; }
```

**Type:** [decimal](https://learn.microsoft.com/dotnet/api/system.decimal "System.Decimal")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 98](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L98)

<a id="maxreal"></a>

### MaxReal

Gets the largest floating-point number seen.

```csharp
public double? MaxReal { get; private set; }
```

**Type:** [double](https://learn.microsoft.com/dotnet/api/system.double "System.Double")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 118](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L118)

<a id="maxscale"></a>

### MaxScale

Gets the most digits a number had after the decimal point.

```csharp
public int MaxScale { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 108](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L108)

<a id="mininstant"></a>

### MinInstant

Gets the earliest date seen.

```csharp
public DateTime? MinInstant { get; private set; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 123](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L123)

<a id="minlength"></a>

### MinLength

Gets the fewest characters a value took as text, or `null` when no value was seen.

```csharp
public int? MinLength { get; private set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L78)

<a id="minnumber"></a>

### MinNumber

Gets the smallest whole or decimal number seen.

```csharp
public decimal? MinNumber { get; private set; }
```

**Type:** [decimal](https://learn.microsoft.com/dotnet/api/system.decimal "System.Decimal")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 93](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L93)

<a id="minreal"></a>

### MinReal

Gets the smallest floating-point number seen.

```csharp
public double? MinReal { get; private set; }
```

**Type:** [double](https://learn.microsoft.com/dotnet/api/system.double "System.Double")?

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 113](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L113)

<a id="name"></a>

### Name

Gets the property name as the source spells it.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L34)

<a id="nonascii"></a>

### NonAscii

Gets a value indicating whether a value held a character outside ASCII.

```csharp
public bool NonAscii { get; private set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L88)

<a id="nulls"></a>

### Nulls

Gets the number of entities whose property had no value.

```csharp
public long Nulls { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L44)

<a id="present"></a>

### Present

Gets the number of entities that carried the property, with or without a value.

```csharp
public long Present { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L39)

<a id="samples"></a>

### Samples

Gets a few of the values seen, as short text.

```csharp
public IReadOnlyList<string> Samples { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 174](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L174)

<a id="values"></a>

### Values

Gets the number of entities whose property had a value.

```csharp
public long Values { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L54)

<a id="wide"></a>

### Wide

Gets the number of whole numbers the provider delivered as 64-bit integers.

```csharp
public long Wide { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 148](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L148)

## Methods

| Name | Description |
|---|---|
| [Add(Observation, int, int)](#add-penguinconverters-syntra-consumer-schemadesigner-analysis-observation-system-int32-system-int32) | Adds the value one entity carried. |
| [Count(ValueKind)](#count-penguinconverters-syntra-consumer-schemadesigner-analysis-valuekind) | Gets the number of values of one kind. |
| [IsUnique(long)](#isunique-system-int64) | Tells whether the property identified every entity analysed: present in each, never without a value, never the same twice. |

<a id="add-penguinconverters-syntra-consumer-schemadesigner-analysis-observation-system-int32-system-int32"></a>

### Add(Observation, int, int)

Adds the value one entity carried.

```csharp
public void Add(Observation observation, int distinctLimit, int sampleLimit)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `observation` | [Observation](Observation.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.Observation") | What the value holds. |
| `distinctLimit` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of different values counted before counting stops. |
| `sampleLimit` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of values kept for a report. |

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 208](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L208)

<a id="count-penguinconverters-syntra-consumer-schemadesigner-analysis-valuekind"></a>

### Count(ValueKind)

Gets the number of values of one kind.

```csharp
public long Count(ValueKind kind)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `kind` | [ValueKind](ValueKind.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueKind") | The kind. |

**Returns:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") - The number of entities whose value was of that kind.

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 185](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L185)

<a id="isunique-system-int64"></a>

### IsUnique(long)

Tells whether the property identified every entity analysed: present in each, never without a value, never the same twice.

```csharp
public bool IsUnique(long entityCount)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entityCount` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") | The number of entities analysed. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the property could serve as a key for these entities.

Source: [Consumer.SchemaDesigner/Analysis/PropertyProfile.cs line 196](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/PropertyProfile.cs#L196)
