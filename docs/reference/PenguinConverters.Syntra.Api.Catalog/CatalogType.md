# PenguinConverters.Syntra.Api.Catalog.CatalogType class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogType.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L9)

The data type of a column or parameter as the database catalog declares it.

```csharp
public sealed class CatalogType
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogType  

## Constructors

| Name | Description |
|---|---|
| [CatalogType(string, int, byte, byte)](#ctor-system-string-system-int32-system-byte-system-byte) | Initializes a new instance of the [`CatalogType`](CatalogType.md) class. |

<a id="ctor-system-string-system-int32-system-byte-system-byte"></a>

### CatalogType(string, int, byte, byte)

Initializes a new instance of the [`CatalogType`](CatalogType.md) class.

```csharp
public CatalogType(string? typeName, int maxLengthBytes, byte precision, byte scale)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `typeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Name of the system type, or `null` when it has none. |
| `maxLengthBytes` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Maximum length in bytes; `-1` for an unbounded type. |
| `precision` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte") | Precision of a numeric or temporal type. |
| `scale` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte") | Scale of a numeric or temporal type. |

Source: [Api/Catalog/CatalogType.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L20)

## Properties

| Name | Description |
|---|---|
| [DbType](#dbtype) | Gets the type a parameter of this type is sent as. |
| [EdmKind](#edmkind) | Gets the primitive type this type is described as in the entity data model. |
| [IsSortable](#issortable) | Gets a value indicating whether rows can be ordered by, and a page can be continued from, a value of this type. |
| [IsSupported](#issupported) | Gets a value indicating whether a value of this type can be read and written by the API. |
| [IsText](#istext) | Gets a value indicating whether the type holds text. |
| [IsUnicode](#isunicode) | Gets a value indicating whether the type holds Unicode text. |
| [MaxLength](#maxlength) | Gets the maximum length, in characters for a character type and in bytes for a binary type; `-1` for an unbounded type. |
| [Precision](#precision) | Gets the precision of a numeric or temporal type. |
| [Scale](#scale) | Gets the scale of a numeric or temporal type. |
| [TypeName](#typename) | Gets the name of the system type. |

<a id="dbtype"></a>

### DbType

Gets the type a parameter of this type is sent as.

```csharp
public SqlDbType DbType { get; }
```

**Type:** [SqlDbType](https://learn.microsoft.com/dotnet/api/system.data.sqldbtype "System.Data.SqlDbType")

Source: [Api/Catalog/CatalogType.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L49)

<a id="edmkind"></a>

### EdmKind

Gets the primitive type this type is described as in the entity data model.

```csharp
public EdmPrimitiveTypeKind EdmKind { get; }
```

**Type:** [EdmPrimitiveTypeKind](https://learn.microsoft.com/dotnet/api/microsoft.odata.edm.edmprimitivetypekind "Microsoft.OData.Edm.EdmPrimitiveTypeKind")

Source: [Api/Catalog/CatalogType.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L54)

<a id="issortable"></a>

### IsSortable

Gets a value indicating whether rows can be ordered by, and a page can be continued from, a value of this type.

```csharp
public bool IsSortable { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogType.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L92)

<a id="issupported"></a>

### IsSupported

Gets a value indicating whether a value of this type can be read and written by the API.

```csharp
public bool IsSupported { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogType.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L59)

<a id="istext"></a>

### IsText

Gets a value indicating whether the type holds text.

```csharp
public bool IsText { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogType.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L80)

<a id="isunicode"></a>

### IsUnicode

Gets a value indicating whether the type holds Unicode text.

```csharp
public bool IsUnicode { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Catalog/CatalogType.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L86)

<a id="maxlength"></a>

### MaxLength

Gets the maximum length, in characters for a character type and in bytes for a binary type; `-1` for an unbounded type.

```csharp
public int MaxLength { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Catalog/CatalogType.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L65)

<a id="precision"></a>

### Precision

Gets the precision of a numeric or temporal type.

```csharp
public byte Precision { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [Api/Catalog/CatalogType.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L70)

<a id="scale"></a>

### Scale

Gets the scale of a numeric or temporal type.

```csharp
public byte Scale { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [Api/Catalog/CatalogType.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L75)

<a id="typename"></a>

### TypeName

Gets the name of the system type.

```csharp
public string TypeName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/CatalogType.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogType.cs#L44)
