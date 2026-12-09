# PenguinConverters.Syntra.Api.Catalog.CatalogObject class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogObject.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L9)

The shape of a database object the API exposes, as the database catalog declares it.

```csharp
public sealed class CatalogObject
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogObject  

## Constructors

| Name | Description |
|---|---|
| [CatalogObject(string, string, CatalogObjectKind, DateTime, IReadOnlyList&lt;CatalogColumn&gt;, IReadOnlyList&lt;CatalogParameter&gt;, IReadOnlyList&lt;string&gt;, IReadOnlyDictionary&lt;string, string&gt;, string)](#ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogobjectkind-system-datetime-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogparameter-system-collections-generic-ireadonlylist-system-string-system-collections-generic-ireadonlydictionary-system-string-system-string-system-string) | Initializes a new instance of the [`CatalogObject`](CatalogObject.md) class. |

<a id="ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogobjectkind-system-datetime-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogcolumn-system-collections-generic-ireadonlylist-penguinconverters-syntra-api-catalog-catalogparameter-system-collections-generic-ireadonlylist-system-string-system-collections-generic-ireadonlydictionary-system-string-system-string-system-string"></a>

### CatalogObject(string, string, CatalogObjectKind, DateTime, IReadOnlyList&lt;CatalogColumn&gt;, IReadOnlyList&lt;CatalogParameter&gt;, IReadOnlyList&lt;string&gt;, IReadOnlyDictionary&lt;string, string&gt;, string)

Initializes a new instance of the [`CatalogObject`](CatalogObject.md) class.

```csharp
public CatalogObject(string schema, string name, CatalogObjectKind kind, DateTime modifiedOn, IReadOnlyList<CatalogColumn> columns, IReadOnlyList<CatalogParameter> parameters, IReadOnlyList<string> primaryKey, IReadOnlyDictionary<string, string> properties, string defaultSchema)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `schema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the schema of the object. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |
| `kind` | [CatalogObjectKind](CatalogObjectKind.md "PenguinConverters.Syntra.Api.Catalog.CatalogObjectKind") | Kind of the object. |
| `modifiedOn` | [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime") | When the object was last altered. |
| `columns` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt; | Columns of the object, in order. |
| `parameters` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogParameter](CatalogParameter.md "PenguinConverters.Syntra.Api.Catalog.CatalogParameter")&gt; | Parameters of the object, in order. |
| `primaryKey` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Names of the primary key columns, in order. |
| `properties` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Extended properties of the object, by name. |
| `defaultSchema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The schema an object name without a schema refers to. |

Source: [Api/Catalog/CatalogObject.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L49)

## Properties

| Name | Description |
|---|---|
| [Columns](#columns) | Gets the columns of the object, in order. A stored procedure has none. |
| [Description](#description) | Gets the description of the object, or `null` when it has none. |
| [ExposedName](#exposedname) | Gets the name the object is addressed by: its name, with the schema in front where the schema is not the default one. |
| [HttpMethod](#httpmethod) | Gets the HTTP method the object answers to. |
| [IsFunction](#isfunction) | Gets a value indicating whether the object is a table-valued function. |
| [IsReadable](#isreadable) | Gets a value indicating whether the object is read rather than executed. |
| [Key](#key) | Gets the columns that identify a row, in order; empty when the object has no key. |
| [Kind](#kind) | Gets the kind of the object. |
| [ModifiedOn](#modifiedon) | Gets when the object was last altered. |
| [Name](#name) | Gets the name of the object. |
| [Parameters](#parameters) | Gets the parameters of the object, in order. A table or a view has none. |
| [Properties](#properties) | Gets the extended properties of the object, by name. |
| [QuotedName](#quotedname) | Gets the schema-qualified name of the object, quoted for use in a statement. |
| [Schema](#schema) | Gets the name of the schema of the object. |
| [TypeName](#typename) | Gets the name of the type that describes a row of the object in the entity data model. |

<a id="columns"></a>

### Columns

Gets the columns of the object, in order. A stored procedure has none.

```csharp
public IReadOnlyList<CatalogColumn> Columns { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;

Source: [Api/Catalog/CatalogObject.cs line 120](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L120)

<a id="description"></a>

### Description

Gets the description of the object, or `null` when it has none.

```csharp
public string? Description { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/Catalog/CatalogObject.cs line 171](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L171)

<a id="exposedname"></a>

### ExposedName

Gets the name the object is addressed by: its name, with the schema in front where the schema is not the default one.

```csharp
public string ExposedName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L141)

<a id="httpmethod"></a>

### HttpMethod

Gets the HTTP method the object answers to.

```csharp
public string HttpMethod { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 151](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L151)

<a id="isfunction"></a>

### IsFunction

Gets a value indicating whether the object is a table-valued function.

```csharp
public bool IsFunction { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogObject.cs line 166](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L166)

<a id="isreadable"></a>

### IsReadable

Gets a value indicating whether the object is read rather than executed.

```csharp
public bool IsReadable { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogObject.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L161)

<a id="key"></a>

### Key

Gets the columns that identify a row, in order; empty when the object has no key.

```csharp
public IReadOnlyList<CatalogColumn> Key { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogColumn](CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")&gt;

Source: [Api/Catalog/CatalogObject.cs line 135](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L135)

<a id="kind"></a>

### Kind

Gets the kind of the object.

```csharp
public CatalogObjectKind Kind { get; }
```

**Type:** [CatalogObjectKind](CatalogObjectKind.md "PenguinConverters.Syntra.Api.Catalog.CatalogObjectKind")

Source: [Api/Catalog/CatalogObject.cs line 110](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L110)

<a id="modifiedon"></a>

### ModifiedOn

Gets when the object was last altered.

```csharp
public DateTime ModifiedOn { get; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")

Source: [Api/Catalog/CatalogObject.cs line 115](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L115)

<a id="name"></a>

### Name

Gets the name of the object.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L105)

<a id="parameters"></a>

### Parameters

Gets the parameters of the object, in order. A table or a view has none.

```csharp
public IReadOnlyList<CatalogParameter> Parameters { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogParameter](CatalogParameter.md "PenguinConverters.Syntra.Api.Catalog.CatalogParameter")&gt;

Source: [Api/Catalog/CatalogObject.cs line 125](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L125)

<a id="properties"></a>

### Properties

Gets the extended properties of the object, by name.

```csharp
public IReadOnlyDictionary<string, string> Properties { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Api/Catalog/CatalogObject.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L130)

<a id="quotedname"></a>

### QuotedName

Gets the schema-qualified name of the object, quoted for use in a statement.

```csharp
public string QuotedName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 156](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L156)

<a id="schema"></a>

### Schema

Gets the name of the schema of the object.

```csharp
public string Schema { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 100](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L100)

<a id="typename"></a>

### TypeName

Gets the name of the type that describes a row of the object in the entity data model.

```csharp
public string TypeName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogObject.cs line 146](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L146)

## Methods

| Name | Description |
|---|---|
| [FindColumn(string)](#findcolumn-system-string) | Finds a column by the name it is exposed under. |
| [FindParameter(string)](#findparameter-system-string) | Finds a parameter by name. |

<a id="findcolumn-system-string"></a>

### FindColumn(string)

Finds a column by the name it is exposed under.

```csharp
public CatalogColumn? FindColumn(string exposedName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `exposedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The exposed name, in any casing. |

**Returns:** [CatalogColumn](CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn")? - The column, or `null` when the object has none of that name.

Source: [Api/Catalog/CatalogObject.cs line 193](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L193)

<a id="findparameter-system-string"></a>

### FindParameter(string)

Finds a parameter by name.

```csharp
public CatalogParameter? FindParameter(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The database name or the exposed name, in any casing, with or without a leading `@`. |

**Returns:** [CatalogParameter](CatalogParameter.md "PenguinConverters.Syntra.Api.Catalog.CatalogParameter")? - The parameter, or `null` when the object has none of that name.

Source: [Api/Catalog/CatalogObject.cs line 205](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogObject.cs#L205)
