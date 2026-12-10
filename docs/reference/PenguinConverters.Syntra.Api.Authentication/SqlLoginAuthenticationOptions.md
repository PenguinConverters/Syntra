# PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationOptions class

Namespace: [PenguinConverters.Syntra.Api.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Authentication/SqlLoginAuthenticationOptions.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationOptions.cs#L9)

Settings of the scheme that authenticates a caller with the user name and password of a SQL Server login, sent with HTTP Basic authentication.

```csharp
public sealed class SqlLoginAuthenticationOptions : AuthenticationSchemeOptions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [AuthenticationSchemeOptions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationschemeoptions "Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions") → SqlLoginAuthenticationOptions  

## Fields

| Name | Description |
|---|---|
| [SectionName](#sectionname) | Name of the configuration section these settings are read from. |

<a id="sectionname"></a>

### SectionName

Name of the configuration section these settings are read from.

```csharp
public const string SectionName = "Authentication:Basic"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginAuthenticationOptions.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationOptions.cs#L16)

## Properties

| Name | Description |
|---|---|
| [Realm](#realm) | Gets or sets the realm named in the challenge sent to a caller that is not authenticated. |
| [RequireHttps](#requirehttps) | Gets or sets a value indicating whether credentials that arrive over an unencrypted request are refused. Behind a proxy that terminates TLS, the forwarded headers of the proxy have to be applied for a request to count as encrypted. |

<a id="realm"></a>

### Realm

Gets or sets the realm named in the challenge sent to a caller that is not authenticated.

```csharp
public string Realm { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginAuthenticationOptions.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationOptions.cs#L25)

<a id="requirehttps"></a>

### RequireHttps

Gets or sets a value indicating whether credentials that arrive over an unencrypted request are refused. Behind a proxy that terminates TLS, the forwarded headers of the proxy have to be applied for a request to count as encrypted.

```csharp
public bool RequireHttps { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Authentication/SqlLoginAuthenticationOptions.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationOptions.cs#L32)
