# PenguinConverters.Keyra.VaultOnboardedException class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A delete was refused because the vault is onboarded to the master key: it opens with a credential nobody typed, kept in the internal store. Also raised when the repository has a master key that cannot be opened here, so whether the vault is onboarded cannot be told ([`VaultOnboardedException.Unchecked`](#unchecked)). Pass `includingOnboarded` to [`VaultRepository.DeleteVault`](VaultRepository.md#deletevault-system-string-system-boolean) to delete it and that credential.

```csharp
public sealed class VaultOnboardedException : InvalidOperationException
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") → [SystemException](https://learn.microsoft.com/dotnet/api/system.systemexception "System.SystemException") → [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") → VaultOnboardedException  
Implements: [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

## Constructors

| Name | Description |
|---|---|
| [VaultOnboardedException(string, string, bool)](#ctor-system-string-system-string-system-boolean) | Creates the exception for the vault `vaultName`. |

<a id="ctor-system-string-system-string-system-boolean"></a>

### VaultOnboardedException(string, string, bool)

Creates the exception for the vault `vaultName`.

```csharp
public VaultOnboardedException(string vaultName, string vaultId, bool unchecked_ = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vaultName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's name. |
| `vaultId` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The vault's id. |
| `unchecked_` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the master key could not be opened to check. |

## Properties

| Name | Description |
|---|---|
| [Unchecked](#unchecked) | True when the master key could not be opened, so the vault may or may not be onboarded. |
| [VaultId](#vaultid) | The vault's id. |
| [VaultName](#vaultname) | The vault's name. |

<a id="unchecked"></a>

### Unchecked

True when the master key could not be opened, so the vault may or may not be onboarded.

```csharp
public bool Unchecked { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="vaultid"></a>

### VaultId

The vault's id.

```csharp
public string VaultId { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="vaultname"></a>

### VaultName

The vault's name.

```csharp
public string VaultName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")
