# PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellParser class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L9)

Reads the SSH plugin outputs: the protocol versions a host answers on, and the algorithms it offers in each negotiation category.

```csharp
public static class SecureShellParser
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SecureShellParser  

## Fields

| Name | Description |
|---|---|
| [AlgorithmSectionMarker](#algorithmsectionmarker) | Preamble each algorithm block of the plugin output begins with. |
| [Protocol](#protocol) | Protocol the SSH plugins report against. |

<a id="algorithmsectionmarker"></a>

### AlgorithmSectionMarker

Preamble each algorithm block of the plugin output begins with.

```csharp
public const string AlgorithmSectionMarker = "The server supports the following options for "
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L16)

<a id="protocol"></a>

### Protocol

Protocol the SSH plugins report against.

```csharp
public const string Protocol = "TCP"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L21)

## Methods

| Name | Description |
|---|---|
| [Clean(string)](#clean-system-string) | Reduces an advertised algorithm name to the primitive it names. |
| [GetTypeGroup(string)](#gettypegroup-system-string) | Returns the category a negotiation type falls under. |
| [ParseAlgorithms(string, NessusPlugin)](#parsealgorithms-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin) | Reads the algorithms a host reported as supported, in each negotiation category. |
| [ParseVersions(string, NessusPlugin)](#parseversions-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin) | Reads the protocol versions a host reported as supported. |

<a id="clean-system-string"></a>

### Clean(string)

Reduces an advertised algorithm name to the primitive it names.

```csharp
public static string Clean(string? name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The advertised name. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The cleaned name.

**Remarks**

A vendor extension is advertised with an `@domain` suffix and an encrypt-then-MAC variant with a trailing `-etm`. Neither changes which primitive is in use, so a policy written against the primitive matches however the server advertised it.

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 147](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L147)

<a id="gettypegroup-system-string"></a>

### GetTypeGroup(string)

Returns the category a negotiation type falls under.

```csharp
public static string GetTypeGroup(string? type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The negotiation type as the plugin named it. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The category.

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L119)

<a id="parsealgorithms-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin"></a>

### ParseAlgorithms(string, NessusPlugin)

Reads the algorithms a host reported as supported, in each negotiation category.

```csharp
public static List<SecureShellAlgorithm> ParseAlgorithms(string? output, NessusPlugin? plugin = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The plugin output. |
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin")? | The row the output came from. |

**Returns:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[SecureShellAlgorithm](SecureShellAlgorithm.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellAlgorithm")&gt; - One record per algorithm per category.

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L63)

<a id="parseversions-system-string-penguinconverters-syntra-provider-tenable-nessus-nessusplugin"></a>

### ParseVersions(string, NessusPlugin)

Reads the protocol versions a host reported as supported.

```csharp
public static List<SecureShellVersion> ParseVersions(string? output, NessusPlugin? plugin = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `output` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The plugin output. |
| `plugin` | [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin")? | The row the output came from. |

**Returns:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[SecureShellVersion](SecureShellVersion.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellVersion")&gt; - One record per version.

Source: [Provider.Tenable/Nessus/SecureShellParser.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/SecureShellParser.cs#L33)
