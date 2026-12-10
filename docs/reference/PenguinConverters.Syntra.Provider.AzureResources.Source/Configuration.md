# PenguinConverters.Syntra.Provider.AzureResources.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.AzureResources.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.AzureResources](../assemblies/PenguinConverters.Syntra.Provider.AzureResources.md)  
Source: [Provider.AzureResources/Source/Configuration.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L25)

Configuration for the Azure Resources source provider, which reads Azure Resource Manager.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

Azure resources are reached from the top: a management group leads to its subscriptions, a subscription to its resource groups, a resource group to its resources. That walk is [`Configuration.Children`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#children), to any depth. The identifier Azure gives an object is the path it is addressed by, so a level names its endpoint relative to the object above it: `<%id%>/resourcegroups`.

Every level answers in the same shape, so the collection path, the identity property, the paging and the API version are defaulted here for the root and for every level below it. A level states only what differs - usually its endpoint and, where the resource type asks for another one, its `api-version` under [`Configuration.Parameters`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#parameters). An endpoint that answers with a single object rather than a collection sets [`Configuration.ResultPath`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#resultpath) to an empty text.

## Fields

| Name | Description |
|---|---|
| [ApiVersionParameter](#apiversionparameter) | Query parameter carrying the API version. |
| [DefaultApiVersion](#defaultapiversion) | API version sent to a level that names none. |
| [DefaultBaseUrl](#defaultbaseurl) | Service root of Azure Resource Manager in the public cloud. |
| [DefaultIdentityProperty](#defaultidentityproperty) | Property holding the identity of an Azure object, which is also the path it is addressed by. |
| [DefaultNextLinkPath](#defaultnextlinkpath) | Path to the URL of the next page within a response. |
| [DefaultResultPath](#defaultresultpath) | Path to the collection within a response. |
| [ScopeFormat](#scopeformat) | Format of the scope a token is requested for, where `{0}` is the service root. |
| [TokenEndPointFormat](#tokenendpointformat) | Format of the endpoint a token is requested from, where `{0}` is the tenant. |

<a id="apiversionparameter"></a>

### ApiVersionParameter

Query parameter carrying the API version.

```csharp
public const string ApiVersionParameter = "api-version"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L42)

<a id="defaultapiversion"></a>

### DefaultApiVersion

API version sent to a level that names none.

```csharp
public const string DefaultApiVersion = "2020-01-01"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L37)

<a id="defaultbaseurl"></a>

### DefaultBaseUrl

Service root of Azure Resource Manager in the public cloud.

```csharp
public const string DefaultBaseUrl = "https://management.azure.com"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L32)

<a id="defaultidentityproperty"></a>

### DefaultIdentityProperty

Property holding the identity of an Azure object, which is also the path it is addressed by.

```csharp
public const string DefaultIdentityProperty = "id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L52)

<a id="defaultnextlinkpath"></a>

### DefaultNextLinkPath

Path to the URL of the next page within a response.

```csharp
public const string DefaultNextLinkPath = "nextLink"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L57)

<a id="defaultresultpath"></a>

### DefaultResultPath

Path to the collection within a response.

```csharp
public const string DefaultResultPath = "value"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L47)

<a id="scopeformat"></a>

### ScopeFormat

Format of the scope a token is requested for, where `{0}` is the service root.

```csharp
public const string ScopeFormat = "{0}/.default"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L67)

<a id="tokenendpointformat"></a>

### TokenEndPointFormat

Format of the endpoint a token is requested from, where `{0}` is the tenant.

```csharp
public const string TokenEndPointFormat = "https://login.microsoftonline.com/{0}/oauth2/v2.0/token"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.AzureResources/Source/Configuration.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L62)

## Properties

| Name | Description |
|---|---|
| [ApiVersion](#apiversion) | Gets or sets the API version sent to every level that does not name one itself. Defaults to `2020-01-01`. |
| [ClientId](#clientid) | Gets or sets the application (client) identifier. |
| [ClientSecret](#clientsecret) | Gets or sets the client secret of the application. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [TenantId](#tenantid) | Gets or sets the identifier of the Entra ID tenant the application is registered in. |

<a id="apiversion"></a>

### ApiVersion

Gets or sets the API version sent to every level that does not name one itself. Defaults to `2020-01-01`.

```csharp
public string ApiVersion { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"2022-12-01"

Source: [Provider.AzureResources/Source/Configuration.cs line 97](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L97)

<a id="clientid"></a>

### ClientId

Gets or sets the application (client) identifier.

```csharp
public string? ClientId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

00000000-0000-0000-0000-000000000000

Source: [Provider.AzureResources/Source/Configuration.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L83)

<a id="clientsecret"></a>

### ClientSecret

Gets or sets the client secret of the application. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ClientSecret { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.AzureResources/Source/Configuration.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L90)

<a id="tenantid"></a>

### TenantId

Gets or sets the identifier of the Entra ID tenant the application is registered in.

```csharp
public string? TenantId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

contoso.onmicrosoft.com

Source: [Provider.AzureResources/Source/Configuration.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L77)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Fills in whatever the configuration file left unset: the service root, the client credentials grant against the configured tenant, and the response shape of every level. |

<a id="applydefaults"></a>

### ApplyDefaults()

Fills in whatever the configuration file left unset: the service root, the client credentials grant against the configured tenant, and the response shape of every level.

```csharp
public override void ApplyDefaults()
```

Overrides: [`Configuration.ApplyDefaults`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#applydefaults)

**Remarks**

Several defaults follow from what the file states - the token scope from the service root, the token endpoint from the tenant, the API version of a level from [`Configuration.ApiVersion`](#apiversion) - so they are applied here, once the file has been read, and not when the instance is created. Every assignment is conditional and leaves a stated value alone.

Source: [Provider.AzureResources/Source/Configuration.cs line 113](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Source/Configuration.cs#L113)
