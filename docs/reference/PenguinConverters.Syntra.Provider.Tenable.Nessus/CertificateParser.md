# PenguinConverters.Syntra.Provider.Tenable.Nessus.CertificateParser class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/CertificateParser.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L14)

Reads the certificate plugin output: every PEM the plugin printed, decoded into the fields a certificate policy is written against.

```csharp
public static class CertificateParser
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CertificateParser  

## Fields

| Name | Description |
|---|---|
| [PemFooter](#pemfooter) | Footer a PEM body is wrapped in for decoding. |
| [PemHeader](#pemheader) | Header a PEM body is wrapped in for decoding. |
| [Protocol](#protocol) | Protocol the certificate plugin reports against. |

<a id="pemfooter"></a>

### PemFooter

Footer a PEM body is wrapped in for decoding.

```csharp
public const string PemFooter = "-----END CERTIFICATE-----"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/CertificateParser.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L26)

<a id="pemheader"></a>

### PemHeader

Header a PEM body is wrapped in for decoding.

```csharp
public const string PemHeader = "-----BEGIN CERTIFICATE-----"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/CertificateParser.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L21)

<a id="protocol"></a>

### Protocol

Protocol the certificate plugin reports against.

```csharp
public const string Protocol = "TCP"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/CertificateParser.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L31)

## Methods

| Name | Description |
|---|---|
| [Parse(string, NessusPlugin, ILogger)](#parse-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger) | Reads one certificate from its PEM. |
| [ParseAll(string, NessusPlugin, ILogger)](#parseall-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger) | Reads every certificate a plugin output carries. |

<a id="parse-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger"></a>

### Parse(string, NessusPlugin, ILogger)

Reads one certificate from its PEM.

```csharp
public static NessusRecord Parse(string pem, NessusPlugin? plugin = null, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `pem` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The PEM. |
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin")? | The row the PEM came from. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable certificate to. |

**Returns:** [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") - The certificate, or a bare record carrying the reason it could not be read. A scan sees whatever a host presents, including a certificate no parser accepts, and recording that it was seen is worth more than dropping the observation.

Source: [Provider.Tenable/Nessus/CertificateParser.cs line 100](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L100)

<a id="parseall-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger"></a>

### ParseAll(string, NessusPlugin, ILogger)

Reads every certificate a plugin output carries.

```csharp
public static List<NessusRecord> ParseAll(string? output, NessusPlugin? plugin = null, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The plugin output. |
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin")? | The row the output came from. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable certificate to. |

**Returns:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord")&gt; - One record per certificate.

**Remarks**

A plugin output that carries no PEM yields nothing rather than failing. A scan reaches hosts that answer without a certificate, and one such host must not take the retrieval down with it.

Source: [Provider.Tenable/Nessus/CertificateParser.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/CertificateParser.cs#L69)
