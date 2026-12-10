# PenguinConverters.Syntra.Consumer.SchemaDesigner.StatedProperty class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/StatedProperty.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/StatedProperty.cs#L6)

A column the target section of a job configuration states, as a table consumer reads it.

```csharp
public class StatedProperty
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → StatedProperty  

## Properties

| Name | Description |
|---|---|
| [PrimaryKey](#primarykey) | Gets or sets a value indicating whether the column is part of the key. |
| [Value](#value) | Gets or sets the value the column is filled with: a placeholder naming a property, a constant, or text composed of both. Empty for the property named like the column. |

<a id="primarykey"></a>

### PrimaryKey

Gets or sets a value indicating whether the column is part of the key.

```csharp
public bool PrimaryKey { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/StatedProperty.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/StatedProperty.cs#L19)

<a id="value"></a>

### Value

Gets or sets the value the column is filled with: a placeholder naming a property, a constant, or text composed of both. Empty for the property named like the column.

```csharp
public string? Value { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Consumer.SchemaDesigner/StatedProperty.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/StatedProperty.cs#L14)
