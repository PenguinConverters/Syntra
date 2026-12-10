# PenguinConverters.Syntra.Core.Types.QuickDictionary class

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L22)

A compact, insertion-ordered dictionary optimised for a large number of instances that each hold only a few entries (rule of thumb: up to ~32). Storage is a single flat array of (hash, key, value) triples. Lookup computes the key hash once and then performs a linear scan comparing 32-bit hashes, falling back to a string comparison only on a hash hit. For small counts this beats [`Dictionary<TKey, TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2) (no bucket array, no modulo, better cache locality), [`ListDictionary`](https://learn.microsoft.com/dotnet/api/system.collections.specialized.listdictionary) (no per-entry node allocation, no pointer chasing) and [`SortedList<TKey, TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2) (string equality is far cheaper than string ordering). Default key semantics are [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal). Enumeration order is insertion order. Not thread-safe.

```csharp
public sealed class QuickDictionary : IDictionary<string, object?>, IReadOnlyDictionary<string, object?>, IDictionary
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → QuickDictionary  
Implements: [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1 "System.Collections.Generic.ICollection<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;, [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;, [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1 "System.Collections.Generic.IReadOnlyCollection<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;, [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [ICollection](https://learn.microsoft.com/dotnet/api/system.collections.icollection "System.Collections.ICollection"), [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.idictionary "System.Collections.IDictionary"), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.ienumerable "System.Collections.IEnumerable")  

## Constructors

| Name | Description |
|---|---|
| [QuickDictionary()](#ctor) | Initializes an empty dictionary using [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics. No backing array is allocated until the first entry is added. |
| [QuickDictionary(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;)](#ctor-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object) | Initializes a dictionary populated from `collection`, using [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics. |
| [QuickDictionary(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;, IEqualityComparer&lt;string&gt;)](#ctor-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object-system-collections-generic-iequalitycomparer-system-string) | Initializes a dictionary populated from `collection` using the given comparer. |
| [QuickDictionary(IEqualityComparer&lt;string&gt;)](#ctor-system-collections-generic-iequalitycomparer-system-string) | Initializes an empty dictionary using the given key comparer. |
| [QuickDictionary(int)](#ctor-system-int32) | Initializes an empty dictionary with the given capacity and [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics. |
| [QuickDictionary(int, IEqualityComparer&lt;string&gt;)](#ctor-system-int32-system-collections-generic-iequalitycomparer-system-string) | Initializes an empty dictionary with the given capacity and key comparer. |

<a id="ctor"></a>

### QuickDictionary()

Initializes an empty dictionary using [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics. No backing array is allocated until the first entry is added.

```csharp
public QuickDictionary()
```

Source: [Core/Types/QuickDictionary.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L74)

<a id="ctor-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object"></a>

### QuickDictionary(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;)

Initializes a dictionary populated from `collection`, using [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics.

```csharp
public QuickDictionary(IEnumerable<KeyValuePair<string, object?>> collection)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `collection` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; | The entries to copy. |

Source: [Core/Types/QuickDictionary.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L130)

<a id="ctor-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object-system-collections-generic-iequalitycomparer-system-string"></a>

### QuickDictionary(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;, IEqualityComparer&lt;string&gt;)

Initializes a dictionary populated from `collection` using the given comparer.

```csharp
public QuickDictionary(IEnumerable<KeyValuePair<string, object?>> collection, IEqualityComparer<string>? comparer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `collection` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; | The entries to copy. |
| `comparer` | [IEqualityComparer](https://learn.microsoft.com/dotnet/api/system.collections.generic.iequalitycomparer-1 "System.Collections.Generic.IEqualityComparer<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The key comparer, or `null` for [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal). |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `collection` is `null`. |

Source: [Core/Types/QuickDictionary.cs line 143](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L143)

<a id="ctor-system-collections-generic-iequalitycomparer-system-string"></a>

### QuickDictionary(IEqualityComparer&lt;string&gt;)

Initializes an empty dictionary using the given key comparer.

```csharp
public QuickDictionary(IEqualityComparer<string>? comparer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `comparer` | [IEqualityComparer](https://learn.microsoft.com/dotnet/api/system.collections.generic.iequalitycomparer-1 "System.Collections.Generic.IEqualityComparer<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The key comparer, or `null` for [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal). |

Source: [Core/Types/QuickDictionary.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L89)

<a id="ctor-system-int32"></a>

### QuickDictionary(int)

Initializes an empty dictionary with the given capacity and [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal) key semantics.

```csharp
public QuickDictionary(int capacity)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `capacity` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of entries the dictionary can hold without growing. |

Source: [Core/Types/QuickDictionary.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L81)

<a id="ctor-system-int32-system-collections-generic-iequalitycomparer-system-string"></a>

### QuickDictionary(int, IEqualityComparer&lt;string&gt;)

Initializes an empty dictionary with the given capacity and key comparer.

```csharp
public QuickDictionary(int capacity, IEqualityComparer<string>? comparer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `capacity` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of entries the dictionary can hold without growing. |
| `comparer` | [IEqualityComparer](https://learn.microsoft.com/dotnet/api/system.collections.generic.iequalitycomparer-1 "System.Collections.Generic.IEqualityComparer<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The key comparer, or `null` for [`StringComparer.Ordinal`](https://learn.microsoft.com/dotnet/api/system.stringcomparer.ordinal). |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception "System.ArgumentOutOfRangeException") | Thrown when `capacity` is negative. |

Source: [Core/Types/QuickDictionary.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L101)

## Properties

| Name | Description |
|---|---|
| [Capacity](#capacity) | Size of the backing array. See [`QuickDictionary.TrimExcess`](#trimexcess) to shrink it. |
| [Comparer](#comparer) | The comparer used for keys. |
| [Count](#count) | Number of entries currently stored. |
| [Keys](#keys) | Gets a view over the keys in insertion order. |
| [Values](#values) | Gets a view over the values in insertion order. |

<a id="capacity"></a>

### Capacity

Size of the backing array. See [`QuickDictionary.TrimExcess`](#trimexcess) to shrink it.

```csharp
public int Capacity { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Core/Types/QuickDictionary.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L161)

<a id="comparer"></a>

### Comparer

The comparer used for keys.

```csharp
public IEqualityComparer<string> Comparer { get; }
```

**Type:** [IEqualityComparer](https://learn.microsoft.com/dotnet/api/system.collections.generic.iequalitycomparer-1 "System.Collections.Generic.IEqualityComparer<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Core/Types/QuickDictionary.cs line 164](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L164)

<a id="count"></a>

### Count

Number of entries currently stored.

```csharp
public int Count { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Implements: [`ICollection<KeyValuePair<string, object>>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.count), [`IReadOnlyCollection<KeyValuePair<string, object>>.Count`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1.count), [`ICollection.Count`](https://learn.microsoft.com/dotnet/api/system.collections.icollection.count)

Source: [Core/Types/QuickDictionary.cs line 158](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L158)

<a id="keys"></a>

### Keys

Gets a view over the keys in insertion order.

```csharp
public QuickDictionary.KeyCollection Keys { get; }
```

**Type:** [QuickDictionary.KeyCollection](QuickDictionary.KeyCollection.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection")

**Remarks**

The view is created on each call rather than cached. Caching would cost two reference fields on every instance, which is the wrong trade for a type that exists in the millions and whose key collection is rarely requested. Prefer enumerating the dictionary directly.

Source: [Core/Types/QuickDictionary.cs line 196](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L196)

<a id="values"></a>

### Values

Gets a view over the values in insertion order.

```csharp
public QuickDictionary.ValueCollection Values { get; }
```

**Type:** [QuickDictionary.ValueCollection](QuickDictionary.ValueCollection.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection")

**Remarks**

See the remarks on [`QuickDictionary.Keys`](#keys) for why this is not cached.

Source: [Core/Types/QuickDictionary.cs line 202](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L202)

## Indexers

| Name | Description |
|---|---|
| [this\[string\]](#item-system-string) | Gets or sets the value associated with `key`. |

<a id="item-system-string"></a>

### this\[string\]

Gets or sets the value associated with `key`.

```csharp
public object? this[string key] { get; set; }
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to look up. |

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | The key does not exist (getter only). |

Implements: [`IDictionary<string, object>.this[]`](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2.this[]), [`IReadOnlyDictionary<string, object>.this[]`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2.this[])

Source: [Core/Types/QuickDictionary.cs line 175](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L175)

## Methods

| Name | Description |
|---|---|
| [Add(KeyValuePair&lt;string, object&gt;)](#add-system-collections-generic-keyvaluepair-system-string-system-object) | Adds an entry. |
| [Add(string, object)](#add-system-string-system-object) | Adds an entry. |
| [Clear()](#clear) | Removes all entries, retaining the backing array. |
| [Contains(KeyValuePair&lt;string, object&gt;)](#contains-system-collections-generic-keyvaluepair-system-string-system-object) | Determines whether the given key/value pair is present. |
| [ContainsKey(string)](#containskey-system-string) | Determines whether the given key is present. |
| [ContainsValue(object)](#containsvalue-system-object) | Determines whether the given value is present. |
| [CopyTo(KeyValuePair&lt;string, object&gt;\[\], int)](#copyto-system-collections-generic-keyvaluepair-system-string-system-object-system-int32) | Copies all entries into `array` starting at `arrayIndex`. |
| [EnsureCapacity(int)](#ensurecapacity-system-int32) | Grows the backing array to hold at least `capacity` entries. |
| [GetEnumerator()](#getenumerator) | Allocation-free enumerator (struct) used by `foreach`. |
| [GetValueOrDefault(string, object)](#getvalueordefault-system-string-system-object) | Returns the value for `key`, or `defaultValue` if absent. |
| [IndexOf(string)](#indexof-system-string) | Returns the index of `key`, or -1. |
| [Remove(KeyValuePair&lt;string, object&gt;)](#remove-system-collections-generic-keyvaluepair-system-string-system-object) | Removes the entry matching both key and value. |
| [Remove(string)](#remove-system-string) | Removes the entry with the given key. |
| [TrimExcess()](#trimexcess) | Shrinks the backing array to [`QuickDictionary.Count`](#count). Worth calling on instances that are built once and then kept alive in large numbers. |
| [TryAdd(string, object)](#tryadd-system-string-system-object) | Adds the entry only if the key is not already present. |
| [TryGetValue(string, out object)](#trygetvalue-system-string-system-object) | Looks up a value by key. |

<a id="add-system-collections-generic-keyvaluepair-system-string-system-object"></a>

### Add(KeyValuePair&lt;string, object&gt;)

Adds an entry.

```csharp
public void Add(KeyValuePair<string, object?> item)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `item` | [KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The key/value pair to add. |

Implements: [`ICollection<KeyValuePair<string, object>>.Add`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.add)

Source: [Core/Types/QuickDictionary.cs line 338](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L338)

<a id="add-system-string-system-object"></a>

### Add(string, object)

Adds an entry.

```csharp
public void Add(string key, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to add. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value to associate with the key. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | The key already exists. |

Implements: [`IDictionary<string, object>.Add`](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2.add)

Source: [Core/Types/QuickDictionary.cs line 324](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L324)

<a id="clear"></a>

### Clear()

Removes all entries, retaining the backing array.

```csharp
public void Clear()
```

Implements: [`ICollection<KeyValuePair<string, object>>.Clear`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.clear), [`IDictionary.Clear`](https://learn.microsoft.com/dotnet/api/system.collections.idictionary.clear)

Source: [Core/Types/QuickDictionary.cs line 432](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L432)

<a id="contains-system-collections-generic-keyvaluepair-system-string-system-object"></a>

### Contains(KeyValuePair&lt;string, object&gt;)

Determines whether the given key/value pair is present.

```csharp
public bool Contains(KeyValuePair<string, object?> item)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `item` | [KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The pair to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the pair exists; otherwise `false`.

Implements: [`ICollection<KeyValuePair<string, object>>.Contains`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.contains)

Source: [Core/Types/QuickDictionary.cs line 372](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L372)

<a id="containskey-system-string"></a>

### ContainsKey(string)

Determines whether the given key is present.

```csharp
public bool ContainsKey(string key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the key exists; otherwise `false`.

Implements: [`IDictionary<string, object>.ContainsKey`](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2.containskey), [`IReadOnlyDictionary<string, object>.ContainsKey`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2.containskey)

Source: [Core/Types/QuickDictionary.cs line 343](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L343)

<a id="containsvalue-system-object"></a>

### ContainsValue(object)

Determines whether the given value is present.

```csharp
public bool ContainsValue(object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value to locate. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value exists; otherwise `false`.

Source: [Core/Types/QuickDictionary.cs line 348](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L348)

<a id="copyto-system-collections-generic-keyvaluepair-system-string-system-object-system-int32"></a>

### CopyTo(KeyValuePair&lt;string, object&gt;\[\], int)

Copies all entries into `array` starting at `arrayIndex`.

```csharp
public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `array` | [KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;[] | The destination array. |
| `arrayIndex` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The zero-based index at which copying begins. |

Implements: [`ICollection<KeyValuePair<string, object>>.CopyTo`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.copyto)

Source: [Core/Types/QuickDictionary.cs line 472](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L472)

<a id="ensurecapacity-system-int32"></a>

### EnsureCapacity(int)

Grows the backing array to hold at least `capacity` entries.

```csharp
public int EnsureCapacity(int capacity)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `capacity` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The minimum capacity required. |

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") - The capacity of the dictionary after the call.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception "System.ArgumentOutOfRangeException") | Thrown when `capacity` is negative. |

Source: [Core/Types/QuickDictionary.cs line 448](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L448)

<a id="getenumerator"></a>

### GetEnumerator()

Allocation-free enumerator (struct) used by `foreach`.

```csharp
public QuickDictionary.Enumerator GetEnumerator()
```

**Returns:** [QuickDictionary.Enumerator](QuickDictionary.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.Enumerator") - A struct enumerator over the entries in insertion order.

Source: [Core/Types/QuickDictionary.cs line 492](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L492)

<a id="getvalueordefault-system-string-system-object"></a>

### GetValueOrDefault(string, object)

Returns the value for `key`, or `defaultValue` if absent.

```csharp
public object? GetValueOrDefault(string key, object? defaultValue = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to look up. |
| `defaultValue` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value to return when the key is absent. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The stored value, or `defaultValue`.

Source: [Core/Types/QuickDictionary.cs line 399](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L399)

<a id="indexof-system-string"></a>

### IndexOf(string)

Returns the index of `key`, or -1.

```csharp
public int IndexOf(string key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to locate. |

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") - The zero-based index of the key, or -1 when absent.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `key` is `null`. |

Source: [Core/Types/QuickDictionary.cs line 241](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L241)

<a id="remove-system-collections-generic-keyvaluepair-system-string-system-object"></a>

### Remove(KeyValuePair&lt;string, object&gt;)

Removes the entry matching both key and value.

```csharp
public bool Remove(KeyValuePair<string, object?> item)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `item` | [KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The pair to remove. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if an entry was removed; otherwise `false`.

Implements: [`ICollection<KeyValuePair<string, object>>.Remove`](https://learn.microsoft.com/dotnet/api/system.collections.generic.icollection-1.remove)

Source: [Core/Types/QuickDictionary.cs line 421](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L421)

<a id="remove-system-string"></a>

### Remove(string)

Removes the entry with the given key.

```csharp
public bool Remove(string key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to remove. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if an entry was removed; otherwise `false`.

Implements: [`IDictionary<string, object>.Remove`](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2.remove)

Source: [Core/Types/QuickDictionary.cs line 408](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L408)

<a id="trimexcess"></a>

### TrimExcess()

Shrinks the backing array to [`QuickDictionary.Count`](#count). Worth calling on instances that are built once and then kept alive in large numbers.

```csharp
public void TrimExcess()
```

Source: [Core/Types/QuickDictionary.cs line 463](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L463)

<a id="tryadd-system-string-system-object"></a>

### TryAdd(string, object)

Adds the entry only if the key is not already present.

```csharp
public bool TryAdd(string key, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to add. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value to associate with the key. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the entry was added; `false` if the key already existed.

Source: [Core/Types/QuickDictionary.cs line 334](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L334)

<a id="trygetvalue-system-string-system-object"></a>

### TryGetValue(string, out object)

Looks up a value by key.

```csharp
public bool TryGetValue(string key, out object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The key to look up. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When this method returns, the value if found; otherwise `null`. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the key exists; otherwise `false`.

Implements: [`IDictionary<string, object>.TryGetValue`](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2.trygetvalue), [`IReadOnlyDictionary<string, object>.TryGetValue`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2.trygetvalue)

Source: [Core/Types/QuickDictionary.cs line 382](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L382)

## Nested types

| Type | Kind | Description |
|---|---|---|
| [QuickDictionary.Enumerator](QuickDictionary.Enumerator.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.Enumerator") | struct | Enumerates the entries of a [`QuickDictionary`](QuickDictionary.md) in insertion order. |
| [QuickDictionary.KeyCollection](QuickDictionary.KeyCollection.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection") | class | A read-only view over the keys of a [`QuickDictionary`](QuickDictionary.md). |
| [QuickDictionary.ValueCollection](QuickDictionary.ValueCollection.md "PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection") | class | A read-only view over the values of a [`QuickDictionary`](QuickDictionary.md). |
