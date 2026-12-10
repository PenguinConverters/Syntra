# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.ColumnProposal class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L9)

The data type recommended for one property, and why.

```csharp
public class ColumnProposal
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ColumnProposal  

## Constructors

| Name | Description |
|---|---|
| [ColumnProposal(string, PropertyProfile)](#ctor-system-string-penguinconverters-syntra-consumer-schemadesigner-analysis-propertyprofile) | Initializes a new instance of the [`ColumnProposal`](ColumnProposal.md) class. |

<a id="ctor-system-string-penguinconverters-syntra-consumer-schemadesigner-analysis-propertyprofile"></a>

### ColumnProposal(string, PropertyProfile)

Initializes a new instance of the [`ColumnProposal`](ColumnProposal.md) class.

```csharp
public ColumnProposal(string name, PropertyProfile? profile)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the column, which is the property name unless the job configuration states another. |
| `profile` | [PropertyProfile](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis/PropertyProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile")? | The profile the recommendation rests on, or `null` for a value the job configuration composes. |

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L18)

## Properties

| Name | Description |
|---|---|
| [IsKey](#iskey) | Gets or sets a value indicating whether the column is part of the key. |
| [Length](#length) | Gets or sets the recommended length of text in characters or of binary data in bytes; `null` for no bound. |
| [Name](#name) | Gets the name of the column. |
| [Notes](#notes) | Gets what a reader should know about the recommendation: why it was made, and what in the data speaks against it. |
| [Nullable](#nullable) | Gets or sets a value indicating whether the column has to accept a missing value. |
| [Precision](#precision) | Gets or sets the total number of digits of a decimal. |
| [Profile](#profile) | Gets the profile the recommendation rests on, or `null` for a composed value. |
| [Scale](#scale) | Gets or sets the number of decimal places of a decimal, or of digits of the fraction of a second of a date and time. |
| [Type](#type) | Gets or sets the recommended type. |
| [Unicode](#unicode) | Gets or sets a value indicating whether text needs characters outside ASCII. |

<a id="iskey"></a>

### IsKey

Gets or sets a value indicating whether the column is part of the key.

```csharp
public bool IsKey { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L73)

<a id="length"></a>

### Length

Gets or sets the recommended length of text in characters or of binary data in bytes; `null` for no bound.

```csharp
public int? Length { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L47)

<a id="name"></a>

### Name

Gets the name of the column.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L31)

<a id="notes"></a>

### Notes

Gets what a reader should know about the recommendation: why it was made, and what in the data speaks against it.

```csharp
public List<string> Notes { get; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L79)

<a id="nullable"></a>

### Nullable

Gets or sets a value indicating whether the column has to accept a missing value.

```csharp
public bool Nullable { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L68)

<a id="precision"></a>

### Precision

Gets or sets the total number of digits of a decimal.

```csharp
public int Precision { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L52)

<a id="profile"></a>

### Profile

Gets the profile the recommendation rests on, or `null` for a composed value.

```csharp
public PropertyProfile? Profile { get; }
```

**Type:** [PropertyProfile](../PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis/PropertyProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile")?

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L36)

<a id="scale"></a>

### Scale

Gets or sets the number of decimal places of a decimal, or of digits of the fraction of a second of a date and time.

```csharp
public int Scale { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 58](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L58)

<a id="type"></a>

### Type

Gets or sets the recommended type.

```csharp
public LogicalType Type { get; set; }
```

**Type:** [LogicalType](LogicalType.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.LogicalType")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L41)

<a id="unicode"></a>

### Unicode

Gets or sets a value indicating whether text needs characters outside ASCII.

```csharp
public bool Unicode { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L63)

## Methods

| Name | Description |
|---|---|
| [Describe()](#describe) | Describes the recommended type without reference to any target system. |

<a id="describe"></a>

### Describe()

Describes the recommended type without reference to any target system.

```csharp
public string Describe()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The type in words, such as `unicode text(128)` or `decimal(9,2)`.

Source: [Consumer.SchemaDesigner/Design/ColumnProposal.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/ColumnProposal.cs#L89)
