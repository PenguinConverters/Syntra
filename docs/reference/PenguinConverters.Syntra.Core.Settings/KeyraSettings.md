# PenguinConverters.Syntra.Core.Settings.KeyraSettings class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/KeyraSettings.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L14)

Locates the Keyra vault key that discloses the [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) values carried by a configuration, and builds the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md) from it.

```csharp
public class KeyraSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → KeyraSettings  

## Remarks

The key password is never read from the configuration file, because that file is exactly what the key protects. It comes from the environment instead, so a configuration can be committed and shared while the credential that opens it stays with the deployment.

## Fields

| Name | Description |
|---|---|
| [DefaultPasswordVariable](#defaultpasswordvariable) | Environment variable consulted for the key password when [`KeyraSettings.PasswordVariable`](#passwordvariable) names none. |
| [DefaultShareVariable](#defaultsharevariable) | Environment variable consulted for the armored vault share when [`KeyraSettings.ShareVariable`](#sharevariable) names none. |

<a id="defaultpasswordvariable"></a>

### DefaultPasswordVariable

Environment variable consulted for the key password when [`KeyraSettings.PasswordVariable`](#passwordvariable) names none.

```csharp
public const string DefaultPasswordVariable = "SYNTRA_KEYRA_PASSWORD"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/KeyraSettings.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L28)

<a id="defaultsharevariable"></a>

### DefaultShareVariable

Environment variable consulted for the armored vault share when [`KeyraSettings.ShareVariable`](#sharevariable) names none.

```csharp
public const string DefaultShareVariable = "SYNTRA_KEYRA_SHARE"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/KeyraSettings.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L22)

## Properties

| Name | Description |
|---|---|
| [KeyFile](#keyfile) | Gets or sets the path to the key source: a `.keyra` package, a file holding an armored share, a key document, or a vault directory. Keyra decides which it is by content, so the file name and extension carry no meaning. |
| [PasswordVariable](#passwordvariable) | Gets or sets the name of the environment variable holding the key password. Defaults to `SYNTRA_KEYRA_PASSWORD`. An absent password is not an error: a Windows-identity key opens without one. |
| [ShareVariable](#sharevariable) | Gets or sets the name of the environment variable holding an armored vault share (`KEYRA:` … `:ARYEK`). Consulted only when [`KeyraSettings.KeyFile`](#keyfile) is unset, which is the usual arrangement for a container or CI runner with no key file on disk. Defaults to `SYNTRA_KEYRA_SHARE`. |

<a id="keyfile"></a>

### KeyFile

Gets or sets the path to the key source: a `.keyra` package, a file holding an armored share, a key document, or a vault directory. Keyra decides which it is by content, so the file name and extension carry no meaning.

```csharp
public string? KeyFile { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

/etc/syntra/syntra.keyra

Source: [Core/Settings/KeyraSettings.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L40)

<a id="passwordvariable"></a>

### PasswordVariable

Gets or sets the name of the environment variable holding the key password. Defaults to `SYNTRA_KEYRA_PASSWORD`. An absent password is not an error: a Windows-identity key opens without one.

```csharp
public string? PasswordVariable { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

CONTOSO\_KEYRA\_PASSWORD

Source: [Core/Settings/KeyraSettings.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L57)

<a id="sharevariable"></a>

### ShareVariable

Gets or sets the name of the environment variable holding an armored vault share (`KEYRA:` … `:ARYEK`). Consulted only when [`KeyraSettings.KeyFile`](#keyfile) is unset, which is the usual arrangement for a container or CI runner with no key file on disk. Defaults to `SYNTRA_KEYRA_SHARE`.

```csharp
public string? ShareVariable { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

CONTOSO\_KEYRA\_SHARE

Source: [Core/Settings/KeyraSettings.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L49)

## Methods

| Name | Description |
|---|---|
| [CreateDecryptor()](#createdecryptor) | Builds the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md) that discloses this configuration's protected values. |

<a id="createdecryptor"></a>

### CreateDecryptor()

Builds the [`Decryptor`](../PenguinConverters.Keyra/Decryptor.md) that discloses this configuration's protected values.

```csharp
public Decryptor CreateDecryptor()
```

**Returns:** [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") - A decryptor holding the vault key. The caller owns it and must dispose it: it holds key material for its lifetime.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when no key source is configured, or when the key cannot be opened with the supplied credential. |

Source: [Core/Settings/KeyraSettings.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/KeyraSettings.cs#L74)
