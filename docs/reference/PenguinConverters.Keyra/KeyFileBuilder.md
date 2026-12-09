# PenguinConverters.Keyra.KeyFileBuilder class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Fluent builder for a key file (`.key.keyra`): a new `aes-gcm` key and the chain that protects it, in one package, as `cmdkeyra key create` writes it. The chain is the passwords, in the order added, then a DPAPI-NG member bound to the Windows principals when there are any; every member is required. The engine composes the chain and generates the key.

```csharp
public sealed class KeyFileBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → KeyFileBuilder  

## Example

```csharp
string keyId = new KeyFileBuilder()
    .AddPassword(password)
    .AddWindowsPrincipal("S-1-5-21-1004336348-1177238915-682003330-512")
    .Write(@"C:\keys\team.key.keyra");
```

## Constructors

| Name | Description |
|---|---|
| [KeyFileBuilder()](#ctor) |   |

<a id="ctor"></a>

### KeyFileBuilder()

```csharp
public KeyFileBuilder()
```

## Properties

| Name | Description |
|---|---|
| [WindowsPrincipals](#windowsprincipals) | The principals the last [`KeyFileBuilder.Write`](#write-system-string-system-boolean) bound the key to, as recorded (the current user resolved); empty before a write or when the key has no Windows member. |

<a id="windowsprincipals"></a>

### WindowsPrincipals

The principals the last [`KeyFileBuilder.Write`](#write-system-string-system-boolean) bound the key to, as recorded (the current user resolved); empty before a write or when the key has no Windows member.

```csharp
public IReadOnlyList<string> WindowsPrincipals { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

## Methods

| Name | Description |
|---|---|
| [AddCurrentUser()](#addcurrentuser) | Adds the current Windows account as a principal, recorded as the Windows member records it by default: the account's SID on a domain account, `LOCAL=user` off-domain, where DPAPI-NG cannot bind to a SID. The same principal `cmdkeyra key create --current-user` records. |
| [AddPassword(SecureString)](#addpassword-system-security-securestring) | Adds a password member. The builder keeps the caller's instance without copying it; the caller disposes it after [`KeyFileBuilder.Write`](#write-system-string-system-boolean). |
| [AddWindowsPrincipal(string)](#addwindowsprincipal-system-string) | Adds a principal of the DPAPI-NG member: a Security Identifier (SID) such as `S-1-5-21-...`, `LOCAL=user` (the current account on this machine) or `LOCAL=machine` (any account on this machine). A principal given twice counts once. |
| [AllowWeakChain()](#allowweakchain) | Accepts a chain with no password and no Windows principal, whose key derives from the key file alone, or a threshold with a combination that holds no secret. Without it such a key is refused. |
| [Armored(bool)](#armored-system-boolean) | Writes armored text (`KEYRA:` ... `:ARYEK`) instead of the raw ZIP; either reads back the same. |
| [KeyFilePath(string)](#keyfilepath-system-string) | The path a key file is written to: `path` ending in `.key.keyra`, added or completed (`team` and `team.keyra` become `team.key.keyra`). |
| [OnWarning(Action&lt;string, string&gt;)](#onwarning-system-action-system-string-system-string) | Receives each warning a chain member reports while [`KeyFileBuilder.Write`](#write-system-string-system-boolean) runs, as title and message. |
| [RequireAllPrincipals(bool)](#requireallprincipals-system-boolean) | Whether every Windows principal must authorise (the default) or any one of them. Under "all", the account opening the key must match every principal: two different users give a key neither can open; a user and a group the user is in is the usual pair. |
| [WithEntropy(byte\[\])](#withentropy-system-byte) | Mixes extra entropy into the key's generation, never substituted for the system's. The builder keeps the caller's array without copying it; the caller zeroes it after [`KeyFileBuilder.Write`](#write-system-string-system-boolean). |
| [WithThreshold(ChainThreshold)](#withthreshold-penguinconverters-keyra-core-authentication-chainthreshold) | Opens the key with some of its members. Positions count the passwords in the order added, then the Windows member. A Windows member is at hand only for the accounts it is bound to: on any other account it counts as absent. A password given here is not typed twice, so its source must be correct: a typo makes a combination nobody can type. |
| [Write(string, bool)](#write-system-string-system-boolean) | Generates the key, protects it with the chain and writes the package to `path`, exactly as given (see [`KeyFileBuilder.KeyFilePath`](#keyfilepath-system-string)). An existing file is replaced only once the new one is complete. |

<a id="addcurrentuser"></a>

### AddCurrentUser()

Adds the current Windows account as a principal, recorded as the Windows member records it by default: the account's SID on a domain account, `LOCAL=user` off-domain, where DPAPI-NG cannot bind to a SID. The same principal `cmdkeyra key create --current-user` records.

```csharp
public KeyFileBuilder AddCurrentUser()
```

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="addpassword-system-security-securestring"></a>

### AddPassword(SecureString)

Adds a password member. The builder keeps the caller's instance without copying it; the caller disposes it after [`KeyFileBuilder.Write`](#write-system-string-system-boolean).

```csharp
public KeyFileBuilder AddPassword(SecureString password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString") | The password; not empty. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="addwindowsprincipal-system-string"></a>

### AddWindowsPrincipal(string)

Adds a principal of the DPAPI-NG member: a Security Identifier (SID) such as `S-1-5-21-...`, `LOCAL=user` (the current account on this machine) or `LOCAL=machine` (any account on this machine). A principal given twice counts once.

```csharp
public KeyFileBuilder AddWindowsPrincipal(string principal)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `principal` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The SID (with or without `SID=`) or local scope. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | Neither a SID nor a local scope. |

<a id="allowweakchain"></a>

### AllowWeakChain()

Accepts a chain with no password and no Windows principal, whose key derives from the key file alone, or a threshold with a combination that holds no secret. Without it such a key is refused.

```csharp
public KeyFileBuilder AllowWeakChain()
```

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="armored-system-boolean"></a>

### Armored(bool)

Writes armored text (`KEYRA:` ... `:ARYEK`) instead of the raw ZIP; either reads back the same.

```csharp
public KeyFileBuilder Armored(bool shaped = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `shaped` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the text is laid out in a decorative shape. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="keyfilepath-system-string"></a>

### KeyFilePath(string)

The path a key file is written to: `path` ending in `.key.keyra`, added or completed (`team` and `team.keyra` become `team.key.keyra`).

```csharp
public static string KeyFilePath(string path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The path as given. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="onwarning-system-action-system-string-system-string"></a>

### OnWarning(Action&lt;string, string&gt;)

Receives each warning a chain member reports while [`KeyFileBuilder.Write`](#write-system-string-system-boolean) runs, as title and message.

```csharp
public KeyFileBuilder OnWarning(Action<string, string> warning)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `warning` | [Action](https://learn.microsoft.com/dotnet/api/system.action-2 "System.Action<T1, T2>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Called once per warning. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="requireallprincipals-system-boolean"></a>

### RequireAllPrincipals(bool)

Whether every Windows principal must authorise (the default) or any one of them. Under "all", the account opening the key must match every principal: two different users give a key neither can open; a user and a group the user is in is the usual pair.

```csharp
public KeyFileBuilder RequireAllPrincipals(bool requireAll = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `requireAll` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | True for AND, false for OR. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="withentropy-system-byte"></a>

### WithEntropy(byte\[\])

Mixes extra entropy into the key's generation, never substituted for the system's. The builder keeps the caller's array without copying it; the caller zeroes it after [`KeyFileBuilder.Write`](#write-system-string-system-boolean).

```csharp
public KeyFileBuilder WithEntropy(byte[] entropy)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entropy` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The entropy, for example typed keystrokes; an empty array adds none. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder")

<a id="withthreshold-penguinconverters-keyra-core-authentication-chainthreshold"></a>

### WithThreshold(ChainThreshold)

Opens the key with some of its members. Positions count the passwords in the order added, then the Windows member. A Windows member is at hand only for the accounts it is bound to: on any other account it counts as absent. A password given here is not typed twice, so its source must be correct: a typo makes a combination nobody can type.

```csharp
public KeyFileBuilder WithThreshold(ChainThreshold? threshold)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `threshold` | ChainThreshold? | The threshold, or null when every member is needed. |

**Returns:** [KeyFileBuilder](KeyFileBuilder.md "PenguinConverters.Keyra.KeyFileBuilder") - This builder.

<a id="write-system-string-system-boolean"></a>

### Write(string, bool)

Generates the key, protects it with the chain and writes the package to `path`, exactly as given (see [`KeyFileBuilder.KeyFilePath`](#keyfilepath-system-string)). An existing file is replaced only once the new one is complete.

```csharp
public string Write(string path, bool overwrite = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Where to write the key file. |
| `overwrite` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether an existing file is replaced. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The new key's identifier.

**Exceptions**

| Exception | Condition |
|---|---|
| [IOException](https://learn.microsoft.com/dotnet/api/system.io.ioexception "System.IO.IOException") | The file exists and `overwrite` is false. |
| [KeyFileException](KeyFileException.md "PenguinConverters.Keyra.KeyFileException") | The chain is refused (no member without [`KeyFileBuilder.AllowWeakChain`](#allowweakchain), a key any account on this machine opens with nothing typed, a SID principal off-domain), a password is empty, the Windows member is not available here, or the key storage provider is not; the reason is [`KeyFileException.Refusal`](KeyFileException.md#refusal). |
