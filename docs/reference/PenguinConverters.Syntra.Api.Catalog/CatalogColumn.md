# PenguinConverters.Syntra.Api.Catalog.CatalogColumn class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogColumn.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L6)

A column of a table, a view or a table-valued function.

```csharp
public sealed class CatalogColumn
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogColumn  

## Constructors

| Name | Description |
|---|---|
| [CatalogColumn(string, string, CatalogType, bool, IReadOnlyDictionary&lt;string, string&gt;)](#ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-boolean-system-collections-generic-ireadonlydictionary-system-string-system-string) | Initializes a new instance of the [`CatalogColumn`](CatalogColumn.md) class. |

<a id="ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-boolean-system-collections-generic-ireadonlydictionary-system-string-system-string"></a>

### CatalogColumn(string, string, CatalogType, bool, IReadOnlyDictionary&lt;string, string&gt;)

Initializes a new instance of the [`CatalogColumn`](CatalogColumn.md) class.

```csharp
public CatalogColumn(string name, string edmName, CatalogType type, bool isNullable, IReadOnlyDictionary<string, string> properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the column in the database. |
| `edmName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the column is exposed under. |
| `type` | [CatalogType](CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | Data type of the column. |
| `isNullable` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the column accepts `NULL`. |
| `properties` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Extended properties of the column, by name. |

Source: [Api/Catalog/CatalogColumn.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L27)

## Fields

| Name | Description |
|---|---|
| [NestingSeparator](#nestingseparator) | The separator that makes a column name a path into a nested object of the response. |

<a id="nestingseparator"></a>

### NestingSeparator

The separator that makes a column name a path into a nested object of the response.

```csharp
public const string NestingSeparator = "=>"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogColumn.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L13)

## Properties

| Name | Description |
|---|---|
| [Description](#description) | Gets the description of the column, or `null` when it has none. |
| [EdmName](#edmname) | Gets the name the column is exposed under: its own name where that is a valid identifier, and otherwise that name with every other character replaced. |
| [IsContent](#iscontent) | Gets a value indicating whether the name of the column is a path into a nested object. Such a column is written to the response and takes no part in filtering, ordering or selection. |
| [IsNullable](#isnullable) | Gets a value indicating whether the column accepts `NULL`. |
| [IsQueryable](#isqueryable) | Gets a value indicating whether the column can be named in a query option. |
| [Name](#name) | Gets the name of the column in the database. |
| [Properties](#properties) | Gets the extended properties of the column, by name. |
| [Type](#type) | Gets the data type of the column. |

<a id="description"></a>

### Description

Gets the description of the column, or `null` when it has none.

```csharp
public string? Description { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/Catalog/CatalogColumn.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L86)

<a id="edmname"></a>

### EdmName

Gets the name the column is exposed under: its own name where that is a valid identifier, and otherwise that name with every other character replaced.

```csharp
public string EdmName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogColumn.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L54)

<a id="iscontent"></a>

### IsContent

Gets a value indicating whether the name of the column is a path into a nested object. Such a column is written to the response and takes no part in filtering, ordering or selection.

```csharp
public bool IsContent { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogColumn.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L76)

<a id="isnullable"></a>

### IsNullable

Gets a value indicating whether the column accepts `NULL`.

```csharp
public bool IsNullable { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogColumn.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L64)

<a id="isqueryable"></a>

### IsQueryable

Gets a value indicating whether the column can be named in a query option.

```csharp
public bool IsQueryable { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogColumn.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L81)

<a id="name"></a>

### Name

Gets the name of the column in the database.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogColumn.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L48)

<a id="properties"></a>

### Properties

Gets the extended properties of the column, by name.

```csharp
public IReadOnlyDictionary<string, string> Properties { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Api/Catalog/CatalogColumn.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L69)

<a id="type"></a>

### Type

Gets the data type of the column.

```csharp
public CatalogType Type { get; }
```

**Type:** [CatalogType](CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType")

Source: [Api/Catalog/CatalogColumn.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogColumn.cs#L59)
