# PenguinConverters.Syntra.Api.Settings.SwaggerUISettings class

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/SwaggerUISettings.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/SwaggerUISettings.cs#L14)

Settings of the Swagger UI page, which renders the OpenAPI description of the API in a browser and sends requests from it.

```csharp
public sealed class SwaggerUISettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SwaggerUISettings  

## Remarks

The page shows the description the caller receives from `api/openapi.json`, so it lists only the objects that caller may reach. Fetching that description already requires authentication, which the browser performs by itself for Negotiate and Basic. A bearer token of Microsoft Entra ID cannot be obtained before the description is loaded, so the page is refused at start when callers authenticate with Entra.

## Fields

| Name | Description |
|---|---|
| [SectionName](#sectionname) | Name of the configuration section these settings are read from. |

<a id="sectionname"></a>

### SectionName

Name of the configuration section these settings are read from.

```csharp
public const string SectionName = "Api:SwaggerUI"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/SwaggerUISettings.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/SwaggerUISettings.cs#L21)

## Properties

| Name | Description |
|---|---|
| [Enabled](#enabled) | Gets or sets a value indicating whether the page is served. |
| [RoutePrefix](#routeprefix) | Gets or sets the path the page is served under, without leading or trailing slash. |

<a id="enabled"></a>

### Enabled

Gets or sets a value indicating whether the page is served.

```csharp
public bool Enabled { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Settings/SwaggerUISettings.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/SwaggerUISettings.cs#L30)

<a id="routeprefix"></a>

### RoutePrefix

Gets or sets the path the page is served under, without leading or trailing slash.

```csharp
public string RoutePrefix { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/SwaggerUISettings.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/SwaggerUISettings.cs#L35)
