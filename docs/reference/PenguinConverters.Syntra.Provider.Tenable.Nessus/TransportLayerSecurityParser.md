# PenguinConverters.Syntra.Provider.Tenable.Nessus.TransportLayerSecurityParser class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/TransportLayerSecurityParser.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/TransportLayerSecurityParser.cs#L9)

Reads the TLS cipher suite plugin output: the suites a host offers, grouped under the protocol version each was offered on.

```csharp
public static class TransportLayerSecurityParser
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → TransportLayerSecurityParser  

## Fields

| Name | Description |
|---|---|
| [Protocol](#protocol) | Protocol the TLS plugin reports against. |
| [VersionMarker](#versionmarker) | Prefix of the line that opens a protocol version's block of suites. |

<a id="protocol"></a>

### Protocol

Protocol the TLS plugin reports against.

```csharp
public const string Protocol = "TCP"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/TransportLayerSecurityParser.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/TransportLayerSecurityParser.cs#L21)

<a id="versionmarker"></a>

### VersionMarker

Prefix of the line that opens a protocol version's block of suites.

```csharp
public const string VersionMarker = "SSL Version : "
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/TransportLayerSecurityParser.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/TransportLayerSecurityParser.cs#L16)

## Methods

| Name | Description |
|---|---|
| [Parse(string, NessusPlugin)](#parse-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin) | Reads the cipher suites a host reported as supported. |

<a id="parse-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin"></a>

### Parse(string, NessusPlugin)

Reads the cipher suites a host reported as supported.

```csharp
public static List<CipherSuite> Parse(string? output, NessusPlugin? plugin = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The plugin output. |
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin")? | The row the output came from. |

**Returns:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[CipherSuite](CipherSuite.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.CipherSuite")&gt; - One record per suite per protocol version.

Source: [Provider.Tenable/Nessus/TransportLayerSecurityParser.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/TransportLayerSecurityParser.cs#L33)
