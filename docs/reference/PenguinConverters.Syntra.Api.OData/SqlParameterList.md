# PenguinConverters.Syntra.Api.OData.SqlParameterList class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/SqlParameterList.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/SqlParameterList.cs#L11)

Collects the parameters of a statement while it is composed and names them.

```csharp
public sealed class SqlParameterList
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlParameterList  

## Properties

| Name | Description |
|---|---|
| [Parameters](#parameters) | Gets the parameters added so far, in order. |

<a id="parameters"></a>

### Parameters

Gets the parameters added so far, in order.

```csharp
public IReadOnlyList<SqlParameter> Parameters { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SqlParameter](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparameter "Microsoft.Data.SqlClient.SqlParameter")&gt;

Source: [Api/OData/SqlParameterList.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/SqlParameterList.cs#L27)

## Methods

| Name | Description |
|---|---|
| [Add(CatalogType, object)](#add-penguinconverters-syntra-api-catalog-catalogtype-system-object) | Adds a parameter of a declared type. |
| [Add(long)](#add-system-int64) | Adds a whole-number parameter. |

<a id="add-penguinconverters-syntra-api-catalog-catalogtype-system-object"></a>

### Add(CatalogType, object)

Adds a parameter of a declared type.

```csharp
public string Add(CatalogType type, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value, already of that type. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The name of the parameter, for use in the statement.

Source: [Api/OData/SqlParameterList.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/SqlParameterList.cs#L39)

<a id="add-system-int64"></a>

### Add(long)

Adds a whole-number parameter.

```csharp
public string Add(long value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") | The value. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The name of the parameter, for use in the statement.

Source: [Api/OData/SqlParameterList.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/SqlParameterList.cs#L51)
