# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.Observation struct

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L6)

What [`ValueClassifier`](ValueClassifier.md) found out about one property value.

```csharp
public readonly struct Observation
```


## Properties

| Name | Description |
|---|---|
| [BinaryLength](#binarylength) | Gets the number of bytes of a [`ValueKind.Binary`](ValueKind.md#binary). |
| [Elements](#elements) | Gets the number of values of an [`ValueKind.Array`](ValueKind.md#array). |
| [FractionDigits](#fractiondigits) | Gets the number of digits of the fraction of a second of a date and time. |
| [FromText](#fromtext) | Gets a value indicating whether the provider delivered the value as text, whatever the text holds. |
| [HasOffset](#hasoffset) | Gets a value indicating whether a date and time states an offset from UTC other than zero. |
| [Identity](#identity) | Gets the text two values are compared by to tell whether they are the same, or `null` for a value that is no candidate for a key. |
| [Instant](#instant) | Gets the point in time of a [`ValueKind.Date`](ValueKind.md#date) or [`ValueKind.DateTime`](ValueKind.md#datetime), in UTC where the value states an offset. |
| [IntegerDigits](#integerdigits) | Gets the number of digits before the decimal point of a number. |
| [Kind](#kind) | Gets what the value holds. |
| [NonAscii](#nonascii) | Gets a value indicating whether the text of the value holds a character outside ASCII. |
| [Number](#number) | Gets the value of an [`ValueKind.Integer`](ValueKind.md#integer) or [`ValueKind.Decimal`](ValueKind.md#decimal). |
| [Real](#real) | Gets the value of a [`ValueKind.Float`](ValueKind.md#float). |
| [Sample](#sample) | Gets the value as short text for a report. |
| [Scale](#scale) | Gets the number of digits after the decimal point of a number. |
| [TextLength](#textlength) | Gets the number of characters the value takes when it is stored as text. |
| [Wide](#wide) | Gets a value indicating whether the provider delivered a whole number as a 64-bit integer. |

<a id="binarylength"></a>

### BinaryLength

Gets the number of bytes of a [`ValueKind.Binary`](ValueKind.md#binary).

```csharp
public int BinaryLength { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L64)

<a id="elements"></a>

### Elements

Gets the number of values of an [`ValueKind.Array`](ValueKind.md#array).

```csharp
public int Elements { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L69)

<a id="fractiondigits"></a>

### FractionDigits

Gets the number of digits of the fraction of a second of a date and time.

```csharp
public int FractionDigits { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L59)

<a id="fromtext"></a>

### FromText

Gets a value indicating whether the provider delivered the value as text, whatever the text holds.

```csharp
public bool FromText { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L74)

<a id="hasoffset"></a>

### HasOffset

Gets a value indicating whether a date and time states an offset from UTC other than zero.

```csharp
public bool HasOffset { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L54)

<a id="identity"></a>

### Identity

Gets the text two values are compared by to tell whether they are the same, or `null` for a value that is no candidate for a key.

```csharp
public string? Identity { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L85)

<a id="instant"></a>

### Instant

Gets the point in time of a [`ValueKind.Date`](ValueKind.md#date) or [`ValueKind.DateTime`](ValueKind.md#datetime), in UTC where the value states an offset.

```csharp
public DateTime Instant { get; init; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L49)

<a id="integerdigits"></a>

### IntegerDigits

Gets the number of digits before the decimal point of a number.

```csharp
public int IntegerDigits { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L33)

<a id="kind"></a>

### Kind

Gets what the value holds.

```csharp
public ValueKind Kind { get; init; }
```

**Type:** [ValueKind](ValueKind.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueKind")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L13)

<a id="nonascii"></a>

### NonAscii

Gets a value indicating whether the text of the value holds a character outside ASCII.

```csharp
public bool NonAscii { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L23)

<a id="number"></a>

### Number

Gets the value of an [`ValueKind.Integer`](ValueKind.md#integer) or [`ValueKind.Decimal`](ValueKind.md#decimal).

```csharp
public decimal Number { get; init; }
```

**Type:** [decimal](https://learn.microsoft.com/dotnet/api/system.decimal "System.Decimal")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L28)

<a id="real"></a>

### Real

Gets the value of a [`ValueKind.Float`](ValueKind.md#float).

```csharp
public double Real { get; init; }
```

**Type:** [double](https://learn.microsoft.com/dotnet/api/system.double "System.Double")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L43)

<a id="sample"></a>

### Sample

Gets the value as short text for a report.

```csharp
public string? Sample { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L90)

<a id="scale"></a>

### Scale

Gets the number of digits after the decimal point of a number.

```csharp
public int Scale { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L38)

<a id="textlength"></a>

### TextLength

Gets the number of characters the value takes when it is stored as text.

```csharp
public int TextLength { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L18)

<a id="wide"></a>

### Wide

Gets a value indicating whether the provider delivered a whole number as a 64-bit integer.

```csharp
public bool Wide { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/Observation.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Analysis/Observation.cs#L79)
