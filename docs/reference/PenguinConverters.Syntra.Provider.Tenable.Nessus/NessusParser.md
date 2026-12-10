# PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusParser class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/NessusParser.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L21)

Expands one row of a Nessus export into the observations its plugin output describes.

```csharp
public static class NessusParser
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NessusParser  

## Remarks

A scan row is not a record: a single "SSL Cipher Suites Supported" row carries every suite a host offers across every protocol version, printed as text. Storing the row leaves that text unqueryable, so it is read here into one record per suite - and likewise per certificate, per SSH algorithm and per SSH version.

A plugin this does not recognise yields nothing. The export is filtered to the plugins a scan policy selected, so an unrecognised one is a row that carries no observation this connector models rather than an error.

## Fields

| Name | Description |
|---|---|
| [PluginCertificate](#plugincertificate) | Plugin reporting the certificates a host presents. |
| [PluginCipherSuites](#pluginciphersuites) | Plugin reporting the TLS cipher suites a host offers. |
| [PluginInternetKeyExchangeVersion1](#plugininternetkeyexchangeversion1) | Plugin reporting the IKE version 1 responders a host runs. |
| [PluginInternetKeyExchangeVersion2](#plugininternetkeyexchangeversion2) | Plugin reporting the IKE version 2 responders a host runs. |
| [PluginKerberos](#pluginkerberos) | Plugin reporting what a Kerberos service discloses. |
| [PluginSecureShellAlgorithms](#pluginsecureshellalgorithms) | Plugin reporting the SSH algorithms a host offers. |
| [PluginSecureShellVersions](#pluginsecureshellversions) | Plugin reporting the SSH protocol versions a host answers on. |

<a id="plugincertificate"></a>

### PluginCertificate

Plugin reporting the certificates a host presents.

```csharp
public const string PluginCertificate = "SSL Certificate Information"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L55)

<a id="pluginciphersuites"></a>

### PluginCipherSuites

Plugin reporting the TLS cipher suites a host offers.

```csharp
public const string PluginCipherSuites = "SSL Cipher Suites Supported"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L60)

<a id="plugininternetkeyexchangeversion1"></a>

### PluginInternetKeyExchangeVersion1

Plugin reporting the IKE version 1 responders a host runs.

```csharp
public const string PluginInternetKeyExchangeVersion1 = "IPSEC Internet Key Exchange (IKE) Version 1 Detection"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L28)

<a id="plugininternetkeyexchangeversion2"></a>

### PluginInternetKeyExchangeVersion2

Plugin reporting the IKE version 2 responders a host runs.

```csharp
public const string PluginInternetKeyExchangeVersion2 = "IPSEC Internet Key Exchange (IKE) Version 2 Detection"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L34)

<a id="pluginkerberos"></a>

### PluginKerberos

Plugin reporting what a Kerberos service discloses.

```csharp
public const string PluginKerberos = "Kerberos Information Disclosure"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L40)

<a id="pluginsecureshellalgorithms"></a>

### PluginSecureShellAlgorithms

Plugin reporting the SSH algorithms a host offers.

```csharp
public const string PluginSecureShellAlgorithms = "SSH Algorithms and Languages Supported"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L50)

<a id="pluginsecureshellversions"></a>

### PluginSecureShellVersions

Plugin reporting the SSH protocol versions a host answers on.

```csharp
public const string PluginSecureShellVersions = "SSH Protocol Versions Supported"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusParser.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L45)

## Methods

| Name | Description |
|---|---|
| [Expand(QuickDictionary, ILogger)](#expand-penguinconverters-syntra-core-types-quickdictionary-microsoft-extensions-logging-ilogger) | Expands one row of an export into the records its plugin output describes. |
| [Parse(NessusPlugin, ILogger)](#parse-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger) | Reads the records a plugin output describes. |

<a id="expand-penguinconverters-syntra-core-types-quickdictionary-microsoft-extensions-logging-ilogger"></a>

### Expand(QuickDictionary, ILogger)

Expands one row of an export into the records its plugin output describes.

```csharp
public static IEnumerable<QuickDictionary> Expand(QuickDictionary row, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `row` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The row. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable plugin output to. |

**Returns:** [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; - One property bag per observation.

Source: [Provider.Tenable/Nessus/NessusParser.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L82)

<a id="parse-penguinconverters-syntra-provider-tenable-nessus-nessusplugin-microsoft-extensions-logging-ilogger"></a>

### Parse(NessusPlugin, ILogger)

Reads the records a plugin output describes.

```csharp
public static IEnumerable<NessusRecord> Parse(NessusPlugin plugin, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin") | The row, mapped onto its plugin fields. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger to report an unreadable plugin output to. |

**Returns:** [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord")&gt; - The records.

Source: [Provider.Tenable/Nessus/NessusParser.cs line 98](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusParser.cs#L98)
