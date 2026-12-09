# PenguinConverters.Syntra.Provider.RESTful.Source.ProxySettings class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/ProxySettings.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L10)

The forward proxy requests are routed through.

```csharp
public class ProxySettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProxySettings  

## Properties

| Name | Description |
|---|---|
| [Address](#address) | Gets or sets the proxy address. Leaving it unset while [`ProxySettings.Enabled`](#enabled) is `true` routes through the proxy the host is configured with. |
| [Enabled](#enabled) | Gets or sets a value indicating whether requests are routed through a proxy. Defaults to `false`. |
| [Password](#password) | Gets or sets the password the proxy authenticates the caller by. |
| [Username](#username) | Gets or sets the username the proxy authenticates the caller by. |

<a id="address"></a>

### Address

Gets or sets the proxy address. Leaving it unset while [`ProxySettings.Enabled`](#enabled) is `true` routes through the proxy the host is configured with.

```csharp
public string? Address { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

http://proxy.contoso.com:8080

Source: [Provider.RESTful/Source/ProxySettings.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L26)

<a id="enabled"></a>

### Enabled

Gets or sets a value indicating whether requests are routed through a proxy. Defaults to `false`.

```csharp
public bool Enabled { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.RESTful/Source/ProxySettings.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L19)

<a id="password"></a>

### Password

Gets or sets the password the proxy authenticates the caller by.

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.RESTful/Source/ProxySettings.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L38)

<a id="username"></a>

### Username

Gets or sets the username the proxy authenticates the caller by.

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "svc-syntra", Protected: false }

Source: [Provider.RESTful/Source/ProxySettings.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L32)

## Methods

| Name | Description |
|---|---|
| [TryGetProxy(DiscloseSecret, out IWebProxy)](#trygetproxy-penguinconverters-syntra-provider-restful-authentication-disclosesecret-system-net-iwebproxy) | Builds the proxy these settings describe. |

<a id="trygetproxy-penguinconverters-syntra-provider-restful-authentication-disclosesecret-system-net-iwebproxy"></a>

### TryGetProxy(DiscloseSecret, out IWebProxy)

Builds the proxy these settings describe.

```csharp
public bool TryGetProxy(DiscloseSecret disclose, out IWebProxy? proxy)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `disclose` | [DiscloseSecret](../PenguinConverters.Syntra.Provider.RESTful.Authentication/DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | The delegate that discloses a configured secret. |
| `proxy` | [IWebProxy](https://learn.microsoft.com/dotnet/api/system.net.iwebproxy "System.Net.IWebProxy")? | When this method returns `true`, the proxy to route requests through. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when a proxy is configured; otherwise, `false`.

Source: [Provider.RESTful/Source/ProxySettings.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/ProxySettings.cs#L52)
