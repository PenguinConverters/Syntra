# PenguinConverters.Syntra.Provider.RESTful.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/Configuration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L20)

Describes one REST endpoint: where it is, how it is authenticated, how its response is shaped and how it is continued past the first page.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  
Derived: [PenguinConverters.Syntra.Provider.AzureResources.Source.Configuration](../PenguinConverters.Syntra.Provider.AzureResources.Source/Configuration.md), [PenguinConverters.Syntra.Provider.CMDB.Source.Configuration](../PenguinConverters.Syntra.Provider.CMDB.Source/Configuration.md), [PenguinConverters.Syntra.Provider.Ciphersuite.Source.Configuration](../PenguinConverters.Syntra.Provider.Ciphersuite.Source/Configuration.md), [PenguinConverters.Syntra.Provider.Infoblox.Source.Configuration](../PenguinConverters.Syntra.Provider.Infoblox.Source/Configuration.md), [PenguinConverters.Syntra.Provider.Tenable.Source.Configuration](../PenguinConverters.Syntra.Provider.Tenable.Source/Configuration.md), [PenguinConverters.Syntra.Provider.Tufin.Source.Configuration](../PenguinConverters.Syntra.Provider.Tufin.Source/Configuration.md)  

## Remarks

The type is self-referential through [`Configuration.Children`](#children), so an endpoint whose objects are only the keys to a second endpoint - policies behind devices, members behind groups - is expressed without code. A child carries its own endpoint, parameters and result shape; the connection settings, credentials and base URL always come from the root.

A connector for a specific API derives from this type and sets its defaults in the constructor, so that a configuration file carries only what actually varies per installation.

## Fields

| Name | Description |
|---|---|
| [DefaultConnectTimeoutSeconds](#defaultconnecttimeoutseconds) | Seconds a connection attempt is given when none is configured. |
| [DefaultDeletedValue](#defaultdeletedvalue) | Value that marks an object as deleted when none is configured. |
| [DefaultFilterCombineFormat](#defaultfiltercombineformat) | Format a delta filter is combined with an already configured filter by, where `{0}` is the configured filter and `{1}` is the delta filter. |
| [DefaultHttpMethod](#defaulthttpmethod) | HTTP method used when none is configured. |
| [DefaultMaxConnectionsPerServer](#defaultmaxconnectionsperserver) | Connections opened per server when none is configured. |
| [DefaultMaxDegreeOfParallelism](#defaultmaxdegreeofparallelism) | Child endpoints read concurrently when no degree of parallelism is configured. |
| [DefaultMediaType](#defaultmediatype) | Media type requested and sent when none is configured. |
| [DefaultOffsetFormat](#defaultoffsetformat) | Format a delta watermark is rendered with when none is configured. |
| [DefaultPooledConnectionLifetimeSeconds](#defaultpooledconnectionlifetimeseconds) | Seconds a pooled connection is kept when none is configured. |
| [DefaultPropertiesFormat](#defaultpropertiesformat) | Format the projected property names are wrapped in when none is configured, which passes the joined list through unchanged. |
| [DefaultPropertiesSeparator](#defaultpropertiesseparator) | Separator joining the projected property names when none is configured. |
| [DefaultReadRetryDelaySeconds](#defaultreadretrydelayseconds) | Base delay in seconds between retries when none is configured. |
| [DefaultReadRetryMaxCount](#defaultreadretrymaxcount) | Retries a failed read is given when none is configured. |
| [DefaultRequestTimeoutSeconds](#defaultrequesttimeoutseconds) | Seconds a whole request is given when none is configured. It bounds the retries the pipeline performs as well as the request itself. |
| [PlaceholderPrefix](#placeholderprefix) | Opening delimiter of a placeholder resolved against the parent object. |
| [PlaceholderSuffix](#placeholdersuffix) | Closing delimiter of a placeholder resolved against the parent object. |

<a id="defaultconnecttimeoutseconds"></a>

### DefaultConnectTimeoutSeconds

Seconds a connection attempt is given when none is configured.

```csharp
public const int DefaultConnectTimeoutSeconds = 120
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L79)

<a id="defaultdeletedvalue"></a>

### DefaultDeletedValue

Value that marks an object as deleted when none is configured.

```csharp
public const string DefaultDeletedValue = "true"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L59)

<a id="defaultfiltercombineformat"></a>

### DefaultFilterCombineFormat

Format a delta filter is combined with an already configured filter by, where `{0}` is the configured filter and `{1}` is the delta filter.

```csharp
public const string DefaultFilterCombineFormat = "({0}) AND {1}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L49)

<a id="defaulthttpmethod"></a>

### DefaultHttpMethod

HTTP method used when none is configured.

```csharp
public const string DefaultHttpMethod = "GET"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L27)

<a id="defaultmaxconnectionsperserver"></a>

### DefaultMaxConnectionsPerServer

Connections opened per server when none is configured.

```csharp
public const int DefaultMaxConnectionsPerServer = 10
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L90)

<a id="defaultmaxdegreeofparallelism"></a>

### DefaultMaxDegreeOfParallelism

Child endpoints read concurrently when no degree of parallelism is configured.

```csharp
public const int DefaultMaxDegreeOfParallelism = 5
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L74)

<a id="defaultmediatype"></a>

### DefaultMediaType

Media type requested and sent when none is configured.

```csharp
public const string DefaultMediaType = "application/json"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L32)

<a id="defaultoffsetformat"></a>

### DefaultOffsetFormat

Format a delta watermark is rendered with when none is configured.

```csharp
public const string DefaultOffsetFormat = "yyyy-MM-ddTHH:mm:ss.fffZ"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L54)

<a id="defaultpooledconnectionlifetimeseconds"></a>

### DefaultPooledConnectionLifetimeSeconds

Seconds a pooled connection is kept when none is configured.

```csharp
public const int DefaultPooledConnectionLifetimeSeconds = 120
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L95)

<a id="defaultpropertiesformat"></a>

### DefaultPropertiesFormat

Format the projected property names are wrapped in when none is configured, which passes the joined list through unchanged.

```csharp
public const string DefaultPropertiesFormat = "{0}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L43)

<a id="defaultpropertiesseparator"></a>

### DefaultPropertiesSeparator

Separator joining the projected property names when none is configured.

```csharp
public const string DefaultPropertiesSeparator = ","
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L37)

<a id="defaultreadretrydelayseconds"></a>

### DefaultReadRetryDelaySeconds

Base delay in seconds between retries when none is configured.

```csharp
public const int DefaultReadRetryDelaySeconds = 5
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L69)

<a id="defaultreadretrymaxcount"></a>

### DefaultReadRetryMaxCount

Retries a failed read is given when none is configured.

```csharp
public const int DefaultReadRetryMaxCount = 3
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L64)

<a id="defaultrequesttimeoutseconds"></a>

### DefaultRequestTimeoutSeconds

Seconds a whole request is given when none is configured. It bounds the retries the pipeline performs as well as the request itself.

```csharp
public const int DefaultRequestTimeoutSeconds = 600
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/Configuration.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L85)

<a id="placeholderprefix"></a>

### PlaceholderPrefix

Opening delimiter of a placeholder resolved against the parent object.

```csharp
public const string PlaceholderPrefix = "<%"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 100](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L100)

<a id="placeholdersuffix"></a>

### PlaceholderSuffix

Closing delimiter of a placeholder resolved against the parent object.

```csharp
public const string PlaceholderSuffix = "%>"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/Configuration.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L105)

## Properties

| Name | Description |
|---|---|
| [Accept](#accept) | Gets or sets the media type requested. Defaults to `application/json`. |
| [Authentication](#authentication) | Gets or sets the credentials and the protocol they are presented with. Consulted on the root configuration only. |
| [BaseUrl](#baseurl) | Gets or sets the absolute service root, such as `https://api.example.com/v2`. It takes precedence over [`Configuration.Host`](#host). Consulted on the root configuration only. |
| [Body](#body) | Gets or sets the request body, for an API that takes its query as a posted document. It accepts the same `<%property%>` placeholders as [`Configuration.EndPoint`](#endpoint). |
| [Children](#children) | Gets or sets the levels read for each object this one returns. When it is set, the objects of the deepest level are streamed and the objects of this one are not. A child is either a request of its own, named by [`Configuration.EndPoint`](#endpoint), or a property of the object above it, named by [`Configuration.Property`](#property). |
| [ConnectTimeoutSeconds](#connecttimeoutseconds) | Gets or sets the seconds a connection attempt is given. Defaults to `120`. |
| [ContentType](#contenttype) | Gets or sets the media type of [`Configuration.Body`](#body). Defaults to `application/json`. |
| [DeletedProperty](#deletedproperty) | Gets or sets the property that marks an object as deleted. |
| [DeletedValue](#deletedvalue) | Gets or sets the value of [`Configuration.DeletedProperty`](#deletedproperty) that marks an object as deleted, compared case-insensitively. Defaults to `true`. |
| [Delta](#delta) | Gets or sets a value indicating whether only what changed since the previous run is retrieved. It needs [`Configuration.OffsetProperty`](#offsetproperty) and [`Configuration.FilterParameter`](#filterparameter) to have anything to filter on. Defaults to `false`. |
| [EndPoint](#endpoint) | Gets or sets the endpoint path relative to the service root. A placeholder written as `<%property%>` is replaced with that property of the parent object, which is how a child endpoint is addressed per parent. The value is escaped segment by segment, so an identifier that is itself a path extends the path. |
| [EntryPath](#entrypath) | Gets or sets the path within each element of the collection to the object carrying the properties, such as `values` for an API that wraps every record alongside its links. |
| [FilterCombineFormat](#filtercombineformat) | Gets or sets the format the delta filter is combined with a filter already present in [`Configuration.Parameters`](#parameters) by, where `{0}` is the configured filter and `{1}` is the delta filter. Defaults to `({0}) AND {1}`. |
| [FilterFormat](#filterformat) | Gets or sets the format of the delta filter, where `{0}` is [`Configuration.OffsetProperty`](#offsetproperty) and `{1}` is the watermark of the previous run. |
| [FilterParameter](#filterparameter) | Gets or sets the query parameter the delta filter is sent under, such as `q` or `$filter`. |
| [Host](#host) | Gets or sets the host name the service root is composed from when [`Configuration.BaseUrl`](#baseurl) is not configured. Consulted on the root configuration only. |
| [HttpHeaders](#httpheaders) | Gets or sets additional request headers. |
| [HttpMethod](#httpmethod) | Gets or sets the HTTP method the endpoint is read with. Defaults to `GET`. |
| [IdentityProperty](#identityproperty) | Gets or sets the property holding the unique identity of an object. It becomes the entity identifier and addresses the object when a child endpoint is read. |
| [MaxConnectionsPerServer](#maxconnectionsperserver) | Gets or sets the connections opened per server. Defaults to `10`. |
| [MaxDegreeOfParallelism](#maxdegreeofparallelism) | Gets or sets the child endpoints read concurrently. Defaults to `5`. |
| [OffsetFormat](#offsetformat) | Gets or sets the format the watermark is rendered with. Defaults to `yyyy-MM-ddTHH:mm:ss.fffZ`. |
| [OffsetProperty](#offsetproperty) | Gets or sets the property carrying the modification timestamp a delta run watermarks on. |
| [Pagination](#pagination) | Gets or sets how this endpoint is continued past its first page. |
| [Parameters](#parameters) | Gets or sets the query parameters sent with the request. The provider adds the property projection, the delta filter and the paging parameters to whatever is configured here. A value accepts the same `<%property%>` placeholders as [`Configuration.EndPoint`](#endpoint). |
| [PooledConnectionLifetimeSeconds](#pooledconnectionlifetimeseconds) | Gets or sets the seconds a pooled connection is kept before it is re-established, which bounds how long a stale DNS answer stays in use. Defaults to `120`. |
| [Port](#port) | Gets or sets the port the service root is composed with. Defaults to `-1`, which uses the default port of [`Configuration.Scheme`](#scheme). |
| [Properties](#properties) | Gets or sets what this level declares: values added to each of its objects and handed to every level below. A level below sees nothing of a level above except what was declared here, so this is how an endpoint further down is addressed and how a value from further up reaches the objects that are streamed. |
| [PropertiesFormat](#propertiesformat) | Gets or sets the format the joined projection is wrapped in, where `{0}` is the joined list - `values({0})` for an API that expects a function call. Defaults to `{0}`. |
| [PropertiesParameter](#propertiesparameter) | Gets or sets the query parameter the projection is sent under, such as `fields`, `_return_fields` or `$select`. Leaving it unset sends no projection, so the API returns whatever it returns by default. |
| [PropertiesSeparator](#propertiesseparator) | Gets or sets the separator the projected property names are joined with. Defaults to `,`. |
| [PropertiesToIgnore](#propertiestoignore) | Gets or sets the properties to withhold from a projection derived from what the consumer asked for. Ignored when [`Configuration.PropertiesToLoad`](#propertiestoload) is set. |
| [PropertiesToLoad](#propertiestoload) | Gets or sets the properties to project. When unset, the properties the consumer asked for are projected instead, less [`Configuration.PropertiesToIgnore`](#propertiestoignore). |
| [Property](#property) | Gets or sets the property of the object above this level whose values are the objects of this level. No request is made: the values were returned with that object. A value that is an object brings its own properties; any other value is held under the name of the property. Consulted on a child, and takes the place of [`Configuration.EndPoint`](#endpoint) there. |
| [Proxy](#proxy) | Gets or sets the forward proxy requests are routed through. Consulted on the root configuration only. |
| [ReadRetryDelaySeconds](#readretrydelayseconds) | Gets or sets the base delay in seconds between retries, which the handler backs off exponentially from. Defaults to `5`. |
| [ReadRetryMaxCount](#readretrymaxcount) | Gets or sets the retries a failed read is given. Projected onto the Kiota retry handler, which honours a `Retry-After` header. Defaults to `3`. |
| [RemoteCertificateValidation](#remotecertificatevalidation) | Gets or sets a value indicating whether the server certificate is verified. Defaults to `true`; turning it off accepts any certificate and is only defensible against an appliance with a self-signed certificate on a trusted network. Consulted on the root configuration only. |
| [RequestTimeoutSeconds](#requesttimeoutseconds) | Gets or sets the seconds a whole request is given, retries included. Defaults to `600`. |
| [ResultPath](#resultpath) | Gets or sets the path to the collection within the response, such as `entries`, `result` or `response.usable`. Leaving it unset takes the response itself, which covers an endpoint answering with a bare array and one answering with a single object. |
| [Scheme](#scheme) | Gets or sets the scheme the service root is composed with. Defaults to `https`. |

<a id="accept"></a>

### Accept

Gets or sets the media type requested. Defaults to `application/json`.

```csharp
public string Accept { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

application/json

Source: [Provider.RESTful/Source/Configuration.cs line 173](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L173)

<a id="authentication"></a>

### Authentication

Gets or sets the credentials and the protocol they are presented with. Consulted on the root configuration only.

```csharp
public AuthenticationSettings? Authentication { get; set; }
```

**Type:** [AuthenticationSettings](AuthenticationSettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationSettings")?

**Example**

{ Mode: Basic, Username: { Value: "svc-syntra", Protected: false }, Password: { Value: "&lt;ciphertext&gt;", Protected: true } }

Source: [Provider.RESTful/Source/Configuration.cs line 343](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L343)

<a id="baseurl"></a>

### BaseUrl

Gets or sets the absolute service root, such as `https://api.example.com/v2`. It takes precedence over [`Configuration.Host`](#host). Consulted on the root configuration only.

```csharp
public string? BaseUrl { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

https://api.contoso.com/v2

Source: [Provider.RESTful/Source/Configuration.cs line 116](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L116)

<a id="body"></a>

### Body

Gets or sets the request body, for an API that takes its query as a posted document. It accepts the same `<%property%>` placeholders as [`Configuration.EndPoint`](#endpoint).

```csharp
public string? Body { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"{\\"filter\\": \\"active\\", \\"limit\\": 500}"

Source: [Provider.RESTful/Source/Configuration.cs line 160](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L160)

<a id="children"></a>

### Children

Gets or sets the levels read for each object this one returns. When it is set, the objects of the deepest level are streamed and the objects of this one are not. A child is either a request of its own, named by [`Configuration.EndPoint`](#endpoint), or a property of the object above it, named by [`Configuration.Property`](#property).

```csharp
public Configuration[]? Children { get; set; }
```

**Type:** [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")[]?

**Example**

\[ { EndPoint: "devices/&lt;%id%&gt;/policies", IdentityProperty: id } \]

Source: [Provider.RESTful/Source/Configuration.cs line 271](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L271)

<a id="connecttimeoutseconds"></a>

### ConnectTimeoutSeconds

Gets or sets the seconds a connection attempt is given. Defaults to `120`.

```csharp
public int ConnectTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

60

Source: [Provider.RESTful/Source/Configuration.cs line 394](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L394)

<a id="contenttype"></a>

### ContentType

Gets or sets the media type of [`Configuration.Body`](#body). Defaults to `application/json`.

```csharp
public string ContentType { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

application/x-www-form-urlencoded

Source: [Provider.RESTful/Source/Configuration.cs line 167](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L167)

<a id="deletedproperty"></a>

### DeletedProperty

Gets or sets the property that marks an object as deleted.

```csharp
public string? DeletedProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

isDeleted

Source: [Provider.RESTful/Source/Configuration.cs line 329](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L329)

<a id="deletedvalue"></a>

### DeletedValue

Gets or sets the value of [`Configuration.DeletedProperty`](#deletedproperty) that marks an object as deleted, compared case-insensitively. Defaults to `true`.

```csharp
public string DeletedValue { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"1"

Source: [Provider.RESTful/Source/Configuration.cs line 336](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L336)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether only what changed since the previous run is retrieved. It needs [`Configuration.OffsetProperty`](#offsetproperty) and [`Configuration.FilterParameter`](#filterparameter) to have anything to filter on. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.RESTful/Source/Configuration.cs line 288](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L288)

<a id="endpoint"></a>

### EndPoint

Gets or sets the endpoint path relative to the service root. A placeholder written as `<%property%>` is replaced with that property of the parent object, which is how a child endpoint is addressed per parent. The value is escaped segment by segment, so an identifier that is itself a path extends the path.

```csharp
public string? EndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

api/v1/devices

Source: [Provider.RESTful/Source/Configuration.cs line 146](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L146)

<a id="entrypath"></a>

### EntryPath

Gets or sets the path within each element of the collection to the object carrying the properties, such as `values` for an API that wraps every record alongside its links.

```csharp
public string? EntryPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

values

Source: [Provider.RESTful/Source/Configuration.cs line 240](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L240)

<a id="filtercombineformat"></a>

### FilterCombineFormat

Gets or sets the format the delta filter is combined with a filter already present in [`Configuration.Parameters`](#parameters) by, where `{0}` is the configured filter and `{1}` is the delta filter. Defaults to `({0}) AND {1}`.

```csharp
public string FilterCombineFormat { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"({0}) and {1}"

Source: [Provider.RESTful/Source/Configuration.cs line 316](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L316)

<a id="filterformat"></a>

### FilterFormat

Gets or sets the format of the delta filter, where `{0}` is [`Configuration.OffsetProperty`](#offsetproperty) and `{1}` is the watermark of the previous run.

```csharp
public string? FilterFormat { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"{0} gt {1}"

Source: [Provider.RESTful/Source/Configuration.cs line 308](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L308)

<a id="filterparameter"></a>

### FilterParameter

Gets or sets the query parameter the delta filter is sent under, such as `q` or `$filter`.

```csharp
public string? FilterParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

$filter

Source: [Provider.RESTful/Source/Configuration.cs line 301](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L301)

<a id="host"></a>

### Host

Gets or sets the host name the service root is composed from when [`Configuration.BaseUrl`](#baseurl) is not configured. Consulted on the root configuration only.

```csharp
public string? Host { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

api.contoso.com

Source: [Provider.RESTful/Source/Configuration.cs line 123](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L123)

<a id="httpheaders"></a>

### HttpHeaders

Gets or sets additional request headers.

```csharp
public SortedList<string, string>? HttpHeaders { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

{ X-Tenant: contoso, User-Agent: Syntra }

Source: [Provider.RESTful/Source/Configuration.cs line 187](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L187)

<a id="httpmethod"></a>

### HttpMethod

Gets or sets the HTTP method the endpoint is read with. Defaults to `GET`.

```csharp
public string HttpMethod { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

POST

Source: [Provider.RESTful/Source/Configuration.cs line 153](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L153)

<a id="identityproperty"></a>

### IdentityProperty

Gets or sets the property holding the unique identity of an object. It becomes the entity identifier and addresses the object when a child endpoint is read.

```csharp
public string? IdentityProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

id

Source: [Provider.RESTful/Source/Configuration.cs line 247](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L247)

<a id="maxconnectionsperserver"></a>

### MaxConnectionsPerServer

Gets or sets the connections opened per server. Defaults to `10`.

```csharp
public int MaxConnectionsPerServer { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

20

Source: [Provider.RESTful/Source/Configuration.cs line 408](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L408)

<a id="maxdegreeofparallelism"></a>

### MaxDegreeOfParallelism

Gets or sets the child endpoints read concurrently. Defaults to `5`.

```csharp
public int MaxDegreeOfParallelism { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

10

Source: [Provider.RESTful/Source/Configuration.cs line 387](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L387)

<a id="offsetformat"></a>

### OffsetFormat

Gets or sets the format the watermark is rendered with. Defaults to `yyyy-MM-ddTHH:mm:ss.fffZ`.

```csharp
public string OffsetFormat { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

yyyy-MM-ddTHH:mm:ssZ

Source: [Provider.RESTful/Source/Configuration.cs line 323](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L323)

<a id="offsetproperty"></a>

### OffsetProperty

Gets or sets the property carrying the modification timestamp a delta run watermarks on.

```csharp
public string? OffsetProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

lastModifiedDateTime

Source: [Provider.RESTful/Source/Configuration.cs line 294](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L294)

<a id="pagination"></a>

### Pagination

Gets or sets how this endpoint is continued past its first page.

```csharp
public PaginationSettings? Pagination { get; set; }
```

**Type:** [PaginationSettings](PaginationSettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.PaginationSettings")?

**Example**

{ Mode: NextLink, NextLinkPath: "@odata.nextLink" }

Source: [Provider.RESTful/Source/Configuration.cs line 349](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L349)

<a id="parameters"></a>

### Parameters

Gets or sets the query parameters sent with the request. The provider adds the property projection, the delta filter and the paging parameters to whatever is configured here. A value accepts the same `<%property%>` placeholders as [`Configuration.EndPoint`](#endpoint).

```csharp
public SortedList<string, object>? Parameters { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Example**

{ "api-version": "2023-01-01", status: active }

Source: [Provider.RESTful/Source/Configuration.cs line 181](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L181)

<a id="pooledconnectionlifetimeseconds"></a>

### PooledConnectionLifetimeSeconds

Gets or sets the seconds a pooled connection is kept before it is re-established, which bounds how long a stale DNS answer stays in use. Defaults to `120`.

```csharp
public int PooledConnectionLifetimeSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

300

Source: [Provider.RESTful/Source/Configuration.cs line 416](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L416)

<a id="port"></a>

### Port

Gets or sets the port the service root is composed with. Defaults to `-1`, which uses the default port of [`Configuration.Scheme`](#scheme).

```csharp
public int Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

8443

Source: [Provider.RESTful/Source/Configuration.cs line 137](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L137)

<a id="properties"></a>

### Properties

Gets or sets what this level declares: values added to each of its objects and handed to every level below. A level below sees nothing of a level above except what was declared here, so this is how an endpoint further down is addressed and how a value from further up reaches the objects that are streamed.

```csharp
public SortedList<string, object>? Properties { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Remarks**

A value written as `<%property%>` is that property of the object, or a value a level above declared, or a setting of the connector written as `<%Source:Name%>`. A text with placeholders in it is composed from them. Any other value is a constant.

**Example**

{ deviceId: "&lt;%id%&gt;", tenant: "&lt;%Source:Host%&gt;" }

Source: [Provider.RESTful/Source/Configuration.cs line 262](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L262)

<a id="propertiesformat"></a>

### PropertiesFormat

Gets or sets the format the joined projection is wrapped in, where `{0}` is the joined list - `values({0})` for an API that expects a function call. Defaults to `{0}`.

```csharp
public string PropertiesFormat { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"values({0})"

Source: [Provider.RESTful/Source/Configuration.cs line 217](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L217)

<a id="propertiesparameter"></a>

### PropertiesParameter

Gets or sets the query parameter the projection is sent under, such as `fields`, `_return_fields` or `$select`. Leaving it unset sends no projection, so the API returns whatever it returns by default.

```csharp
public string? PropertiesParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

fields

Source: [Provider.RESTful/Source/Configuration.cs line 209](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L209)

<a id="propertiesseparator"></a>

### PropertiesSeparator

Gets or sets the separator the projected property names are joined with. Defaults to `,`.

```csharp
public string PropertiesSeparator { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

";"

Source: [Provider.RESTful/Source/Configuration.cs line 224](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L224)

<a id="propertiestoignore"></a>

### PropertiesToIgnore

Gets or sets the properties to withhold from a projection derived from what the consumer asked for. Ignored when [`Configuration.PropertiesToLoad`](#propertiestoload) is set.

```csharp
public string[]? PropertiesToIgnore { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]?

**Example**

\[ links, thumbnail \]

Source: [Provider.RESTful/Source/Configuration.cs line 201](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L201)

<a id="propertiestoload"></a>

### PropertiesToLoad

Gets or sets the properties to project. When unset, the properties the consumer asked for are projected instead, less [`Configuration.PropertiesToIgnore`](#propertiestoignore).

```csharp
public string[]? PropertiesToLoad { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]?

**Example**

\[ id, name, mail \]

Source: [Provider.RESTful/Source/Configuration.cs line 194](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L194)

<a id="property"></a>

### Property

Gets or sets the property of the object above this level whose values are the objects of this level. No request is made: the values were returned with that object. A value that is an object brings its own properties; any other value is held under the name of the property. Consulted on a child, and takes the place of [`Configuration.EndPoint`](#endpoint) there.

```csharp
public string? Property { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

members

Source: [Provider.RESTful/Source/Configuration.cs line 280](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L280)

<a id="proxy"></a>

### Proxy

Gets or sets the forward proxy requests are routed through. Consulted on the root configuration only.

```csharp
public ProxySettings? Proxy { get; set; }
```

**Type:** [ProxySettings](ProxySettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.ProxySettings")?

**Example**

{ Enabled: true, Address: "http://proxy.contoso.com:8080" }

Source: [Provider.RESTful/Source/Configuration.cs line 356](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L356)

<a id="readretrydelayseconds"></a>

### ReadRetryDelaySeconds

Gets or sets the base delay in seconds between retries, which the handler backs off exponentially from. Defaults to `5`.

```csharp
public int ReadRetryDelaySeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

10

Source: [Provider.RESTful/Source/Configuration.cs line 380](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L380)

<a id="readretrymaxcount"></a>

### ReadRetryMaxCount

Gets or sets the retries a failed read is given. Projected onto the Kiota retry handler, which honours a `Retry-After` header. Defaults to `3`.

```csharp
public int ReadRetryMaxCount { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

5

Source: [Provider.RESTful/Source/Configuration.cs line 373](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L373)

<a id="remotecertificatevalidation"></a>

### RemoteCertificateValidation

Gets or sets a value indicating whether the server certificate is verified. Defaults to `true`; turning it off accepts any certificate and is only defensible against an appliance with a self-signed certificate on a trusted network. Consulted on the root configuration only.

```csharp
public bool RemoteCertificateValidation { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.RESTful/Source/Configuration.cs line 365](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L365)

<a id="requesttimeoutseconds"></a>

### RequestTimeoutSeconds

Gets or sets the seconds a whole request is given, retries included. Defaults to `600`.

```csharp
public int RequestTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

900

Source: [Provider.RESTful/Source/Configuration.cs line 401](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L401)

<a id="resultpath"></a>

### ResultPath

Gets or sets the path to the collection within the response, such as `entries`, `result` or `response.usable`. Leaving it unset takes the response itself, which covers an endpoint answering with a bare array and one answering with a single object.

```csharp
public string? ResultPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

entries

Source: [Provider.RESTful/Source/Configuration.cs line 233](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L233)

<a id="scheme"></a>

### Scheme

Gets or sets the scheme the service root is composed with. Defaults to `https`.

```csharp
public string Scheme { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

https

Source: [Provider.RESTful/Source/Configuration.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L130)

## Methods

| Name | Description |
|---|---|
| [AddHttpHeader(string, string, bool)](#addhttpheader-system-string-system-string-system-boolean) | Adds a request header. |
| [AddParameter(string, object, bool)](#addparameter-system-string-system-object-system-boolean) | Adds a query parameter. |
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |
| [Bind(PlaceholderResolver)](#bind-penguinconverters-syntra-core-mapping-placeholderresolver) | Returns this endpoint addressed for one object of the level above: the placeholders in [`Configuration.EndPoint`](#endpoint), [`Configuration.Parameters`](#parameters), [`Configuration.HttpHeaders`](#httpheaders) and [`Configuration.Body`](#body) are filled with what the levels above declared. |
| [Bind(PlaceholderResolver, bool)](#bind-penguinconverters-syntra-core-mapping-placeholderresolver-system-boolean) | Returns this endpoint with its placeholders filled, optionally leaving those that cannot be resolved as written. |
| [GetBaseUrl()](#getbaseurl) | Returns the service root this configuration addresses, composed from [`Configuration.BaseUrl`](#baseurl) or from [`Configuration.Host`](#host), [`Configuration.Scheme`](#scheme) and [`Configuration.Port`](#port). |
| [GetHttpMethod()](#gethttpmethod) | Returns the HTTP method named by [`Configuration.HttpMethod`](#httpmethod). |

<a id="addhttpheader-system-string-system-string-system-boolean"></a>

### AddHttpHeader(string, string, bool)

Adds a request header.

```csharp
public void AddHttpHeader(string key, string value, bool overwrite = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The header name. |
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The header value. |
| `overwrite` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to replace a value already configured under `key`; `false` to leave the configured value in place. Defaults to `true`. |

Source: [Provider.RESTful/Source/Configuration.cs line 576](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L576)

<a id="addparameter-system-string-system-object-system-boolean"></a>

### AddParameter(string, object, bool)

Adds a query parameter.

```csharp
public void AddParameter(string key, object value, bool overwrite = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The parameter name. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") | The parameter value. |
| `overwrite` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to replace a value already configured under `key`; `false` to leave the configured value in place. Defaults to `true`. |

Source: [Provider.RESTful/Source/Configuration.cs line 551](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L551)

<a id="applydefaults"></a>

### ApplyDefaults()

Re-applies this connector's defaults after a configuration file has been deserialized over it.

```csharp
public virtual void ApplyDefaults()
```

**Remarks**

A deserializer fills an object it is given rather than merging into one, so a nested section a configuration file mentions arrives whole and replaces what the constructor put there. A file naming nothing but a username and a password under [`Configuration.Authentication`](#authentication) would therefore also silently discard the authentication mode the connector defaults to, and its requests would go out anonymous.

A derived configuration overrides this to restore the defaults of any nested section it sets, filling in only what is still unset so that a configured value always wins. It runs once, after deserialization, whichever serializer the host uses.

Source: [Provider.RESTful/Source/Configuration.cs line 438](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L438)

<a id="bind-penguinconverters-syntra-core-mapping-placeholderresolver"></a>

### Bind(PlaceholderResolver)

Returns this endpoint addressed for one object of the level above: the placeholders in [`Configuration.EndPoint`](#endpoint), [`Configuration.Parameters`](#parameters), [`Configuration.HttpHeaders`](#httpheaders) and [`Configuration.Body`](#body) are filled with what the levels above declared.

```csharp
public Configuration Bind(PlaceholderResolver resolve)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `resolve` | [PlaceholderResolver](../PenguinConverters.Syntra.Core.Mapping/PlaceholderResolver.md "PenguinConverters.Syntra.Core.Mapping.PlaceholderResolver") | Resolves a placeholder name against what is in scope. |

**Returns:** [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") - The addressed endpoint, or this instance when it carries no placeholder.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when a placeholder names nothing a level above declared. |

**Remarks**

A value put into [`Configuration.EndPoint`](#endpoint) is escaped segment by segment, so an identifier that is itself a path - `/subscriptions/…/resourceGroups/…` - extends the path it is put into. A value put into [`Configuration.Body`](#body) is escaped for a JSON string. The endpoint itself is left as configured, because it is addressed again for every object. A placeholder that calls a function of the connector is left as written for the connector.

Source: [Provider.RESTful/Source/Configuration.cs line 459](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L459)

<a id="bind-penguinconverters-syntra-core-mapping-placeholderresolver-system-boolean"></a>

### Bind(PlaceholderResolver, bool)

Returns this endpoint with its placeholders filled, optionally leaving those that cannot be resolved as written.

```csharp
public Configuration Bind(PlaceholderResolver resolve, bool strict)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `resolve` | [PlaceholderResolver](../PenguinConverters.Syntra.Core.Mapping/PlaceholderResolver.md "PenguinConverters.Syntra.Core.Mapping.PlaceholderResolver") | Resolves a placeholder name against what is in scope. |
| `strict` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to fail on a placeholder that cannot be resolved; `false` to leave it as written, which is how the root level hands it to the connector. |

**Returns:** [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") - The addressed endpoint, or this instance when it carries no placeholder.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when `strict` is set and a placeholder cannot be resolved. |

Source: [Provider.RESTful/Source/Configuration.cs line 477](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L477)

<a id="getbaseurl"></a>

### GetBaseUrl()

Returns the service root this configuration addresses, composed from [`Configuration.BaseUrl`](#baseurl) or from [`Configuration.Host`](#host), [`Configuration.Scheme`](#scheme) and [`Configuration.Port`](#port).

```csharp
public string? GetBaseUrl()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The service root without a trailing slash, or `null` when neither is configured.

Source: [Provider.RESTful/Source/Configuration.cs line 600](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L600)

<a id="gethttpmethod"></a>

### GetHttpMethod()

Returns the HTTP method named by [`Configuration.HttpMethod`](#httpmethod).

```csharp
public HttpMethod GetHttpMethod()
```

**Returns:** [HttpMethod](https://learn.microsoft.com/dotnet/api/system.net.http.httpmethod "System.Net.Http.HttpMethod") - The method, falling back to [`HttpMethod.Get`](https://learn.microsoft.com/dotnet/api/system.net.http.httpmethod.get) when the configured name does not name one.

Source: [Provider.RESTful/Source/Configuration.cs line 629](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/Configuration.cs#L629)
