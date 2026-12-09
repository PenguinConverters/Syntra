# PenguinConverters.Syntra.Lease.DataStoreOptions class

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/DataStoreOptions.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L8)

Where the data of synchronizations is kept, bound from the `Data` section of the host configuration.

```csharp
public sealed class DataStoreOptions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DataStoreOptions  

## Fields

| Name | Description |
|---|---|
| [AzureBlobStore](#azureblobstore) | The store that keeps data blobs in an Azure Storage container, locked by blob leases. |
| [DefaultFolder](#defaultfolder) | The default folder, relative to the executable, of the file store. |
| [FileStore](#filestore) | The store that keeps data files in a local folder, locked by opening them exclusively. |

<a id="azureblobstore"></a>

### AzureBlobStore

The store that keeps data blobs in an Azure Storage container, locked by blob leases.

```csharp
public const string AzureBlobStore = "AzureBlob"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataStoreOptions.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L20)

<a id="defaultfolder"></a>

### DefaultFolder

The default folder, relative to the executable, of the file store.

```csharp
public const string DefaultFolder = "Data"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataStoreOptions.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L25)

<a id="filestore"></a>

### FileStore

The store that keeps data files in a local folder, locked by opening them exclusively.

```csharp
public const string FileStore = "File"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataStoreOptions.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L15)

## Properties

| Name | Description |
|---|---|
| [ContainerUri](#containeruri) | Gets or sets the URI of the container of the Azure blob store, reached with the Azure identity of the host. |
| [Folder](#folder) | Gets or sets the folder of the file store. A relative path is resolved against the folder of the executable. |
| [LeaseSeconds](#leaseseconds) | Gets or sets the duration, in seconds from 15 to 60, of a blob lease of the Azure blob store. |
| [Store](#store) | Gets or sets the store: `File`, the default, or `AzureBlob`. |

<a id="containeruri"></a>

### ContainerUri

Gets or sets the URI of the container of the Azure blob store, reached with the Azure identity of the host.

```csharp
public string? ContainerUri { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Lease/DataStoreOptions.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L44)

<a id="folder"></a>

### Folder

Gets or sets the folder of the file store. A relative path is resolved against the folder of the executable.

```csharp
public string Folder { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataStoreOptions.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L39)

<a id="leaseseconds"></a>

### LeaseSeconds

Gets or sets the duration, in seconds from 15 to 60, of a blob lease of the Azure blob store.

```csharp
public int LeaseSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Lease/DataStoreOptions.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L49)

<a id="store"></a>

### Store

Gets or sets the store: `File`, the default, or `AzureBlob`.

```csharp
public string Store { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataStoreOptions.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L34)

## Methods

| Name | Description |
|---|---|
| [CreateProvider()](#createprovider) | Creates the provider of the configured store. |
| [FromConfiguration(IConfiguration)](#fromconfiguration-microsoft-extensions-configuration-iconfiguration) | Binds the options from a configuration section, normally `Data`. |

<a id="createprovider"></a>

### CreateProvider()

Creates the provider of the configured store.

```csharp
public IDataLeaseProvider CreateProvider()
```

**Returns:** [IDataLeaseProvider](IDataLeaseProvider.md "PenguinConverters.Syntra.Lease.IDataLeaseProvider") - The provider that hands out leases on the data.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the store is unknown or not fully configured. |

Source: [Lease/DataStoreOptions.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L74)

<a id="fromconfiguration-microsoft-extensions-configuration-iconfiguration"></a>

### FromConfiguration(IConfiguration)

Binds the options from a configuration section, normally `Data`.

```csharp
public static DataStoreOptions FromConfiguration(IConfiguration section)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `section` | [IConfiguration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.iconfiguration "Microsoft.Extensions.Configuration.IConfiguration") | The section the options are bound from. |

**Returns:** [DataStoreOptions](DataStoreOptions.md "PenguinConverters.Syntra.Lease.DataStoreOptions") - The bound options.

Source: [Lease/DataStoreOptions.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataStoreOptions.cs#L60)
