# PenguinConverters.Syntra.Api.OData.QueryOptions class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/QueryOptions.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L12)

The query options of a read, parsed against the shape of the object that is read.

```csharp
public sealed class QueryOptions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → QueryOptions  

## Constructors

| Name | Description |
|---|---|
| [QueryOptions(FilterClause, IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;CatalogColumn&gt;, int, long?, bool, string)](#ctor-microsoft-odata-uriparser-filterclause-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-int32-system-nullable-system-int64-system-boolean-system-string) | Initializes a new instance of the [`QueryOptions`](QueryOptions.md) class. |

<a id="ctor-microsoft-odata-uriparser-filterclause-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-int32-system-nullable-system-int64-system-boolean-system-string"></a>

### QueryOptions(FilterClause, IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;CatalogColumn&gt;, int, long?, bool, string)

Initializes a new instance of the [`QueryOptions`](QueryOptions.md) class.

```csharp
public QueryOptions(FilterClause? filter, IReadOnlyList<SortColumn> orderBy, IReadOnlyList<CatalogColumn>? select, int top, long? skip, bool count, string? skipToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `filter` | [FilterClause](https://learn.microsoft.com/dotnet/api/microsoft.odata.uriparser.filterclause "Microsoft.OData.UriParser.FilterClause")? | The filter, or `null` when the request states none. |
| `orderBy` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt; | The columns the request orders by, in order. |
| `select` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;? | The columns the request selects, or `null` for every column. |
| `top` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of rows in a page. |
| `skip` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")? | The number of rows to pass over, or `null` when the request states none. |
| `count` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the number of matching rows is requested. |
| `skipToken` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The continuation token, or `null` when the request carries none. |

Source: [Api/OData/QueryOptions.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L38)

## Properties

| Name | Description |
|---|---|
| [Count](#count) | Gets a value indicating whether the number of matching rows is requested. |
| [Filter](#filter) | Gets the filter, or `null` when the request states none. |
| [OrderBy](#orderby) | Gets the columns the request orders by, in order. |
| [Select](#select) | Gets the columns the request selects, or `null` for every column. |
| [Skip](#skip) | Gets the number of rows to pass over, or `null` when the request states none. |
| [SkipToken](#skiptoken) | Gets the continuation token, or `null` when the request carries none. |
| [Top](#top) | Gets the number of rows in a page. |

<a id="count"></a>

### Count

Gets a value indicating whether the number of matching rows is requested.

```csharp
public bool Count { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/QueryOptions.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L88)

<a id="filter"></a>

### Filter

Gets the filter, or `null` when the request states none.

```csharp
public FilterClause? Filter { get; }
```

**Type:** [FilterClause](https://learn.microsoft.com/dotnet/api/microsoft.odata.uriparser.filterclause "Microsoft.OData.UriParser.FilterClause")?

Source: [Api/OData/QueryOptions.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L63)

<a id="orderby"></a>

### OrderBy

Gets the columns the request orders by, in order.

```csharp
public IReadOnlyList<SortColumn> OrderBy { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt;

Source: [Api/OData/QueryOptions.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L68)

<a id="select"></a>

### Select

Gets the columns the request selects, or `null` for every column.

```csharp
public IReadOnlyList<CatalogColumn>? Select { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;?

Source: [Api/OData/QueryOptions.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L73)

<a id="skip"></a>

### Skip

Gets the number of rows to pass over, or `null` when the request states none.

```csharp
public long? Skip { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")?

Source: [Api/OData/QueryOptions.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L83)

<a id="skiptoken"></a>

### SkipToken

Gets the continuation token, or `null` when the request carries none.

```csharp
public string? SkipToken { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/OData/QueryOptions.cs line 93](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L93)

<a id="top"></a>

### Top

Gets the number of rows in a page.

```csharp
public int Top { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/OData/QueryOptions.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L78)

## Methods

| Name | Description |
|---|---|
| [Parse(CatalogObject, IQueryCollection, ApiSettings)](#parse-penguinconverters-syntra-api-catalog-catalogobject-microsoft-aspnetcore-http-iquerycollection-penguinconverters-syntra-api-settings-apisettings) | Parses the query options of a request. |

<a id="parse-penguinconverters-syntra-api-catalog-catalogobject-microsoft-aspnetcore-http-iquerycollection-penguinconverters-syntra-api-settings-apisettings"></a>

### Parse(CatalogObject, IQueryCollection, ApiSettings)

Parses the query options of a request.

```csharp
public static QueryOptions Parse(CatalogObject catalogObject, IQueryCollection query, ApiSettings settings)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `catalogObject` | [CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject") | The object that is read. |
| `query` | [IQueryCollection](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iquerycollection "Microsoft.AspNetCore.Http.IQueryCollection") | The query string of the request. |
| `settings` | [ApiSettings](../PenguinConverters.Syntra.Api.Settings/ApiSettings.md "PenguinConverters.Syntra.Api.Settings.ApiSettings") | The API settings. |

**Returns:** [QueryOptions](QueryOptions.md "PenguinConverters.Syntra.Api.OData.QueryOptions") - The parsed options.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | An option is not supported, names something the object does not have, or holds a value outside its range. |

Source: [Api/OData/QueryOptions.cs line 110](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/QueryOptions.cs#L110)
