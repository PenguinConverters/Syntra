# PenguinConverters.Syntra.Provider.RESTful.Authentication.AuthenticationHandler class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/AuthenticationHandler.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/AuthenticationHandler.cs#L21)

Applies a Kiota authentication provider to every request leaving the pipeline.

```csharp
public sealed class AuthenticationHandler : DelegatingHandler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler "System.Net.Http.HttpMessageHandler") → [DelegatingHandler](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler "System.Net.Http.DelegatingHandler") → AuthenticationHandler  
Implements: [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Kiota ships an authorization handler of its own, but it accepts only a `BaseBearerTokenAuthenticationProvider`. A REST connector has to present Basic credentials and API keys as readily as bearer tokens, so this handler works against the `IAuthenticationProvider` interface instead and any provider will do - including one a derived connector writes itself.

Authentication is applied per request rather than once per client, so a token that expires mid-retrieval is renewed by its provider on the next request instead of failing the run, and a request the pipeline retries carries a freshly issued credential.

## Constructors

| Name | Description |
|---|---|
| [AuthenticationHandler(IAuthenticationProvider)](#ctor-microsoft-kiota-abstractions-authentication-iauthenticationprovider) | Initializes a new instance of the [`AuthenticationHandler`](AuthenticationHandler.md) class. |

<a id="ctor-microsoft-kiota-abstractions-authentication-iauthenticationprovider"></a>

### AuthenticationHandler(IAuthenticationProvider)

Initializes a new instance of the [`AuthenticationHandler`](AuthenticationHandler.md) class.

```csharp
public AuthenticationHandler(IAuthenticationProvider authenticationProvider)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `authenticationProvider` | IAuthenticationProvider | The provider that authenticates each request. |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `authenticationProvider` is `null`. |

Source: [Provider.RESTful/Authentication/AuthenticationHandler.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/AuthenticationHandler.cs#L38)

## Methods

| Name | Description |
|---|---|
| [SendAsync(HttpRequestMessage, CancellationToken)](#sendasync-system-net-http-httprequestmessage-system-threading-cancellationtoken) | Sends an HTTP request to the inner handler to send to the server as an asynchronous operation. |

<a id="sendasync-system-net-http-httprequestmessage-system-threading-cancellationtoken"></a>

### SendAsync(HttpRequestMessage, CancellationToken)

Sends an HTTP request to the inner handler to send to the server as an asynchronous operation.

```csharp
protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `request` | [HttpRequestMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httprequestmessage "System.Net.Http.HttpRequestMessage") | The HTTP request message to send to the server. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A cancellation token to cancel operation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[HttpResponseMessage](https://learn.microsoft.com/dotnet/api/system.net.http.httpresponsemessage "System.Net.Http.HttpResponseMessage")&gt; - The task object representing the asynchronous operation.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | The `request` was `null`. |
| [OperationCanceledException](https://learn.microsoft.com/dotnet/api/system.operationcanceledexception "System.OperationCanceledException") | The cancellation token was canceled. This exception is stored into the returned task. |

Overrides: [`DelegatingHandler.SendAsync`](https://learn.microsoft.com/dotnet/api/system.net.http.delegatinghandler.sendasync)

Source: [Provider.RESTful/Authentication/AuthenticationHandler.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/AuthenticationHandler.cs#L49)
