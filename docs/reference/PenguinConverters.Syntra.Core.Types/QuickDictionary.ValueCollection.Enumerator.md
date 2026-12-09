# PenguinConverters.Syntra.Core.Types.QuickDictionary.ValueCollection.Enumerator struct

Namespace: [PenguinConverters.Syntra.Core.Types](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Types/QuickDictionary.cs line 777](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L777)

Enumerates the values of a [`QuickDictionary`](QuickDictionary.md) in insertion order.

```csharp
public struct QuickDictionary.ValueCollection.Enumerator : IEnumerator<object?>
```

Implements: [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1 "System.Collections.Generic.IEnumerator<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;, [IEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator "System.Collections.IEnumerator"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Current](#current) | Gets the value at the current position. |

<a id="current"></a>

### Current

Gets the value at the current position.

```csharp
public object? Current { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Implements: [`IEnumerator<object>.Current`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerator-1.current), [`IEnumerator.Current`](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator.current)

Source: [Core/Types/QuickDictionary.cs line 793](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L793)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Releases resources held by the enumerator. This implementation does nothing. |
| [MoveNext()](#movenext) | Advances to the next value. |

<a id="dispose"></a>

### Dispose()

Releases resources held by the enumerator. This implementation does nothing.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Core/Types/QuickDictionary.cs line 820](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L820)

<a id="movenext"></a>

### MoveNext()

Advances to the next value.

```csharp
public bool MoveNext()
```

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if there was a next value; otherwise `false`.

Implements: [`IEnumerator.MoveNext`](https://learn.microsoft.com/dotnet/api/system.collections.ienumerator.movenext)

Source: [Core/Types/QuickDictionary.cs line 797](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Types/QuickDictionary.cs#L797)
