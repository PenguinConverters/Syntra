# PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection class

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 720](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L720)

A read-only view over the values of a [`QuickDictionary`](QuickDictionary.md).

```csharp
public sealed class QuickDictionary.ValueCollection : ICollection<object?>, IReadOnlyCollection<object?>, ICollection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → QuickDictionary.ValueCollection  
Implements: [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1 "System.Collections.Generic.ICollection<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1 "System.Collections.Generic.IReadOnlyCollection<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.icollection "System.Collections.ICollection"), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable "System.Collections.IEnumerable")  

## Properties

| Name | Description |
|---|---|
| [Count](#count) | Number of values in the underlying dictionary. |

<a id="count"></a>

### Count

Number of values in the underlying dictionary.

```csharp
public int Count { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Implements: [`ICollection<object>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.count), [`IReadOnlyCollection<object>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1.count), [`ICollection.Count`](https://learn.microsoft.com/dotnet/api/system.collections.icollection.count)

Source: [Core/Types/QuickDictionary.cs line 727](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L727)

## Methods

| Name | Description |
|---|---|
| [Contains(object)](#contains-system-object) | Determines whether the given value is present. |
| [CopyTo(object\[\], int)](#copyto-system-object-system-int32) | Copies the values into `array` starting at `arrayIndex`. |
| [GetEnumerator()](#getenumerator) | Returns an allocation-free struct enumerator over the values. |

<a id="contains-system-object"></a>

### Contains(object)

Determines whether the given value is present.

```csharp
public bool Contains(object? item)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `item` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value exists; otherwise `false`.

Implements: [`ICollection<object>.Contains`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.contains)

Source: [Core/Types/QuickDictionary.cs line 736](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L736)

<a id="copyto-system-object-system-int32"></a>

### CopyTo(object\[\], int)

Copies the values into `array` starting at `arrayIndex`.

```csharp
public void CopyTo(object?[] array, int arrayIndex)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `array` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?[] | The destination array. |
| `arrayIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The zero-based index at which copying begins. |

Implements: [`ICollection<object>.CopyTo`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.copyto)

Source: [Core/Types/QuickDictionary.cs line 741](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L741)

<a id="getenumerator"></a>

### GetEnumerator()

Returns an allocation-free struct enumerator over the values.

```csharp
public QuickDictionary.ValueCollection.Enumerator GetEnumerator()
```

**Returns:** [QuickDictionary.ValueCollection.Enumerator](QuickDictionary.ValueCollection.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection.Enumerator") - A struct enumerator.

Source: [Core/Types/QuickDictionary.cs line 767](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L767)

## Nested types

| Type | Kind | Description |
|---|---|---|
| [QuickDictionary.ValueCollection.Enumerator](QuickDictionary.ValueCollection.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection.Enumerator") | struct | Enumerates the values of a [`QuickDictionary`](QuickDictionary.md) in insertion order. |
