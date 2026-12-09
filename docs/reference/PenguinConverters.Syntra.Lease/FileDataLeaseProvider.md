# PenguinConverters.Syntra.Lease.FileDataLeaseProvider class

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/FileDataLeaseProvider.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/FileDataLeaseProvider.cs#L8)

Holds the data of a synchronization in a file of a local folder, `<configuration-file-name>.data`. The file is opened exclusively for the length of the run, so the file itself is the lock: no other run, and no other process, can read or change it until the lease is released.

```csharp
public sealed class FileDataLeaseProvider : IDataLeaseProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FileDataLeaseProvider  
Implements: [IDataLeaseProvider](IDataLeaseProvider.md "PenguinConverters.Syntra.Lease.IDataLeaseProvider")  

## Constructors

| Name | Description |
|---|---|
| [FileDataLeaseProvider(string)](#ctor-system-string) | Initializes a new instance of the [`FileDataLeaseProvider`](FileDataLeaseProvider.md) class. |

<a id="ctor-system-string"></a>

### FileDataLeaseProvider(string)

Initializes a new instance of the [`FileDataLeaseProvider`](FileDataLeaseProvider.md) class.

```csharp
public FileDataLeaseProvider(string folder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `folder` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The absolute folder the data files are kept in. |

Source: [Lease/FileDataLeaseProvider.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/FileDataLeaseProvider.cs#L31)

## Fields

| Name | Description |
|---|---|
| [DataExtension](#dataextension) | The extension of a data file. |

<a id="dataextension"></a>

### DataExtension

The extension of a data file.

```csharp
public const string DataExtension = ".data"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/FileDataLeaseProvider.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/FileDataLeaseProvider.cs#L15)

## Methods

| Name | Description |
|---|---|
| [Describe(DataKey)](#describe-penguinconverters-syntra-lease-datakey) | Gets the path of the data file of a configuration. |
| [TryAcquireAsync(DataKey, CancellationToken)](#tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken) | Opens the data file of the configuration, `<configuration-file-name>.data`, exclusively, creating it when it does not exist, and reads what it holds. |

<a id="describe-penguinconverters-syntra-lease-datakey"></a>

### Describe(DataKey)

Gets the path of the data file of a configuration.

```csharp
public string Describe(DataKey key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names of the data; the file store uses the name of the configuration file. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The absolute path of the data file.

Implements: [`IDataLeaseProvider.Describe`](IDataLeaseProvider.md#describe-penguinconverters-syntra-lease-datakey)

Source: [Lease/FileDataLeaseProvider.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/FileDataLeaseProvider.cs#L89)

<a id="tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken"></a>

### TryAcquireAsync(DataKey, CancellationToken)

Opens the data file of the configuration, `<configuration-file-name>.data`, exclusively, creating it when it does not exist, and reads what it holds.

```csharp
public Task<IDataLease?> TryAcquireAsync(DataKey key, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey") | The names of the data; the file store uses the name of the configuration file. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IDataLease](IDataLease.md "PenguinConverters.Syntra.Lease.IDataLease")?&gt; - The lease, or `null` when another run has the file open.

Implements: [`IDataLeaseProvider.TryAcquireAsync`](IDataLeaseProvider.md#tryacquireasync-penguinconverters-syntra-lease-datakey-system-threading-cancellationtoken)

Source: [Lease/FileDataLeaseProvider.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/FileDataLeaseProvider.cs#L48)
