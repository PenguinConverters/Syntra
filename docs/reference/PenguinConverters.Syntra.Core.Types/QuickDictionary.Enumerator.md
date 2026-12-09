# PenguinConverters.Syntra.Core.Types.QuickDictionary.Enumerator struct

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 502](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L502)

Enumerates the entries of a [`QuickDictionary`](QuickDictionary.md) in insertion order.

```csharp
public struct QuickDictionary.Enumerator : IEnumerator<KeyValuePair<string, object?>>, IDictionaryEnumerator
```

Implements: [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1 "System.Collections.Generic.IEnumerator<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;, [IDictionaryEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.idictionaryenumerator "System.Collections.IDictionaryEnumerator"), [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator "System.Collections.IEnumerator"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Current](#current) | Gets the entry at the current position. |

<a id="current"></a>

### Current

Gets the entry at the current position.

```csharp
public KeyValuePair<string, object?> Current { get; }
```

**Type:** [KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;

Implements: [`IEnumerator<KeyValuePair<string, object>>.Current`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1.current)

Source: [Core/Types/QuickDictionary.cs line 520](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L520)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Releases resources held by the enumerator. This implementation does nothing. |
| [MoveNext()](#movenext) | Advances to the next entry. |

<a id="dispose"></a>

### Dispose()

Releases resources held by the enumerator. This implementation does nothing.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Core/Types/QuickDictionary.cs line 590](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L590)

<a id="movenext"></a>

### MoveNext()

Advances to the next entry.

```csharp
public bool MoveNext()
```

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if there was a next entry; otherwise `false`.

Implements: [`IEnumerator.MoveNext`](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator.movenext)

Source: [Core/Types/QuickDictionary.cs line 524](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L524)
