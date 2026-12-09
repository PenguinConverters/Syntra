# PenguinConverters.Syntra.Core.Settings.CertificateSettings class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/CertificateSettings.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L9)

Configuration settings for X.509 certificate-based authentication.

```csharp
public class CertificateSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CertificateSettings  

## Properties

| Name | Description |
|---|---|
| [Password](#password) | Gets or sets the password for the certificate file, if applicable. May be a Keyra-protected value; disclose it with the pipeline's decryptor. |
| [Path](#path) | Gets or sets the file path to a certificate file (PFX/PEM). |
| [StoreLocation](#storelocation) | Gets or sets the certificate store location (e.g., `CurrentUser`, `LocalMachine`). |
| [StoreName](#storename) | Gets or sets the certificate store name (e.g., `My`, `Root`). |
| [Thumbprint](#thumbprint) | Gets or sets the certificate thumbprint for store-based lookup. |

<a id="password"></a>

### Password

Gets or sets the password for the certificate file, if applicable. May be a Keyra-protected value; disclose it with the pipeline's decryptor.

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

Source: [Core/Settings/CertificateSettings.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L37)

<a id="path"></a>

### Path

Gets or sets the file path to a certificate file (PFX/PEM).

```csharp
public string? Path { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Settings/CertificateSettings.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L31)

<a id="storelocation"></a>

### StoreLocation

Gets or sets the certificate store location (e.g., `CurrentUser`, `LocalMachine`).

```csharp
public StoreLocation StoreLocation { get; set; }
```

**Type:** [StoreLocation](https://learn.microsoft.com/dotnet/api/system.security.cryptography.x509certificates.storelocation "System.Security.Cryptography.X509Certificates.StoreLocation")

Source: [Core/Settings/CertificateSettings.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L21)

<a id="storename"></a>

### StoreName

Gets or sets the certificate store name (e.g., `My`, `Root`).

```csharp
public StoreName StoreName { get; set; }
```

**Type:** [StoreName](https://learn.microsoft.com/dotnet/api/system.security.cryptography.x509certificates.storename "System.Security.Cryptography.X509Certificates.StoreName")

Source: [Core/Settings/CertificateSettings.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L16)

<a id="thumbprint"></a>

### Thumbprint

Gets or sets the certificate thumbprint for store-based lookup.

```csharp
public string? Thumbprint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Settings/CertificateSettings.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/CertificateSettings.cs#L26)
