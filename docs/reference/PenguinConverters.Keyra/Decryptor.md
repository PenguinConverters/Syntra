# PenguinConverters.Keyra.Decryptor class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Encrypt/decrypt API over a secret's values. Backed either by a Rust `KeyraSecretCipher` (AES-GCM / portable keys, where the key stays inside the native engine and never reaches the managed heap) or by the `ISecretCipher` opened from an `IKey`. The key is held only to own its lifetime; no crypto call touches it directly.

```csharp
public class Decryptor : IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Decryptor  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Properties

| Name | Description |
|---|---|
| [KeyId](#keyid) | Unique key identifier. |

<a id="keyid"></a>

### KeyId

Unique key identifier.

```csharp
public string KeyId { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

## Methods

| Name | Description |
|---|---|
| [Decrypt(string)](#decrypt-system-string) | Decrypts BASE64 encoded ciphertext into plaintext char array. Compatible with [`Secret.TryGetValue`](../PenguinConverters.Keyra.Settings/Secret.md#trygetvalue-system-func-system-string-system-char-system-char). |
| [DecryptBytes(string)](#decryptbytes-system-string) | Decrypts BASE64 encoded ciphertext into raw bytes, e.g. a file attachment. |
| [DecryptBytesToBuffer(KeyraFieldContext, string)](#decryptbytestobuffer-penguinconverters-candystore-keyrafieldcontext-system-string) | [`Decryptor.DecryptToBuffer`](#decrypttobuffer-penguinconverters-candystore-keyrafieldcontext-system-string) for binary content (an encrypted file attachment). |
| [DecryptBytesToBuffer(string)](#decryptbytestobuffer-system-string) | Decrypts BASE64-encoded ciphertext into a byte buffer backed by a Rust-owned allocation — the plaintext never lands on the managed heap. |
| [DecryptShare(string, string, out KeyraShareFieldKind)](#decryptshare-system-string-system-string-penguinconverters-candystore-keyrasharefieldkind) | Decrypts the one secret share in `share` with this key and answers the field `field` names, or the secret's value when it is null or empty, as the engine selects it for every head (#1010): a plain property first, then a sealed one, then `Value`; an exact name wins, then one equal in full Unicode lowercase. |
| [DecryptShareJson(string)](#decryptsharejson-system-string) | Decrypts every share in `share` into the `--json` document the engine writes for every head (#1010): one object for one share, an array for several. |
| [DecryptToBuffer(KeyraFieldContext, string)](#decrypttobuffer-penguinconverters-candystore-keyrafieldcontext-system-string) | Decrypts one field of a vault secret, bound to where it sits, into a zeroing buffer of UTF-16 characters. The unbound [`Decryptor.DecryptToBuffer`](#decrypttobuffer-system-string) is for a blob the caller encrypted itself; a secret's field only verifies here. |
| [DecryptToBuffer(string)](#decrypttobuffer-system-string) | Decrypts BASE64-encoded ciphertext into a char buffer backed by a Rust-owned allocation — the plaintext never lands on the managed heap. |
| [Dispose()](#dispose) | Disposes the Decryptor and its wrapped key. |
| [Dispose(bool)](#dispose-system-boolean) | Disposes the ciphers and the wrapped key. |
| [Encrypt(char\[\])](#encrypt-system-char) | Encrypts plaintext char array into BASE64 encoded ciphertext. |
| [Encrypt(string)](#encrypt-system-string) | Encrypts plaintext string into BASE64 encoded ciphertext. |
| [EncryptBytes(byte\[\])](#encryptbytes-system-byte) | Encrypts raw bytes into BASE64 encoded ciphertext, e.g. a file attachment. |
| [ShareCount(string)](#sharecount-system-string) | How many secret shares (`KEYRA::` ... `::ARYEK`) `text` holds, as the engine counts them (#1010); zero means none, so the text is a raw ciphertext for [`Decryptor.Decrypt`](#decrypt-system-string). |

<a id="decrypt-system-string"></a>

### Decrypt(string)

Decrypts BASE64 encoded ciphertext into plaintext char array. Compatible with [`Secret.TryGetValue`](../PenguinConverters.Keyra.Settings/Secret.md#trygetvalue-system-func-system-string-system-char-system-char).

```csharp
public char[] Decrypt(string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | BASE64 encoded ciphertext |

**Returns:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] - Decrypted plaintext as char array

<a id="decryptbytes-system-string"></a>

### DecryptBytes(string)

Decrypts BASE64 encoded ciphertext into raw bytes, e.g. a file attachment.

```csharp
public byte[] DecryptBytes(string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | BASE64 encoded ciphertext |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - Decrypted bytes

<a id="decryptbytestobuffer-penguinconverters-candystore-keyrafieldcontext-system-string"></a>

### DecryptBytesToBuffer(KeyraFieldContext, string)

[`Decryptor.DecryptToBuffer`](#decrypttobuffer-penguinconverters-candystore-keyrafieldcontext-system-string) for binary content (an encrypted file attachment).

```csharp
public SecureBuffer<byte> DecryptBytesToBuffer(KeyraFieldContext context, string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | KeyraFieldContext | Where the field sits. |
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Base64 ciphertext. |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")&gt;

<a id="decryptbytestobuffer-system-string"></a>

### DecryptBytesToBuffer(string)

Decrypts BASE64-encoded ciphertext into a byte buffer backed by a Rust-owned allocation — the plaintext never lands on the managed heap.

```csharp
public SecureBuffer<byte> DecryptBytesToBuffer(string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | BASE64 encoded ciphertext |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")&gt; - The plaintext buffer; the caller must dispose it.

<a id="decryptshare-system-string-system-string-penguinconverters-candystore-keyrasharefieldkind"></a>

### DecryptShare(string, string, out KeyraShareFieldKind)

Decrypts the one secret share in `share` with this key and answers the field `field` names, or the secret's value when it is null or empty, as the engine selects it for every head (#1010): a plain property first, then a sealed one, then `Value`; an exact name wins, then one equal in full Unicode lowercase.

```csharp
public SecureBuffer<char> DecryptShare(string share, string? field, out KeyraShareFieldKind kind)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `share` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | One share. |
| `field` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The field's name, or null for the value. |
| `kind` | KeyraShareFieldKind | What was answered: the value, a plain or a sealed property. |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - The text; the caller must dispose it.

**Exceptions**

| Exception | Condition |
|---|---|
| KeyraShareException | The share was not read; `KeyraShareException.Failure` says why. |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception "System.NotSupportedException") | This decryptor borrows a vault's cipher, which holds no engine handle. |

<a id="decryptsharejson-system-string"></a>

### DecryptShareJson(string)

Decrypts every share in `share` into the `--json` document the engine writes for every head (#1010): one object for one share, an array for several.

```csharp
public SecureBuffer<char> DecryptShareJson(string share)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `share` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | One share or several. |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - The document; the caller must dispose it.

**Exceptions**

| Exception | Condition |
|---|---|
| KeyraShareException | A share was not read; `KeyraShareException.Failure` says why. |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception "System.NotSupportedException") | This decryptor borrows a vault's cipher, which holds no engine handle. |

<a id="decrypttobuffer-penguinconverters-candystore-keyrafieldcontext-system-string"></a>

### DecryptToBuffer(KeyraFieldContext, string)

Decrypts one field of a vault secret, bound to where it sits, into a zeroing buffer of UTF-16 characters. The unbound [`Decryptor.DecryptToBuffer`](#decrypttobuffer-system-string) is for a blob the caller encrypted itself; a secret's field only verifies here.

```csharp
public SecureBuffer<char> DecryptToBuffer(KeyraFieldContext context, string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | KeyraFieldContext | Where the field sits. |
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Base64 ciphertext. |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt;

<a id="decrypttobuffer-system-string"></a>

### DecryptToBuffer(string)

Decrypts BASE64-encoded ciphertext into a char buffer backed by a Rust-owned allocation — the plaintext never lands on the managed heap.

```csharp
public SecureBuffer<char> DecryptToBuffer(string ciphertext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ciphertext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | BASE64 encoded ciphertext |

**Returns:** [SecureBuffer](SecureBuffer-1.md "PenguinConverters.Keyra.SecureBuffer<T>")&lt;[char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")&gt; - The plaintext buffer; the caller must dispose it.

<a id="dispose"></a>

### Dispose()

Disposes the Decryptor and its wrapped key.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

<a id="dispose-system-boolean"></a>

### Dispose(bool)

Disposes the ciphers and the wrapped key.

```csharp
protected virtual void Dispose(bool disposing)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `disposing` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | True if called from Dispose() |

<a id="encrypt-system-char"></a>

### Encrypt(char\[\])

Encrypts plaintext char array into BASE64 encoded ciphertext.

```csharp
public string Encrypt(char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | Plaintext value to encrypt |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - BASE64 encoded ciphertext

<a id="encrypt-system-string"></a>

### Encrypt(string)

Encrypts plaintext string into BASE64 encoded ciphertext.

```csharp
public string Encrypt(string plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `plaintext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Plaintext value to encrypt |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - BASE64 encoded ciphertext

<a id="encryptbytes-system-byte"></a>

### EncryptBytes(byte\[\])

Encrypts raw bytes into BASE64 encoded ciphertext, e.g. a file attachment.

```csharp
public string EncryptBytes(byte[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `plaintext` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | Raw bytes to encrypt |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - BASE64 encoded ciphertext

<a id="sharecount-system-string"></a>

### ShareCount(string)

How many secret shares (`KEYRA::` ... `::ARYEK`) `text` holds, as the engine counts them (#1010); zero means none, so the text is a raw ciphertext for [`Decryptor.Decrypt`](#decrypt-system-string).

```csharp
public static int ShareCount(string text)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The input. |

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")
