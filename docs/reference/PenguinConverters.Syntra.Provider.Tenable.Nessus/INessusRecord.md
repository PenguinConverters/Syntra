# PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord interface

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/INessusRecord.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L6)

The network asset metadata every record parsed out of a Nessus plugin output carries.

```csharp
public interface INessusRecord
```

Implemented by: [PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord](NessusRecord.md)  

## Properties

| Name | Description |
|---|---|
| [DNSName](#dnsname) | Gets or sets the DNS name of the scanned host. |
| [FirstDiscovered](#firstdiscovered) | Gets or sets the date the scanner first discovered the asset. |
| [IPAddress](#ipaddress) | Gets or sets the IP address of the scanned host. |
| [LastModified](#lastmodified) | Gets the later of [`INessusRecord.FirstDiscovered`](#firstdiscovered) and [`INessusRecord.LastObserved`](#lastobserved). |
| [LastObserved](#lastobserved) | Gets or sets the date the scanner last observed the asset. |
| [Message](#message) | Gets or sets a note about the record, carrying the reason when a plugin output could not be parsed. |
| [Port](#port) | Gets or sets the port the service was reached on. |
| [Protocol](#protocol) | Gets or sets the network protocol the service was reached over. |
| [ShortName](#shortname) | Gets or sets the leading label of [`INessusRecord.DNSName`](#dnsname). |

<a id="dnsname"></a>

### DNSName

Gets or sets the DNS name of the scanned host.

```csharp
string? DNSName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L18)

<a id="firstdiscovered"></a>

### FirstDiscovered

Gets or sets the date the scanner first discovered the asset.

```csharp
DateOnly? FirstDiscovered { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L44)

<a id="ipaddress"></a>

### IPAddress

Gets or sets the IP address of the scanned host.

```csharp
string? IPAddress { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L13)

<a id="lastmodified"></a>

### LastModified

Gets the later of [`INessusRecord.FirstDiscovered`](#firstdiscovered) and [`INessusRecord.LastObserved`](#lastobserved).

```csharp
DateOnly? LastModified { get; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L54)

<a id="lastobserved"></a>

### LastObserved

Gets or sets the date the scanner last observed the asset.

```csharp
DateOnly? LastObserved { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L49)

<a id="message"></a>

### Message

Gets or sets a note about the record, carrying the reason when a plugin output could not be parsed.

```csharp
string? Message { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L39)

<a id="port"></a>

### Port

Gets or sets the port the service was reached on.

```csharp
int? Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L33)

<a id="protocol"></a>

### Protocol

Gets or sets the network protocol the service was reached over.

```csharp
string? Protocol { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L28)

<a id="shortname"></a>

### ShortName

Gets or sets the leading label of [`INessusRecord.DNSName`](#dnsname).

```csharp
string? ShortName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L23)

## Methods

| Name | Description |
|---|---|
| [GetKey()](#getkey) | Returns the key identifying the service this record was observed on. |

<a id="getkey"></a>

### GetKey()

Returns the key identifying the service this record was observed on.

```csharp
string GetKey()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The key.

Source: [Provider.Tenable/Nessus/INessusRecord.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/INessusRecord.cs#L64)
