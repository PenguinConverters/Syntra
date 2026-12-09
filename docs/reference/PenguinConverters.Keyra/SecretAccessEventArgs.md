# PenguinConverters.Keyra.SecretAccessEventArgs class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Event arguments for secret access auditing. Raised when a secret's encrypted data is decrypted.

```csharp
public class SecretAccessEventArgs : EventArgs
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs "System.EventArgs") → SecretAccessEventArgs  

## Constructors

| Name | Description |
|---|---|
| [SecretAccessEventArgs(string, SecretAccessType, string)](#ctor-system-string-penguinconverters-keyra-secretaccesstype-system-string) | Creates a new SecretAccessEventArgs. |

<a id="ctor-system-string-penguinconverters-keyra-secretaccesstype-system-string"></a>

### SecretAccessEventArgs(string, SecretAccessType, string)

Creates a new SecretAccessEventArgs.

```csharp
public SecretAccessEventArgs(string secretIdentifier, SecretAccessType accessType, string? targetName = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secretIdentifier` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") |   |
| `accessType` | [SecretAccessType](SecretAccessType.md "PenguinConverters.Keyra.SecretAccessType") |   |
| `targetName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? |   |

## Properties

| Name | Description |
|---|---|
| [AccessType](#accesstype) | The type of access performed (value, property, or file). |
| [SecretIdentifier](#secretidentifier) | The identifier of the secret that was accessed. |
| [TargetName](#targetname) | The name of the property or file that was decrypted. Null when [`SecretAccessEventArgs.AccessType`](#accesstype) is [`SecretAccessType.Value`](SecretAccessType.md#value). |
| [Timestamp](#timestamp) | When the access occurred, in local time. |

<a id="accesstype"></a>

### AccessType

The type of access performed (value, property, or file).

```csharp
public SecretAccessType AccessType { get; }
```

**Type:** [SecretAccessType](SecretAccessType.md "PenguinConverters.Keyra.SecretAccessType")

<a id="secretidentifier"></a>

### SecretIdentifier

The identifier of the secret that was accessed.

```csharp
public string SecretIdentifier { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

<a id="targetname"></a>

### TargetName

The name of the property or file that was decrypted. Null when [`SecretAccessEventArgs.AccessType`](#accesstype) is [`SecretAccessType.Value`](SecretAccessType.md#value).

```csharp
public string? TargetName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="timestamp"></a>

### Timestamp

When the access occurred, in local time.

```csharp
public DateTimeOffset Timestamp { get; }
```

**Type:** [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset "System.DateTimeOffset")
