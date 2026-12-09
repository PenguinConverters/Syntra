# PenguinConverters.Syntra.Api.Endpoints.RequestServices class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/RequestServices.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L14)

What every handler needs to serve a request: the session of the caller and the shape of the object the request addresses.

```csharp
public sealed class RequestServices
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → RequestServices  

## Constructors

| Name | Description |
|---|---|
| [RequestServices(ISqlConnectionFactory, CatalogCache, IOptions&lt;ApiSettings&gt;, IOptions&lt;DatabaseSettings&gt;, ILogger&lt;RequestServices&gt;)](#ctor-penguinconverters-syntra-api-execution-isqlconnectionfactory-penguinconverters-syntra-api-catalog-catalogcache-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-apisettings-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-requestservices) | Initializes a new instance of the [`RequestServices`](RequestServices.md) class. |

<a id="ctor-penguinconverters-syntra-api-execution-isqlconnectionfactory-penguinconverters-syntra-api-catalog-catalogcache-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-apisettings-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-endpoints-requestservices"></a>

### RequestServices(ISqlConnectionFactory, CatalogCache, IOptions&lt;ApiSettings&gt;, IOptions&lt;DatabaseSettings&gt;, ILogger&lt;RequestServices&gt;)

Initializes a new instance of the [`RequestServices`](RequestServices.md) class.

```csharp
public RequestServices(ISqlConnectionFactory connectionFactory, CatalogCache catalog, IOptions<ApiSettings> api, IOptions<DatabaseSettings> database, ILogger<RequestServices> logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connectionFactory` | [ISqlConnectionFactory](../PenguinConverters.Syntra.Api.Execution/ISqlConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.ISqlConnectionFactory") | Opens the session of the caller. |
| `catalog` | [CatalogCache](../PenguinConverters.Syntra.Api.Catalog/CatalogCache.md "PenguinConverters.Syntra.Api.Catalog.CatalogCache") | Holds the shapes of database objects. |
| `api` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[ApiSettings](../PenguinConverters.Syntra.Api.Settings/ApiSettings.md "PenguinConverters.Syntra.Api.Settings.ApiSettings")&gt; | The API settings. |
| `database` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings")&gt; | The database settings. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[RequestServices](RequestServices.md "PenguinConverters.Syntra.Api.Endpoints.RequestServices")&gt; | The logger. |

Source: [Api/Endpoints/RequestServices.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L40)

## Properties

| Name | Description |
|---|---|
| [Api](#api) | Gets the API settings. |
| [Catalog](#catalog) | Gets the holder of the shapes of database objects. |
| [Database](#database) | Gets the database settings. |

<a id="api"></a>

### Api

Gets the API settings.

```csharp
public ApiSettings Api { get; }
```

**Type:** [ApiSettings](../PenguinConverters.Syntra.Api.Settings/ApiSettings.md "PenguinConverters.Syntra.Api.Settings.ApiSettings")

Source: [Api/Endpoints/RequestServices.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L66)

<a id="catalog"></a>

### Catalog

Gets the holder of the shapes of database objects.

```csharp
public CatalogCache Catalog { get; }
```

**Type:** [CatalogCache](../PenguinConverters.Syntra.Api.Catalog/CatalogCache.md "PenguinConverters.Syntra.Api.Catalog.CatalogCache")

Source: [Api/Endpoints/RequestServices.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L61)

<a id="database"></a>

### Database

Gets the database settings.

```csharp
public DatabaseSettings Database { get; }
```

**Type:** [DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings")

Source: [Api/Endpoints/RequestServices.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L71)

## Methods

| Name | Description |
|---|---|
| [GetBaseUrl(HttpContext)](#getbaseurl-microsoft-aspnetcore-http-httpcontext) | Gets the address of the root of the API as the caller reached it. |
| [OpenAsync(HttpContext, bool)](#openasync-microsoft-aspnetcore-http-httpcontext-system-boolean) | Opens the session of the caller of a request. |
| [ResolveAsync(SqlConnection, ResourcePath, CancellationToken)](#resolveasync-microsoft-data-sqlclient-sqlconnection-penguinconverters-syntra-api-odata-resourcepath-system-threading-cancellationtoken) | Resolves the object a request addresses. |

<a id="getbaseurl-microsoft-aspnetcore-http-httpcontext"></a>

### GetBaseUrl(HttpContext)

Gets the address of the root of the API as the caller reached it.

```csharp
public static string GetBaseUrl(HttpContext context)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The address, without a trailing slash.

Source: [Api/Endpoints/RequestServices.cs line 134](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L134)

<a id="openasync-microsoft-aspnetcore-http-httpcontext-system-boolean"></a>

### OpenAsync(HttpContext, bool)

Opens the session of the caller of a request.

```csharp
public Task<SqlConnection> OpenAsync(HttpContext context, bool readOnly)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `readOnly` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the request only reads. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection")&gt; - An open connection, which the handler disposes.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | No connection became free in time: every pooled connection of the caller is in use. |

Source: [Api/Endpoints/RequestServices.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L86)

<a id="resolveasync-microsoft-data-sqlclient-sqlconnection-penguinconverters-syntra-api-odata-resourcepath-system-threading-cancellationtoken"></a>

### ResolveAsync(SqlConnection, ResourcePath, CancellationToken)

Resolves the object a request addresses.

```csharp
public Task<CatalogObject> ResolveAsync(SqlConnection connection, ResourcePath path, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection") | The session of the caller. |
| `path` | [ResourcePath](../PenguinConverters.Syntra.Api.OData/ResourcePath.md "PenguinConverters.Syntra.Api.OData.ResourcePath") | The parsed address. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token that cancels the resolution. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject")&gt; - The shape of the object.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The object does not exist or the caller cannot see it. |

Source: [Api/Endpoints/RequestServices.cs line 115](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestServices.cs#L115)
