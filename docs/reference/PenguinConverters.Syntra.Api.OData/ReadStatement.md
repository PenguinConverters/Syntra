# PenguinConverters.Syntra.Api.OData.ReadStatement class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/ReadStatement.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L10)

A composed read: the statement, its parameters, and what is needed to turn its result into a page and the links to the neighbouring pages.

```csharp
public sealed class ReadStatement
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReadStatement  

## Constructors

| Name | Description |
|---|---|
| [ReadStatement(string, IReadOnlyList&lt;SqlParameter&gt;, IReadOnlyList&lt;CatalogColumn&gt;, int, IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;int&gt;, bool, bool, bool, int, long, bool)](#ctor-system-string-system-collections-generic-ireadonlylist-microsoft-data-sqlclient-sqlparameter-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-int32-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-system-int32-system-boolean-system-boolean-system-boolean-system-int32-system-int64-system-boolean) | Initializes a new instance of the [`ReadStatement`](ReadStatement.md) class. |

<a id="ctor-system-string-system-collections-generic-ireadonlylist-microsoft-data-sqlclient-sqlparameter-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-int32-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-odata-sortcolumn-system-collections-generic-ireadonlylist-system-int32-system-boolean-system-boolean-system-boolean-system-int32-system-int64-system-boolean"></a>

### ReadStatement(string, IReadOnlyList&lt;SqlParameter&gt;, IReadOnlyList&lt;CatalogColumn&gt;, int, IReadOnlyList&lt;SortColumn&gt;, IReadOnlyList&lt;int&gt;, bool, bool, bool, int, long, bool)

Initializes a new instance of the [`ReadStatement`](ReadStatement.md) class.

```csharp
public ReadStatement(string text, IReadOnlyList<SqlParameter> parameters, IReadOnlyList<CatalogColumn> columns, int visibleCount, IReadOnlyList<SortColumn> sort, IReadOnlyList<int> sortOrdinals, bool hasCount, bool seek, bool backward, int pageSize, long skip, bool isSingle)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The statement text. |
| `parameters` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SqlParameter](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparameter "Microsoft.Data.SqlClient.SqlParameter")&gt; | The parameters of the statement. |
| `columns` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt; | The selected columns, in the order of the result. |
| `visibleCount` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Number of leading columns that are written to the response. |
| `sort` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt; | The ordering the statement applies. |
| `sortOrdinals` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt; | Position in the result of each ordering column. |
| `hasCount` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether a first result holding the number of matching rows precedes the rows. |
| `seek` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the page continues from a row rather than from a number of rows. |
| `backward` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the page lies before its position. |
| `pageSize` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Number of rows in a page. |
| `skip` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") | Number of rows passed over. |
| `isSingle` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the statement reads one row by its key. |

Source: [Api/OData/ReadStatement.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L29)

## Properties

| Name | Description |
|---|---|
| [Backward](#backward) | Gets a value indicating whether the page lies before its position. The last column of the result then numbers the rows from the position outwards. |
| [Columns](#columns) | Gets the selected columns, in the order of the result. |
| [HasCount](#hascount) | Gets a value indicating whether a first result holding the number of matching rows precedes the rows. |
| [IsSingle](#issingle) | Gets a value indicating whether the statement reads one row by its key. |
| [PageSize](#pagesize) | Gets the number of rows in a page. The statement reads one row more, to learn whether a further page exists. |
| [Parameters](#parameters) | Gets the parameters of the statement. |
| [Seek](#seek) | Gets a value indicating whether the page continues from a row rather than from a number of rows. |
| [Skip](#skip) | Gets the number of rows passed over. |
| [Sort](#sort) | Gets the ordering the statement applies. |
| [SortOrdinals](#sortordinals) | Gets the position in the result of each ordering column. |
| [Text](#text) | Gets the statement text. |
| [VisibleCount](#visiblecount) | Gets the number of leading columns that are written to the response. The columns after them are selected only to continue a page. |

<a id="backward"></a>

### Backward

Gets a value indicating whether the page lies before its position. The last column of the result then numbers the rows from the position outwards.

```csharp
public bool Backward { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ReadStatement.cs line 108](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L108)

<a id="columns"></a>

### Columns

Gets the selected columns, in the order of the result.

```csharp
public IReadOnlyList<CatalogColumn> Columns { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;

Source: [Api/OData/ReadStatement.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L74)

<a id="hascount"></a>

### HasCount

Gets a value indicating whether a first result holding the number of matching rows precedes the rows.

```csharp
public bool HasCount { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ReadStatement.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L96)

<a id="issingle"></a>

### IsSingle

Gets a value indicating whether the statement reads one row by its key.

```csharp
public bool IsSingle { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ReadStatement.cs line 124](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L124)

<a id="pagesize"></a>

### PageSize

Gets the number of rows in a page. The statement reads one row more, to learn whether a further page exists.

```csharp
public int PageSize { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/OData/ReadStatement.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L114)

<a id="parameters"></a>

### Parameters

Gets the parameters of the statement.

```csharp
public IReadOnlyList<SqlParameter> Parameters { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SqlParameter](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparameter "Microsoft.Data.SqlClient.SqlParameter")&gt;

Source: [Api/OData/ReadStatement.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L69)

<a id="seek"></a>

### Seek

Gets a value indicating whether the page continues from a row rather than from a number of rows.

```csharp
public bool Seek { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ReadStatement.cs line 102](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L102)

<a id="skip"></a>

### Skip

Gets the number of rows passed over.

```csharp
public long Skip { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Api/OData/ReadStatement.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L119)

<a id="sort"></a>

### Sort

Gets the ordering the statement applies.

```csharp
public IReadOnlyList<SortColumn> Sort { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt;

Source: [Api/OData/ReadStatement.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L85)

<a id="sortordinals"></a>

### SortOrdinals

Gets the position in the result of each ordering column.

```csharp
public IReadOnlyList<int> SortOrdinals { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt;

Source: [Api/OData/ReadStatement.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L90)

<a id="text"></a>

### Text

Gets the statement text.

```csharp
public string Text { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ReadStatement.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L64)

<a id="visiblecount"></a>

### VisibleCount

Gets the number of leading columns that are written to the response. The columns after them are selected only to continue a page.

```csharp
public int VisibleCount { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/OData/ReadStatement.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ReadStatement.cs#L80)
