# PenguinConverters.Syntra.Api.OData.ResourcePath class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/ResourcePath.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L7)

The part of a request address that follows the root of the API: the object, and either the arguments of a function or the key of one row.

```csharp
public sealed class ResourcePath
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ResourcePath  

## Properties

| Name | Description |
|---|---|
| [HasArguments](#hasarguments) | Gets a value indicating whether the address carries any argument. |
| [Name](#name) | Gets the name of the object. |
| [NamedArguments](#namedarguments) | Gets the literals given by name inside the parentheses. |
| [PositionalArguments](#positionalarguments) | Gets the literals given without a name: inside the parentheses, or as a segment after the object. |
| [Schema](#schema) | Gets the name of the schema, or `null` for the default schema. |

<a id="hasarguments"></a>

### HasArguments

Gets a value indicating whether the address carries any argument.

```csharp
public bool HasArguments { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ResourcePath.cs line 58](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L58)

<a id="name"></a>

### Name

Gets the name of the object.

```csharp
public string Name { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ResourcePath.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L42)

<a id="namedarguments"></a>

### NamedArguments

Gets the literals given by name inside the parentheses.

```csharp
public IReadOnlyDictionary<string, string> NamedArguments { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Api/OData/ResourcePath.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L47)

<a id="positionalarguments"></a>

### PositionalArguments

Gets the literals given without a name: inside the parentheses, or as a segment after the object.

```csharp
public IReadOnlyList<string> PositionalArguments { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Api/OData/ResourcePath.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L53)

<a id="schema"></a>

### Schema

Gets the name of the schema, or `null` for the default schema.

```csharp
public string? Schema { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/OData/ResourcePath.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L37)

## Methods

| Name | Description |
|---|---|
| [Parse(string)](#parse-system-string) | Parses the part of a request address that follows the root of the API. |

<a id="parse-system-string"></a>

### Parse(string)

Parses the part of a request address that follows the root of the API.

```csharp
public static ResourcePath Parse(string path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The path, already decoded: `Name`, `schema.Name`, `Name(key)`, `Name(a=1,b='x')` or `Name/key`. |

**Returns:** [ResourcePath](ResourcePath.md "PenguinConverters.Syntra.Api.OData.ResourcePath") - The parsed path.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The path is malformed. |

Source: [Api/OData/ResourcePath.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/OData/ResourcePath.cs#L73)
