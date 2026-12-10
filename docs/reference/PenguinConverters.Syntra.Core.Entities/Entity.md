# PenguinConverters.Syntra.Core.Entities.Entity class

Namespace: [PenguinConverters.Syntra.Core.Entities](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Entities/Entity.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L9)

Default implementation of [`IEntity`](IEntity.md) backed by a [`QuickDictionary`](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md), which is sized for the handful of properties a typical entity carries.

```csharp
public class Entity : IEntity
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Entity  
Implements: [IEntity](IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")  

## Constructors

| Name | Description |
|---|---|
| [Entity()](#ctor) | Initializes a new instance of the [`Entity`](Entity.md) class. |
| [Entity(IDictionary&lt;string, object&gt;)](#ctor-system-collections-generic-idictionary-system-string-system-object) | Initializes a new instance of the [`Entity`](Entity.md) class from a property bag, as produced by a source query returning one dictionary per record. |
| [Entity(string)](#ctor-system-string) | Initializes a new instance of the [`Entity`](Entity.md) class with the specified identifier. |
| [Entity(string, IDictionary&lt;string, object&gt;)](#ctor-system-string-system-collections-generic-idictionary-system-string-system-object) | Initializes a new instance of the [`Entity`](Entity.md) class with the specified identifier and property bag. |

<a id="ctor"></a>

### Entity()

Initializes a new instance of the [`Entity`](Entity.md) class.

```csharp
public Entity()
```

Source: [Core/Entities/Entity.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L22)

<a id="ctor-system-collections-generic-idictionary-system-string-system-object"></a>

### Entity(IDictionary&lt;string, object&gt;)

Initializes a new instance of the [`Entity`](Entity.md) class from a property bag, as produced by a source query returning one dictionary per record.

```csharp
public Entity(IDictionary<string, object?> properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The properties of this entity. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `properties` is `null`. |

Source: [Core/Entities/Entity.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L44)

<a id="ctor-system-string"></a>

### Entity(string)

Initializes a new instance of the [`Entity`](Entity.md) class with the specified identifier.

```csharp
public Entity(string? identifier)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `identifier` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The unique identifier for this entity. |

Source: [Core/Entities/Entity.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L31)

<a id="ctor-system-string-system-collections-generic-idictionary-system-string-system-object"></a>

### Entity(string, IDictionary&lt;string, object&gt;)

Initializes a new instance of the [`Entity`](Entity.md) class with the specified identifier and property bag.

```csharp
public Entity(string? identifier, IDictionary<string, object?> properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `identifier` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The unique identifier for this entity. |
| `properties` | [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The properties of this entity. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `properties` is `null`. |

**Remarks**

A [`QuickDictionary`](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md) that already carries the case-insensitive key semantics this type guarantees is taken over rather than copied, because a source query allocates one per record and copying every one of them would double the allocation for no gain. Any other dictionary is copied, so the entity is never left aliasing a collection with different key semantics.

Source: [Core/Entities/Entity.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L64)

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
public string? Identifier { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`IEntity.Identifier`](IEntity.md#identifier)

Source: [Core/Entities/Entity.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L82)

<a id="properties"></a>

### Properties

Gets the property bag containing all entity attributes.

```csharp
public IDictionary<string, object?> Properties { get; }
```

**Type:** [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;

Implements: [`IEntity.Properties`](IEntity.md#properties)

Source: [Core/Entities/Entity.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L88)

<a id="state"></a>

### State

Gets or sets the synchronization state of this entity.

```csharp
public EntityState State { get; set; }
```

**Type:** [EntityState](EntityState.md "PenguinConverters.Syntra.Core.Entities.EntityState")

Implements: [`IEntity.State`](IEntity.md#state)

Source: [Core/Entities/Entity.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L85)

## Indexers

| Name | Description |
|---|---|
| [this\[string\]](#item-system-string) | Gets or sets a property value by name. |

<a id="item-system-string"></a>

### this\[string\]

Gets or sets a property value by name.

```csharp
public object? this[string propertyName] { get; set; }
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `propertyName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the property. |

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Implements: [`IEntity.this[]`](IEntity.md#item-system-string)

Source: [Core/Entities/Entity.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L95)

## Methods

| Name | Description |
|---|---|
| [ToString()](#tostring) | Returns a string representation of this entity. |

<a id="tostring"></a>

### ToString()

Returns a string representation of this entity.

```csharp
public override string ToString()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Overrides: [`object.ToString`](https://learn.microsoft.com/dotnet/api/system.object.tostring)

Source: [Core/Entities/Entity.cs line 108](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Entities/Entity.cs#L108)
