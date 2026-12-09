# PenguinConverters.Keyra.VaultMetadata class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Read-only metadata from a vault export package (vault.json).

```csharp
public class VaultMetadata
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultMetadata  

## Constructors

| Name | Description |
|---|---|
| [VaultMetadata()](#ctor) |   |

<a id="ctor"></a>

### VaultMetadata()

```csharp
public VaultMetadata()
```

## Properties

| Name | Description |
|---|---|
| [Created](#created) | When the vault was originally created, in local time; the package holds it in UTC. |
| [ExportType](#exporttype) | The type of export that was performed (e.g., "Full", "SecretsOnly"). |
| [Exported](#exported) | When the export was created, in local time. |
| [ExportedUtc](#exportedutc) | When the export was created, in UTC as the package holds it; [`VaultMetadata.Exported`](#exported) is the same in local time. |
| [KeyIdentifier](#keyidentifier) | Identifier of the key used by this vault. |
| [Name](#name) | Name of the exported vault. |
| [VaultId](#vaultid) | The exported vault's immutable identity (`keyra.<32 hex>`). Stable across a rename, so it is the handle to hold on to; [`VaultMetadata.Name`](#name) may change. |

<a id="created"></a>

### Created

When the vault was originally created, in local time; the package holds it in UTC.

```csharp
public DateTimeOffset? Created { get; init; }
```

**Type:** [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")?

<a id="exporttype"></a>

### ExportType

The type of export that was performed (e.g., "Full", "SecretsOnly").

```csharp
public string? ExportType { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="exported"></a>

### Exported

When the export was created, in local time.

```csharp
public DateTimeOffset? Exported { get; init; }
```

**Type:** [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")?

<a id="exportedutc"></a>

### ExportedUtc

When the export was created, in UTC as the package holds it; [`VaultMetadata.Exported`](#exported) is the same in local time.

```csharp
public DateTime? ExportedUtc { get; init; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")?

<a id="keyidentifier"></a>

### KeyIdentifier

Identifier of the key used by this vault.

```csharp
public string? KeyIdentifier { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="name"></a>

### Name

Name of the exported vault.

```csharp
public string? Name { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="vaultid"></a>

### VaultId

The exported vault's immutable identity (`keyra.<32 hex>`). Stable across a rename, so it is the handle to hold on to; [`VaultMetadata.Name`](#name) may change.

```csharp
public string? VaultId { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?
