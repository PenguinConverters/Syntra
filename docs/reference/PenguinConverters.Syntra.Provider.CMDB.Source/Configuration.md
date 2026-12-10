# PenguinConverters.Syntra.Provider.CMDB.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.CMDB.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.CMDB](../assemblies/PenguinConverters.Syntra.Provider.CMDB.md)  
Source: [Provider.CMDB/Source/Configuration.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L19)

Configuration for the CMDB source provider.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

Everything a CMDB read needs beyond the installation's own details - which host, which form, which credentials - is settled here as a default, so a configuration file carries only what actually varies. The rest of the connector is [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md) unchanged.

The shape these defaults describe is the CMDB REST API: a JSON envelope carrying its records under `entries`, each wrapping its fields in `values` alongside its links, with the next page addressed by a HAL link and the session established by a JWT login.

## Constructors

| Name | Description |
|---|---|
| [Configuration()](#ctor) | Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the CMDB REST API needs. Every one of them may be overridden by the configuration file. |

<a id="ctor"></a>

### Configuration()

Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the CMDB REST API needs. Every one of them may be overridden by the configuration file.

```csharp
public Configuration()
```

Source: [Provider.CMDB/Source/Configuration.cs line 107](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L107)

## Fields

| Name | Description |
|---|---|
| [DefaultClientType](#defaultclienttype) | Client type an integration identifies itself as. |
| [DefaultClientTypeHeader](#defaultclienttypeheader) | Header identifying the kind of client making the request. |
| [DefaultDeletedMarker](#defaultdeletedmarker) | Value of [`Configuration.DefaultDeletedProperty`](#defaultdeletedproperty) that marks a record as deleted. |
| [DefaultDeletedProperty](#defaultdeletedproperty) | Property that marks a record as deleted. |
| [DefaultEntryPath](#defaultentrypath) | Path within each element of the collection to the object carrying the field values. |
| [DefaultFilterFormat](#defaultfilterformat) | Format of the delta filter, in the quoted query language the API expects. |
| [DefaultFilterParameter](#defaultfilterparameter) | Query parameter the record filter is sent under. |
| [DefaultLoginEndPoint](#defaultloginendpoint) | Endpoint a session is established at. |
| [DefaultLogoutEndPoint](#defaultlogoutendpoint) | Endpoint a session is released at. |
| [DefaultNextLinkPath](#defaultnextlinkpath) | Path to the URL of the next page within the response. |
| [DefaultOffsetProperty](#defaultoffsetproperty) | Property carrying the modification timestamp a delta run watermarks on. |
| [DefaultProjectionFormat](#defaultprojectionformat) | Format the property projection is wrapped in, which addresses the field values of a record rather than the record envelope. |
| [DefaultPropertiesParameter](#defaultpropertiesparameter) | Query parameter the property projection is sent under. |
| [DefaultResultPath](#defaultresultpath) | Path to the collection within the response. |
| [DefaultTokenScheme](#defaulttokenscheme) | Scheme the session token is presented under. |

<a id="defaultclienttype"></a>

### DefaultClientType

Client type an integration identifies itself as.

```csharp
public const string DefaultClientType = "34"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L46)

<a id="defaultclienttypeheader"></a>

### DefaultClientTypeHeader

Header identifying the kind of client making the request.

```csharp
public const string DefaultClientTypeHeader = "X-AR-Client-Type"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L41)

<a id="defaultdeletedmarker"></a>

### DefaultDeletedMarker

Value of [`Configuration.DefaultDeletedProperty`](#defaultdeletedproperty) that marks a record as deleted.

```csharp
public const string DefaultDeletedMarker = "Yes"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 97](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L97)

<a id="defaultdeletedproperty"></a>

### DefaultDeletedProperty

Property that marks a record as deleted.

```csharp
public const string DefaultDeletedProperty = "Mark As Deleted"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L92)

<a id="defaultentrypath"></a>

### DefaultEntryPath

Path within each element of the collection to the object carrying the field values.

```csharp
public const string DefaultEntryPath = "values"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L67)

<a id="defaultfilterformat"></a>

### DefaultFilterFormat

Format of the delta filter, in the quoted query language the API expects.

```csharp
public const string DefaultFilterFormat = "'{0}' > \"{1}\""
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L82)

<a id="defaultfilterparameter"></a>

### DefaultFilterParameter

Query parameter the record filter is sent under.

```csharp
public const string DefaultFilterParameter = "q"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L77)

<a id="defaultloginendpoint"></a>

### DefaultLoginEndPoint

Endpoint a session is established at.

```csharp
public const string DefaultLoginEndPoint = "/api/jwt/login"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L26)

<a id="defaultlogoutendpoint"></a>

### DefaultLogoutEndPoint

Endpoint a session is released at.

```csharp
public const string DefaultLogoutEndPoint = "/api/jwt/logout"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L31)

<a id="defaultnextlinkpath"></a>

### DefaultNextLinkPath

Path to the URL of the next page within the response.

```csharp
public const string DefaultNextLinkPath = "_links.next.0.href"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L72)

<a id="defaultoffsetproperty"></a>

### DefaultOffsetProperty

Property carrying the modification timestamp a delta run watermarks on.

```csharp
public const string DefaultOffsetProperty = "Modified Date"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L87)

<a id="defaultprojectionformat"></a>

### DefaultProjectionFormat

Format the property projection is wrapped in, which addresses the field values of a record rather than the record envelope.

```csharp
public const string DefaultProjectionFormat = "values({0})"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L57)

<a id="defaultpropertiesparameter"></a>

### DefaultPropertiesParameter

Query parameter the property projection is sent under.

```csharp
public const string DefaultPropertiesParameter = "fields"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L51)

<a id="defaultresultpath"></a>

### DefaultResultPath

Path to the collection within the response.

```csharp
public const string DefaultResultPath = "entries"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L62)

<a id="defaulttokenscheme"></a>

### DefaultTokenScheme

Scheme the session token is presented under.

```csharp
public const string DefaultTokenScheme = "AR-JWT"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Source/Configuration.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L36)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |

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

Source: [Provider.CMDB/Source/Configuration.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Source/Configuration.cs#L117)
