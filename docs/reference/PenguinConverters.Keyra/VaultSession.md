# PenguinConverters.Keyra.VaultSession class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

An unlocked vault inside a [`VaultRepository`](VaultRepository.md), which secrets can be read from and written to. Every write goes through Core's `ISecretService`, the same path the desktop app and CMDKEYRA use, so the on-disk bytes are authored once by the Rust engine with a collision-safe filename; the SDK never writes secret files itself.

```csharp
public sealed class VaultSession : IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultSession  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Name](#name) | The vault's name. |
| [ReadOnlyReason](#readonlyreason) | Why the vault is read-only now, or null when it takes writes: its chain breaks a rule and must be changed, or index findings wait to be acknowledged in Keyra or CMDKEYRA. |
| [VaultId](#vaultid) | The vault's identifier (its path within the repository). |

<a id="name"></a>

### Name

The vault's name.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="readonlyreason"></a>

### ReadOnlyReason

Why the vault is read-only now, or null when it takes writes: its chain breaks a rule and must be changed, or index findings wait to be acknowledged in Keyra or CMDKEYRA.

```csharp
public VaultWriteRefusal? ReadOnlyReason { get; }
```

**Type:** VaultWriteRefusal?

<a id="vaultid"></a>

### VaultId

The vault's identifier (its path within the repository).

```csharp
public string VaultId { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

## Events

| Name | Description |
|---|---|
| [SecretAccessed](#secretaccessed) | Raised when a field of a secret from [`VaultSession.GetSecrets`](#getsecrets-system-threading-cancellationtoken), [`VaultSession.GetSecret`](#getsecret-system-string-system-collections-generic-ireadonlylist-system-string) or [`VaultSession.Search`](#search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean) is decrypted, for audit logging of secret access. |

<a id="secretaccessed"></a>

### SecretAccessed

Raised when a field of a secret from [`VaultSession.GetSecrets`](#getsecrets-system-threading-cancellationtoken), [`VaultSession.GetSecret`](#getsecret-system-string-system-collections-generic-ireadonlylist-system-string) or [`VaultSession.Search`](#search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean) is decrypted, for audit logging of secret access.

```csharp
public event EventHandler<SecretAccessEventArgs>? SecretAccessed
```

**Type:** [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler-1 "System.EventHandler<TEventArgs>")&lt;[SecretAccessEventArgs](SecretAccessEventArgs.md "PenguinConverters.Keyra.SecretAccessEventArgs")&gt;?

## Methods

| Name | Description |
|---|---|
| [ChangeAuthentication(VaultChain)](#changeauthentication-penguinconverters-keyra-vaultchain) | Puts the vault under a new authenticator chain. The vault key stays the same, so every secret, share and synced device keeps working; who can open the vault from now on is `chain`. Anyone who knew the old credentials and kept a copy of the old key document can still open that copy: replacing the key is a rotation, not this. The current chain is not asked for again: the session is already open, as in CMDKEYRA. The new wrap is written as one key document by Core; a change that is refused (a weak chain not allowed, a chain that cannot be composed) writes nothing, and the vault keeps opening with its old chain. |
| [CreateDecryptor()](#createdecryptor) | A decryptor over the vault's key for values that live outside the vault: what [`Decryptor.Encrypt`](Decryptor.md#encrypt-system-string) writes opens only here and in another holder of the vault key. It cannot open a field of a secret: those are bound to where they sit, and an unbound decrypt fails on them. Usable until the session is closed; disposing it leaves the vault open. |
| [CreateFolder(IReadOnlyList&lt;string&gt;)](#createfolder-system-collections-generic-ireadonlylist-system-string) | Creates the folder at `path`, and any folder above it that is missing. |
| [Dispose()](#dispose) | Releases the vault's key material. |
| [ExportAsync(string, VaultExportType, VaultChain, KeyraFileForm)](#exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-penguinconverters-keyra-core-export-keyrafileform) | Writes the vault to a `.keyra` package, as the desktop app's Share and Export do. A package that carries the key (`VaultExportType.Full`, `VaultExportType.KeyOnly`) protects it under `share`, never under the vault's own chain; give the recipient those credentials, not yours. |
| [ExportAsync(string, VaultExportType, VaultChain, bool, KeyraFileForm)](#exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-system-boolean-penguinconverters-keyra-core-export-keyrafileform) | Writes the vault to a `.keyra` package as [`VaultSession.ExportAsync`](#exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-penguinconverters-keyra-core-export-keyrafileform) does; with `includeGitCredential` a full package also carries the vault's sealed Git credential, the remote's access token, so whoever opens the package can use the remote with it (#881). |
| [GetFolders()](#getfolders) | Every folder in the vault, empty ones included, as typed folder names from the vault root. |
| [GetSecret(string, IReadOnlyList&lt;string&gt;)](#getsecret-system-string-system-collections-generic-ireadonlylist-system-string) | One secret, by name and folder. |
| [GetSecretNames()](#getsecretnames) | Lists the names of the secrets in this vault. |
| [GetSecretValue(string)](#getsecretvalue-system-string) | Decrypts a secret's value. |
| [GetSecrets(CancellationToken)](#getsecrets-system-threading-cancellationtoken) | Every secret in the vault, at the root and in every folder, as metadata views whose fields decrypt on request. Nothing is decrypted here. |
| [NewSecret(SecretWriteOptions, IReadOnlyList&lt;string&gt;)](#newsecret-penguinconverters-keyra-core-services-secretwriteoptions-system-collections-generic-ireadonlylist-system-string) | Adds a secret, refusing one that already exists. Every field of `secret` is written: value, username, url, notes, expiry, plaintext and encrypted properties, plaintext and encrypted files. Encrypted fields are bound to where the secret sits before they are written. |
| [RemoveFolder(IReadOnlyList&lt;string&gt;)](#removefolder-system-collections-generic-ireadonlylist-system-string) | Removes the folder at `path` with every folder and secret in it. Each removed record is remembered in this device's index, so a remote that serves it back is named. |
| [RemoveSecret(string)](#removesecret-system-string) | Deletes a secret. |
| [RemoveSecret(string, IReadOnlyList&lt;string&gt;)](#removesecret-system-string-system-collections-generic-ireadonlylist-system-string) | Deletes a secret from a folder. |
| [Rename(string)](#rename-system-string) | Gives the vault a new display name. Its id, directory and key stay as they are, and every repository syncing it sees the new name. |
| [RenameFolder(IReadOnlyList&lt;string&gt;, string)](#renamefolder-system-collections-generic-ireadonlylist-system-string-system-string) | Renames the folder at `path`. Every field below it is bound to the folder's name, so the engine re-binds the whole subtree first; a field that does not verify refuses the rename and nothing changes. |
| [Search(string, SecretSortKey, bool)](#search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean) | The secrets anywhere in the vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret. |
| [SearchSecretNames(string, SecretSortKey, bool)](#searchsecretnames-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean) | The names of the secrets in this vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret. |
| [SetSecret(SecretWriteOptions, IReadOnlyList&lt;string&gt;)](#setsecret-penguinconverters-keyra-core-services-secretwriteoptions-system-collections-generic-ireadonlylist-system-string) | Writes a secret: adds it, or updates it in place when it already exists. A field left null in `secret` keeps what the stored secret has, so metadata can be edited without knowing the value; a property or file named in it is added or replaced. |
| [SetSecret(string, SecureString, string, string, string, DateTimeOffset?)](#setsecret-system-string-system-security-securestring-system-string-system-string-system-string-system-nullable-system-datetimeoffset) | Writes a secret: adds it, or updates it in place when it already exists. |

<a id="changeauthentication-penguinconverters-keyra-vaultchain"></a>

### ChangeAuthentication(VaultChain)

Puts the vault under a new authenticator chain. The vault key stays the same, so every secret, share and synced device keeps working; who can open the vault from now on is `chain`. Anyone who knew the old credentials and kept a copy of the old key document can still open that copy: replacing the key is a rotation, not this.

The current chain is not asked for again: the session is already open, as in CMDKEYRA. The new wrap is written as one key document by Core; a change that is refused (a weak chain not allowed, a chain that cannot be composed) writes nothing, and the vault keeps opening with its old chain.

```csharp
public void ChangeAuthentication(VaultChain chain)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `chain` | [VaultChain](VaultChain.md "PenguinConverters.Keyra.VaultChain") | The new chain. |

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The chain could not be composed, is weak and was not allowed, or the change failed. |

<a id="createdecryptor"></a>

### CreateDecryptor()

A decryptor over the vault's key for values that live outside the vault: what [`Decryptor.Encrypt`](Decryptor.md#encrypt-system-string) writes opens only here and in another holder of the vault key. It cannot open a field of a secret: those are bound to where they sit, and an unbound decrypt fails on them. Usable until the session is closed; disposing it leaves the vault open.

```csharp
public Decryptor CreateDecryptor()
```

**Returns:** [Decryptor](Decryptor.md "PenguinConverters.Keyra.Decryptor")

<a id="createfolder-system-collections-generic-ireadonlylist-system-string"></a>

### CreateFolder(IReadOnlyList&lt;string&gt;)

Creates the folder at `path`, and any folder above it that is missing.

```csharp
public void CreateFolder(IReadOnlyList<string> path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The typed folder names from the vault root. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | The path is empty, too deep, or has an empty name. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The folder exists already, or could not be created. |

<a id="dispose"></a>

### Dispose()

Releases the vault's key material.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

<a id="exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-penguinconverters-keyra-core-export-keyrafileform"></a>

### ExportAsync(string, VaultExportType, VaultChain, KeyraFileForm)

Writes the vault to a `.keyra` package, as the desktop app's Share and Export do. A package that carries the key (`VaultExportType.Full`, `VaultExportType.KeyOnly`) protects it under `share`, never under the vault's own chain; give the recipient those credentials, not yours.

```csharp
public Task<string> ExportAsync(string outputPath, VaultExportType exportType, VaultChain? share, KeyraFileForm fileForm = Raw)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `outputPath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Where the package is written. |
| `exportType` | VaultExportType | What the package carries. |
| `share` | [VaultChain](VaultChain.md "PenguinConverters.Keyra.VaultChain")? | Who can open the package's key; null only for a secrets-only package. |
| `fileForm` | KeyraFileForm | The raw ZIP, or its armored text. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The path written.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | A key-bearing export without `share`, or a repository export (it needs the Git settings this API does not take). |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The export failed or was refused by policy. |

<a id="exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-system-boolean-penguinconverters-keyra-core-export-keyrafileform"></a>

### ExportAsync(string, VaultExportType, VaultChain, bool, KeyraFileForm)

Writes the vault to a `.keyra` package as [`VaultSession.ExportAsync`](#exportasync-system-string-penguinconverters-keyra-core-export-vaultexporttype-penguinconverters-keyra-vaultchain-penguinconverters-keyra-core-export-keyrafileform) does; with `includeGitCredential` a full package also carries the vault's sealed Git credential, the remote's access token, so whoever opens the package can use the remote with it (#881).

```csharp
public Task<string> ExportAsync(string outputPath, VaultExportType exportType, VaultChain? share, bool includeGitCredential, KeyraFileForm fileForm = Raw)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `outputPath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Where the package is written. |
| `exportType` | VaultExportType | What the package carries. |
| `share` | [VaultChain](VaultChain.md "PenguinConverters.Keyra.VaultChain")? | Who can open the package's key, with its threshold if it has one; null only for a secrets-only package. |
| `includeGitCredential` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether a full package carries the Git credential. |
| `fileForm` | KeyraFileForm | The raw ZIP, or its armored text. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The path written.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | A key-bearing export without `share`, a repository export, or the Git credential asked of a package that is not full. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The export failed or was refused by policy. |

<a id="getfolders"></a>

### GetFolders()

Every folder in the vault, empty ones included, as typed folder names from the vault root.

```csharp
public IReadOnlyList<IReadOnlyList<string>> GetFolders()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt;

<a id="getsecret-system-string-system-collections-generic-ireadonlylist-system-string"></a>

### GetSecret(string, IReadOnlyList&lt;string&gt;)

One secret, by name and folder.

```csharp
public VaultSecret GetSecret(string name, IReadOnlyList<string>? folder = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The secret's name, matched case-insensitively. |
| `folder` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The typed folder names from the vault root; null or empty for the root. |

**Returns:** [VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No secret by that name in that folder. |

<a id="getsecretnames"></a>

### GetSecretNames()

Lists the names of the secrets in this vault.

```csharp
public IReadOnlyList<string> GetSecretNames()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

<a id="getsecretvalue-system-string"></a>

### GetSecretValue(string)

Decrypts a secret's value.

```csharp
public SecureBuffer<char> GetSecretValue(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The secret's name. |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - The plaintext, in a buffer the caller must dispose — it is zeroed on disposal.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No secret by that name. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The value could not be decrypted. |

<a id="getsecrets-system-threading-cancellationtoken"></a>

### GetSecrets(CancellationToken)

Every secret in the vault, at the root and in every folder, as metadata views whose fields decrypt on request. Nothing is decrypted here.

```csharp
public IReadOnlyList<VaultSecret> GetSecrets(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token to cancel the walk. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")&gt;

<a id="newsecret-penguinconverters-keyra-core-services-secretwriteoptions-system-collections-generic-ireadonlylist-system-string"></a>

### NewSecret(SecretWriteOptions, IReadOnlyList&lt;string&gt;)

Adds a secret, refusing one that already exists. Every field of `secret` is written: value, username, url, notes, expiry, plaintext and encrypted properties, plaintext and encrypted files. Encrypted fields are bound to where the secret sits before they are written.

```csharp
public void NewSecret(SecretWriteOptions secret, IReadOnlyList<string>? folder = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secret` | SecretWriteOptions | What to write; the caller keeps and disposes the values it holds. |
| `folder` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The typed folder names from the vault root; null or empty for the root. The folder must exist. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | The folder does not exist. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | A secret by that name exists, or the write failed. |

<a id="removefolder-system-collections-generic-ireadonlylist-system-string"></a>

### RemoveFolder(IReadOnlyList&lt;string&gt;)

Removes the folder at `path` with every folder and secret in it. Each removed record is remembered in this device's index, so a remote that serves it back is named.

```csharp
public void RemoveFolder(IReadOnlyList<string> path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The typed folder names from the vault root. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No folder at that path. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The folder could not be removed. |

<a id="removesecret-system-string"></a>

### RemoveSecret(string)

Deletes a secret.

```csharp
public void RemoveSecret(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The secret's name. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No secret by that name. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The delete failed. |

<a id="removesecret-system-string-system-collections-generic-ireadonlylist-system-string"></a>

### RemoveSecret(string, IReadOnlyList&lt;string&gt;)

Deletes a secret from a folder.

```csharp
public void RemoveSecret(string name, IReadOnlyList<string>? folder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The secret's name. |
| `folder` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The typed folder names from the vault root; null or empty for the root. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No such folder, or no secret by that name in it. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The delete failed. |

<a id="rename-system-string"></a>

### Rename(string)

Gives the vault a new display name. Its id, directory and key stay as they are, and every repository syncing it sees the new name.

```csharp
public void Rename(string newName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `newName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The new name. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | The name is not allowed or is taken; the message says which. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The rename could not be saved. |

<a id="renamefolder-system-collections-generic-ireadonlylist-system-string-system-string"></a>

### RenameFolder(IReadOnlyList&lt;string&gt;, string)

Renames the folder at `path`. Every field below it is bound to the folder's name, so the engine re-binds the whole subtree first; a field that does not verify refuses the rename and nothing changes.

```csharp
public void RenameFolder(IReadOnlyList<string> path, string newName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The typed folder names from the vault root. |
| `newName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The folder's new name. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | No folder at that path. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | A folder of that name is beside it, or the rename failed. |

<a id="search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean"></a>

### Search(string, SecretSortKey, bool)

The secrets anywhere in the vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret.

```csharp
public IReadOnlyList<VaultSecret> Search(string? query, SecretSortKey sort = Name, bool descending = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `query` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Words, "phrases", -exclusions, OR, and field terms such as user:, folder:, prop:Key=text, is:expired or expires&lt;YYYY-MM-DD. |
| `sort` | SecretSortKey | The column to order by. |
| `descending` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the order is reversed. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The query cannot be read; the message names the term. |

<a id="searchsecretnames-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean"></a>

### SearchSecretNames(string, SecretSortKey, bool)

The names of the secrets in this vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret.

```csharp
public IReadOnlyList<string> SearchSecretNames(string? query, SecretSortKey sort = Name, bool descending = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `query` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Words, "phrases", -exclusions, OR, and field terms such as user:, prop:Key=text, is:expired or expires&lt;YYYY-MM-DD. |
| `sort` | SecretSortKey | The column to order by. |
| `descending` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the order is reversed. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The query cannot be read; the message names the term. |

<a id="setsecret-penguinconverters-keyra-core-services-secretwriteoptions-system-collections-generic-ireadonlylist-system-string"></a>

### SetSecret(SecretWriteOptions, IReadOnlyList&lt;string&gt;)

Writes a secret: adds it, or updates it in place when it already exists. A field left null in `secret` keeps what the stored secret has, so metadata can be edited without knowing the value; a property or file named in it is added or replaced.

```csharp
public void SetSecret(SecretWriteOptions secret, IReadOnlyList<string>? folder = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secret` | SecretWriteOptions | What to write; the caller keeps and disposes the values it holds. |
| `folder` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The typed folder names from the vault root; null or empty for the root. The folder must exist. |

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | The folder does not exist. |
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The write failed. |

<a id="setsecret-system-string-system-security-securestring-system-string-system-string-system-string-system-nullable-system-datetimeoffset"></a>

### SetSecret(string, SecureString, string, string, string, DateTimeOffset?)

Writes a secret: adds it, or updates it in place when it already exists.

```csharp
public void SetSecret(string name, SecureString? value, string? username = null, string? url = null, string? notes = null, DateTimeOffset? expires = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The secret's name, stored verbatim. Any characters are allowed; the storage provider derives a filesystem-safe filename from it. |
| `value` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")? | The plaintext value, encrypted under the vault key before it is written. Null leaves an existing secret's value untouched, so metadata can be edited without knowing the secret. |
| `username` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Optional username property; null leaves any existing one alone. |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Optional URL property; null leaves any existing one alone. |
| `notes` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Optional notes property; null leaves any existing one alone. |
| `expires` | [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")? | When the secret expires; null uses the key algorithm's default. |

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The write failed. |
