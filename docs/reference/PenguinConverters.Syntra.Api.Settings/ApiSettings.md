# PenguinConverters.Syntra.Api.Settings.ApiSettings class

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/ApiSettings.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L6)

Settings of the surface the API exposes.

```csharp
public sealed class ApiSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ApiSettings  

## Fields

| Name | Description |
|---|---|
| [SectionName](#sectionname) | Name of the configuration section these settings are read from. |

<a id="sectionname"></a>

### SectionName

Name of the configuration section these settings are read from.

```csharp
public const string SectionName = "Api"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/ApiSettings.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L13)

## Properties

| Name | Description |
|---|---|
| [AllowMultiStatementFunctions](#allowmultistatementfunctions) | Gets or sets a value indicating whether a multi-statement table-valued function may be read. Such a function materialises its whole result before any row is returned. |
| [CatalogRefreshSeconds](#catalogrefreshseconds) | Gets or sets the number of seconds the shape of a database object is held before it is read from the catalog again. |
| [DefaultPageSize](#defaultpagesize) | Gets or sets the number of rows in a page when the request states none. |
| [MaxPageSize](#maxpagesize) | Gets or sets the largest number of rows a page may hold. |
| [MaxProcedureResponseBytes](#maxprocedureresponsebytes) | Gets or sets the largest response, in bytes, a procedure may produce. |
| [Schemas](#schemas) | Gets or sets the database schemas whose objects are exposed. The first is the one an object name without a schema refers to. |

<a id="allowmultistatementfunctions"></a>

### AllowMultiStatementFunctions

Gets or sets a value indicating whether a multi-statement table-valued function may be read. Such a function materialises its whole result before any row is returned.

```csharp
public bool AllowMultiStatementFunctions { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Settings/ApiSettings.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L45)

<a id="catalogrefreshseconds"></a>

### CatalogRefreshSeconds

Gets or sets the number of seconds the shape of a database object is held before it is read from the catalog again.

```csharp
public int CatalogRefreshSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/ApiSettings.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L39)

<a id="defaultpagesize"></a>

### DefaultPageSize

Gets or sets the number of rows in a page when the request states none.

```csharp
public int DefaultPageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/ApiSettings.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L28)

<a id="maxpagesize"></a>

### MaxPageSize

Gets or sets the largest number of rows a page may hold.

```csharp
public int MaxPageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/ApiSettings.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L33)

<a id="maxprocedureresponsebytes"></a>

### MaxProcedureResponseBytes

Gets or sets the largest response, in bytes, a procedure may produce.

```csharp
public int MaxProcedureResponseBytes { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/ApiSettings.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L50)

<a id="schemas"></a>

### Schemas

Gets or sets the database schemas whose objects are exposed. The first is the one an object name without a schema refers to.

```csharp
public string[] Schemas { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]

Source: [Api/Settings/ApiSettings.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/ApiSettings.cs#L23)
