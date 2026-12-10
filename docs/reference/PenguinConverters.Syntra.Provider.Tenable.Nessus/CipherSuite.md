# PenguinConverters.Syntra.Provider.Tenable.Nessus.CipherSuite class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/CipherSuite.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CipherSuite.cs#L6)

A TLS cipher suite a host reported as supported, under the protocol version it was offered on.

```csharp
public class CipherSuite : NessusRecord
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") → CipherSuite  
Implements: [INessusRecord](INessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord")  

## Properties

| Name | Description |
|---|---|
| [Code](#code) | Gets or sets the two-byte code identifying the suite on the wire. |
| [Name](#name) | Gets or sets the name of the suite as the plugin reported it. |
| [TLSVersion](#tlsversion) | Gets or sets the protocol version the suite was offered on, such as `TLSv1.2`. |

<a id="code"></a>

### Code

Gets or sets the two-byte code identifying the suite on the wire.

```csharp
public List<string> Code { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Provider.Tenable/Nessus/CipherSuite.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CipherSuite.cs#L23)

<a id="name"></a>

### Name

Gets or sets the name of the suite as the plugin reported it.

```csharp
public string Name { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/CipherSuite.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CipherSuite.cs#L18)

<a id="tlsversion"></a>

### TLSVersion

Gets or sets the protocol version the suite was offered on, such as `TLSv1.2`.

```csharp
public string TLSVersion { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/CipherSuite.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CipherSuite.cs#L13)
