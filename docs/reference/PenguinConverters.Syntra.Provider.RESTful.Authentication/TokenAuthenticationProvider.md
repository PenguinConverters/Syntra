# PenguinConverters.Syntra.Provider.RESTful.Authentication.TokenAuthenticationProvider class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/TokenAuthenticationProvider.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/TokenAuthenticationProvider.cs#L15)

Presents a token under a configurable scheme and header.

```csharp
public sealed class TokenAuthenticationProvider : IAuthenticationProvider, IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → TokenAuthenticationProvider  
Implements: IAuthenticationProvider, [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Kiota's own bearer provider hard-codes the `Bearer` scheme and the `Authorization` header. Enough APIs name their own scheme - `AR-JWT`, `SSWS`, `Token` - or expect the token under a header of their own that the scheme is worth making configuration. An empty scheme presents the token unprefixed.

## Constructors

| Name | Description |
|---|---|
| [TokenAuthenticationProvider(IAccessTokenProvider, string, string)](#ctor-microsoft-kiota-abstractions-authentication-iaccesstokenprovider-system-string-system-string) | Initializes a new instance of the [`TokenAuthenticationProvider`](TokenAuthenticationProvider.md) class. |

<a id="ctor-microsoft-kiota-abstractions-authentication-iaccesstokenprovider-system-string-system-string"></a>

### TokenAuthenticationProvider(IAccessTokenProvider, string, string)

Initializes a new instance of the [`TokenAuthenticationProvider`](TokenAuthenticationProvider.md) class.

```csharp
public TokenAuthenticationProvider(IAccessTokenProvider accessTokenProvider, string? headerName = null, string? scheme = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `accessTokenProvider` | IAccessTokenProvider | The provider issuing the token. |
| `headerName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The header the token is attached to. |
| `scheme` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The scheme prefixing the token, or an empty value for none. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `accessTokenProvider` is `null`. |

Source: [Provider.RESTful/Authentication/TokenAuthenticationProvider.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/TokenAuthenticationProvider.cs#L36)

## Methods

| Name | Description |
|---|---|
| [AuthenticateRequestAsync(RequestInformation, Dictionary&lt;string, object&gt;, CancellationToken)](#authenticaterequestasync-microsoft-kiota-abstractions-requestinformation-system-collections-generic-dictionary-system-string-system-object-system-threading-cancellationtoken) | Authenticates the application request. |
| [Dispose()](#dispose) | Releases the token provider, which is how a negotiated session is handed back rather than left to expire on the API's own schedule. |

<a id="authenticaterequestasync-microsoft-kiota-abstractions-requestinformation-system-collections-generic-dictionary-system-string-system-object-system-threading-cancellationtoken"></a>

### AuthenticateRequestAsync(RequestInformation, Dictionary&lt;string, object&gt;, CancellationToken)

Authenticates the application request.

```csharp
public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `request` | RequestInformation | The request to authenticate. |
| `additionalAuthenticationContext` | [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;? | Additional authentication context to pass to the authentication library. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | The cancellation token for the task |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task to await for the authentication to be completed.

Implements: `IAuthenticationProvider.AuthenticateRequestAsync`

Source: [Provider.RESTful/Authentication/TokenAuthenticationProvider.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/TokenAuthenticationProvider.cs#L56)

<a id="dispose"></a>

### Dispose()

Releases the token provider, which is how a negotiated session is handed back rather than left to expire on the API's own schedule.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Provider.RESTful/Authentication/TokenAuthenticationProvider.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/TokenAuthenticationProvider.cs#L87)
