# PenguinConverters.Keyra.VaultSecret class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Read-only view of a vault secret, with methods to decrypt its protected fields.

```csharp
public class VaultSecret
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultSecret  

## Properties

| Name | Description |
|---|---|
| [Created](#created) | When this secret was created, in local time; the vault holds it in UTC. |
| [Expires](#expires) | When this secret expires, in local time; the vault holds it in UTC. [`DateTimeOffset.MaxValue`](https://learn.microsoft.com/dotnet/api/system.datetimeoffset.maxvalue) means never. |
| [Files](#files) | Plaintext file attachment names and their Base64-encoded content. |
| [Folder](#folder) | The secret's folder for display, or null when it sits at the vault root. Use [`VaultSecret.FolderPath`](#folderpath) to address the folder: a folder name may itself contain a slash. |
| [FolderPath](#folderpath) | The typed folder names from the vault root to this secret; empty at the root. |
| [HasValue](#hasvalue) | Whether this secret has an encrypted value. |
| [Identifier](#identifier) | Unique identifier of this secret. |
| [Properties](#properties) | Plaintext properties, such as Username or Description. |
| [SecretFileNames](#secretfilenames) | Names of encrypted file attachments. Content requires decryption via [`VaultSecret.DecryptSecretFile`](#decryptsecretfile-system-string). |
| [SecretPropertyNames](#secretpropertynames) | Names of encrypted secret properties. Values require decryption via [`VaultSecret.DecryptSecretProperty`](#decryptsecretproperty-system-string). |

<a id="created"></a>

### Created

When this secret was created, in local time; the vault holds it in UTC.

```csharp
public DateTimeOffset Created { get; }
```

**Type:** [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")

<a id="expires"></a>

### Expires

When this secret expires, in local time; the vault holds it in UTC. [`DateTimeOffset.MaxValue`](https://learn.microsoft.com/dotnet/api/system.datetimeoffset.maxvalue) means never.

```csharp
public DateTimeOffset Expires { get; }
```

**Type:** [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")

<a id="files"></a>

### Files

Plaintext file attachment names and their Base64-encoded content.

```csharp
public IReadOnlyDictionary<string, string> Files { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

<a id="folder"></a>

### Folder

The secret's folder for display, or null when it sits at the vault root. Use [`VaultSecret.FolderPath`](#folderpath) to address the folder: a folder name may itself contain a slash.

```csharp
public string? Folder { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="folderpath"></a>

### FolderPath

The typed folder names from the vault root to this secret; empty at the root.

```csharp
public IReadOnlyList<string> FolderPath { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

<a id="hasvalue"></a>

### HasValue

Whether this secret has an encrypted value.

```csharp
public bool HasValue { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="identifier"></a>

### Identifier

Unique identifier of this secret.

```csharp
public string Identifier { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="properties"></a>

### Properties

Plaintext properties, such as Username or Description.

```csharp
public IReadOnlyDictionary<string, string?> Properties { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;

<a id="secretfilenames"></a>

### SecretFileNames

Names of encrypted file attachments. Content requires decryption via [`VaultSecret.DecryptSecretFile`](#decryptsecretfile-system-string).

```csharp
public IReadOnlyList<string> SecretFileNames { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

<a id="secretpropertynames"></a>

### SecretPropertyNames

Names of encrypted secret properties. Values require decryption via [`VaultSecret.DecryptSecretProperty`](#decryptsecretproperty-system-string).

```csharp
public IReadOnlyList<string> SecretPropertyNames { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

## Methods

| Name | Description |
|---|---|
| [DecryptSecretFile(string)](#decryptsecretfile-system-string) | Decrypts an encrypted file attachment. The returned buffer zeroes its memory on disposal. |
| [DecryptSecretProperty(string)](#decryptsecretproperty-system-string) | Decrypts a secret property by key. The returned buffer zeroes its memory on disposal. |
| [DecryptValue()](#decryptvalue) | Decrypts the main secret value. The returned buffer zeroes its memory on disposal. |

<a id="decryptsecretfile-system-string"></a>

### DecryptSecretFile(string)

Decrypts an encrypted file attachment. The returned buffer zeroes its memory on disposal.

```csharp
public SecureBuffer<byte> DecryptSecretFile(string filename)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `filename` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | File attachment name |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")&gt; - Decrypted file content in a [`SecureBuffer<T>`](SecureBuffer-1.md). Dispose when done to zero memory.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | Thrown when the file is not found |

<a id="decryptsecretproperty-system-string"></a>

### DecryptSecretProperty(string)

Decrypts a secret property by key. The returned buffer zeroes its memory on disposal.

```csharp
public SecureBuffer<char> DecryptSecretProperty(string key)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Secret property key |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - Decrypted plaintext in a [`SecureBuffer<T>`](SecureBuffer-1.md). Dispose when done to zero memory.

**Exceptions**

| Exception | Condition |
|---|---|
| [KeyNotFoundException](https://learn.microsoft.com/dotnet/api/system.collections.generic.keynotfoundexception "System.Collections.Generic.KeyNotFoundException") | Thrown when the property key is not found |

<a id="decryptvalue"></a>

### DecryptValue()

Decrypts the main secret value. The returned buffer zeroes its memory on disposal.

```csharp
public SecureBuffer<char> DecryptValue()
```

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - Decrypted plaintext in a [`SecureBuffer<T>`](SecureBuffer-1.md). Dispose when done to zero memory.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the secret has no value |
