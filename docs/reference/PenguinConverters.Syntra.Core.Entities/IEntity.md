# PenguinConverters.Syntra.Core.Entities.IEntity interface

Namespace: [PenguinConverters.Syntra.Core.Entities](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Entities/IEntity.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/IEntity.cs#L6)

Represents a single data entity flowing through the synchronization pipeline.

```csharp
public interface IEntity
```

Implemented by: [PenguinConverters.Syntra.Core.Entities.Entity](Entity.md)  

## Properties

| Name | Description |
|---|---|
| [Identifier](#identifier) | Gets the unique identifier for this entity, typically a composite key value. |
| [Properties](#properties) | Gets the property bag containing all entity attributes. |
| [State](#state) | Gets or sets the synchronization state of this entity. |

<a id="identifier"></a>

### Identifier

Gets the unique identifier for this entity, typically a composite key value.

```csharp
string? Identifier { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Entities/IEntity.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/IEntity.cs#L13)

<a id="properties"></a>

### Properties

Gets the property bag containing all entity attributes.

```csharp
IDictionary<string, object?> Properties { get; }
```

**Type:** [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;

Source: [Core/Entities/IEntity.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/IEntity.cs#L23)

<a id="state"></a>

### State

Gets or sets the synchronization state of this entity.

```csharp
EntityState State { get; set; }
```

**Type:** [EntityState](EntityState.md "PenguinConverters.Syntra.Core.Entities.EntityState")

Source: [Core/Entities/IEntity.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/IEntity.cs#L18)

## Indexers

| Name | Description |
|---|---|
| [this\[string\]](#item-system-string) | Gets or sets a property value by name. |

<a id="item-system-string"></a>

### this\[string\]

Gets or sets a property value by name.

```csharp
object? this[string propertyName] { get; set; }
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `propertyName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the property. |

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Source: [Core/Entities/IEntity.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/IEntity.cs#L34)
