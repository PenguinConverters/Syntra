# PenguinConverters.Syntra.Api.OData.ReadStatementBuilder class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/ReadStatementBuilder.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L12)

Composes the statement of a read. The statement is one parameterised `SELECT` over the table, view or table-valued function: names come from the catalog and are quoted, values are parameters of the type of the column or parameter they belong to.

```csharp
public static class ReadStatementBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReadStatementBuilder  

## Fields

| Name | Description |
|---|---|
| [CommittedBoundVariable](#committedboundvariable) | Name of the variable that holds the lowest row version a transaction still open has taken. A read that orders or filters by a row version returns only rows below it. |
| [PageAlias](#pagealias) | Alias of the page read in reverse before it is put back in order. |
| [RowNumberColumn](#rownumbercolumn) | Name of the column that numbers the rows of a page read in reverse. |
| [SourceAlias](#sourcealias) | Alias of the object that is read. |

<a id="committedboundvariable"></a>

### CommittedBoundVariable

Name of the variable that holds the lowest row version a transaction still open has taken. A read that orders or filters by a row version returns only rows below it.

```csharp
public const string CommittedBoundVariable = "@S1Committed"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ReadStatementBuilder.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L35)

<a id="pagealias"></a>

### PageAlias

Alias of the page read in reverse before it is put back in order.

```csharp
public const string PageAlias = "PAGE"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ReadStatementBuilder.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L24)

<a id="rownumbercolumn"></a>

### RowNumberColumn

Name of the column that numbers the rows of a page read in reverse.

```csharp
public const string RowNumberColumn = "__S1Row"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ReadStatementBuilder.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L29)

<a id="sourcealias"></a>

### SourceAlias

Alias of the object that is read.

```csharp
public const string SourceAlias = "SRC"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ReadStatementBuilder.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L19)

## Methods

| Name | Description |
|---|---|
| [Build(CatalogObject, ResourcePath, IQueryCollection, QueryOptions)](#build-penguinconverters-syntra-api-catalog-catalogobject-penguinconverters-syntra-api-odata-resourcepath-microsoft-aspnetcore-http-iquerycollection-penguinconverters-syntra-api-odata-queryoptions) | Composes the statement of a read. |
| [BuildSeekPredicate(IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;object&gt;, bool, string, SqlParameterList)](#buildseekpredicate-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-system-object-system-boolean-system-string-penguinconverters-syntra-api-odata-sqlparameterlist) | Builds the condition that selects the rows after, or before, a position in an ordering. |

<a id="build-penguinconverters-syntra-api-catalog-catalogobject-penguinconverters-syntra-api-odata-resourcepath-microsoft-aspnetcore-http-iquerycollection-penguinconverters-syntra-api-odata-queryoptions"></a>

### Build(CatalogObject, ResourcePath, IQueryCollection, QueryOptions)

Composes the statement of a read.

```csharp
public static ReadStatement Build(CatalogObject catalogObject, ResourcePath path, IQueryCollection query, QueryOptions options)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `catalogObject` | [CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject") | The table, view or table-valued function that is read. |
| `path` | [ResourcePath](ResourcePath.md "PenguinConverters.Syntra.Api.OData.ResourcePath") | The parsed address of the request. |
| `query` | [IQueryCollection](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.iquerycollection "Microsoft.AspNetCore.Http.IQueryCollection") | The query string of the request. |
| `options` | [QueryOptions](QueryOptions.md "PenguinConverters.Syntra.Api.OData.QueryOptions") | The parsed query options. |

**Returns:** [ReadStatement](ReadStatement.md "PenguinConverters.Syntra.Api.OData.ReadStatement") - The composed read.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The request cannot be turned into a statement. |

**Remarks**

A read that orders or filters by a row version column is a read of changes. A change made by a transaction that is still open carries a lower row version than changes committed after it began, and is not visible yet; a caller that remembered the highest row version it saw would pass that change and never read it. Such a read therefore returns only rows below `MIN_ACTIVE_ROWVERSION()`: the rows at and above the oldest open change are held back until it is committed. The bound is taken by a statement of its own in front of the read, so the read sees every change committed below it also when the database reads from row versions (read committed snapshot).

Source: [Api/OData/ReadStatementBuilder.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L60)

<a id="buildseekpredicate-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-system-object-system-boolean-system-string-penguinconverters-syntra-api-odata-sqlparameterlist"></a>

### BuildSeekPredicate(IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;object&gt;, bool, string, SqlParameterList)

Builds the condition that selects the rows after, or before, a position in an ordering.

```csharp
public static string BuildSeekPredicate(IReadOnlyList<SortColumn> sort, IReadOnlyList<object?> values, bool backward, string alias, SqlParameterList parameters)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `sort` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt; | The ordering. |
| `values` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The value of each ordering column at the position. |
| `backward` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the rows before the position are selected. |
| `alias` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The alias of the object in the statement. |
| `parameters` | [SqlParameterList](SqlParameterList.md "PenguinConverters.Syntra.Api.OData.SqlParameterList") | The parameters of the statement. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - A condition with one branch per ordering column: the columns in front of it equal their values and the column itself lies beyond its value. A `NULL` is ordered in front of every value, and each branch is written for whether its value is one, so no branch tests a parameter for `NULL`.

Source: [Api/OData/ReadStatementBuilder.cs line 192](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ReadStatementBuilder.cs#L192)
