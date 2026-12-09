# PenguinConverters.Keyra.Settings.Secret class

Namespace: [PenguinConverters.Keyra.Settings](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A settings node holding a secret string, either plaintext or ciphertext.

```csharp
public class Secret
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Secret  

## Constructors

| Name | Description |
|---|---|
| [Secret()](#ctor) | Creates an empty node. |

<a id="ctor"></a>

### Secret()

Creates an empty node.

```csharp
public Secret()
```

## Properties

| Name | Description |
|---|---|
| [Protected](#protected) | Whether [`Secret.Value`](#value) is encrypted. |
| [Value](#value) | The stored value: plaintext unless [`Secret.Protected`](#protected) is true. |

<a id="protected"></a>

### Protected

Whether [`Secret.Value`](#value) is encrypted.

```csharp
public bool Protected { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="value"></a>

### Value

The stored value: plaintext unless [`Secret.Protected`](#protected) is true.

```csharp
public string Value { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

## Methods

| Name | Description |
|---|---|
| [FromPlaintext(string)](#fromplaintext-system-string) | Creates an unprotected node carrying the value as-is. |
| [Protect(Decryptor, char\[\])](#protect-penguinconverters-keyra-decryptor-system-char) | Creates a protected node by encrypting the plaintext with the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md). The node serializes as `{"Value": "<ciphertext>", "Protected": true}`. |
| [Protect(Decryptor, string)](#protect-penguinconverters-keyra-decryptor-system-string) | Creates a protected node by encrypting the plaintext with the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md). Prefer the `char[]` overload when the plaintext is already in an erasable buffer. |
| [TryGetValue(Decryptor, out char\[\])](#trygetvalue-penguinconverters-keyra-decryptor-system-char) | Tries to disclose the secret value using a [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md). |
| [TryGetValue(Secret, Func&lt;string, char\[\]&gt;, out char\[\])](#trygetvalue-penguinconverters-keyra-settings-secret-system-func-system-string-system-char-system-char) | Tries to disclose the value of a node, returning false when the node is null. |
| [TryGetValue(Func&lt;string, char\[\]&gt;, out char\[\])](#trygetvalue-system-func-system-string-system-char-system-char) | Tries to disclose the secret value. A protected value with no decryption method fails rather than returning the ciphertext as if it were plaintext. |

<a id="fromplaintext-system-string"></a>

### FromPlaintext(string)

Creates an unprotected node carrying the value as-is.

```csharp
public static Secret FromPlaintext(string value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Plaintext value |

**Returns:** [Secret](Secret.md "PenguinConverters.Keyra.Settings.Secret") - A node carrying the plaintext

<a id="protect-penguinconverters-keyra-decryptor-system-char"></a>

### Protect(Decryptor, char\[\])

Creates a protected node by encrypting the plaintext with the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md). The node serializes as `{"Value": "<ciphertext>", "Protected": true}`.

```csharp
public static Secret Protect(Decryptor decryptor, char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | Decryptor holding the vault key |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | Plaintext value to protect |

**Returns:** [Secret](Secret.md "PenguinConverters.Keyra.Settings.Secret") - A node carrying the ciphertext

<a id="protect-penguinconverters-keyra-decryptor-system-string"></a>

### Protect(Decryptor, string)

Creates a protected node by encrypting the plaintext with the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md). Prefer the `char[]` overload when the plaintext is already in an erasable buffer.

```csharp
public static Secret Protect(Decryptor decryptor, string plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | Decryptor holding the vault key |
| `plaintext` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Plaintext value to protect |

**Returns:** [Secret](Secret.md "PenguinConverters.Keyra.Settings.Secret") - A node carrying the ciphertext

<a id="trygetvalue-penguinconverters-keyra-decryptor-system-char"></a>

### TryGetValue(Decryptor, out char\[\])

Tries to disclose the secret value using a [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md).

```csharp
public bool TryGetValue(Decryptor decryptor, out char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | Decryptor holding the vault key |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | Plaintext value |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - True when the value was disclosed (or there is none); false when disclosure failed.

**Example**

```csharp
Secret node = JsonSerializer.Deserialize<MySettings>(json).ConnectionString;
if (node.TryGetValue(decryptor, out char[] plaintext))
{
    try { /* use plaintext */ }
    finally { Array.Clear(plaintext, 0, plaintext.Length); }
}
```

<a id="trygetvalue-penguinconverters-keyra-settings-secret-system-func-system-string-system-char-system-char"></a>

### TryGetValue(Secret, Func&lt;string, char\[\]&gt;, out char\[\])

Tries to disclose the value of a node, returning false when the node is null.

```csharp
public static bool TryGetValue(Secret value, Func<string, char[]> decrypt, out char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [Secret](Secret.md "PenguinConverters.Keyra.Settings.Secret") | The node, or null |
| `decrypt` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[]&gt; | Decryption or other disclosure method |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | Plaintext value |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - True when the value was disclosed; false otherwise.

<a id="trygetvalue-system-func-system-string-system-char-system-char"></a>

### TryGetValue(Func&lt;string, char\[\]&gt;, out char\[\])

Tries to disclose the secret value. A protected value with no decryption method fails rather than returning the ciphertext as if it were plaintext.

```csharp
public bool TryGetValue(Func<string, char[]> decrypt, out char[] plaintext)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decrypt` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[]&gt; | Decryption or other disclosure method |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | Plaintext value |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - True when the value was disclosed (or there is none); false when disclosure failed.
