# PenguinConverters.Syntra.Provider.ServiceNow.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.ServiceNow.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ServiceNow](../assemblies/PenguinConverters.Syntra.Provider.ServiceNow.md)  
Source: [Provider.ServiceNow/Source/Configuration.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L10)

Configuration settings for the ServiceNow source provider. Defines REST API connection parameters with JWT authentication.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Properties

| Name | Description |
|---|---|
| [ClientId](#clientid) | Gets or sets the OAuth client identifier for JWT authentication. |
| [ClientSecret](#clientsecret) | Gets or sets the OAuth client secret for JWT authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [DeletedProperty](#deletedproperty) | Gets or sets the property name that indicates a record has been deleted. Used during delta synchronization to identify soft-deleted records. |
| [Endpoint](#endpoint) | Gets or sets the REST API endpoint path (e.g., "/api/now/table/sys\_user"). |
| [Host](#host) | Gets or sets the ServiceNow instance hostname (e.g., "instance.service-now.com"). |
| [Parameters](#parameters) | Gets or sets additional query parameters appended to the API request. |

<a id="clientid"></a>

### ClientId

Gets or sets the OAuth client identifier for JWT authentication.

```csharp
public string? ClientId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"00000000000000000000000000000000"

Source: [Provider.ServiceNow/Source/Configuration.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L43)

<a id="clientsecret"></a>

### ClientSecret

Gets or sets the OAuth client secret for JWT authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ClientSecret { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.ServiceNow/Source/Configuration.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L50)

<a id="deletedproperty"></a>

### DeletedProperty

Gets or sets the property name that indicates a record has been deleted. Used during delta synchronization to identify soft-deleted records.

```csharp
public string? DeletedProperty { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

sys\_deleted

Source: [Provider.ServiceNow/Source/Configuration.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L37)

<a id="endpoint"></a>

### Endpoint

Gets or sets the REST API endpoint path (e.g., "/api/now/table/sys\_user").

```csharp
public string? Endpoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

/api/now/table/sys\_user

Source: [Provider.ServiceNow/Source/Configuration.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L24)

<a id="host"></a>

### Host

Gets or sets the ServiceNow instance hostname (e.g., "instance.service-now.com").

```csharp
public string? Host { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

contoso.service-now.com

Source: [Provider.ServiceNow/Source/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L18)

<a id="parameters"></a>

### Parameters

Gets or sets additional query parameters appended to the API request.

```csharp
public string? Parameters { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"sysparm\_query=active=true&amp;sysparm\_limit=1000"

Source: [Provider.ServiceNow/Source/Configuration.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Source/Configuration.cs#L30)
