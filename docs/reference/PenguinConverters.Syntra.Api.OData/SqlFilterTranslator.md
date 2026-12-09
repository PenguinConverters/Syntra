# PenguinConverters.Syntra.Api.OData.SqlFilterTranslator class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/SqlFilterTranslator.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SqlFilterTranslator.cs#L12)

Translates a parsed filter into a condition of a statement. Every value becomes a parameter of the type of the column it is compared with, and every name is one the catalog returned.

```csharp
public sealed class SqlFilterTranslator
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlFilterTranslator  

## Constructors

| Name | Description |
|---|---|
| [SqlFilterTranslator(CatalogObject, SqlParameterList, string)](#ctor-penguinconverters-syntra-api-catalog-catalogobject-penguinconverters-syntra-api-odata-sqlparameterlist-system-string) | Initializes a new instance of the [`SqlFilterTranslator`](SqlFilterTranslator.md) class. |

<a id="ctor-penguinconverters-syntra-api-catalog-catalogobject-penguinconverters-syntra-api-odata-sqlparameterlist-system-string"></a>

### SqlFilterTranslator(CatalogObject, SqlParameterList, string)

Initializes a new instance of the [`SqlFilterTranslator`](SqlFilterTranslator.md) class.

```csharp
public SqlFilterTranslator(CatalogObject catalogObject, SqlParameterList parameters, string alias)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `catalogObject` | [CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject") | The object the filter applies to. |
| `parameters` | [SqlParameterList](SqlParameterList.md "PenguinConverters.Syntra.Api.OData.SqlParameterList") | The parameters of the statement. |
| `alias` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The alias the object carries in the statement. |

Source: [Api/OData/SqlFilterTranslator.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SqlFilterTranslator.cs#L60)

## Properties

| Name | Description |
|---|---|
| [RowVersionColumns](#rowversioncolumns) | Gets the row version columns the translated filter refers to. A read that selects rows by their row version is a read of changes, and is bounded so that it cannot pass a change that is not committed yet. |

<a id="rowversioncolumns"></a>

### RowVersionColumns

Gets the row version columns the translated filter refers to. A read that selects rows by their row version is a read of changes, and is bounded so that it cannot pass a change that is not committed yet.

```csharp
public IReadOnlyCollection<CatalogColumn> RowVersionColumns { get; }
```

**Type:** [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1 "System.Collections.Generic.IReadOnlyCollection<T>")&lt;[CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;

Source: [Api/OData/SqlFilterTranslator.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SqlFilterTranslator.cs#L76)

## Methods

| Name | Description |
|---|---|
| [Translate(FilterClause)](#translate-microsoft-odata-uriparser-filterclause) | Translates a filter. |

<a id="translate-microsoft-odata-uriparser-filterclause"></a>

### Translate(FilterClause)

Translates a filter.

```csharp
public string Translate(FilterClause filter)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `filter` | [FilterClause](https://learn.microsoft.com/dotnet/api/microsoft.odata.uriparser.filterclause "Microsoft.OData.UriParser.FilterClause") | The parsed filter. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The condition.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The filter uses something that is not supported. |

Source: [Api/OData/SqlFilterTranslator.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SqlFilterTranslator.cs#L88)
