# PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/NessusRecord.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L7)

A single observation parsed out of a Nessus plugin output, carrying the asset it was made against. The parsers derive from this to add what their plugin reports.

```csharp
public class NessusRecord : INessusRecord
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NessusRecord  
Implements: [INessusRecord](INessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord")  
Derived: [PenguinConverters.Syntra.Provider.Tenable.Nessus.Certificate](Certificate.md), [PenguinConverters.Syntra.Provider.Tenable.Nessus.CipherSuite](CipherSuite.md), [PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellAlgorithm](SecureShellAlgorithm.md), [PenguinConverters.Syntra.Provider.Tenable.Nessus.SecureShellVersion](SecureShellVersion.md)  

## Fields

| Name | Description |
|---|---|
| [KeySeparator](#keyseparator) | Separator joining the parts of [`NessusRecord.GetKey`](#getkey). |

<a id="keyseparator"></a>

### KeySeparator

Separator joining the parts of [`NessusRecord.GetKey`](#getkey).

```csharp
public const char KeySeparator = '|'
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L14)

## Properties

| Name | Description |
|---|---|
| [DNSName](#dnsname) | Gets or sets the DNS name of the scanned host. |
| [FirstDiscovered](#firstdiscovered) | Gets or sets the date the scanner first discovered the asset. |
| [IPAddress](#ipaddress) | Gets or sets the IP address of the scanned host. |
| [LastModified](#lastmodified) | Gets the later of [`INessusRecord.FirstDiscovered`](INessusRecord.md#firstdiscovered) and [`INessusRecord.LastObserved`](INessusRecord.md#lastobserved). |
| [LastObserved](#lastobserved) | Gets or sets the date the scanner last observed the asset. |
| [Message](#message) | Gets or sets a note about the record, carrying the reason when a plugin output could not be parsed. |
| [Plugin](#plugin) | Gets or sets the identifier of the plugin that produced the observation. |
| [PluginName](#pluginname) | Gets or sets the name of the plugin that produced the observation. |
| [Port](#port) | Gets or sets the port the service was reached on. |
| [Protocol](#protocol) | Gets or sets the network protocol the service was reached over. |
| [ShortName](#shortname) | Gets or sets the leading label of [`INessusRecord.DNSName`](INessusRecord.md#dnsname). |

<a id="dnsname"></a>

### DNSName

Gets or sets the DNS name of the scanned host.

```csharp
public string? DNSName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`INessusRecord.DNSName`](INessusRecord.md#dnsname)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L34)

<a id="firstdiscovered"></a>

### FirstDiscovered

Gets or sets the date the scanner first discovered the asset.

```csharp
public DateOnly? FirstDiscovered { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Implements: [`INessusRecord.FirstDiscovered`](INessusRecord.md#firstdiscovered)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L49)

<a id="ipaddress"></a>

### IPAddress

Gets or sets the IP address of the scanned host.

```csharp
public string? IPAddress { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`INessusRecord.IPAddress`](INessusRecord.md#ipaddress)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L31)

<a id="lastmodified"></a>

### LastModified

Gets the later of [`INessusRecord.FirstDiscovered`](INessusRecord.md#firstdiscovered) and [`INessusRecord.LastObserved`](INessusRecord.md#lastobserved).

```csharp
public DateOnly? LastModified { get; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Implements: [`INessusRecord.LastModified`](INessusRecord.md#lastmodified)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L55)

<a id="lastobserved"></a>

### LastObserved

Gets or sets the date the scanner last observed the asset.

```csharp
public DateOnly? LastObserved { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Implements: [`INessusRecord.LastObserved`](INessusRecord.md#lastobserved)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L52)

<a id="message"></a>

### Message

Gets or sets a note about the record, carrying the reason when a plugin output could not be parsed.

```csharp
public string? Message { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`INessusRecord.Message`](INessusRecord.md#message)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L46)

<a id="plugin"></a>

### Plugin

Gets or sets the identifier of the plugin that produced the observation.

```csharp
public long? Plugin { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")?

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L28)

<a id="pluginname"></a>

### PluginName

Gets or sets the name of the plugin that produced the observation.

```csharp
public string? PluginName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L23)

<a id="port"></a>

### Port

Gets or sets the port the service was reached on.

```csharp
public int? Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Implements: [`INessusRecord.Port`](INessusRecord.md#port)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L43)

<a id="protocol"></a>

### Protocol

Gets or sets the network protocol the service was reached over.

```csharp
public string? Protocol { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`INessusRecord.Protocol`](INessusRecord.md#protocol)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L40)

<a id="shortname"></a>

### ShortName

Gets or sets the leading label of [`INessusRecord.DNSName`](INessusRecord.md#dnsname).

```csharp
public string? ShortName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Implements: [`INessusRecord.ShortName`](INessusRecord.md#shortname)

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L37)

## Methods

| Name | Description |
|---|---|
| [GetKey()](#getkey) | Returns the key identifying the service this record was observed on. |

<a id="getkey"></a>

### GetKey()

Returns the key identifying the service this record was observed on.

```csharp
public string GetKey()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The key.

Implements: [`INessusRecord.GetKey`](INessusRecord.md#getkey)

**Remarks**

The parts are joined by a separator rather than concatenated, so that an address ending in a digit and a port cannot run together into the same key as a different pair.

Source: [Provider.Tenable/Nessus/NessusRecord.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusRecord.cs#L66)
