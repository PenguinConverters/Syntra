# PenguinConverters.Syntra.Provider.RESTful.Authentication.AuthenticationFactory class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/AuthenticationFactory.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/AuthenticationFactory.cs#L18)

Builds the Kiota authentication provider a configuration describes.

```csharp
public static class AuthenticationFactory
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AuthenticationFactory  

## Remarks

The modes here cover what a REST API typically asks for. An API that asks for something else - a signed request, a mutual TLS handshake, a bespoke challenge - is served by overriding `ProviderBuilder.CreateAuthenticationProvider` or by assigning its authentication factory, either of which returns an arbitrary `IAuthenticationProvider` that the same request pipeline then applies.

## Methods

| Name | Description |
|---|---|
| [Create(Configuration, DiscloseSecret, Func&lt;HttpClient&gt;, ILogger)](#create-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret-system-func-system-net-http-httpclient-microsoft-extensions-logging-ilogger) | Builds the authentication provider for a configuration. |

<a id="create-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret-system-func-system-net-http-httpclient-microsoft-extensions-logging-ilogger"></a>

### Create(Configuration, DiscloseSecret, Func&lt;HttpClient&gt;, ILogger)

Builds the authentication provider for a configuration.

```csharp
public static IAuthenticationProvider? Create(Configuration configuration, DiscloseSecret disclose, Func<HttpClient> tokenClientFactory, ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The root configuration carrying the credentials. |
| `disclose` | [DiscloseSecret](DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | The delegate that discloses a configured secret. |
| `tokenClientFactory` | [Func](https://learn.microsoft.com/dotnet/api/system.func-1 "System.Func<TResult>")&lt;[HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient "System.Net.Http.HttpClient")&gt; | Creates the client a negotiated credential is requested with. It must not be authenticated by the provider being built, which would recurse. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use for diagnostic output. |

**Returns:** IAuthenticationProvider? - The authentication provider, or `null` when the API is anonymous or the credentials the configured mode needs are missing.

Source: [Provider.RESTful/Authentication/AuthenticationFactory.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/AuthenticationFactory.cs#L36)
