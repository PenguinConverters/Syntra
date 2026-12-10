# PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellVersion class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/SecureShellVersion.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellVersion.cs#L6)

An SSH protocol version a host reported as supported.

```csharp
public class SecureShellVersion : NessusRecord
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") → SecureShellVersion  
Implements: [INessusRecord](INessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord")  

## Properties

| Name | Description |
|---|---|
| [Version](#version) | Gets or sets the protocol version, such as `2.0` or `1.99`. |

<a id="version"></a>

### Version

Gets or sets the protocol version, such as `2.0` or `1.99`.

```csharp
public string? Version { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/SecureShellVersion.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/SecureShellVersion.cs#L13)
