# PenguinConverters.Keyra.DecryptorBuilder class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Fluent builder for [`Decryptor`](Decryptor.md) instances. The key is an `aes-gcm` entry opened inside the Rust engine; the credential is derived from the key document's chain.

```csharp
public class DecryptorBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DecryptorBuilder  

## Constructors

| Name | Description |
|---|---|
| [DecryptorBuilder()](#ctor) |   |

<a id="ctor"></a>

### DecryptorBuilder()

```csharp
public DecryptorBuilder()
```

## Methods

| Name | Description |
|---|---|
| [Build()](#build) | Builds the [`Decryptor`](Decryptor.md) by loading the key from the configured source ([`DecryptorBuilder.UseKeyFile`](#usekeyfile-system-string) or [`DecryptorBuilder.UseShare`](#useshare-system-string)). When the key document records a chain, the passwords are derived through it (per-password Argon2id + XOR + HMAC-SHA256). |
| [UseKeyFile(string)](#usekeyfile-system-string) | Sets the path to the key source. The content decides how it is read; the name and extension carry no meaning: - a `.keyra` package (ZIP), whatever it is named; - a text file holding an armored vault share (`KEYRA:` ... `:ARYEK`, plain or decoratively shaped); - a raw key document (`key.json`) or single key entry (`.key`); - a vault directory, or its `vault.json`, in which case the sibling `key.json` is loaded. Replaces any share text set by [`DecryptorBuilder.UseShare`](#useshare-system-string). |
| [UseShare(string)](#useshare-system-string) | Sets an in-memory armored vault share (`KEYRA:` ... `:ARYEK`), for shares kept in an environment variable, a cloud secret store or a CI secret rather than a file. Plain and decoratively shaped armor are both accepted. Replaces any path set by [`DecryptorBuilder.UseKeyFile`](#usekeyfile-system-string). |
| [WithPassword(SecureString)](#withpassword-system-security-securestring) | Sets the password used to protect the key, without a SecureString-to-string round-trip. |
| [WithPassword(string)](#withpassword-system-string) | Sets the password used to protect the key. |
| [WithPasswords(IList&lt;SecureString&gt;)](#withpasswords-system-collections-generic-ilist-system-security-securestring) | Sets multiple passwords for authenticator chains that require more than one password. For a chain with a threshold, an empty password skips its member and any left off the end are absent; where some of the passwords are enough, give the always-needed ones first, then any of the others in any order. [`DecryptorBuilder.Build`](#build) refuses too few, naming what is missing. |

<a id="build"></a>

### Build()

Builds the [`Decryptor`](Decryptor.md) by loading the key from the configured source ([`DecryptorBuilder.UseKeyFile`](#usekeyfile-system-string) or [`DecryptorBuilder.UseShare`](#useshare-system-string)). When the key document records a chain, the passwords are derived through it (per-password Argon2id + XOR + HMAC-SHA256).

```csharp
public Decryptor Build()
```

**Returns:** [Decryptor](Decryptor.md "PenguinConverters.Keyra.Decryptor") - Ready-to-use Decryptor instance

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when no key source is set, the key's provider is not available, or too few members of a threshold chain are at hand, named in the message |
| LegacyWindowsProtectionException | The key uses the Windows protection of Keyra 3.4 and earlier. |
| [NotSupportedException](https://learn.microsoft.com/dotnet/api/system.notsupportedexception "System.NotSupportedException") | The chain has a member this SDK cannot answer (a YubiKey, or a DPAPI-NG member without the authenticator beside the SDK); the message names it. |

**Example**

```csharp
using Decryptor decryptor = new DecryptorBuilder()
    .UseKeyFile(@"D:\secure\myapp.share")   // .keyra, key.json, vault.json, or KEYRA:...:ARYEK
    .WithPassword(password)
    .Build();
string protectedValue = decryptor.Encrypt(connectionString);
char[] plaintext = decryptor.Decrypt(protectedValue);
```

<a id="usekeyfile-system-string"></a>

### UseKeyFile(string)

Sets the path to the key source. The content decides how it is read; the name and extension carry no meaning:

- a `.keyra` package (ZIP), whatever it is named;
- a text file holding an armored vault share (`KEYRA:` ... `:ARYEK`, plain or decoratively shaped);
- a raw key document (`key.json`) or single key entry (`.key`);
- a vault directory, or its `vault.json`, in which case the sibling `key.json` is loaded.

Replaces any share text set by [`DecryptorBuilder.UseShare`](#useshare-system-string).

```csharp
public DecryptorBuilder UseKeyFile(string filePath)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `filePath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Path to the key source |

**Returns:** [DecryptorBuilder](DecryptorBuilder.md "PenguinConverters.Keyra.DecryptorBuilder") - This builder instance

<a id="useshare-system-string"></a>

### UseShare(string)

Sets an in-memory armored vault share (`KEYRA:` ... `:ARYEK`), for shares kept in an environment variable, a cloud secret store or a CI secret rather than a file. Plain and decoratively shaped armor are both accepted. Replaces any path set by [`DecryptorBuilder.UseKeyFile`](#usekeyfile-system-string).

```csharp
public DecryptorBuilder UseShare(string armoredShare)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `armoredShare` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The armored share text |

**Returns:** [DecryptorBuilder](DecryptorBuilder.md "PenguinConverters.Keyra.DecryptorBuilder") - This builder instance

<a id="withpassword-system-security-securestring"></a>

### WithPassword(SecureString)

Sets the password used to protect the key, without a SecureString-to-string round-trip.

```csharp
public DecryptorBuilder WithPassword(SecureString password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString") | Export password as SecureString |

**Returns:** [DecryptorBuilder](DecryptorBuilder.md "PenguinConverters.Keyra.DecryptorBuilder") - This builder instance

<a id="withpassword-system-string"></a>

### WithPassword(string)

Sets the password used to protect the key.

```csharp
public DecryptorBuilder WithPassword(string password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Export password |

**Returns:** [DecryptorBuilder](DecryptorBuilder.md "PenguinConverters.Keyra.DecryptorBuilder") - This builder instance

<a id="withpasswords-system-collections-generic-ilist-system-security-securestring"></a>

### WithPasswords(IList&lt;SecureString&gt;)

Sets multiple passwords for authenticator chains that require more than one password. For a chain with a threshold, an empty password skips its member and any left off the end are absent; where some of the passwords are enough, give the always-needed ones first, then any of the others in any order. [`DecryptorBuilder.Build`](#build) refuses too few, naming what is missing.

```csharp
public DecryptorBuilder WithPasswords(IList<SecureString> passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `passwords` | [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1 "System.Collections.Generic.IList<T>")&lt;[SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")&gt; | Ordered list of passwords matching the authenticator chain |

**Returns:** [DecryptorBuilder](DecryptorBuilder.md "PenguinConverters.Keyra.DecryptorBuilder") - This builder instance
