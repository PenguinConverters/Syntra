# PenguinConverters.Syntra.Lease.BlobDataLeaseProvider class

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/BlobDataLeaseProvider.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/BlobDataLeaseProvider.cs#L15)

Holds the data of a synchronization in a blob of an Azure Storage container, named by the object namespace of the configuration, which falls back to the name of the configuration file. A blob lease is taken for the length of the run and renewed in the background, so the blob itself is the lock across every machine that reaches the container; writes carry the lease, so a run that lost it cannot write.

```csharp
public sealed class BlobDataLeaseProvider : IDataLeaseProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → BlobDataLeaseProvider  
Implements: [IDataLeaseProvider](IDataLeaseProvider.md "PenguinConverters.Syntra.Lease.IDataLeaseProvider")  

## Constructors

| Name | Description |
|---|---|
| [BlobDataLeaseProvider(BlobContainerClient, TimeSpan)](#ctor-azure-storage-blobs-blobcontainerclient-system-timespan) | Initializes a new instance of the [`BlobDataLeaseProvider`](BlobDataLeaseProvider.md) class. |

<a id="ctor-azure-storage-blobs-blobcontainerclient-system-timespan"></a>

### BlobDataLeaseProvider(BlobContainerClient, TimeSpan)

Initializes a new instance of the [`BlobDataLeaseProvider`](BlobDataLeaseProvider.md) class.

```csharp
public BlobDataLeaseProvider(BlobContainerClient container, TimeSpan leaseDuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `container` | [BlobContainerClient](https://learn.microsoft.com/dotnet/api/azure.storage.blobs.blobcontainerclient "Azure.Storage.Blobs.BlobContainerClient") | The container the data blobs are kept in. |
| `leaseDuration` | [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan") | The duration of a blob lease, from 15 to 60 seconds; it is renewed every third of it. |

Source: [Lease/BlobDataLeaseProvider.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/BlobDataLeaseProvider.cs#L31)

## Methods

| Name | Description |
|---|---|
| [Describe(DataKey)](#describe-penguinconverters-syntra-lease-datakey) | Gets the URI of the data blob of a synchronization. |
| [FromContainerUri(Uri, TimeSpan)](#fromcontaineruri-system-uri-system-timespan) | Creates a provider for a container reached with the Azure identity of the host: a managed identity in Azure, the signed-in account elsewhere. No secret is configured. |
| [TryAcquireAsync(DataKey, CancellationToken)](#tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken) | Takes a lease on the data blob, creating the container and an empty blob when they do not exist, and reads what the blob holds. |

<a id="describe-penguinconverters-syntra-lease-datakey"></a>

### Describe(DataKey)

Gets the URI of the data blob of a synchronization.

```csharp
public string Describe(DataKey key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names of the data; the blob store uses the object namespace. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The URI of the data blob.

Implements: [`IDataLeaseProvider.Describe`](IDataLeaseProvider.md#describe-penguinconverters-syntra-lease-datakey)

Source: [Lease/BlobDataLeaseProvider.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/BlobDataLeaseProvider.cs#L117)

<a id="fromcontaineruri-system-uri-system-timespan"></a>

### FromContainerUri(Uri, TimeSpan)

Creates a provider for a container reached with the Azure identity of the host: a managed identity in Azure, the signed-in account elsewhere. No secret is configured.

```csharp
public static BlobDataLeaseProvider FromContainerUri(Uri containerUri, TimeSpan leaseDuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `containerUri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri "System.Uri") | The URI of the container. |
| `leaseDuration` | [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan") | The duration of a blob lease, from 15 to 60 seconds. |

**Returns:** [BlobDataLeaseProvider](BlobDataLeaseProvider.md "PenguinConverters.Syntra.Lease.BlobDataLeaseProvider") - The provider.

Source: [Lease/BlobDataLeaseProvider.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/BlobDataLeaseProvider.cs#L53)

<a id="tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken"></a>

### TryAcquireAsync(DataKey, CancellationToken)

Takes a lease on the data blob, creating the container and an empty blob when they do not exist, and reads what the blob holds.

```csharp
public Task<IDataLease?> TryAcquireAsync(DataKey key, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names of the data; the blob store uses the object namespace. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IDataLease](IDataLease.md "PenguinConverters.Syntra.Lease.IDataLease")?&gt; - The lease, or `null` when another run holds the blob.

Implements: [`IDataLeaseProvider.TryAcquireAsync`](IDataLeaseProvider.md#tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken)

Source: [Lease/BlobDataLeaseProvider.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/BlobDataLeaseProvider.cs#L67)
