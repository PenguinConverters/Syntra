# PenguinConverters.Syntra.Lease.IDataLeaseProvider interface

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/IDataLeaseProvider.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/IDataLeaseProvider.cs#L6)

Hands out exclusive holds on the data of synchronizations.

```csharp
public interface IDataLeaseProvider
```

Implemented by: [PenguinConverters.Syntra.Lease.BlobDataLeaseProvider](BlobDataLeaseProvider.md), [PenguinConverters.Syntra.Lease.FileDataLeaseProvider](FileDataLeaseProvider.md)  

## Methods

| Name | Description |
|---|---|
| [Describe(DataKey)](#describe-penguinconverters-syntra-lease-datakey) | Describes where the data of a synchronization is stored, for messages. |
| [TryAcquireAsync(DataKey, CancellationToken)](#tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken) | Takes the hold on the data stored under a key, reading what is stored. |

<a id="describe-penguinconverters-syntra-lease-datakey"></a>

### Describe(DataKey)

Describes where the data of a synchronization is stored, for messages.

```csharp
string Describe(DataKey key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names the data can be kept under; the store takes the one that fits it. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The location of the data.

Source: [Lease/IDataLeaseProvider.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/IDataLeaseProvider.cs#L23)

<a id="tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken"></a>

### TryAcquireAsync(DataKey, CancellationToken)

Takes the hold on the data stored under a key, reading what is stored.

```csharp
Task<IDataLease?> TryAcquireAsync(DataKey key, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names the data can be kept under; the store takes the one that fits it. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IDataLease](IDataLease.md "PenguinConverters.Syntra.Lease.IDataLease")?&gt; - The lease, or `null` when another run holds the data.

Source: [Lease/IDataLeaseProvider.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/IDataLeaseProvider.cs#L16)
