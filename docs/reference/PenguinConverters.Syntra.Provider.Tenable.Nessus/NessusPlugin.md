# PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L15)

One row of a Nessus export: the host that was scanned, the plugin that ran against it, and the text that plugin produced.

```csharp
public class NessusPlugin
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NessusPlugin  

## Remarks

The export names its columns in prose - `IP Address`, `Plugin Output` - so a row is mapped onto this type by [`NessusPlugin.FromRow`](#fromrow-penguinconverters-syntra-core-types-quickdictionary) rather than by a serializer, which keeps the column names in one visible place and avoids a round trip through JSON to reach them.

## Fields

| Name | Description |
|---|---|
| [ColumnDNSName](#columndnsname) | Column carrying the DNS name of the scanned host. |
| [ColumnFirstDiscovered](#columnfirstdiscovered) | Column carrying the date the asset was first discovered. |
| [ColumnIPAddress](#columnipaddress) | Column carrying the IP address of the scanned host. |
| [ColumnLastObserved](#columnlastobserved) | Column carrying the date the asset was last observed. |
| [ColumnPlugin](#columnplugin) | Column carrying the identifier of the plugin that ran. |
| [ColumnPluginName](#columnpluginname) | Column carrying the name of the plugin that ran. |
| [ColumnPluginOutput](#columnpluginoutput) | Column carrying the text the plugin produced. |
| [ColumnPort](#columnport) | Column carrying the port the service was reached on. |
| [DateFormat](#dateformat) | Format the export renders a date in, such as `Jan 1, 2026 00:00:00 UTC`. |

<a id="columndnsname"></a>

### ColumnDNSName

Column carrying the DNS name of the scanned host.

```csharp
public const string ColumnDNSName = "DNS Name"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L27)

<a id="columnfirstdiscovered"></a>

### ColumnFirstDiscovered

Column carrying the date the asset was first discovered.

```csharp
public const string ColumnFirstDiscovered = "First Discovered"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L52)

<a id="columnipaddress"></a>

### ColumnIPAddress

Column carrying the IP address of the scanned host.

```csharp
public const string ColumnIPAddress = "IP Address"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L22)

<a id="columnlastobserved"></a>

### ColumnLastObserved

Column carrying the date the asset was last observed.

```csharp
public const string ColumnLastObserved = "Last Observed"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L57)

<a id="columnplugin"></a>

### ColumnPlugin

Column carrying the identifier of the plugin that ran.

```csharp
public const string ColumnPlugin = "Plugin"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L47)

<a id="columnpluginname"></a>

### ColumnPluginName

Column carrying the name of the plugin that ran.

```csharp
public const string ColumnPluginName = "Plugin Name"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L32)

<a id="columnpluginoutput"></a>

### ColumnPluginOutput

Column carrying the text the plugin produced.

```csharp
public const string ColumnPluginOutput = "Plugin Output"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L37)

<a id="columnport"></a>

### ColumnPort

Column carrying the port the service was reached on.

```csharp
public const string ColumnPort = "Port"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L42)

<a id="dateformat"></a>

### DateFormat

Format the export renders a date in, such as `Jan 1, 2026 00:00:00 UTC`.

```csharp
public const string DateFormat = "MMM d, yyyy HH:mm:ss 'UTC'"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L62)

## Properties

| Name | Description |
|---|---|
| [DNSName](#dnsname) | Gets or sets the DNS name of the scanned host. |
| [FirstDiscovered](#firstdiscovered) | Gets or sets the date the asset was first discovered. |
| [IPAddress](#ipaddress) | Gets or sets the IP address of the scanned host. |
| [LastObserved](#lastobserved) | Gets or sets the date the asset was last observed. |
| [Plugin](#plugin) | Gets or sets the identifier of the plugin that ran. |
| [PluginName](#pluginname) | Gets or sets the name of the plugin that ran, which selects the parser. |
| [PluginOutput](#pluginoutput) | Gets or sets the text the plugin produced, which the parsers read. |
| [Port](#port) | Gets or sets the port the service was reached on. |
| [ShortName](#shortname) | Gets the leading label of [`NessusPlugin.DNSName`](#dnsname), which is the host name without its domain. |

<a id="dnsname"></a>

### DNSName

Gets or sets the DNS name of the scanned host.

```csharp
public string DNSName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L76)

<a id="firstdiscovered"></a>

### FirstDiscovered

Gets or sets the date the asset was first discovered.

```csharp
public DateOnly? FirstDiscovered { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L101)

<a id="ipaddress"></a>

### IPAddress

Gets or sets the IP address of the scanned host.

```csharp
public string IPAddress { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L71)

<a id="lastobserved"></a>

### LastObserved

Gets or sets the date the asset was last observed.

```csharp
public DateOnly? LastObserved { get; set; }
```

**Type:** [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly "System.DateOnly")?

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 106](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L106)

<a id="plugin"></a>

### Plugin

Gets or sets the identifier of the plugin that ran.

```csharp
public long? Plugin { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")?

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L96)

<a id="pluginname"></a>

### PluginName

Gets or sets the name of the plugin that ran, which selects the parser.

```csharp
public string PluginName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L81)

<a id="pluginoutput"></a>

### PluginOutput

Gets or sets the text the plugin produced, which the parsers read.

```csharp
public string PluginOutput { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L86)

<a id="port"></a>

### Port

Gets or sets the port the service was reached on.

```csharp
public int Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 91](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L91)

<a id="shortname"></a>

### ShortName

Gets the leading label of [`NessusPlugin.DNSName`](#dnsname), which is the host name without its domain.

```csharp
public string? ShortName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 111](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L111)

## Methods

| Name | Description |
|---|---|
| [FromRow(QuickDictionary)](#fromrow-penguinconverters-syntra-core-types-quickdictionary) | Maps one row of an export onto a plugin record. |

<a id="fromrow-penguinconverters-syntra-core-types-quickdictionary"></a>

### FromRow(QuickDictionary)

Maps one row of an export onto a plugin record.

```csharp
public static NessusPlugin FromRow(QuickDictionary row)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `row` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The row. |

**Returns:** [NessusPlugin](NessusPlugin.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusPlugin") - The plugin record.

Source: [Provider.Tenable/Nessus/NessusPlugin.cs line 122](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/NessusPlugin.cs#L122)
