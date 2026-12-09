# PenguinConverters.Syntra.Api.Endpoints.MetadataHandler class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/MetadataHandler.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L21)

Serves the descriptions of the service. Every description is built from what the database catalog shows the caller, so it lists the objects that caller may reach and no others.

```csharp
public sealed class MetadataHandler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → MetadataHandler  

## Constructors

| Name | Description |
|---|---|
| [MetadataHandler(RequestServices)](#ctor-penguinconverters-syntra-api-endpoints-requestservices) | Initializes a new instance of the [`MetadataHandler`](MetadataHandler.md) class. |

<a id="ctor-penguinconverters-syntra-api-endpoints-requestservices"></a>

### MetadataHandler(RequestServices)

Initializes a new instance of the [`MetadataHandler`](MetadataHandler.md) class.

```csharp
public MetadataHandler(RequestServices services)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `services` | [RequestServices](RequestServices.md "PenguinConverters.Syntra.Api.Endpoints.RequestServices") | The services of the request. |

Source: [Api/Endpoints/MetadataHandler.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L38)

## Methods

| Name | Description |
|---|---|
| [HandleCsdlAsync(HttpContext)](#handlecsdlasync-microsoft-aspnetcore-http-httpcontext) | Serves the entity data model of the service as CSDL. |
| [HandleDescribeAsync(HttpContext, string)](#handledescribeasync-microsoft-aspnetcore-http-httpcontext-system-string) | Serves the description of one object: its kind, the method it answers to, its key, its columns and its parameters. |
| [HandleOpenApiAsync(HttpContext, OpenApiFormat)](#handleopenapiasync-microsoft-aspnetcore-http-httpcontext-penguinconverters-syntra-api-endpoints-openapiformat) | Serves the OpenAPI 3.0 description of the service, converted from its entity data model, as JSON or YAML. |
| [HandleServiceDocumentAsync(HttpContext)](#handleservicedocumentasync-microsoft-aspnetcore-http-httpcontext) | Serves the service document: the list of what the caller can address. |

<a id="handlecsdlasync-microsoft-aspnetcore-http-httpcontext"></a>

### HandleCsdlAsync(HttpContext)

Serves the entity data model of the service as CSDL.

```csharp
public Task HandleCsdlAsync(HttpContext context)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the response is written.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The model cannot be written. |

Source: [Api/Endpoints/MetadataHandler.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L86)

<a id="handledescribeasync-microsoft-aspnetcore-http-httpcontext-system-string"></a>

### HandleDescribeAsync(HttpContext, string)

Serves the description of one object: its kind, the method it answers to, its key, its columns and its parameters.

```csharp
public Task HandleDescribeAsync(HttpContext context, string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the response is written.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The object does not exist or the caller cannot see it. |

Source: [Api/Endpoints/MetadataHandler.cs line 168](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L168)

<a id="handleopenapiasync-microsoft-aspnetcore-http-httpcontext-penguinconverters-syntra-api-endpoints-openapiformat"></a>

### HandleOpenApiAsync(HttpContext, OpenApiFormat)

Serves the OpenAPI 3.0 description of the service, converted from its entity data model, as JSON or YAML.

```csharp
public Task HandleOpenApiAsync(HttpContext context, OpenApiFormat? format)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `format` | [OpenApiFormat](OpenApiFormat.md "PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat")? | The format to write, or `null` to take it from the `Accept` header of the request; the response then varies by that header. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the response is written.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | `context` is `null`. |
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | `format` is `null` and the `Accept` header names neither JSON nor YAML. |

Source: [Api/Endpoints/MetadataHandler.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L117)

<a id="handleservicedocumentasync-microsoft-aspnetcore-http-httpcontext"></a>

### HandleServiceDocumentAsync(HttpContext)

Serves the service document: the list of what the caller can address.

```csharp
public Task HandleServiceDocumentAsync(HttpContext context)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the response is written.

Source: [Api/Endpoints/MetadataHandler.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/MetadataHandler.cs#L52)
