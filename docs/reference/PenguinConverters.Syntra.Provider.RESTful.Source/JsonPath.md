# PenguinConverters.Syntra.Provider.RESTful.Source.JsonPath class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/JsonPath.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/JsonPath.cs#L14)

Resolves a dotted path against a parsed JSON document, so that the shape of a response is configuration rather than code.

```csharp
public static class JsonPath
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → JsonPath  

## Remarks

A segment that is an integer indexes an array, which makes `_links.next.0.href` reach into a HAL response. A property name may itself contain dots - `@odata.nextLink` is one - so a whole path that matches a property outright wins before the path is split.

## Fields

| Name | Description |
|---|---|
| [Separator](#separator) | Separator between the segments of a path. |

<a id="separator"></a>

### Separator

Separator between the segments of a path.

```csharp
public const char Separator = '.'
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

Source: [Provider.RESTful/Source/JsonPath.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/JsonPath.cs#L21)

## Methods

| Name | Description |
|---|---|
| [ResolveString(JsonElement, string)](#resolvestring-system-text-json-jsonelement-system-string) | Resolves a path to a non-empty string. |
| [TryResolve(JsonElement, string, out JsonElement)](#tryresolve-system-text-json-jsonelement-system-string-system-text-json-jsonelement) | Resolves a path against an element. |

<a id="resolvestring-system-text-json-jsonelement-system-string"></a>

### ResolveString(JsonElement, string)

Resolves a path to a non-empty string.

```csharp
public static string? ResolveString(JsonElement element, string? path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement "System.Text.Json.JsonElement") | The element to resolve against. |
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The path to resolve, or `null`. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The string the path names, or `null` when the path does not resolve, resolves to a value that is not a string or a number, or resolves to an empty string.

Source: [Provider.RESTful/Source/JsonPath.cs line 98](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/JsonPath.cs#L98)

<a id="tryresolve-system-text-json-jsonelement-system-string-system-text-json-jsonelement"></a>

### TryResolve(JsonElement, string, out JsonElement)

Resolves a path against an element.

```csharp
public static bool TryResolve(JsonElement element, string? path, out JsonElement value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement "System.Text.Json.JsonElement") | The element to resolve against. |
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The path to resolve. An empty path resolves to `element` itself. |
| `value` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement "System.Text.Json.JsonElement") | When this method returns `true`, the element the path names. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the path resolves; otherwise, `false`.

Source: [Provider.RESTful/Source/JsonPath.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/JsonPath.cs#L36)
