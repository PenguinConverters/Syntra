# PenguinConverters.Syntra.Core.Security.PublisherVerifier class

Namespace: [PenguinConverters.Syntra.Core.Security](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Security/PublisherVerifier.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerifier.cs#L20)

Establishes who produced a file from its Authenticode signature.

```csharp
public static class PublisherVerifier
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PublisherVerifier  

## Remarks

This is the check a strong name cannot make. .NET does not verify strong-name signatures when it loads an assembly, so a public key says which assembly claims to be which; Authenticode says who signed it and that the bytes have not changed since.

Authenticode is a Windows facility. Everywhere else the answer is [`PublisherTrust.NotVerifiable`](PublisherTrust.md#notverifiable), which is a statement about the platform and not about the file.

## Methods

| Name | Description |
|---|---|
| [GetPublisher(string)](#getpublisher-system-string) | Returns the publisher of the file an assembly was loaded from, which is the publisher a connector is expected to share. |
| [Verify(string, string)](#verify-system-string-system-string) | Establishes who produced a file, and whether that is the publisher expected. |

<a id="getpublisher-system-string"></a>

### GetPublisher(string)

Returns the publisher of the file an assembly was loaded from, which is the publisher a connector is expected to share.

```csharp
public static string? GetPublisher(string? path)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The file to read the publisher from. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The common name of the signing certificate, or `null` when there is none.

Source: [Core/Security/PublisherVerifier.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerifier.cs#L119)

<a id="verify-system-string-system-string"></a>

### Verify(string, string)

Establishes who produced a file, and whether that is the publisher expected.

```csharp
public static PublisherVerification Verify(string path, string? expectedSubject)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The file to verify. |
| `expectedSubject` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The common name the signing certificate is expected to carry, or `null` to report the publisher without judging it. |

**Returns:** [PublisherVerification](PublisherVerification.md "PenguinConverters.Syntra.Core.Security.PublisherVerification") - What was established.

Source: [Core/Security/PublisherVerifier.cs line 97](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerifier.cs#L97)
