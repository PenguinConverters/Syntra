# PenguinConverters.Syntra.Provider.RESTful.Authentication.StaticAccessTokenProvider class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/StaticAccessTokenProvider.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/StaticAccessTokenProvider.cs#L9)

Issues a token that was configured rather than negotiated, for an API whose credential is a long-lived personal or service token.

```csharp
public sealed class StaticAccessTokenProvider : IAccessTokenProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → StaticAccessTokenProvider  
Implements: IAccessTokenProvider  

## Constructors

| Name | Description |
|---|---|
| [StaticAccessTokenProvider(string, IEnumerable&lt;string&gt;)](#ctor-system-string-system-collections-generic-ienumerable-system-string) | Initializes a new instance of the [`StaticAccessTokenProvider`](StaticAccessTokenProvider.md) class. |

<a id="ctor-system-string-system-collections-generic-ienumerable-system-string"></a>

### StaticAccessTokenProvider(string, IEnumerable&lt;string&gt;)

Initializes a new instance of the [`StaticAccessTokenProvider`](StaticAccessTokenProvider.md) class.

```csharp
public StaticAccessTokenProvider(string token, IEnumerable<string>? allowedHosts = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `token` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The token to present. |
| `allowedHosts` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The hosts the token may be presented to. An empty set allows any host, which is what a configuration naming a single service root amounts to. |

Source: [Provider.RESTful/Authentication/StaticAccessTokenProvider.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/StaticAccessTokenProvider.cs#L27)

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

Source: [Provider.RESTful/Authentication/StaticAccessTokenProvider.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/StaticAccessTokenProvider.cs#L38)

## Methods

| Name | Description |
|---|---|
| [GetAuthorizationTokenAsync(Uri, Dictionary&lt;string, object&gt;, CancellationToken)](#getauthorizationtokenasync-system-uri-system-collections-generic-dictionary-system-string-system-object-system-threading-cancellationtoken) | This method is called by the `BaseBearerTokenAuthenticationProvider` class to get the access token. |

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

Source: [Provider.RESTful/Authentication/StaticAccessTokenProvider.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Authentication/StaticAccessTokenProvider.cs#L45)
