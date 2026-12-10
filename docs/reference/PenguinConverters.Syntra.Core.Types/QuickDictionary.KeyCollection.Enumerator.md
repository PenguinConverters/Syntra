# PenguinConverters.Syntra.Core.Types.QuickDictionary.KeyCollection.Enumerator struct

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 669](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L669)

Enumerates the keys of a [`QuickDictionary`](QuickDictionary.md) in insertion order.

```csharp
public struct QuickDictionary.KeyCollection.Enumerator : IEnumerator<string>
```

Implements: [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1 "System.Collections.Generic.IEnumerator<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;, [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator "System.Collections.IEnumerator"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Current](#current) | Gets the key at the current position. |

<a id="current"></a>

### Current

Gets the key at the current position.

```csharp
public string Current { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Implements: [`IEnumerator<string>.Current`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1.current)

Source: [Core/Types/QuickDictionary.cs line 685](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L685)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Releases resources held by the enumerator. This implementation does nothing. |
| [MoveNext()](#movenext) | Advances to the next key. |

<a id="dispose"></a>

### Dispose()

Releases resources held by the enumerator. This implementation does nothing.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Core/Types/QuickDictionary.cs line 714](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L714)

<a id="movenext"></a>

### MoveNext()

Advances to the next key.

```csharp
public bool MoveNext()
```

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if there was a next key; otherwise `false`.

Implements: [`IEnumerator.MoveNext`](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator.movenext)

Source: [Core/Types/QuickDictionary.cs line 691](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Types/QuickDictionary.cs#L691)
