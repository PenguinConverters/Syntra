# PenguinConverters.Syntra.Api.Endpoints.ProcedureHandler class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/ProcedureHandler.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ProcedureHandler.cs#L17)

Serves the execution of a stored procedure. The procedure is called as a procedure, with a typed parameter for every value, and its whole outcome is read before the answer is begun, so an error the procedure raises at any point is answered with a status.

```csharp
public sealed class ProcedureHandler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProcedureHandler  

## Constructors

| Name | Description |
|---|---|
| [ProcedureHandler(RequestServices, ILogger&lt;ProcedureHandler&gt;)](#ctor-penguinconverters-syntra-api-endpoints-requestservices-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-procedurehandler) | Initializes a new instance of the [`ProcedureHandler`](ProcedureHandler.md) class. |

<a id="ctor-penguinconverters-syntra-api-endpoints-requestservices-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-procedurehandler"></a>

### ProcedureHandler(RequestServices, ILogger&lt;ProcedureHandler&gt;)

Initializes a new instance of the [`ProcedureHandler`](ProcedureHandler.md) class.

```csharp
public ProcedureHandler(RequestServices services, ILogger<ProcedureHandler> logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `services` | [RequestServices](RequestServices.md "PenguinConverters.Syntra.Api.Endpoints.RequestServices") | The services of the request. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[ProcedureHandler](ProcedureHandler.md "PenguinConverters.Syntra.Api.Endpoints.ProcedureHandler")&gt; | The logger. |

Source: [Api/Endpoints/ProcedureHandler.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ProcedureHandler.cs#L62)

## Methods

| Name | Description |
|---|---|
| [HandleAsync(HttpContext, string)](#handleasync-microsoft-aspnetcore-http-httpcontext-system-string) | Serves the execution of a stored procedure. |

<a id="handleasync-microsoft-aspnetcore-http-httpcontext-system-string"></a>

### HandleAsync(HttpContext, string)

Serves the execution of a stored procedure.

```csharp
public Task HandleAsync(HttpContext context, string path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The part of the address that follows the root of the API. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the response is written.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The request cannot be served. |

Source: [Api/Endpoints/ProcedureHandler.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/ProcedureHandler.cs#L79)
