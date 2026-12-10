# PenguinConverters.Syntra.Api.Endpoints.ApiEndpoints class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/ApiEndpoints.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiEndpoints.cs#L6)

Maps the addresses of the API to their handlers.

```csharp
public static class ApiEndpoints
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ApiEndpoints  

## Fields

| Name | Description |
|---|---|
| [CallerPolicy](#callerpolicy) | Name of the authorization policy a caller has to meet. |
| [Root](#root) | The path every address of the API starts with. |

<a id="callerpolicy"></a>

### CallerPolicy

Name of the authorization policy a caller has to meet.

```csharp
public const string CallerPolicy = "SyntraCaller"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Endpoints/ApiEndpoints.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiEndpoints.cs#L18)

<a id="root"></a>

### Root

The path every address of the API starts with.

```csharp
public const string Root = "api"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Endpoints/ApiEndpoints.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiEndpoints.cs#L13)

## Methods

| Name | Description |
|---|---|
| [MapSyntraApi(IEndpointRouteBuilder)](#mapsyntraapi-microsoft-aspnetcore-routing-iendpointroutebuilder) | Maps the addresses of the API. |

<a id="mapsyntraapi-microsoft-aspnetcore-routing-iendpointroutebuilder"></a>

### MapSyntraApi(IEndpointRouteBuilder)

Maps the addresses of the API.

```csharp
public static RouteGroupBuilder MapSyntraApi(this IEndpointRouteBuilder endpoints)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `endpoints` | [IEndpointRouteBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder "Microsoft.AspNetCore.Routing.IEndpointRouteBuilder") | The route builder of the application. |

**Returns:** [RouteGroupBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.routegroupbuilder "Microsoft.AspNetCore.Routing.RouteGroupBuilder") - The group the addresses were mapped into.

**Remarks**

A `GET` reaches a table, a view or a table-valued function, and never a stored procedure. `POST`, `PATCH`, `PUT` and `DELETE` reach a stored procedure, and nothing else.

Source: [Api/Endpoints/ApiEndpoints.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiEndpoints.cs#L43)
