# PenguinConverters.Syntra.Provider.EntraID.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.EntraID.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md)  
Source: [Provider.EntraID/Source/Configuration.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L16)

Configuration settings for the Entra ID (Azure AD) source provider. Defines Microsoft Graph API connection parameters, the OData query to issue, and the levels below it whose objects are streamed instead of the objects themselves.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Remarks

The type is self-referential: [`Configuration.Children`](#children) holds further [`Configuration`](Configuration.md) instances, so a nested level carries its own property projection, query parameters and headers. Only the fields that make sense on a nested read are consulted there; credentials and [`Configuration.BaseUrl`](#baseurl) always come from the outer instance.

## Fields

| Name | Description |
|---|---|
| [DefaultBaseUrl](#defaultbaseurl) | Microsoft Graph service root used when [`Configuration.BaseUrl`](#baseurl) is not configured. |
| [DefaultEndPoint](#defaultendpoint) | Graph endpoint used when [`Configuration.EndPoint`](#endpoint) is not configured. |
| [DefaultMaxDegreeOfParallelism](#defaultmaxdegreeofparallelism) | Number of relationship endpoints read concurrently. Default: `5`. |
| [DefaultReadRetryDelaySeconds](#defaultreadretrydelayseconds) | Base delay in seconds between retries of a throttled or failed read. Default: `5`. |
| [DefaultReadRetryMaxCount](#defaultreadretrymaxcount) | Number of retries a throttled or failed read is given. Default: `1`. |

<a id="defaultbaseurl"></a>

### DefaultBaseUrl

Microsoft Graph service root used when [`Configuration.BaseUrl`](#baseurl) is not configured.

```csharp
public const string DefaultBaseUrl = "https://graph.microsoft.com/v1.0"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Source/Configuration.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L23)

<a id="defaultendpoint"></a>

### DefaultEndPoint

Graph endpoint used when [`Configuration.EndPoint`](#endpoint) is not configured.

```csharp
public const string DefaultEndPoint = "directoryObjects"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Source/Configuration.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L28)

<a id="defaultmaxdegreeofparallelism"></a>

### DefaultMaxDegreeOfParallelism

Number of relationship endpoints read concurrently. Default: `5`.

```csharp
public const int DefaultMaxDegreeOfParallelism = 5
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.EntraID/Source/Configuration.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L43)

<a id="defaultreadretrydelayseconds"></a>

### DefaultReadRetryDelaySeconds

Base delay in seconds between retries of a throttled or failed read. Default: `5`.

```csharp
public const int DefaultReadRetryDelaySeconds = 5
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.EntraID/Source/Configuration.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L38)

<a id="defaultreadretrymaxcount"></a>

### DefaultReadRetryMaxCount

Number of retries a throttled or failed read is given. Default: `1`.

```csharp
public const int DefaultReadRetryMaxCount = 1
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.EntraID/Source/Configuration.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L33)

## Properties

| Name | Description |
|---|---|
| [BaseUrl](#baseurl) | Gets or sets the Microsoft Graph service root, which selects the API version. Defaults to `https://graph.microsoft.com/v1.0`; set it to the `/beta` root to reach endpoints that have not reached general availability. |
| [Children](#children) | Gets or sets the levels read for each object of [`Configuration.EndPoint`](#endpoint). When it is set, the objects of those levels are streamed and the objects of the endpoint are not. |
| [ClientId](#clientid) | Gets or sets the application (client) identifier for the Graph API service principal. Leaving it unset falls back to the ambient identity of the host, which is the managed identity when running in Azure. |
| [ClientSecret](#clientsecret) | Gets or sets the client secret credential for the Graph API service principal. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [Delta](#delta) | Gets or sets a value indicating whether delta synchronization is enabled. When `true` the `delta` segment is appended to [`Configuration.EndPoint`](#endpoint) and the delta token of the previous run, if any, scopes the query to what has changed since. Defaults to `false`. |
| [EndPoint](#endpoint) | Gets or sets the Microsoft Graph API endpoint path relative to [`Configuration.BaseUrl`](#baseurl) (for example `users`, `groups`, `auditLogs/directoryAudits`). Defaults to `directoryObjects` on a level that names no [`Configuration.Property`](#property). |
| [HttpHeaders](#httpheaders) | Gets or sets additional HTTP request headers. Advanced queries need `ConsistencyLevel: eventual` here. |
| [MaxDegreeOfParallelism](#maxdegreeofparallelism) | Gets or sets the number of relationship endpoints read concurrently during a full pass. Defaults to `5`. |
| [Parameters](#parameters) | Gets or sets the OData query parameters sent with the request, such as `$filter` or `$count`. `$select` and `$deltatoken` are added by the provider. |
| [Properties](#properties) | Gets or sets what the objects of this level declare: values added to each object and handed to the level below, which sees nothing of an object except what is declared here. |
| [PropertiesToIgnore](#propertiestoignore) | Gets or sets the properties to withhold from `$select` when the projection is derived from the properties the consumer requested. Ignored when [`Configuration.PropertiesToLoad`](#propertiestoload) is set. |
| [PropertiesToLoad](#propertiestoload) | Gets or sets the properties to project through `$select`. When unset, what the level loads follows from what refers to it - the properties the consumer asks for on the level that is streamed, and what [`Configuration.Properties`](#properties) and the children are made from on the level above - less [`Configuration.PropertiesToIgnore`](#propertiestoignore). |
| [Property](#property) | Gets or sets the property of the object above this level whose values are the objects of this level, such as `members@delta` on a delta response. No request is made. Consulted on a child, and takes the place of [`Configuration.EndPoint`](#endpoint) there. |
| [ReadRetryDelaySeconds](#readretrydelayseconds) | Gets or sets the base delay in seconds between retries. The retry handler backs off exponentially from it, and a `Retry-After` header overrides it. Defaults to `5`. |
| [ReadRetryMaxCount](#readretrymaxcount) | Gets or sets the number of retries a throttled or failed read is given. Projected onto the Kiota retry handler, which honours the `Retry-After` header Graph sends with an HTTP 429. Defaults to `1`. |
| [TenantId](#tenantid) | Gets or sets the Azure AD tenant identifier. |

<a id="baseurl"></a>

### BaseUrl

Gets or sets the Microsoft Graph service root, which selects the API version. Defaults to `https://graph.microsoft.com/v1.0`; set it to the `/beta` root to reach endpoints that have not reached general availability.

```csharp
public string BaseUrl { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

https://graph.microsoft.com/beta

Source: [Provider.EntraID/Source/Configuration.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L55)

<a id="children"></a>

### Children

Gets or sets the levels read for each object of [`Configuration.EndPoint`](#endpoint). When it is set, the objects of those levels are streamed and the objects of the endpoint are not.

```csharp
public Configuration[]? Children { get; set; }
```

**Type:** [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.EntraID.Source.Configuration")[]?

**Remarks**

A child is either requested - [`Configuration.EndPoint`](#endpoint) names its address relative to [`Configuration.BaseUrl`](#baseurl), such as `groups/<%objectId%>/members` - or read from the object above it, when [`Configuration.Property`](#property) names the property carrying it. Only the second form reports single additions and removals on a delta pass.

**Example**

\[ { EndPoint: "groups/&lt;%id%&gt;/members", Property: members } \]

Source: [Provider.EntraID/Source/Configuration.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L119)

<a id="clientid"></a>

### ClientId

Gets or sets the application (client) identifier for the Graph API service principal. Leaving it unset falls back to the ambient identity of the host, which is the managed identity when running in Azure.

```csharp
public string? ClientId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"00000000-0000-0000-0000-000000000000"

Source: [Provider.EntraID/Source/Configuration.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L69)

<a id="clientsecret"></a>

### ClientSecret

Gets or sets the client secret credential for the Graph API service principal. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ClientSecret { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.EntraID/Source/Configuration.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L76)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether delta synchronization is enabled. When `true` the `delta` segment is appended to [`Configuration.EndPoint`](#endpoint) and the delta token of the previous run, if any, scopes the query to what has changed since. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.EntraID/Source/Configuration.cs line 93](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L93)

<a id="endpoint"></a>

### EndPoint

Gets or sets the Microsoft Graph API endpoint path relative to [`Configuration.BaseUrl`](#baseurl) (for example `users`, `groups`, `auditLogs/directoryAudits`). Defaults to `directoryObjects` on a level that names no [`Configuration.Property`](#property).

```csharp
public string? EndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

users

Source: [Provider.EntraID/Source/Configuration.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L84)

<a id="httpheaders"></a>

### HttpHeaders

Gets or sets additional HTTP request headers. Advanced queries need `ConsistencyLevel: eventual` here.

```csharp
public SortedList<string, string>? HttpHeaders { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

{ ConsistencyLevel: eventual }

Source: [Provider.EntraID/Source/Configuration.cs line 159](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L159)

<a id="maxdegreeofparallelism"></a>

### MaxDegreeOfParallelism

Gets or sets the number of relationship endpoints read concurrently during a full pass. Defaults to `5`.

```csharp
public int MaxDegreeOfParallelism { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

8

Source: [Provider.EntraID/Source/Configuration.cs line 182](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L182)

<a id="parameters"></a>

### Parameters

Gets or sets the OData query parameters sent with the request, such as `$filter` or `$count`. `$select` and `$deltatoken` are added by the provider.

```csharp
public SortedList<string, object>? Parameters { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Example**

{ $filter: "accountEnabled eq true", $count: true }

Source: [Provider.EntraID/Source/Configuration.cs line 152](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L152)

<a id="properties"></a>

### Properties

Gets or sets what the objects of this level declare: values added to each object and handed to the level below, which sees nothing of an object except what is declared here.

```csharp
public SortedList<string, object>? Properties { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Remarks**

A value written as `<%property%>` is that property of the object, a value the level above declared, or a setting of the connector written as `<%Source:Name%>`, such as `<%Source:TenantId%>`. A text with placeholders in it is composed from them. Any other value is a constant.

**Example**

{ EntraUserTenantId: "&lt;%Source:TenantId%&gt;", groupId: "&lt;%id%&gt;" }

Source: [Provider.EntraID/Source/Configuration.cs line 106](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L106)

<a id="propertiestoignore"></a>

### PropertiesToIgnore

Gets or sets the properties to withhold from `$select` when the projection is derived from the properties the consumer requested. Ignored when [`Configuration.PropertiesToLoad`](#propertiestoload) is set.

```csharp
public string[]? PropertiesToIgnore { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]?

**Example**

\[ signInActivity, onPremisesExtensionAttributes \]

Source: [Provider.EntraID/Source/Configuration.cs line 145](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L145)

<a id="propertiestoload"></a>

### PropertiesToLoad

Gets or sets the properties to project through `$select`. When unset, what the level loads follows from what refers to it - the properties the consumer asks for on the level that is streamed, and what [`Configuration.Properties`](#properties) and the children are made from on the level above - less [`Configuration.PropertiesToIgnore`](#propertiestoignore).

```csharp
public string[]? PropertiesToLoad { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]?

**Example**

\[ id, displayName, mail \]

Source: [Provider.EntraID/Source/Configuration.cs line 137](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L137)

<a id="property"></a>

### Property

Gets or sets the property of the object above this level whose values are the objects of this level, such as `members@delta` on a delta response. No request is made. Consulted on a child, and takes the place of [`Configuration.EndPoint`](#endpoint) there.

```csharp
public string? Property { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

members@delta

Source: [Provider.EntraID/Source/Configuration.cs line 127](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L127)

<a id="readretrydelayseconds"></a>

### ReadRetryDelaySeconds

Gets or sets the base delay in seconds between retries. The retry handler backs off exponentially from it, and a `Retry-After` header overrides it. Defaults to `5`.

```csharp
public int ReadRetryDelaySeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

10

Source: [Provider.EntraID/Source/Configuration.cs line 175](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L175)

<a id="readretrymaxcount"></a>

### ReadRetryMaxCount

Gets or sets the number of retries a throttled or failed read is given. Projected onto the Kiota retry handler, which honours the `Retry-After` header Graph sends with an HTTP 429. Defaults to `1`.

```csharp
public int ReadRetryMaxCount { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

3

Source: [Provider.EntraID/Source/Configuration.cs line 167](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L167)

<a id="tenantid"></a>

### TenantId

Gets or sets the Azure AD tenant identifier.

```csharp
public string? TenantId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"00000000-0000-0000-0000-000000000000"

Source: [Provider.EntraID/Source/Configuration.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L61)

## Methods

| Name | Description |
|---|---|
| [AddParameter(string, object, bool)](#addparameter-system-string-system-object-system-boolean) | Adds an OData query parameter. |

<a id="addparameter-system-string-system-object-system-boolean"></a>

### AddParameter(string, object, bool)

Adds an OData query parameter.

```csharp
public void AddParameter(string key, object value, bool overwrite = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `key` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The parameter name, including its leading `$` where applicable. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") | The parameter value. |
| `overwrite` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to replace a value already configured under `key`; `false` to leave the configured value in place. Defaults to `true`. |

Source: [Provider.EntraID/Source/Configuration.cs line 197](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.EntraID/Source/Configuration.cs#L197)
