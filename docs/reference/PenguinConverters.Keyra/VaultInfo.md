# PenguinConverters.Keyra.VaultInfo class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A vault in a repository, as it appears before anything is unlocked: its stable identity and its current display name. [`VaultInfo.Name`](#name) is what a person calls the vault and any desktop user can change it, so show it but do not store it; [`VaultInfo.VaultId`](#vaultid) never changes, so a script, config file or saved selection keeps that instead.

```csharp
public sealed class VaultInfo
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultInfo  

## Constructors

| Name | Description |
|---|---|
| [VaultInfo()](#ctor) |   |

<a id="ctor"></a>

### VaultInfo()

```csharp
public VaultInfo()
```

## Properties

| Name | Description |
|---|---|
| [Name](#name) | The vault's current display name; it can change between reads. |
| [VaultId](#vaultid) | The vault's immutable identity (`keyra.<32 hex>`). Stable across renames, and the argument to [`VaultRepository.OpenVaultById`](VaultRepository.md#openvaultbyid-system-string-system-security-securestring). |

<a id="name"></a>

### Name

The vault's current display name; it can change between reads.

```csharp
public required string Name { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="vaultid"></a>

### VaultId

The vault's immutable identity (`keyra.<32 hex>`). Stable across renames, and the argument to [`VaultRepository.OpenVaultById`](VaultRepository.md#openvaultbyid-system-string-system-security-securestring).

```csharp
public required string VaultId { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

## Methods

| Name | Description |
|---|---|
| [ToString()](#tostring) | The name, for display — not the id, so a caller who wants the stable handle asks for it. |

<a id="tostring"></a>

### ToString()

The name, for display — not the id, so a caller who wants the stable handle asks for it.

```csharp
public override string ToString()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The vault's name.

Overrides: [`object.ToString`](https://learn.microsoft.com/dotnet/api/system.object.tostring)
