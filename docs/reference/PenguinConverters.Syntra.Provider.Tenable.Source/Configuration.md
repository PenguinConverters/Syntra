# PenguinConverters.Syntra.Provider.Tenable.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Source/Configuration.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L13)

Configuration for the Tenable source provider.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

Tenable identifies a caller by an access key beside a secret key in one header, and answers a report download with a delimited export rather than JSON. Both are settled here as defaults.

## Constructors

| Name | Description |
|---|---|
| [Configuration()](#ctor) | Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the Tenable API needs. Every one of them may be overridden by the configuration file. |

<a id="ctor"></a>

### Configuration()

Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the Tenable API needs. Every one of them may be overridden by the configuration file.

```csharp
public Configuration()
```

Source: [Provider.Tenable/Source/Configuration.cs line 126](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L126)

## Fields

| Name | Description |
|---|---|
| [DefaultAccept](#defaultaccept) | Media type a report download is requested as. |
| [DefaultDelimiter](#defaultdelimiter) | Character separating the fields of an export. |
| [DefaultEncoding](#defaultencoding) | Web name of the encoding an export is read with. |
| [DefaultHeaderName](#defaultheadername) | Header the API key is presented in. |
| [DefaultKeyFormat](#defaultkeyformat) | Format composing the access key and the secret key into the header value. |
| [DefaultReportEndPoint](#defaultreportendpoint) | Endpoint the reports available to the caller are listed at. |
| [DefaultReportIdentityProperty](#defaultreportidentityproperty) | Property carrying a report's identifier in the listing. |
| [DefaultReportNameProperty](#defaultreportnameproperty) | Property carrying a report's name in the listing. |
| [DefaultReportResultPath](#defaultreportresultpath) | Path to the report list within the listing response. |

<a id="defaultaccept"></a>

### DefaultAccept

Media type a report download is requested as.

```csharp
public const string DefaultAccept = "text/csv"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L30)

<a id="defaultdelimiter"></a>

### DefaultDelimiter

Character separating the fields of an export.

```csharp
public const char DefaultDelimiter = ','
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

Source: [Provider.Tenable/Source/Configuration.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L35)

<a id="defaultencoding"></a>

### DefaultEncoding

Web name of the encoding an export is read with.

```csharp
public const string DefaultEncoding = "utf-8"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L40)

<a id="defaultheadername"></a>

### DefaultHeaderName

Header the API key is presented in.

```csharp
public const string DefaultHeaderName = "x-apikey"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L20)

<a id="defaultkeyformat"></a>

### DefaultKeyFormat

Format composing the access key and the secret key into the header value.

```csharp
public const string DefaultKeyFormat = "accesskey={0};secretkey={1};"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L25)

<a id="defaultreportendpoint"></a>

### DefaultReportEndPoint

Endpoint the reports available to the caller are listed at.

```csharp
public const string DefaultReportEndPoint = "rest/report"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L45)

<a id="defaultreportidentityproperty"></a>

### DefaultReportIdentityProperty

Property carrying a report's identifier in the listing.

```csharp
public const string DefaultReportIdentityProperty = "id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L60)

<a id="defaultreportnameproperty"></a>

### DefaultReportNameProperty

Property carrying a report's name in the listing.

```csharp
public const string DefaultReportNameProperty = "name"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L55)

<a id="defaultreportresultpath"></a>

### DefaultReportResultPath

Path to the report list within the listing response.

```csharp
public const string DefaultReportResultPath = "response.usable"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/Configuration.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L50)

## Properties

| Name | Description |
|---|---|
| [Delimiter](#delimiter) | Gets or sets the character separating the fields of an export. Defaults to `,`. |
| [Encoding](#encoding) | Gets or sets the web name of the encoding an export is read with, such as `utf-8`, `windows-1252` or `iso-8859-1`. Defaults to `utf-8`. |
| [Plugin](#plugin) | Gets or sets what is made of each row of an export. Defaults to `None`, which stores the row as it stands; [`Plugin.Nessus`](Plugin.md#nessus) expands it into the observations its plugin output describes. |
| [ReportEndPoint](#reportendpoint) | Gets or sets the endpoint the reports available to the caller are listed at, which is read to resolve a `<%ReportId(name)%>` written into [`Configuration.EndPoint`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#endpoint). Defaults to `rest/report`. |
| [ReportIdentityProperty](#reportidentityproperty) | Gets or sets the property carrying a report's identifier in the listing. Defaults to `id`. |
| [ReportNameProperty](#reportnameproperty) | Gets or sets the property carrying a report's name in the listing. Defaults to `name`. |
| [ReportResultPath](#reportresultpath) | Gets or sets the path to the report list within the listing response. Defaults to `response.usable`. |

<a id="delimiter"></a>

### Delimiter

Gets or sets the character separating the fields of an export. Defaults to `,`.

```csharp
public char Delimiter { get; set; }
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

**Example**

";"

Source: [Provider.Tenable/Source/Configuration.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L79)

<a id="encoding"></a>

### Encoding

Gets or sets the web name of the encoding an export is read with, such as `utf-8`, `windows-1252` or `iso-8859-1`. Defaults to `utf-8`.

```csharp
public string Encoding { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

windows-1252

Source: [Provider.Tenable/Source/Configuration.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L86)

<a id="plugin"></a>

### Plugin

Gets or sets what is made of each row of an export. Defaults to `None`, which stores the row as it stands; [`Plugin.Nessus`](Plugin.md#nessus) expands it into the observations its plugin output describes.

```csharp
public Plugin Plugin { get; set; }
```

**Type:** [Plugin](Plugin.md "PenguinConverters.Syntra.Provider.Tenable.Source.Plugin")

**Example**

Nessus

Source: [Provider.Tenable/Source/Configuration.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L72)

<a id="reportendpoint"></a>

### ReportEndPoint

Gets or sets the endpoint the reports available to the caller are listed at, which is read to resolve a `<%ReportId(name)%>` written into [`Configuration.EndPoint`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#endpoint). Defaults to `rest/report`.

```csharp
public string ReportEndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

rest/report

Source: [Provider.Tenable/Source/Configuration.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L95)

<a id="reportidentityproperty"></a>

### ReportIdentityProperty

Gets or sets the property carrying a report's identifier in the listing. Defaults to `id`.

```csharp
public string ReportIdentityProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

id

Source: [Provider.Tenable/Source/Configuration.cs line 116](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L116)

<a id="reportnameproperty"></a>

### ReportNameProperty

Gets or sets the property carrying a report's name in the listing. Defaults to `name`.

```csharp
public string ReportNameProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

name

Source: [Provider.Tenable/Source/Configuration.cs line 109](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L109)

<a id="reportresultpath"></a>

### ReportResultPath

Gets or sets the path to the report list within the listing response. Defaults to `response.usable`.

```csharp
public string ReportResultPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

response.manageable

Source: [Provider.Tenable/Source/Configuration.cs line 102](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L102)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |
| [GetEncoding()](#getencoding) | Returns the encoding named by [`Configuration.Encoding`](#encoding). |
| [GetReportConfiguration()](#getreportconfiguration) | Returns the configuration the report listing is read with. |

<a id="applydefaults"></a>

### ApplyDefaults()

Re-applies this connector's defaults after a configuration file has been deserialized over it.

```csharp
public override void ApplyDefaults()
```

Overrides: [`Configuration.ApplyDefaults`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#applydefaults)

**Remarks**

A deserializer fills an object it is given rather than merging into one, so a nested section a configuration file mentions arrives whole and replaces what the constructor put there. A file naming nothing but a username and a password under [`Configuration.Authentication`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#authentication) would therefore also silently discard the authentication mode the connector defaults to, and its requests would go out anonymous.

A derived configuration overrides this to restore the defaults of any nested section it sets, filling in only what is still unset so that a configured value always wins. It runs once, after deserialization, whichever serializer the host uses.

Source: [Provider.Tenable/Source/Configuration.cs line 136](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L136)

<a id="getencoding"></a>

### GetEncoding()

Returns the encoding named by [`Configuration.Encoding`](#encoding).

```csharp
public Encoding GetEncoding()
```

**Returns:** [Encoding](https://learn.microsoft.com/dotnet/api/system.text.encoding "System.Text.Encoding") - The encoding, falling back to UTF-8 when the configured name does not name one.

Source: [Provider.Tenable/Source/Configuration.cs line 180](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L180)

<a id="getreportconfiguration"></a>

### GetReportConfiguration()

Returns the configuration the report listing is read with.

```csharp
public Configuration GetReportConfiguration()
```

**Returns:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") - The listing configuration.

**Remarks**

The listing answers with JSON while the export it points at answers with a delimited body, so the listing carries its own media type and result path rather than the report's.

Source: [Provider.Tenable/Source/Configuration.cs line 200](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Configuration.cs#L200)
