# PenguinConverters.Syntra.Provider.Exchange.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Exchange.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Exchange](../assemblies/PenguinConverters.Syntra.Provider.Exchange.md)  
Source: [Provider.Exchange/Source/Configuration.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Exchange/Source/Configuration.cs#L10)

Configuration settings for the Exchange Online source provider. Defines Microsoft Graph API connection parameters for Exchange mailbox data.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Properties

| Name | Description |
|---|---|
| [ClientId](#clientid) | Gets or sets the application (client) identifier. |
| [ClientSecret](#clientsecret) | Gets or sets the client secret credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [EndPoint](#endpoint) | Gets or sets the Graph API endpoint path for Exchange data (e.g., "/users/{id}/mailFolders", "/users/{id}/messages"). |
| [TenantId](#tenantid) | Gets or sets the Azure AD tenant identifier. |

<a id="clientid"></a>

### ClientId

Gets or sets the application (client) identifier.

```csharp
public string? ClientId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"00000000-0000-0000-0000-000000000000"

Source: [Provider.Exchange/Source/Configuration.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Exchange/Source/Configuration.cs#L24)

<a id="clientsecret"></a>

### ClientSecret

Gets or sets the client secret credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ClientSecret { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.Exchange/Source/Configuration.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Exchange/Source/Configuration.cs#L31)

<a id="endpoint"></a>

### EndPoint

Gets or sets the Graph API endpoint path for Exchange data (e.g., "/users/{id}/mailFolders", "/users/{id}/messages").

```csharp
public string? EndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"/users/{id}/mailFolders"

Source: [Provider.Exchange/Source/Configuration.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Exchange/Source/Configuration.cs#L38)

<a id="tenantid"></a>

### TenantId

Gets or sets the Azure AD tenant identifier.

```csharp
public string? TenantId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"00000000-0000-0000-0000-000000000000"

Source: [Provider.Exchange/Source/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Exchange/Source/Configuration.cs#L18)
