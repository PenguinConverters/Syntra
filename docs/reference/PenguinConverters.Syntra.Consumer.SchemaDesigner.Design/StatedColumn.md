# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.StatedColumn class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L8)

A column a job configuration or the command line states, resolved to where its value comes from.

```csharp
public class StatedColumn
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → StatedColumn  

## Constructors

| Name | Description |
|---|---|
| [StatedColumn(string, string, bool)](#ctor-system-string-system-string-system-boolean) | Initializes a new instance of the [`StatedColumn`](StatedColumn.md) class. |

<a id="ctor-system-string-system-string-system-boolean"></a>

### StatedColumn(string, string, bool)

Initializes a new instance of the [`StatedColumn`](StatedColumn.md) class.

```csharp
public StatedColumn(string name, string? value, bool isKey)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the column. |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The value the column is stated to be filled with; empty for the property named like the column. |
| `isKey` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the column is part of the key. |

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L18)

## Properties

| Name | Description |
|---|---|
| [Composed](#composed) | Gets a value indicating whether the value is composed of placeholders and text, or taken from the job rather than from the entity. |
| [Constant](#constant) | Gets the constant the column is filled with, or `null`. |
| [IsKey](#iskey) | Gets a value indicating whether the column is part of the key. |
| [Name](#name) | Gets the name of the column. |
| [Property](#property) | Gets the property the column takes its value from, or `null` when the value is a constant or composed. |

<a id="composed"></a>

### Composed

Gets a value indicating whether the value is composed of placeholders and text, or taken from the job rather than from the entity.

```csharp
public bool Composed { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L74)

<a id="constant"></a>

### Constant

Gets the constant the column is filled with, or `null`.

```csharp
public string? Constant { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L68)

<a id="iskey"></a>

### IsKey

Gets a value indicating whether the column is part of the key.

```csharp
public bool IsKey { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L57)

<a id="name"></a>

### Name

Gets the name of the column.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L52)

<a id="property"></a>

### Property

Gets the property the column takes its value from, or `null` when the value is a constant or composed.

```csharp
public string? Property { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L63)

## Methods

| Name | Description |
|---|---|
| [Resolve(Configuration)](#resolve-penguinconverters-syntra-consumer-schemadesigner-configuration) | Resolves the columns a configuration states. |

<a id="resolve-penguinconverters-syntra-consumer-schemadesigner-configuration"></a>

### Resolve(Configuration)

Resolves the columns a configuration states.

```csharp
public static IReadOnlyList<StatedColumn> Resolve(Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Consumer.SchemaDesigner/Configuration.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Configuration") | The settings of the designer. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[StatedColumn](StatedColumn.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.StatedColumn")&gt; - The stated columns. A key given on the command line replaces the key of the target section, whose columns are then stated without being part of a key.

Source: [Consumer.SchemaDesigner/Design/StatedColumn.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.SchemaDesigner/Design/StatedColumn.cs#L88)
