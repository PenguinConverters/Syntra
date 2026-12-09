# PenguinConverters.Syntra.Core.Security.PublisherVerification record

Namespace: [PenguinConverters.Syntra.Core.Security](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Security/PublisherVerification.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L18)

What was established about who produced a file.

```csharp
public sealed record PublisherVerification : IEquatable<PublisherVerification>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PublisherVerification  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[PublisherVerification](PublisherVerification.md "PenguinConverters.Syntra.Core.Security.PublisherVerification")&gt;  

## Constructors

| Name | Description |
|---|---|
| [PublisherVerification(PublisherTrust, string, string, string)](#ctor-penguinconverters-syntra-core-security-publishertrust-system-string-system-string-system-string) | What was established about who produced a file. |

<a id="ctor-penguinconverters-syntra-core-security-publishertrust-system-string-system-string-system-string"></a>

### PublisherVerification(PublisherTrust, string, string, string)

What was established about who produced a file.

```csharp
public PublisherVerification(PublisherTrust Trust, string? Subject, string? Thumbprint, string? Detail = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Trust` | [PublisherTrust](PublisherTrust.md "PenguinConverters.Syntra.Core.Security.PublisherTrust") | What could be established. |
| `Subject` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The common name of the signing certificate, or `null` when the file carries no usable signature. |
| `Thumbprint` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The SHA-1 thumbprint of the signing certificate, which is what a certificate store and a signature dialog show, or `null` when there is no signature to take one from. |
| `Detail` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The reason behind [`PublisherVerification.Trust`](#trust) when it is worth reporting, or `null`. |

Source: [Core/Security/PublisherVerification.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L18)

## Properties

| Name | Description |
|---|---|
| [Detail](#detail) | The reason behind [`PublisherVerification.Trust`](#trust) when it is worth reporting, or `null`. |
| [Subject](#subject) | The common name of the signing certificate, or `null` when the file carries no usable signature. |
| [Thumbprint](#thumbprint) | The SHA-1 thumbprint of the signing certificate, which is what a certificate store and a signature dialog show, or `null` when there is no signature to take one from. |
| [Trust](#trust) | What could be established. |

<a id="detail"></a>

### Detail

The reason behind [`PublisherVerification.Trust`](#trust) when it is worth reporting, or `null`.

```csharp
public string? Detail { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Security/PublisherVerification.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L22)

<a id="subject"></a>

### Subject

The common name of the signing certificate, or `null` when the file carries no usable signature.

```csharp
public string? Subject { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Security/PublisherVerification.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L20)

<a id="thumbprint"></a>

### Thumbprint

The SHA-1 thumbprint of the signing certificate, which is what a certificate store and a signature dialog show, or `null` when there is no signature to take one from.

```csharp
public string? Thumbprint { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Security/PublisherVerification.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L21)

<a id="trust"></a>

### Trust

What could be established.

```csharp
public PublisherTrust Trust { get; init; }
```

**Type:** [PublisherTrust](PublisherTrust.md "PenguinConverters.Syntra.Core.Security.PublisherTrust")

Source: [Core/Security/PublisherVerification.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherVerification.cs#L19)
