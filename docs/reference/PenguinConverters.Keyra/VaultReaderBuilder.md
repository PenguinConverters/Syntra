# PenguinConverters.Keyra.VaultReaderBuilder class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Fluent builder for [`VaultReader`](VaultReader.md) instances. Opens a `.keyra` export package, loads the key and builds a secret index; secrets stay undeserialized until accessed.

```csharp
public class VaultReaderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultReaderBuilder  

## Constructors

| Name | Description |
|---|---|
| [VaultReaderBuilder()](#ctor) |   |

<a id="ctor"></a>

### VaultReaderBuilder()

```csharp
public VaultReaderBuilder()
```

## Methods

| Name | Description |
|---|---|
| [Build(CancellationToken)](#build-system-threading-cancellationtoken) | Builds the [`VaultReader`](VaultReader.md) by loading the key and indexing the package's secrets. The package stays open for lazy deserialization and closes when the reader is disposed. |
| [UsePackage(string)](#usepackage-system-string) | Sets the path to the vault export .keyra package. |
| [WithPassword(SecureString)](#withpassword-system-security-securestring) | Sets the password used to protect the vault key. |
| [WithPassword(string)](#withpassword-system-string) | Sets the password used to protect the vault key. |
| [WithPasswords(IList&lt;SecureString&gt;)](#withpasswords-system-collections-generic-ilist-system-security-securestring) | Sets multiple passwords for authenticator chains that require more than one password. |

<a id="build-system-threading-cancellationtoken"></a>

### Build(CancellationToken)

Builds the [`VaultReader`](VaultReader.md) by loading the key and indexing the package's secrets. The package stays open for lazy deserialization and closes when the reader is disposed.

```csharp
public VaultReader Build(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token to cancel the build operation |

**Returns:** [VaultReader](VaultReader.md "PenguinConverters.Keyra.VaultReader") - Ready-to-use VaultReader instance

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when package path is not set or package is invalid |

<a id="usepackage-system-string"></a>

### UsePackage(string)

Sets the path to the vault export .keyra package.

```csharp
public VaultReaderBuilder UsePackage(string filePath)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `filePath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Path to the .keyra vault export file |

**Returns:** [VaultReaderBuilder](VaultReaderBuilder.md "PenguinConverters.Keyra.VaultReaderBuilder") - This builder instance

<a id="withpassword-system-security-securestring"></a>

### WithPassword(SecureString)

Sets the password used to protect the vault key.

```csharp
public VaultReaderBuilder WithPassword(SecureString password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString") | Export password as SecureString |

**Returns:** [VaultReaderBuilder](VaultReaderBuilder.md "PenguinConverters.Keyra.VaultReaderBuilder") - This builder instance

<a id="withpassword-system-string"></a>

### WithPassword(string)

Sets the password used to protect the vault key.

```csharp
public VaultReaderBuilder WithPassword(string password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Export password |

**Returns:** [VaultReaderBuilder](VaultReaderBuilder.md "PenguinConverters.Keyra.VaultReaderBuilder") - This builder instance

<a id="withpasswords-system-collections-generic-ilist-system-security-securestring"></a>

### WithPasswords(IList&lt;SecureString&gt;)

Sets multiple passwords for authenticator chains that require more than one password.

```csharp
public VaultReaderBuilder WithPasswords(IList<SecureString> passwords)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `passwords` | [IList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ilist-1 "System.Collections.Generic.IList<T>")&lt;[SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString")&gt; | Ordered list of passwords matching the authenticator chain |

**Returns:** [VaultReaderBuilder](VaultReaderBuilder.md "PenguinConverters.Keyra.VaultReaderBuilder") - This builder instance
