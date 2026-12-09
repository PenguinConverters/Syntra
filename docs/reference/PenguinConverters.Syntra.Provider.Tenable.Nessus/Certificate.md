# PenguinConverters.Syntra.Provider.Tenable.Nessus.Certificate class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/Certificate.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L6)

An X.509 certificate a host presented, as read out of the PEM a plugin printed.

```csharp
public class Certificate : NessusRecord
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") → Certificate  
Implements: [INessusRecord](INessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.INessusRecord")  

## Properties

| Name | Description |
|---|---|
| [CriticalExtensions](#criticalextensions) | Gets or sets the extensions the certificate marks critical. |
| [Expired](#expired) | Gets or sets a value indicating whether the validity period has passed. |
| [ExtendedKeyUsage](#extendedkeyusage) | Gets or sets the extended key usages the certificate permits. |
| [HasPrivateKey](#hasprivatekey) | Gets or sets a value indicating whether the private key was presented alongside the certificate. Always `false` for one read out of a scan, which sees only the public half. |
| [Issuer](#issuer) | Gets or sets the full distinguished name of the issuer. |
| [IssuerFriendlyName](#issuerfriendlyname) | Gets or sets the common name of the issuer. |
| [KeySize](#keysize) | Gets or sets the size of the public key in bits, or `null` when the key is of an algorithm whose size this connector does not read. |
| [KeyUsage](#keyusage) | Gets or sets the key usages the certificate permits. |
| [PEM](#pem) | Gets or sets the PEM the certificate was read from. |
| [PublicKeyAlgorithm](#publickeyalgorithm) | Gets or sets the algorithm of the public key the certificate carries. |
| [SelfSigned](#selfsigned) | Gets or sets a value indicating whether the certificate issued itself. |
| [SignatureAlgorithm](#signaturealgorithm) | Gets or sets the algorithm the certificate was signed with. |
| [Subject](#subject) | Gets or sets the full distinguished name of the subject. |
| [SubjectAlternativeNames](#subjectalternativenames) | Gets or sets the subject alternative names the certificate covers. |
| [SubjectFriendlyName](#subjectfriendlyname) | Gets or sets the common name of the subject. |
| [ThumbprintSHA1](#thumbprintsha1) | Gets or sets the SHA-1 digest of the encoded certificate, which is what a scanner, a browser and a certificate store have historically shown and is kept for matching against those. It is not relied on to distinguish two certificates. |
| [ThumbprintSHA256](#thumbprintsha256) | Gets or sets the SHA-256 digest of the encoded certificate. |
| [ValidFrom](#validfrom) | Gets or sets the first day the certificate is valid. |
| [ValidUntil](#validuntil) | Gets or sets the last day the certificate is valid. |
| [ValidityDays](#validitydays) | Gets or sets the span of the validity period in whole days, which is what a policy on maximum certificate lifetime is expressed against. |

<a id="criticalextensions"></a>

### CriticalExtensions

Gets or sets the extensions the certificate marks critical.

```csharp
public List<string>? CriticalExtensions { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

Source: [Provider.Tenable/Nessus/Certificate.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L94)

<a id="expired"></a>

### Expired

Gets or sets a value indicating whether the validity period has passed.

```csharp
public bool Expired { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Provider.Tenable/Nessus/Certificate.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L54)

<a id="extendedkeyusage"></a>

### ExtendedKeyUsage

Gets or sets the extended key usages the certificate permits.

```csharp
public string? ExtendedKeyUsage { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 109](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L109)

<a id="hasprivatekey"></a>

### HasPrivateKey

Gets or sets a value indicating whether the private key was presented alongside the certificate. Always `false` for one read out of a scan, which sees only the public half.

```csharp
public bool HasPrivateKey { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Provider.Tenable/Nessus/Certificate.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L61)

<a id="issuer"></a>

### Issuer

Gets or sets the full distinguished name of the issuer.

```csharp
public string? Issuer { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L18)

<a id="issuerfriendlyname"></a>

### IssuerFriendlyName

Gets or sets the common name of the issuer.

```csharp
public string? IssuerFriendlyName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L28)

<a id="keysize"></a>

### KeySize

Gets or sets the size of the public key in bits, or `null` when the key is of an algorithm whose size this connector does not read.

```csharp
public int? KeySize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L89)

<a id="keyusage"></a>

### KeyUsage

Gets or sets the key usages the certificate permits.

```csharp
public string? KeyUsage { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 104](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L104)

<a id="pem"></a>

### PEM

Gets or sets the PEM the certificate was read from.

```csharp
public string? PEM { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L114)

<a id="publickeyalgorithm"></a>

### PublicKeyAlgorithm

Gets or sets the algorithm of the public key the certificate carries.

```csharp
public string? PublicKeyAlgorithm { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L71)

<a id="selfsigned"></a>

### SelfSigned

Gets or sets a value indicating whether the certificate issued itself.

```csharp
public bool SelfSigned { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Provider.Tenable/Nessus/Certificate.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L33)

<a id="signaturealgorithm"></a>

### SignatureAlgorithm

Gets or sets the algorithm the certificate was signed with.

```csharp
public string? SignatureAlgorithm { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L66)

<a id="subject"></a>

### Subject

Gets or sets the full distinguished name of the subject.

```csharp
public string? Subject { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L13)

<a id="subjectalternativenames"></a>

### SubjectAlternativeNames

Gets or sets the subject alternative names the certificate covers.

```csharp
public string? SubjectAlternativeNames { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 99](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L99)

<a id="subjectfriendlyname"></a>

### SubjectFriendlyName

Gets or sets the common name of the subject.

```csharp
public string? SubjectFriendlyName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L23)

<a id="thumbprintsha1"></a>

### ThumbprintSHA1

Gets or sets the SHA-1 digest of the encoded certificate, which is what a scanner, a browser and a certificate store have historically shown and is kept for matching against those. It is not relied on to distinguish two certificates.

```csharp
public string? ThumbprintSHA1 { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L83)

<a id="thumbprintsha256"></a>

### ThumbprintSHA256

Gets or sets the SHA-256 digest of the encoded certificate.

```csharp
public string? ThumbprintSHA256 { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L76)

<a id="validfrom"></a>

### ValidFrom

Gets or sets the first day the certificate is valid.

```csharp
public string? ValidFrom { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L38)

<a id="validuntil"></a>

### ValidUntil

Gets or sets the last day the certificate is valid.

```csharp
public string? ValidUntil { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Tenable/Nessus/Certificate.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L43)

<a id="validitydays"></a>

### ValidityDays

Gets or sets the span of the validity period in whole days, which is what a policy on maximum certificate lifetime is expressed against.

```csharp
public int ValidityDays { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.Tenable/Nessus/Certificate.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tenable/Nessus/Certificate.cs#L49)
