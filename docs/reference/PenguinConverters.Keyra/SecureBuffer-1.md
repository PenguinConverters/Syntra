# PenguinConverters.Keyra.SecureBuffer&lt;T&gt; class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A disposable buffer for sensitive data (char or byte), backed by a Rust-owned allocation (`KeyraSecureBuffer`) — the plaintext lives in native memory, is never moved by the GC, and is zeroized inside Rust on disposal. It reaches the managed heap only through an explicit [`SecureBuffer<T>.ToArray`](#toarray), whose copy the caller owns and must clear.

```csharp
public sealed class SecureBuffer<T> : IDisposable where T : struct
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SecureBuffer&lt;T&gt;  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

**Type parameters**

| Name | Description |
|---|---|
| `T` | Element type (char or byte) |

## Example

```csharp
using SecureBuffer<char> value = secret.DecryptValue();
string password = new string(value.Span);
// the native buffer is zeroized when disposed
```

## Properties

| Name | Description |
|---|---|
| [Length](#length) | Gets the length of the data (in elements). |
| [Span](#span) | Gets a read-only span over the native data. Preferred for zero-copy access; valid only until disposal — do not store it. |

<a id="length"></a>

### Length

Gets the length of the data (in elements).

```csharp
public int Length { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

<a id="span"></a>

### Span

Gets a read-only span over the native data. Preferred for zero-copy access; valid only until disposal — do not store it.

```csharp
public ReadOnlySpan<T> Span { get; }
```

**Type:** [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1 "System.ReadOnlySpan<T>")&lt;T&gt;

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Zeroizes the native memory (inside Rust) and releases the buffer. |
| [ToArray()](#toarray) | Copies the data to a new managed array. The caller is responsible for clearing the returned array. Prefer using [`SecureBuffer<T>.Span`](#span) for zero-copy access when possible. |

<a id="dispose"></a>

### Dispose()

Zeroizes the native memory (inside Rust) and releases the buffer.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

<a id="toarray"></a>

### ToArray()

Copies the data to a new managed array. The caller is responsible for clearing the returned array. Prefer using [`SecureBuffer<T>.Span`](#span) for zero-copy access when possible.

```csharp
public T[] ToArray()
```

**Returns:** T[] - A copy of the data
