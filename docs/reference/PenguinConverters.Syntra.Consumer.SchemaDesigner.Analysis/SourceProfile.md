# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.SourceProfile class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L9)

What the entities of one source looked like: a profile of every property, and how well a stated key told the entities apart.

```csharp
public class SourceProfile
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SourceProfile  

## Constructors

| Name | Description |
|---|---|
| [SourceProfile(IEnumerable&lt;string&gt;, int, int)](#ctor-system-collections-generic-ienumerable-system-string-system-int32-system-int32) | Initializes a new instance of the [`SourceProfile`](SourceProfile.md) class. |

<a id="ctor-system-collections-generic-ienumerable-system-string-system-int32-system-int32"></a>

### SourceProfile(IEnumerable&lt;string&gt;, int, int)

Initializes a new instance of the [`SourceProfile`](SourceProfile.md) class.

```csharp
public SourceProfile(IEnumerable<string> keyProperties, int distinctLimit, int sampleLimit)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `keyProperties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The properties that are stated to identify an entity together; empty when no key is stated. |
| `distinctLimit` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of different values counted before counting stops. |
| `sampleLimit` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of values of a property kept for a report. |

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L41)

## Properties

| Name | Description |
|---|---|
| [DeletedCount](#deletedcount) | Gets the number of entities the source reported as deleted, which carry a key and nothing to analyse. |
| [EntityCount](#entitycount) | Gets the number of entities analysed. |
| [KeyChecked](#keychecked) | Gets a value indicating whether every entity was checked against the stated key. |
| [KeyDuplicates](#keyduplicates) | Gets the number of entities whose stated key had been seen before. |
| [KeyMissing](#keymissing) | Gets the number of entities that lacked a value for a property of the stated key. |
| [Properties](#properties) | Gets the profiles of the properties, in the order the properties were first seen. |

<a id="deletedcount"></a>

### DeletedCount

Gets the number of entities the source reported as deleted, which carry a key and nothing to analyse.

```csharp
public long DeletedCount { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L61)

<a id="entitycount"></a>

### EntityCount

Gets the number of entities analysed.

```csharp
public long EntityCount { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L55)

<a id="keychecked"></a>

### KeyChecked

Gets a value indicating whether every entity was checked against the stated key.

```csharp
public bool KeyChecked { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L81)

<a id="keyduplicates"></a>

### KeyDuplicates

Gets the number of entities whose stated key had been seen before.

```csharp
public long KeyDuplicates { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L76)

<a id="keymissing"></a>

### KeyMissing

Gets the number of entities that lacked a value for a property of the stated key.

```csharp
public long KeyMissing { get; private set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L71)

<a id="properties"></a>

### Properties

Gets the profiles of the properties, in the order the properties were first seen.

```csharp
public IReadOnlyList<PropertyProfile> Properties { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[PropertyProfile](PropertyProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile")&gt;

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L66)

## Methods

| Name | Description |
|---|---|
| [Add(IEntity)](#add-penguinconverters-syntra-core-entities-ientity) | Adds one entity to the profile. |
| [Find(string)](#find-system-string) | Finds the profile of a property. |

<a id="add-penguinconverters-syntra-core-entities-ientity"></a>

### Add(IEntity)

Adds one entity to the profile.

```csharp
public void Add(IEntity entity)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entity` | [IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity") | The entity. |

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L101)

<a id="find-system-string"></a>

### Find(string)

Finds the profile of a property.

```csharp
public PropertyProfile? Find(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The property name, matched without regard to case. |

**Returns:** [PropertyProfile](PropertyProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile")? - The profile, or `null` when no entity carried the property.

Source: [Consumer.SchemaDesigner/Analysis/SourceProfile.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Analysis/SourceProfile.cs#L92)
