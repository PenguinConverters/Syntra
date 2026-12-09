# PenguinConverters.Syntra.Api.Execution.SqlValueConverter class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/SqlValueConverter.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L14)

Converts values between the request, the database and the response. A value sent to the database always takes the declared type of the column or parameter it is meant for, so no comparison or assignment in a statement converts implicitly.

```csharp
public static class SqlValueConverter
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlValueConverter  

## Methods

| Name | Description |
|---|---|
| [CreateParameter(string, CatalogType, object)](#createparameter-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-object) | Creates a parameter of a declared type. |
| [EnsureFits(object, CatalogType, bool)](#ensurefits-system-object-penguinconverters-syntra-api-catalog-catalogtype-system-boolean) | Verifies that a value fits the declared type it is sent as. A parameter takes the length, precision and scale of its declaration, and a value beyond them would be cut or rounded on the way without a word: a comparison would then select rows the caller did not ask for, and an assignment would store something else than was sent. |
| [FromJson(JsonElement, CatalogType)](#fromjson-system-text-json-jsonelement-penguinconverters-syntra-api-catalog-catalogtype) | Converts a JSON value of a request body to a value of a declared type. |
| [FromLiteral(string, CatalogType)](#fromliteral-system-string-penguinconverters-syntra-api-catalog-catalogtype) | Converts a literal of a request address to a value of a declared type. |
| [FromText(string, CatalogType)](#fromtext-system-string-penguinconverters-syntra-api-catalog-catalogtype) | Converts text to a value of a declared type. |
| [ToText(object)](#totext-system-object) | Converts a value read from the database to text a page can be continued from. |
| [WriteJson(Utf8JsonWriter, object)](#writejson-system-text-json-utf8jsonwriter-system-object) | Writes a value read from the database to a response. |

<a id="createparameter-system-string-penguinconverters-syntra-api-catalog-catalogtype-system-object"></a>

### CreateParameter(string, CatalogType, object)

Creates a parameter of a declared type.

```csharp
public static SqlParameter CreateParameter(string name, CatalogType type, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the parameter, with its leading `@`. |
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value, already of the type `type` stands for. |

**Returns:** [SqlParameter](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparameter "Microsoft.Data.SqlClient.SqlParameter") - A parameter carrying the type, length, precision and scale of the declaration.

Source: [Api/Execution/SqlValueConverter.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L49)

<a id="ensurefits-system-object-penguinconverters-syntra-api-catalog-catalogtype-system-boolean"></a>

### EnsureFits(object, CatalogType, bool)

Verifies that a value fits the declared type it is sent as. A parameter takes the length, precision and scale of its declaration, and a value beyond them would be cut or rounded on the way without a word: a comparison would then select rows the caller did not ask for, and an assignment would store something else than was sent.

```csharp
public static void EnsureFits(object? value, CatalogType type, bool exact)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value, already of the type `type` stands for. |
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |
| `exact` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` for a value a column is compared with, which has to be held by the type exactly, to the last decimal place and fraction of a second. `false` for a value that is assigned, such as the argument of a procedure: text and binary data must not be longer than the type and a number must be within its range, while decimal places and fractions of a second beyond its scale are rounded as the database itself rounds them. |

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The value does not fit; the message says why. |

Source: [Api/Execution/SqlValueConverter.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L141)

<a id="fromjson-system-text-json-jsonelement-penguinconverters-syntra-api-catalog-catalogtype"></a>

### FromJson(JsonElement, CatalogType)

Converts a JSON value of a request body to a value of a declared type.

```csharp
public static object? FromJson(JsonElement element, CatalogType type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement "System.Text.Json.JsonElement") | The JSON value. |
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The value, or `null` for JSON `null`.

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The JSON value is not a value of the declared type. |

Source: [Api/Execution/SqlValueConverter.cs line 212](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L212)

<a id="fromliteral-system-string-penguinconverters-syntra-api-catalog-catalogtype"></a>

### FromLiteral(string, CatalogType)

Converts a literal of a request address to a value of a declared type.

```csharp
public static object? FromLiteral(string literal, CatalogType type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `literal` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The literal: `null`, text in single quotes with an embedded quote doubled, or a bare value. |
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The value, or `null` for the literal `null`.

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The literal is not a value of the declared type. |

Source: [Api/Execution/SqlValueConverter.cs line 192](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L192)

<a id="fromtext-system-string-penguinconverters-syntra-api-catalog-catalogtype"></a>

### FromText(string, CatalogType)

Converts text to a value of a declared type.

```csharp
public static object? FromText(string? text, CatalogType type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The text, or `null`. |
| `type` | [CatalogType](../PenguinConverters.Syntra.Api.Catalog/CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | The declared type. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The value, or `null` for no value.

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | The text is not a value of the declared type. |

Source: [Api/Execution/SqlValueConverter.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L90)

<a id="totext-system-object"></a>

### ToText(object)

Converts a value read from the database to text a page can be continued from.

```csharp
public static string? ToText(object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - Text [`SqlValueConverter.FromText`](#fromtext-system-string-penguinconverters-syntra-api-catalog-catalogtype) converts back to the same value, or `null`.

Source: [Api/Execution/SqlValueConverter.cs line 242](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L242)

<a id="writejson-system-text-json-utf8jsonwriter-system-object"></a>

### WriteJson(Utf8JsonWriter, object)

Writes a value read from the database to a response.

```csharp
public static void WriteJson(Utf8JsonWriter writer, object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `writer` | [Utf8JsonWriter](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonwriter "System.Text.Json.Utf8JsonWriter") | The writer of the response. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | The value. |

**Remarks**

A date and time without an offset is written as coordinated universal time. Binary data is written in Base64.

Source: [Api/Execution/SqlValueConverter.cs line 269](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlValueConverter.cs#L269)
