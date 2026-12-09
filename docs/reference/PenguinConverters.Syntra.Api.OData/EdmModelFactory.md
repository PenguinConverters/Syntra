# PenguinConverters.Syntra.Api.OData.EdmModelFactory class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/EdmModelFactory.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L12)

Builds entity data models from database objects.

```csharp
public static class EdmModelFactory
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → EdmModelFactory  

## Fields

| Name | Description |
|---|---|
| [ContainerName](#containername) | Name of the entity container of the service. |
| [HttpMethodTermName](#httpmethodtermname) | Name of the annotation term that states the HTTP method an action answers to. |
| [Namespace](#namespace) | Namespace of every type, function and action of the service. |

<a id="containername"></a>

### ContainerName

Name of the entity container of the service.

```csharp
public const string ContainerName = "Container"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/EdmModelFactory.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L24)

<a id="httpmethodtermname"></a>

### HttpMethodTermName

Name of the annotation term that states the HTTP method an action answers to.

```csharp
public const string HttpMethodTermName = "HttpMethod"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/EdmModelFactory.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L29)

<a id="namespace"></a>

### Namespace

Namespace of every type, function and action of the service.

```csharp
public const string Namespace = "Syntra"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/EdmModelFactory.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L19)

## Methods

| Name | Description |
|---|---|
| [CreateQueryModel(CatalogObject)](#createquerymodel-penguinconverters-syntra-api-catalog-catalogobject) | Builds the model the query options of a request for one object are parsed against. |
| [CreateServiceModel(IEnumerable&lt;CatalogObject&gt;, bool)](#createservicemodel-system-collections-generic-ienumerable-penguinconverters-syntra-api-catalog-catalogobject-system-boolean) | Builds the model that describes the whole service to a caller. |
| [GetTypeReference(CatalogType, bool)](#gettypereference-penguinconverters-syntra-api-catalog-catalogtype-system-boolean) | Gets the reference to the primitive type a database type is described as. |

<a id="createquerymodel-penguinconverters-syntra-api-catalog-catalogobject"></a>

### CreateQueryModel(CatalogObject)

Builds the model the query options of a request for one object are parsed against.

```csharp
public static (IEdmModel Model, IEdmStructuredType Type) CreateQueryModel(CatalogObject catalogObject)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `catalogObject` | [CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject") | The object. |

**Returns:** ([IEdmModel](https://learn.microsoft.com/dotnet/api/microsoft.odata.edm.iedmmodel "Microsoft.OData.Edm.IEdmModel") Model, [IEdmStructuredType](https://learn.microsoft.com/dotnet/api/microsoft.odata.edm.iedmstructuredtype "Microsoft.OData.Edm.IEdmStructuredType") Type) - The model and the type of a row of the object in it.

Source: [Api/OData/EdmModelFactory.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L40)

<a id="createservicemodel-system-collections-generic-ienumerable-penguinconverters-syntra-api-catalog-catalogobject-system-boolean"></a>

### CreateServiceModel(IEnumerable&lt;CatalogObject&gt;, bool)

Builds the model that describes the whole service to a caller.

```csharp
public static IEdmModel CreateServiceModel(IEnumerable<CatalogObject> objects, bool allowMultiStatementFunctions)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `objects` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[CatalogObject](../PenguinConverters.Syntra.Api.Catalog/CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject")&gt; | The objects the caller can see. |
| `allowMultiStatementFunctions` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether multi-statement table-valued functions are part of the service. |

**Returns:** [IEdmModel](https://learn.microsoft.com/dotnet/api/microsoft.odata.edm.iedmmodel "Microsoft.OData.Edm.IEdmModel") - A model in which a table or a view with a key is an entity set, a table or a view without one and every table-valued function is a function returning a collection, and every stored procedure is an action.

Source: [Api/OData/EdmModelFactory.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L62)

<a id="gettypereference-penguinconverters-syntra-api-catalog-catalogtype-system-boolean"></a>

### GetTypeReference(CatalogType, bool)

Gets the reference to the primitive type a database type is described as.

```csharp
public static IEdmTypeReference GetTypeReference(CatalogType type, bool isNullable)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The database type. |
| `isNullable` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the value may be absent. |

**Returns:** [IEdmTypeReference](https://learn.microsoft.com/dotnet/api/microsoft.odata.edm.iedmtypereference "Microsoft.OData.Edm.IEdmTypeReference") - The type reference, with length, precision and scale where the type has them.

Source: [Api/OData/EdmModelFactory.cs line 111](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/EdmModelFactory.cs#L111)
