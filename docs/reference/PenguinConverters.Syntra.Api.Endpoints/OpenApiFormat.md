# PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/OpenApiFormat.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L10)

A format the OpenAPI description is written in, with its file extension and its media type, and the choice of a format from the `Accept` header of a request.

```csharp
public sealed class OpenApiFormat
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → OpenApiFormat  

## Fields

| Name | Description |
|---|---|
| [Json](#json) | The JSON format, file extension `json`, media type `application/json`. |
| [Yaml](#yaml) | The YAML format, file extension `yaml`, media type `application/yaml`. |

<a id="json"></a>

### Json

The JSON format, file extension `json`, media type `application/json`.

```csharp
public static readonly OpenApiFormat Json
```

**Type:** [OpenApiFormat](OpenApiFormat.md "PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat")

Source: [Api/Endpoints/OpenApiFormat.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L17)

<a id="yaml"></a>

### Yaml

The YAML format, file extension `yaml`, media type `application/yaml`.

```csharp
public static readonly OpenApiFormat Yaml
```

**Type:** [OpenApiFormat](OpenApiFormat.md "PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat")

Source: [Api/Endpoints/OpenApiFormat.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L22)

## Properties

| Name | Description |
|---|---|
| [ContentType](#contenttype) | Gets the content type the description is answered with. |
| [Extension](#extension) | Gets the file extension of the format, without the dot. |

<a id="contenttype"></a>

### ContentType

Gets the content type the description is answered with.

```csharp
public string ContentType { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Endpoints/OpenApiFormat.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L64)

<a id="extension"></a>

### Extension

Gets the file extension of the format, without the dot.

```csharp
public string Extension { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Endpoints/OpenApiFormat.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L59)

## Methods

| Name | Description |
|---|---|
| [FromExtension(string)](#fromextension-system-string) | Finds the format with a file extension. |
| [Negotiate(StringValues)](#negotiate-microsoft-extensions-primitives-stringvalues) | Chooses the format a request asks for in its `Accept` header. |

<a id="fromextension-system-string"></a>

### FromExtension(string)

Finds the format with a file extension.

```csharp
public static OpenApiFormat? FromExtension(string extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The file extension, without the dot; case is ignored. |

**Returns:** [OpenApiFormat](OpenApiFormat.md "PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat")? - The format, or `null` when no format has the extension.

Source: [Api/Endpoints/OpenApiFormat.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L141)

<a id="negotiate-microsoft-extensions-primitives-stringvalues"></a>

### Negotiate(StringValues)

Chooses the format a request asks for in its `Accept` header.

```csharp
public static OpenApiFormat Negotiate(StringValues accept)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `accept` | [StringValues](https://learn.microsoft.com/dotnet/api/microsoft.extensions.primitives.stringvalues "Microsoft.Extensions.Primitives.StringValues") | The values of the `Accept` header. |

**Returns:** [OpenApiFormat](OpenApiFormat.md "PenguinConverters.Syntra.Api.Endpoints.OpenApiFormat") - The format of the served media type with the highest quality; among equal qualities the one whose media range is listed first in the header. JSON when the header is absent or empty.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The header is malformed, answered with status 400; or it gives every served media type a quality of zero, answered with status 406. |

**Remarks**

JSON is served as `application/json`; YAML as `application/yaml`, `application/x-yaml`, `text/yaml` or `text/x-yaml`. A served media type takes the quality of the most specific media range that covers it, so `application/json;q=0, */*` selects YAML. Parameters of a media range other than its quality are ignored. `*/*` and `application/*` select JSON, `text/*` selects YAML.

Source: [Api/Endpoints/OpenApiFormat.cs line 91](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/OpenApiFormat.cs#L91)
