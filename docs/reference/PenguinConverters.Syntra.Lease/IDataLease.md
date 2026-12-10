# PenguinConverters.Syntra.Lease.IDataLease interface

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/IDataLease.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Lease/IDataLease.cs#L7)

Exclusive hold on the data of one synchronization for the length of a run. While it is held no other run can read or write the data; disposing it releases the hold.

```csharp
public interface IDataLease : IAsyncDisposable
```

Implements: [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  

## Properties

| Name | Description |
|---|---|
| [Content](#content) | Gets the data the previous run stored, or `null` when nothing has been stored yet. |
| [Key](#key) | Gets the name the data is stored under in its store. |
| [Location](#location) | Gets where the data is stored, for messages. |

<a id="content"></a>

### Content

Gets the data the previous run stored, or `null` when nothing has been stored yet.

```csharp
byte[]? Content { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Lease/IDataLease.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Lease/IDataLease.cs#L24)

<a id="key"></a>

### Key

Gets the name the data is stored under in its store.

```csharp
string Key { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/IDataLease.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Lease/IDataLease.cs#L14)

<a id="location"></a>

### Location

Gets where the data is stored, for messages.

```csharp
string Location { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/IDataLease.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Lease/IDataLease.cs#L19)

## Methods

| Name | Description |
|---|---|
| [WriteAsync(byte\[\], CancellationToken)](#writeasync-system-byte-system-threading-cancellationtoken) | Replaces the stored data, under the hold of this lease. |

<a id="writeasync-system-byte-system-threading-cancellationtoken"></a>

### WriteAsync(byte\[\], CancellationToken)

Replaces the stored data, under the hold of this lease.

```csharp
Task WriteAsync(byte[] content, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `content` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The data to store. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the data is stored.

Source: [Lease/IDataLease.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Lease/IDataLease.cs#L36)
