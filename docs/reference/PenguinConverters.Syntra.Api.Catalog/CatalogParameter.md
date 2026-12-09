# PenguinConverters.Syntra.Api.Catalog.CatalogParameter class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogParameter.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L6)

A parameter of a table-valued function or a stored procedure.

```csharp
public sealed class CatalogParameter
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogParameter  

## Constructors

| Name | Description |
|---|---|
| [CatalogParameter(string, string, CatalogType, bool, bool, IReadOnlyDictionary&lt;string, string&gt;)](#ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-boolean-system-boolean-system-collections-generic-ireadonlydictionary-system-string-system-string) | Initializes a new instance of the [`CatalogParameter`](CatalogParameter.md) class. |

<a id="ctor-system-string-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-boolean-system-boolean-system-collections-generic-ireadonlydictionary-system-string-system-string"></a>

### CatalogParameter(string, string, CatalogType, bool, bool, IReadOnlyDictionary&lt;string, string&gt;)

Initializes a new instance of the [`CatalogParameter`](CatalogParameter.md) class.

```csharp
public CatalogParameter(string name, string edmName, CatalogType type, bool isOutput, bool isTableValued, IReadOnlyDictionary<string, string> properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the parameter without its leading `@`. |
| `edmName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the parameter is exposed under. |
| `type` | [CatalogType](CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | Data type of the parameter. |
| `isOutput` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the parameter returns a value. |
| `isTableValued` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the parameter takes a table. |
| `properties` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | Extended properties of the parameter, by name. |

Source: [Api/Catalog/CatalogParameter.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L19)

## Properties

| Name | Description |
|---|---|
| [Description](#description) | Gets the description of the parameter, or `null` when it has none. |
| [EdmName](#edmname) | Gets the name the parameter is exposed under. |
| [IsOutput](#isoutput) | Gets a value indicating whether the parameter returns a value. |
| [IsRequired](#isrequired) | Gets a value indicating whether the parameter is declared as one a caller has to supply. |
| [IsSupported](#issupported) | Gets a value indicating whether the API can pass a value for the parameter. |
| [IsTableValued](#istablevalued) | Gets a value indicating whether the parameter takes a table. |
| [Name](#name) | Gets the name of the parameter without its leading `@`. |
| [Properties](#properties) | Gets the extended properties of the parameter, by name. |
| [Type](#type) | Gets the data type of the parameter. |

<a id="description"></a>

### Description

Gets the description of the parameter, or `null` when it has none.

```csharp
public string? Description { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/Catalog/CatalogParameter.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L77)

<a id="edmname"></a>

### EdmName

Gets the name the parameter is exposed under.

```csharp
public string EdmName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogParameter.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L47)

<a id="isoutput"></a>

### IsOutput

Gets a value indicating whether the parameter returns a value.

```csharp
public bool IsOutput { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogParameter.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L57)

<a id="isrequired"></a>

### IsRequired

Gets a value indicating whether the parameter is declared as one a caller has to supply.

```csharp
public bool IsRequired { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogParameter.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L82)

<a id="issupported"></a>

### IsSupported

Gets a value indicating whether the API can pass a value for the parameter.

```csharp
public bool IsSupported { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogParameter.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L72)

<a id="istablevalued"></a>

### IsTableValued

Gets a value indicating whether the parameter takes a table.

```csharp
public bool IsTableValued { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogParameter.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L62)

<a id="name"></a>

### Name

Gets the name of the parameter without its leading `@`.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogParameter.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L42)

<a id="properties"></a>

### Properties

Gets the extended properties of the parameter, by name.

```csharp
public IReadOnlyDictionary<string, string> Properties { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Api/Catalog/CatalogParameter.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L67)

<a id="type"></a>

### Type

Gets the data type of the parameter.

```csharp
public CatalogType Type { get; }
```

**Type:** [CatalogType](CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType")

Source: [Api/Catalog/CatalogParameter.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogParameter.cs#L52)
