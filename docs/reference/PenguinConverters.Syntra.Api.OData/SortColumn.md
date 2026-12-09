# PenguinConverters.Syntra.Api.OData.SortColumn record

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/SortColumn.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SortColumn.cs#L10)

A column rows are ordered by, and the direction.

```csharp
public sealed record SortColumn : IEquatable<SortColumn>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SortColumn  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt;  

## Constructors

| Name | Description |
|---|---|
| [SortColumn(CatalogColumn, bool)](#ctor-penguinconverters-syntra-api-catalog-catalogcolumn-system-boolean) | A column rows are ordered by, and the direction. |

<a id="ctor-penguinconverters-syntra-api-catalog-catalogcolumn-system-boolean"></a>

### SortColumn(CatalogColumn, bool)

A column rows are ordered by, and the direction.

```csharp
public SortColumn(CatalogColumn Column, bool Descending)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Column` | [CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn") | The column. |
| `Descending` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the largest value comes first. |

Source: [Api/OData/SortColumn.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SortColumn.cs#L10)

## Properties

| Name | Description |
|---|---|
| [Column](#column) | The column. |
| [Descending](#descending) | Whether the largest value comes first. |

<a id="column"></a>

### Column

The column.

```csharp
public CatalogColumn Column { get; init; }
```

**Type:** [CatalogColumn](../PenguinConverters.Syntra.Api.Catalog/CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")

Source: [Api/OData/SortColumn.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SortColumn.cs#L10)

<a id="descending"></a>

### Descending

Whether the largest value comes first.

```csharp
public bool Descending { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/SortColumn.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/SortColumn.cs#L10)
