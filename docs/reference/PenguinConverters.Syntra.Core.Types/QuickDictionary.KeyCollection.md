# PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection class

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 608](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L608)

A read-only view over the keys of a [`QuickDictionary`](QuickDictionary.md).

```csharp
public sealed class QuickDictionary.KeyCollection : ICollection<string>, IReadOnlyCollection<string>, ICollection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → QuickDictionary.KeyCollection  
Implements: [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1 "System.Collections.Generic.ICollection<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;, [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;, [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1 "System.Collections.Generic.IReadOnlyCollection<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;, [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.icollection "System.Collections.ICollection"), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable "System.Collections.IEnumerable")  

## Properties

| Name | Description |
|---|---|
| [Count](#count) | Number of keys in the underlying dictionary. |

<a id="count"></a>

### Count

Number of keys in the underlying dictionary.

```csharp
public int Count { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Implements: [`ICollection<string>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.count), [`IReadOnlyCollection<string>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1.count), [`ICollection.Count`](https://learn.microsoft.com/dotnet/api/system.collections.icollection.count)

Source: [Core/Types/QuickDictionary.cs line 615](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L615)

## Methods

| Name | Description |
|---|---|
| [Contains(string)](#contains-system-string) | Determines whether the given key is present. |
| [CopyTo(string\[\], int)](#copyto-system-string-system-int32) | Copies the keys into `array` starting at `arrayIndex`. |
| [GetEnumerator()](#getenumerator) | Returns an allocation-free struct enumerator over the keys. |

<a id="contains-system-string"></a>

### Contains(string)

Determines whether the given key is present.

```csharp
public bool Contains(string item)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `item` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the key exists; otherwise `false`.

Implements: [`ICollection<string>.Contains`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.contains)

Source: [Core/Types/QuickDictionary.cs line 624](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L624)

<a id="copyto-system-string-system-int32"></a>

### CopyTo(string\[\], int)

Copies the keys into `array` starting at `arrayIndex`.

```csharp
public void CopyTo(string[] array, int arrayIndex)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `array` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | The destination array. |
| `arrayIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The zero-based index at which copying begins. |

Implements: [`ICollection<string>.CopyTo`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.copyto)

Source: [Core/Types/QuickDictionary.cs line 629](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L629)

<a id="getenumerator"></a>

### GetEnumerator()

Returns an allocation-free struct enumerator over the keys.

```csharp
public QuickDictionary.KeyCollection.Enumerator GetEnumerator()
```

**Returns:** [QuickDictionary.KeyCollection.Enumerator](QuickDictionary.KeyCollection.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection.Enumerator") - A struct enumerator.

Source: [Core/Types/QuickDictionary.cs line 659](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L659)

## Nested types

| Type | Kind | Description |
|---|---|---|
| [QuickDictionary.KeyCollection.Enumerator](QuickDictionary.KeyCollection.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection.Enumerator") | struct | Enumerates the keys of a [`QuickDictionary`](QuickDictionary.md) in insertion order. |
