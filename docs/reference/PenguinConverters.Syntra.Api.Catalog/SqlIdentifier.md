# PenguinConverters.Syntra.Api.Catalog.SqlIdentifier class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/SqlIdentifier.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L8)

Writes database identifiers into statements and into the names the API exposes.

```csharp
public static class SqlIdentifier
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlIdentifier  

## Methods

| Name | Description |
|---|---|
| [IsIdentifier(string)](#isidentifier-system-string) | Determines whether a name can be exposed unchanged. |
| [Quote(string)](#quote-system-string) | Quotes an identifier for use in a statement. |
| [Quote(string, string)](#quote-system-string-system-string) | Quotes a schema-qualified object name for use in a statement. |
| [ToExposedName(string)](#toexposedname-system-string) | Turns a database name into the name it is exposed under. |
| [ToExposedNames(IEnumerable&lt;string&gt;)](#toexposednames-system-collections-generic-ienumerable-system-string) | Makes a list of exposed names unique. |

<a id="isidentifier-system-string"></a>

### IsIdentifier(string)

Determines whether a name can be exposed unchanged.

```csharp
public static bool IsIdentifier(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name starts with a letter or an underscore and holds only letters, digits and underscores.

Source: [Api/Catalog/SqlIdentifier.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L41)

<a id="quote-system-string"></a>

### Quote(string)

Quotes an identifier for use in a statement.

```csharp
public static string Quote(string identifier)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `identifier` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The identifier as the catalog holds it. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The identifier in brackets, with every closing bracket in it doubled.

Source: [Api/Catalog/SqlIdentifier.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L17)

<a id="quote-system-string-system-string"></a>

### Quote(string, string)

Quotes a schema-qualified object name for use in a statement.

```csharp
public static string Quote(string schema, string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `schema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the schema. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - Both names quoted and joined by a dot.

Source: [Api/Catalog/SqlIdentifier.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L28)

<a id="toexposedname-system-string"></a>

### ToExposedName(string)

Turns a database name into the name it is exposed under.

```csharp
public static string ToExposedName(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name as the catalog holds it. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The name itself where it is a valid identifier; otherwise the name with every character that is not a letter, a digit or an underscore replaced by an underscore, and an underscore put in front where it would start with a digit.

Source: [Api/Catalog/SqlIdentifier.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L64)

<a id="toexposednames-system-collections-generic-ienumerable-system-string"></a>

### ToExposedNames(IEnumerable&lt;string&gt;)

Makes a list of exposed names unique.

```csharp
public static IReadOnlyList<string> ToExposedNames(IEnumerable<string> names)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `names` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The database names, in order. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - One exposed name per database name; a name another database name already produced is given a numeric suffix.

Source: [Api/Catalog/SqlIdentifier.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/SqlIdentifier.cs#L88)
