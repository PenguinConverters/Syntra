# PenguinConverters.Keyra.VaultRepositoryBuilder class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Fluent builder for [`VaultRepository`](VaultRepository.md) — a live Keyra repository opened for reading and writing. (For a read-only exported `.keyra` package, use [`VaultReaderBuilder`](VaultReaderBuilder.md).)

```csharp
public class VaultRepositoryBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultRepositoryBuilder  

## Example

```csharp
using VaultRepository repository = new VaultRepositoryBuilder()
    .UsePath(@"C:\keyra")
    .UseUserRoot(@"C:\Users\me\.keyra")
    .Build();
```

## Constructors

| Name | Description |
|---|---|
| [VaultRepositoryBuilder()](#ctor) |   |

<a id="ctor"></a>

### VaultRepositoryBuilder()

```csharp
public VaultRepositoryBuilder()
```

## Methods

| Name | Description |
|---|---|
| [Build()](#build) | Opens the repository. |
| [CreateIfMissing()](#createifmissing) | Creates the repository at the path when none is there, as `cmdkeyra config init` does: its folders and descriptor, no vault. An existing repository is opened as it is. |
| [UsePath(string)](#usepath-system-string) | Sets the repository directory, the one containing `vaults/`. |
| [UsePluginDirectory(string)](#useplugindirectory-system-string) | Overrides where key/secret storage provider plugins are discovered. Rarely needed: by default the SDK probes its own directory, which is where a normal application layout puts them. |
| [UseUserRoot(string)](#useuserroot-system-string) | Sets the user root, which holds the master key, the internal store and the installation's settings for every repository this process opens. Without it the SDK takes the user root the host already set (`KeyraRoots.UserRootPath`), and refuses without one; it never chooses the user's home itself. A process uses one user root. |

<a id="build"></a>

### Build()

Opens the repository.

```csharp
public VaultRepository Build()
```

**Returns:** [VaultRepository](VaultRepository.md "PenguinConverters.Keyra.VaultRepository") - The opened repository. Dispose it to release any vault keys it unlocked.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | No path was set; no user root was set and the process has none (`KeyraRoots.UserRootPath`); or the process already uses another user root. |
| [DirectoryNotFoundException](https://learn.microsoft.com/dotnet/api/system.io.directorynotfoundexception "System.IO.DirectoryNotFoundException") | There is no directory at the path and [`VaultRepositoryBuilder.CreateIfMissing`](#createifmissing) was not called. |

<a id="createifmissing"></a>

### CreateIfMissing()

Creates the repository at the path when none is there, as `cmdkeyra config init` does: its folders and descriptor, no vault. An existing repository is opened as it is.

```csharp
public VaultRepositoryBuilder CreateIfMissing()
```

**Returns:** [VaultRepositoryBuilder](VaultRepositoryBuilder.md "PenguinConverters.Keyra.VaultRepositoryBuilder") - This builder instance.

<a id="usepath-system-string"></a>

### UsePath(string)

Sets the repository directory, the one containing `vaults/`.

```csharp
public VaultRepositoryBuilder UsePath(string repositoryPath)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `repositoryPath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Path to the Keyra repository. |

**Returns:** [VaultRepositoryBuilder](VaultRepositoryBuilder.md "PenguinConverters.Keyra.VaultRepositoryBuilder") - This builder instance.

<a id="useplugindirectory-system-string"></a>

### UsePluginDirectory(string)

Overrides where key/secret storage provider plugins are discovered. Rarely needed: by default the SDK probes its own directory, which is where a normal application layout puts them.

```csharp
public VaultRepositoryBuilder UsePluginDirectory(string pluginDirectory)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `pluginDirectory` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Directory to probe for provider assemblies. |

**Returns:** [VaultRepositoryBuilder](VaultRepositoryBuilder.md "PenguinConverters.Keyra.VaultRepositoryBuilder") - This builder instance.

<a id="useuserroot-system-string"></a>

### UseUserRoot(string)

Sets the user root, which holds the master key, the internal store and the installation's settings for every repository this process opens. Without it the SDK takes the user root the host already set (`KeyraRoots.UserRootPath`), and refuses without one; it never chooses the user's home itself. A process uses one user root.

```csharp
public VaultRepositoryBuilder UseUserRoot(string userRoot)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `userRoot` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Path to the user root. |

**Returns:** [VaultRepositoryBuilder](VaultRepositoryBuilder.md "PenguinConverters.Keyra.VaultRepositoryBuilder") - This builder instance.
