# PenguinConverters.Syntra.Core.Extensions.UrlResolver class

Namespace: [PenguinConverters.Syntra.Core.Extensions](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Extensions/UrlResolver.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Extensions/UrlResolver.cs#L21)

Resolves the URLs a configuration and an API response state, which may be absolute or relative.

```csharp
public static class UrlResolver
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → UrlResolver  

## Remarks

Whether a string is an absolute URL cannot be settled by [`UriKind.Absolute`](https://learn.microsoft.com/dotnet/api/system.urikind.absolute) alone. On a Unix host a leading slash makes `/api/jwt/login` an absolute `file` URL, so a root-relative endpoint parses successfully and then addresses the local filesystem instead of the API - on Linux only, which is where the service host runs. Only an `http` or `https` URL is treated as absolute here; anything else is resolved against its base.

This lives in the core rather than in one connector because every connector that reads an HTTP API has to settle the same question, and each one answering it separately is how the mistake gets made again.

## Methods

| Name | Description |
|---|---|
| [IsAbsolute(string, out Uri)](#isabsolute-system-string-system-uri) | Determines whether a URL addresses an API on its own. |
| [Resolve(string, string)](#resolve-system-string-system-string) | Resolves a URL against the request it was stated relative to. |

<a id="isabsolute-system-string-system-uri"></a>

### IsAbsolute(string, out Uri)

Determines whether a URL addresses an API on its own.

```csharp
public static bool IsAbsolute(string? url, out Uri? absolute)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The URL. |
| `absolute` | [Uri](https://learn.microsoft.com/dotnet/api/system.uri "System.Uri")? | When this method returns `true`, the parsed URL. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the URL is an absolute web URL; otherwise, `false`.

Source: [Core/Extensions/UrlResolver.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Extensions/UrlResolver.cs#L31)

<a id="resolve-system-string-system-string"></a>

### Resolve(string, string)

Resolves a URL against the request it was stated relative to.

```csharp
public static string Resolve(string baseUrl, string url)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `baseUrl` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The absolute URL to resolve against. |
| `url` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The URL, absolute or relative. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The absolute URL.

Source: [Core/Extensions/UrlResolver.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Extensions/UrlResolver.cs#L55)
