# PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellAlgorithm class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/SecureShellAlgorithm.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellAlgorithm.cs#L6)

An SSH algorithm a host reported as supported, in one of the negotiation categories.

```csharp
public class SecureShellAlgorithm : NessusRecord
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") → SecureShellAlgorithm  
Implements: [INessusRecord](INessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord")  

## Properties

| Name | Description |
|---|---|
| [Algorithm](#algorithm) | Gets or sets the algorithm name as the plugin reported it. |
| [AlgorithmClean](#algorithmclean) | Gets or sets the algorithm name with its vendor suffix and encrypt-then-MAC marker removed, so that the same primitive compares equal however it was advertised. |
| [Type](#type) | Gets or sets the negotiation category as the plugin named it, such as `encryption_algorithms_client_to_server`. |
| [TypeGroup](#typegroup) | Gets or sets the category the type falls under, such as `Encryption`, `MAC`, `KEX`, `Host Key` or `Compression`. |

<a id="algorithm"></a>

### Algorithm

Gets or sets the algorithm name as the plugin reported it.

```csharp
public string Algorithm { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/SecureShellAlgorithm.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellAlgorithm.cs#L25)

<a id="algorithmclean"></a>

### AlgorithmClean

Gets or sets the algorithm name with its vendor suffix and encrypt-then-MAC marker removed, so that the same primitive compares equal however it was advertised.

```csharp
public string AlgorithmClean { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/SecureShellAlgorithm.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellAlgorithm.cs#L31)

<a id="type"></a>

### Type

Gets or sets the negotiation category as the plugin named it, such as `encryption_algorithms_client_to_server`.

```csharp
public string? Type { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/SecureShellAlgorithm.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellAlgorithm.cs#L14)

<a id="typegroup"></a>

### TypeGroup

Gets or sets the category the type falls under, such as `Encryption`, `MAC`, `KEX`, `Host Key` or `Compression`.

```csharp
public string? TypeGroup { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/SecureShellAlgorithm.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellAlgorithm.cs#L20)
