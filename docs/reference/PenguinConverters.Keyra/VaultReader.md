# PenguinConverters.Keyra.VaultReader class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Read access to the secrets in a vault export package. Secrets are deserialized lazily on access, so all the ciphertext is never in memory at once, and the package file stays open until [`VaultReader.Dispose`](#dispose).

```csharp
public class VaultReader : IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultReader  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [Metadata](#metadata) | Vault metadata from vault.json. |

<a id="metadata"></a>

### Metadata

Vault metadata from vault.json.

```csharp
public VaultMetadata Metadata { get; }
```

**Type:** [VaultMetadata](VaultMetadata.md "PenguinConverters.Keyra.VaultMetadata")

## Events

| Name | Description |
|---|---|
| [SecretAccessed](#secretaccessed) | Raised when a secret's encrypted data is decrypted, for audit logging of secret access. |

<a id="secretaccessed"></a>

### SecretAccessed

Raised when a secret's encrypted data is decrypted, for audit logging of secret access.

```csharp
public event EventHandler<SecretAccessEventArgs>? SecretAccessed
```

**Type:** [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler-1 "System.EventHandler<TEventArgs>")&lt;[SecretAccessEventArgs](SecretAccessEventArgs.md "PenguinConverters.Keyra.SecretAccessEventArgs")&gt;?

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Disposes the VaultReader, its underlying package, and the Decryptor. |
| [Dispose(bool)](#dispose-system-boolean) | Disposes the VaultReader, its underlying package, and the Decryptor. |
| [GetFolders()](#getfolders) | Gets all distinct folder names, deserializing no secret data. |
| [GetSecret(string)](#getsecret-system-string) | Gets a secret by its identifier. The secret is deserialized from the package on each call. |
| [GetSecretIdentifiers()](#getsecretidentifiers) | Gets the identifiers of all secrets in the vault, deserializing no secret data. |
| [GetSecrets(string, CancellationToken)](#getsecrets-system-string-system-threading-cancellationtoken) | Gets secrets in a specific folder. Each matching secret is deserialized from the package. |
| [GetSecrets(CancellationToken)](#getsecrets-system-threading-cancellationtoken) | Gets all secrets in the vault. Each secret is deserialized from the package. |
| [Search(string, SecretSortKey, bool, CancellationToken)](#search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean-system-threading-cancellationtoken) | The secrets anywhere in the vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret. |

<a id="dispose"></a>

### Dispose()

Disposes the VaultReader, its underlying package, and the Decryptor.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

<a id="dispose-system-boolean"></a>

### Dispose(bool)

Disposes the VaultReader, its underlying package, and the Decryptor.

```csharp
protected virtual void Dispose(bool disposing)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `disposing` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | True if called from Dispose() |

<a id="getfolders"></a>

### GetFolders()

Gets all distinct folder names, deserializing no secret data.

```csharp
public IReadOnlyList<string> GetFolders()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - List of folder names

<a id="getsecret-system-string"></a>

### GetSecret(string)

Gets a secret by its identifier. The secret is deserialized from the package on each call.

```csharp
public VaultSecret GetSecret(string identifier)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `identifier` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Secret identifier |

**Returns:** [VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret") - The vault secret

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | Thrown when the identifier is not found |

<a id="getsecretidentifiers"></a>

### GetSecretIdentifiers()

Gets the identifiers of all secrets in the vault, deserializing no secret data.

```csharp
public IReadOnlyList<string> GetSecretIdentifiers()
```

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - List of secret identifiers

<a id="getsecrets-system-string-system-threading-cancellationtoken"></a>

### GetSecrets(string, CancellationToken)

Gets secrets in a specific folder. Each matching secret is deserialized from the package.

```csharp
public IReadOnlyList<VaultSecret> GetSecrets(string folder, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `folder` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Folder name |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token to cancel the operation |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")&gt; - List of secrets in the specified folder

<a id="getsecrets-system-threading-cancellationtoken"></a>

### GetSecrets(CancellationToken)

Gets all secrets in the vault. Each secret is deserialized from the package.

```csharp
public IReadOnlyList<VaultSecret> GetSecrets(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token to cancel the operation |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")&gt; - List of all vault secrets

<a id="search-system-string-penguinconverters-keyra-core-services-secretsortkey-system-boolean-system-threading-cancellationtoken"></a>

### Search(string, SecretSortKey, bool, CancellationToken)

The secrets anywhere in the vault matching `query`, in the order chosen, through the same grammar every Keyra client uses. Only plaintext metadata is matched; nothing is decrypted. An empty query orders every secret.

```csharp
public IReadOnlyList<VaultSecret> Search(string? query, SecretSortKey sort = Name, bool descending = false, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `query` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Words, "phrases", -exclusions, OR, and field terms such as user:, folder:, prop:Key=text, is:expired or expires&lt;YYYY-MM-DD. |
| `sort` | SecretSortKey | The column to order by. |
| `descending` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the order is reversed. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token to cancel the operation |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[VaultSecret](VaultSecret.md "PenguinConverters.Keyra.VaultSecret")&gt; - The matching secrets in order.

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The query cannot be read; the message names the term. |
