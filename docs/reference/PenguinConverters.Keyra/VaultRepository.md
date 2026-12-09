# PenguinConverters.Keyra.VaultRepository class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A Keyra repository on disk, opened for reading and writing — the read/write counterpart to [`VaultReader`](VaultReader.md), which opens an exported `.keyra` package read-only. This opens the live repository directory the desktop app and CMDKEYRA work against, so secrets written here are secrets they see.

Vaults stay locked until [`VaultRepository.OpenVault`](#openvault-system-string-system-security-securestring) unlocks one into a writable [`VaultSession`](VaultSession.md). A vault's name is a display label anyone can change, so anything durable (a config file, a scheduled job) should hold the id from [`VaultRepository.GetVaults`](#getvaults) and open with [`VaultRepository.OpenVaultById`](#openvaultbyid-system-string-system-security-securestring).

```csharp
public sealed class VaultRepository : IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultRepository  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Example

```csharp
using VaultRepository repository = new VaultRepositoryBuilder()
    .UsePath(@"C:\keyra").UseUserRoot(@"C:\Users\me\.keyra").Build();
using VaultSession vault = repository.OpenVault("Prod", password);
vault.SetSecret("api-key", newValue);
```

## Constructors

| Name | Description |
|---|---|
| [VaultRepository(string, string, string)](#ctor-system-string-system-string-system-string) | Opens the repository at the given path. Prefer [`VaultRepositoryBuilder`](VaultRepositoryBuilder.md). |

<a id="ctor-system-string-system-string-system-string"></a>

### VaultRepository(string, string, string)

Opens the repository at the given path. Prefer [`VaultRepositoryBuilder`](VaultRepositoryBuilder.md).

```csharp
public VaultRepository(string repositoryPath, string userRoot, string? pluginDirectory = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `repositoryPath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Path to the Keyra repository directory (the one holding `vaults/`). |
| `userRoot` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The user root holding the master key, the internal store and the installation's settings. It becomes this process's user root (`KeyraRoots.Claim`); a process that already uses another one refuses it. |
| `pluginDirectory` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Directory to discover key/secret storage provider and authenticator plugins in. Null uses the directory the SDK was loaded from. |

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | This process already uses another user root. |

## Properties

| Name | Description |
|---|---|
| [RepositoryPath](#repositorypath) | The repository directory this instance is bound to. |
| [UserRootPath](#userrootpath) | The user root this instance takes the master key, the internal store and the installation's settings from. |

<a id="repositorypath"></a>

### RepositoryPath

The repository directory this instance is bound to.

```csharp
public string RepositoryPath { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="userrootpath"></a>

### UserRootPath

The user root this instance takes the master key, the internal store and the installation's settings from.

```csharp
public string UserRootPath { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

## Methods

| Name | Description |
|---|---|
| [CreateVault(string, VaultChain)](#createvault-system-string-penguinconverters-keyra-vaultchain) | Creates a vault protected by `chain`. The key comes from the engine's CSPRNG, and the chain decides the key storage provider, as in the desktop app. |
| [DeleteVault(string, bool)](#deletevault-system-string-system-boolean) | Deletes a vault from the repository: its directory, key document, secrets and this device's settings for it. Nothing unlocks it first, as in CMDKEYRA; anyone who can write the repository can delete a vault in it. There is no undo and no secure erase: the files are deleted, not overwritten, so their bytes may stay on the disk until reused. |
| [Dispose()](#dispose) | Disposes every session opened from this repository, releasing their key material, and locks the device store and the master key it opened. Waits for an open in progress. |
| [GetVaultNames()](#getvaultnames) | Lists the names of the vaults in this repository, unlocking nothing. Names are display labels any desktop user can change; to store what is returned, use [`VaultRepository.GetVaults`](#getvaults) and keep the id instead. |
| [GetVaults()](#getvaults) | Lists the vaults in this repository as id and name together, unlocking nothing. |
| [ImportAsync(string, SecureString\[\], string)](#importasync-system-string-system-security-securestring-system-string) | Imports a `.keyra` package that carries a key (a full or key-only export) as a vault of this repository. The package's key opens in the engine under the share's credentials before anything is written, and the imported vault keeps the share's chain: it opens with those same credentials. A rejection leaves nothing behind. |
| [IsOnboarded(string)](#isonboarded-system-string) | Whether the vault `vaultId` is onboarded to the master key: it opens with a credential kept in the internal store. False when the repository has no master key or the vault has no stored credential; null when the repository has a master key that cannot be opened here, so it cannot be told. |
| [OpenVault(string, bool, params SecureString\[\])](#openvault-system-string-system-boolean-system-security-securestring) | Opens and unlocks a vault for reading and writing; with `acceptChangedChain` a chain that differs from the one this computer recorded is accepted and recorded anew, the headless counterpart of the desktop app's confirmation and `CMDKEYRA --accept-changed-chain`. Pass it only from the user's explicit choice: a changed chain is how an attacker who could write the vault's key document would make it open for them. |
| [OpenVault(string, params SecureString\[\])](#openvault-system-string-system-security-securestring) | Opens and unlocks a vault for reading and writing. |
| [OpenVaultById(string, bool, params SecureString\[\])](#openvaultbyid-system-string-system-boolean-system-security-securestring) | Opens and unlocks a vault by its id; with `acceptChangedChain` a changed chain is accepted, as for [`VaultRepository.OpenVault`](#openvault-system-string-system-boolean-system-security-securestring). |
| [OpenVaultById(string, params SecureString\[\])](#openvaultbyid-system-string-system-security-securestring) | Opens and unlocks a vault by its immutable id, the durable way to address one. |

<a id="createvault-system-string-penguinconverters-keyra-vaultchain"></a>

### CreateVault(string, VaultChain)

Creates a vault protected by `chain`. The key comes from the engine's CSPRNG, and the chain decides the key storage provider, as in the desktop app.

```csharp
public VaultInfo CreateVault(string name, VaultChain chain)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's display name. |
| `chain` | [VaultChain](VaultChain.md "PenguinConverters.Keyra.VaultChain") | Who can open it. |

**Returns:** [VaultInfo](VaultInfo.md "PenguinConverters.Keyra.VaultInfo") - The new vault's id and name; open it with [`VaultRepository.OpenVaultById`](#openvaultbyid-system-string-system-security-securestring).

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | The name is not allowed or is taken; the message says which. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The chain could not be composed, is weak and was not allowed, or creation failed. |

<a id="deletevault-system-string-system-boolean"></a>

### DeleteVault(string, bool)

Deletes a vault from the repository: its directory, key document, secrets and this device's settings for it. Nothing unlocks it first, as in CMDKEYRA; anyone who can write the repository can delete a vault in it. There is no undo and no secure erase: the files are deleted, not overwritten, so their bytes may stay on the disk until reused.

```csharp
public void DeleteVault(string vaultId, bool includingOnboarded = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultId` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's id, matched exactly. |
| `includingOnboarded` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Also delete a vault onboarded to the master key, or one that cannot be checked, with its stored credential. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No vault with that id. |
| [VaultOnboardedException](VaultOnboardedException.md "PenguinConverters.Keyra.VaultOnboardedException") | The vault is onboarded to the master key, or cannot be checked, and `includingOnboarded` is not set. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The delete failed, or only part of it was done; the message says which. |

**Remarks**

The master key (`master-key/`) is not a vault and is never addressed here: no id names it, so asking for it answers [`KeyNotFoundException`](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception).

A vault onboarded to the master key opens with a credential nobody typed, kept in the internal store. It is refused unless `includingOnboarded` is set; then its stored credential is removed with it. The check fails closed: when the repository has a master key that cannot be opened here, whether the vault is onboarded cannot be told, and the delete is refused the same way ([`VaultOnboardedException.Unchecked`](VaultOnboardedException.md#unchecked)). A user whose master key opens only in the desktop app (another platform, another account) meets this case for every vault and passes `includingOnboarded`; a stored credential that cannot be reached is then left in the internal store.

Once the vault's directory is gone its stored credential is removed even when this device's settings for it could not be, since the key it opened is gone too; a credential that cannot be removed is reported, never left silently.

Sessions this instance opened on the vault are closed first. A session another [`VaultRepository`](VaultRepository.md) or process holds is not: its next write is refused, since the repository no longer holds the vault. A write already under way when the delete lands is not stopped.

<a id="dispose"></a>

### Dispose()

Disposes every session opened from this repository, releasing their key material, and locks the device store and the master key it opened. Waits for an open in progress.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

<a id="getvaultnames"></a>

### GetVaultNames()

Lists the names of the vaults in this repository, unlocking nothing. Names are display labels any desktop user can change; to store what is returned, use [`VaultRepository.GetVaults`](#getvaults) and keep the id instead.

```csharp
public IReadOnlyList<string> GetVaultNames()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The vault names, in no particular order.

<a id="getvaults"></a>

### GetVaults()

Lists the vaults in this repository as id and name together, unlocking nothing.

```csharp
public IReadOnlyList<VaultInfo> GetVaults()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultInfo](VaultInfo.md "PenguinConverters.Keyra.VaultInfo")&gt; - One entry per vault, in no particular order.

<a id="importasync-system-string-system-security-securestring-system-string"></a>

### ImportAsync(string, SecureString\[\], string)

Imports a `.keyra` package that carries a key (a full or key-only export) as a vault of this repository. The package's key opens in the engine under the share's credentials before anything is written, and the imported vault keeps the share's chain: it opens with those same credentials. A rejection leaves nothing behind.

```csharp
public Task<VaultInfo> ImportAsync(string packagePath, SecureString[]? passwords = null, string? newName = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `packagePath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The package, raw or armored. |
| `passwords` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")[]? | The share's passwords, in chain order; none for a share bound to this Windows account or without members. Where some of the passwords are enough, a shorter list gives the always-needed ones first, then any of the others. |
| `newName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The vault's name here, or null to keep the package's. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[VaultInfo](VaultInfo.md "PenguinConverters.Keyra.VaultInfo")&gt; - The imported vault's id and name.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The package was refused; the message says why. |

<a id="isonboarded-system-string"></a>

### IsOnboarded(string)

Whether the vault `vaultId` is onboarded to the master key: it opens with a credential kept in the internal store. False when the repository has no master key or the vault has no stored credential; null when the repository has a master key that cannot be opened here, so it cannot be told.

```csharp
public bool? IsOnboarded(string vaultId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultId` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's id. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")?

<a id="openvault-system-string-system-boolean-system-security-securestring"></a>

### OpenVault(string, bool, params SecureString\[\])

Opens and unlocks a vault for reading and writing; with `acceptChangedChain` a chain that differs from the one this computer recorded is accepted and recorded anew, the headless counterpart of the desktop app's confirmation and `CMDKEYRA --accept-changed-chain`. Pass it only from the user's explicit choice: a changed chain is how an attacker who could write the vault's key document would make it open for them.

```csharp
public VaultSession OpenVault(string vaultName, bool acceptChangedChain, params SecureString[] passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's name, matched case-insensitively. |
| `acceptChangedChain` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether a changed chain is accepted. |
| `passwords` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")[] | One password per authenticator in the vault's chain, in order. Where some of the passwords are enough, a shorter list gives the always-needed ones first, then any of the others. |

**Returns:** [VaultSession](VaultSession.md "PenguinConverters.Keyra.VaultSession") - An unlocked, writable session. Dispose it (or this repository) when done.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No vault by that name. |
| [UnauthorizedAccessException](https://learn.microsoft.com/dotnet/api/system.unauthorizedaccessexception "System.UnauthorizedAccessException") | The credentials did not unlock the key. |
| ChainChangedException | The chain changed and `acceptChangedChain` is false. |

<a id="openvault-system-string-system-security-securestring"></a>

### OpenVault(string, params SecureString\[\])

Opens and unlocks a vault for reading and writing.

```csharp
public VaultSession OpenVault(string vaultName, params SecureString[] passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's name, matched case-insensitively. |
| `passwords` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")[] | One password per authenticator in the vault's chain, in order. Where some of the passwords are enough, a shorter list gives the always-needed ones first, then any of the others. Pass none for a vault with no authenticators — its key is then derived deterministically and no credential is needed. |

**Returns:** [VaultSession](VaultSession.md "PenguinConverters.Keyra.VaultSession") - An unlocked, writable session. Dispose it (or this repository) when done.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No vault by that name. |
| [UnauthorizedAccessException](https://learn.microsoft.com/dotnet/api/system.unauthorizedaccessexception "System.UnauthorizedAccessException") | The credentials did not unlock the key. |
| ChainChangedException | The vault's chain is not the one this computer recorded; open it once in Keyra, with `CMDKEYRA --accept-changed-chain`, or through the overload that takes `acceptChangedChain`. |
| LegacyWindowsProtectionException | The vault uses the Windows protection of Keyra 3.4 and earlier. |

**Remarks**

A name is a display label, not an address: a rename in the desktop app changes what this call resolves, with no error explaining why. Use it for a name a person just typed; for anything durable, hold the id and call [`VaultRepository.OpenVaultById`](#openvaultbyid-system-string-system-security-securestring).

<a id="openvaultbyid-system-string-system-boolean-system-security-securestring"></a>

### OpenVaultById(string, bool, params SecureString\[\])

Opens and unlocks a vault by its id; with `acceptChangedChain` a changed chain is accepted, as for [`VaultRepository.OpenVault`](#openvault-system-string-system-boolean-system-security-securestring).

```csharp
public VaultSession OpenVaultById(string vaultId, bool acceptChangedChain, params SecureString[] passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultId` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's id, matched exactly. |
| `acceptChangedChain` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether a changed chain is accepted; only from the user's explicit choice. |
| `passwords` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")[] | One password per authenticator in the vault's chain, in order. Where some of the passwords are enough, a shorter list gives the always-needed ones first, then any of the others. |

**Returns:** [VaultSession](VaultSession.md "PenguinConverters.Keyra.VaultSession") - An unlocked, writable session. Dispose it (or this repository) when done.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No vault with that id. |
| [UnauthorizedAccessException](https://learn.microsoft.com/dotnet/api/system.unauthorizedaccessexception "System.UnauthorizedAccessException") | The credentials did not unlock the key. |
| ChainChangedException | The chain changed and `acceptChangedChain` is false. |

<a id="openvaultbyid-system-string-system-security-securestring"></a>

### OpenVaultById(string, params SecureString\[\])

Opens and unlocks a vault by its immutable id, the durable way to address one.

```csharp
public VaultSession OpenVaultById(string vaultId, params SecureString[] passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultId` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's id (`keyra.<32 hex>`), from [`VaultRepository.GetVaults`](#getvaults) or [`VaultSession.VaultId`](VaultSession.md#vaultid). Matched exactly. |
| `passwords` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")[] | One password per authenticator in the vault's chain, in order. Where some of the passwords are enough, a shorter list gives the always-needed ones first, then any of the others. Pass none for a vault with no authenticators - its key is then derived deterministically and no credential is needed. |

**Returns:** [VaultSession](VaultSession.md "PenguinConverters.Keyra.VaultSession") - An unlocked, writable session. Dispose it (or this repository) when done.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No vault with that id. |
| [UnauthorizedAccessException](https://learn.microsoft.com/dotnet/api/system.unauthorizedaccessexception "System.UnauthorizedAccessException") | The credentials did not unlock the key. |
| ChainChangedException | The vault's chain is not the one this computer recorded; open it once in Keyra, with `CMDKEYRA --accept-changed-chain`, or through the overload that takes `acceptChangedChain`. |

**Remarks**

Unaffected by renames, so a caller that stored the id keeps working.
