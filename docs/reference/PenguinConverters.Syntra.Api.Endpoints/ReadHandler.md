# PenguinConverters.Syntra.Api.Endpoints.ReadHandler class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/ReadHandler.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ReadHandler.cs#L15)

Serves a read of a table, a view or a table-valued function. Rows are written to the response as they arrive from the database; the result is never held in memory as a whole.

```csharp
public sealed class ReadHandler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReadHandler  

## Constructors

| Name | Description |
|---|---|
| [ReadHandler(RequestServices)](#ctor-penguinconverters-syntra-api-endpoints-requestservices) | Initializes a new instance of the [`ReadHandler`](ReadHandler.md) class. |

<a id="ctor-penguinconverters-syntra-api-endpoints-requestservices"></a>

### ReadHandler(RequestServices)

Initializes a new instance of the [`ReadHandler`](ReadHandler.md) class.

```csharp
public ReadHandler(RequestServices services)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `services` | [RequestServices](RequestServices.md "PenguinConverters.Syntra.Api.Endpoints.RequestServices") | The services of the request. |

Source: [Api/Endpoints/ReadHandler.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ReadHandler.cs#L41)

## Methods

| Name | Description |
|---|---|
| [HandleAsync(HttpContext, string)](#handleasync-microsoft-aspnetcore-http-httpcontext-system-string) | Serves a read. |

<a id="handleasync-microsoft-aspnetcore-http-httpcontext-system-string"></a>

### HandleAsync(HttpContext, string)

Serves a read.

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

Source: [Api/Endpoints/ReadHandler.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ReadHandler.cs#L57)
