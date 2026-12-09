# PenguinConverters.Syntra.Api.Endpoints.ApiExceptionHandler class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/ApiExceptionHandler.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ApiExceptionHandler.cs#L10)

Answers an exception that was raised outside the work of an address - while the caller is authenticated, or in any other part of the request before or after it - in the same format, and with the same logging, as a failure of the work itself.

```csharp
public sealed class ApiExceptionHandler : IExceptionHandler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ApiExceptionHandler  
Implements: [IExceptionHandler](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics.iexceptionhandler "Microsoft.AspNetCore.Diagnostics.IExceptionHandler")  

## Constructors

| Name | Description |
|---|---|
| [ApiExceptionHandler(ILogger&lt;ApiExceptionHandler&gt;)](#ctor-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-apiexceptionhandler) | Initializes a new instance of the [`ApiExceptionHandler`](ApiExceptionHandler.md) class. |

<a id="ctor-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-apiexceptionhandler"></a>

### ApiExceptionHandler(ILogger&lt;ApiExceptionHandler&gt;)

Initializes a new instance of the [`ApiExceptionHandler`](ApiExceptionHandler.md) class.

```csharp
public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[ApiExceptionHandler](ApiExceptionHandler.md "PenguinConverters.Syntra.Api.Endpoints.ApiExceptionHandler")&gt; | The logger. |

Source: [Api/Endpoints/ApiExceptionHandler.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ApiExceptionHandler.cs#L27)

## Methods

| Name | Description |
|---|---|
| [TryHandleAsync(HttpContext, Exception, CancellationToken)](#tryhandleasync-microsoft-aspnetcore-http-httpcontext-system-exception-system-threading-cancellationtoken) | Tries to handle the specified exception asynchronously within the ASP.NET Core pipeline. Implementations of this method can provide custom exception-handling logic for different scenarios. |

<a id="tryhandleasync-microsoft-aspnetcore-http-httpcontext-system-exception-system-threading-cancellationtoken"></a>

### TryHandleAsync(HttpContext, Exception, CancellationToken)

Tries to handle the specified exception asynchronously within the ASP.NET Core pipeline. Implementations of this method can provide custom exception-handling logic for different scenarios.

```csharp
public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `httpContext` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The [`HttpContext`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext) for the request. |
| `exception` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") | The unhandled exception. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | The cancellation token. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1 "System.Threading.Tasks.ValueTask<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - A task that represents the asynchronous read operation. The value of its [`ValueTask<TResult>.Result`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1.result) property contains the result of the handling operation. `true` if the exception was handled successfully; otherwise `false`.

Implements: [`IExceptionHandler.TryHandleAsync`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics.iexceptionhandler.tryhandleasync)

Source: [Api/Endpoints/ApiExceptionHandler.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ApiExceptionHandler.cs#L37)
