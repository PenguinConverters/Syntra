# PenguinConverters.Syntra.Provider.RESTful.Authentication.EndpointAccessTokenProvider class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs#L22)

Negotiates a token with a token or login endpoint and caches it until it expires.

```csharp
public sealed class EndpointAccessTokenProvider : IAccessTokenProvider, IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → EndpointAccessTokenProvider  
Implements: IAccessTokenProvider, [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

An OAuth 2.0 client credentials grant and a session login differ only in the fields they post and in whether the session is released afterwards, so both are served here. The token is requested once and renewed on demand: concurrent requests that arrive while a renewal is in flight wait for it rather than each opening a session of their own, which matters against an API that caps the sessions a caller may hold.

## Constructors

| Name | Description |
|---|---|
| [EndpointAccessTokenProvider(HttpClient, AuthenticationSettings, string, DiscloseSecret, ILogger, IEnumerable&lt;string&gt;)](#ctor-system-net-http-httpclient-penguinconverters-syntra-provider-restful-source-authenticationsettings-system-string-penguinconverters-syntra-provider-restful-authentication-disclosesecret-microsoft-extensions-logging-ilogger-system-collections-generic-ienumerable-system-string) | Initializes a new instance of the [`EndpointAccessTokenProvider`](EndpointAccessTokenProvider.md) class. |

<a id="ctor-system-net-http-httpclient-penguinconverters-syntra-provider-restful-source-authenticationsettings-system-string-penguinconverters-syntra-provider-restful-authentication-disclosesecret-microsoft-extensions-logging-ilogger-system-collections-generic-ienumerable-system-string"></a>

### EndpointAccessTokenProvider(HttpClient, AuthenticationSettings, string, DiscloseSecret, ILogger, IEnumerable&lt;string&gt;)

Initializes a new instance of the [`EndpointAccessTokenProvider`](EndpointAccessTokenProvider.md) class.

```csharp
public EndpointAccessTokenProvider(HttpClient httpClient, AuthenticationSettings settings, string? baseUrl, DiscloseSecret disclose, ILogger logger, IEnumerable<string>? allowedHosts = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `httpClient` | [HttpClient](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient "System.Net.Http.HttpClient") | The client the token endpoint is called with. It must not itself be authenticated by this provider, which would recurse. It is owned by this instance and disposed with it. |
| `settings` | [AuthenticationSettings](../PenguinConverters.Syntra.Provider.RESTful.Source/AuthenticationSettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationSettings") | The credentials and the endpoints they are exchanged at. |
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The service root a relative token endpoint is resolved against. |
| `disclose` | [DiscloseSecret](DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | The delegate that discloses a configured secret. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use for diagnostic output. |
| `allowedHosts` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The hosts the token may be presented to. An empty set allows any host. |

Source: [Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs#L55)

## Properties

| Name | Description |
|---|---|
| [AllowedHostsValidator](#allowedhostsvalidator) | Returns the `IAccessTokenProvider.AllowedHostsValidator` for the provider. |

<a id="allowedhostsvalidator"></a>

### AllowedHostsValidator

Returns the `IAccessTokenProvider.AllowedHostsValidator` for the provider.

```csharp
public AllowedHostsValidator AllowedHostsValidator { get; }
```

**Type:** AllowedHostsValidator

Implements: `IAccessTokenProvider.AllowedHostsValidator`

Source: [Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs#L77)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. |
| [GetAuthorizationTokenAsync(Uri, Dictionary&lt;string, object&gt;, CancellationToken)](#getauthorizationtokenasync-system-uri-system-collections-generic-dictionary-system-string-system-object-system-threading-cancellationtoken) | This method is called by the `BaseBearerTokenAuthenticationProvider` class to get the access token. |

<a id="dispose"></a>

### Dispose()

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs line 323](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs#L323)

<a id="getauthorizationtokenasync-system-uri-system-collections-generic-dictionary-system-string-system-object-system-threading-cancellationtoken"></a>

### GetAuthorizationTokenAsync(Uri, Dictionary&lt;string, object&gt;, CancellationToken)

This method is called by the `BaseBearerTokenAuthenticationProvider` class to get the access token.

```csharp
public Task<string> GetAuthorizationTokenAsync(Uri uri, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `uri` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri "System.Uri") | The target URI to get an access token for. |
| `additionalAuthenticationContext` | [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;? | Additional authentication context to pass to the authentication library. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | The cancellation token for the task |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - A Task that holds the access token to use for the request.

Implements: `IAccessTokenProvider.GetAuthorizationTokenAsync`

Source: [Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/EndpointAccessTokenProvider.cs#L84)
