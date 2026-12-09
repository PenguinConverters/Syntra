# PenguinConverters.Syntra.ActiveDirectory.AttributeOverride class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/AttributeSchema.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L78)

Overrides how one attribute is cast, taking precedence over what the directory schema declares.

```csharp
public class AttributeOverride
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AttributeOverride  

## Properties

| Name | Description |
|---|---|
| [MultiValue](#multivalue) | Gets or sets whether the attribute is surfaced as an array. `false` surfaces the first value of an attribute the schema declares multi-valued as a scalar; `true` surfaces a single-valued attribute as an array. `null` keeps what the schema declares. |
| [Type](#type) | Gets or sets the name of the [`AttributeType`](AttributeType.md) the values are cast to. `null` keeps the type the schema declares. |

<a id="multivalue"></a>

### MultiValue

Gets or sets whether the attribute is surfaced as an array. `false` surfaces the first value of an attribute the schema declares multi-valued as a scalar; `true` surfaces a single-valued attribute as an array. `null` keeps what the schema declares.

```csharp
public bool? MultiValue { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")?

**Example**

false

Source: [ActiveDirectory/AttributeSchema.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L88)

<a id="type"></a>

### Type

Gets or sets the name of the [`AttributeType`](AttributeType.md) the values are cast to. `null` keeps the type the schema declares.

```csharp
public string? Type { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

String

Source: [ActiveDirectory/AttributeSchema.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L95)
