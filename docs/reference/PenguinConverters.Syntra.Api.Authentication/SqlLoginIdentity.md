# PenguinConverters.Syntra.Api.Authentication.SqlLoginIdentity class

Namespace: [PenguinConverters.Syntra.Api.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Authentication/SqlLoginIdentity.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginIdentity.cs#L9)

A caller authenticated with the user name and password of a SQL Server login. The password is held for the request only, to open the session of the caller, and never by a claim.

```csharp
public sealed class SqlLoginIdentity : ClaimsIdentity
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [ClaimsIdentity](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsidentity "System.Security.Claims.ClaimsIdentity") → SqlLoginIdentity  
Implements: [IIdentity](https://learn.microsoft.com/dotnet/api/system.security.principal.iidentity "System.Security.Principal.IIdentity")  

## Constructors

| Name | Description |
|---|---|
| [SqlLoginIdentity(string, string)](#ctor-system-string-system-string) | Initializes a new instance of the [`SqlLoginIdentity`](SqlLoginIdentity.md) class. |

<a id="ctor-system-string-system-string"></a>

### SqlLoginIdentity(string, string)

Initializes a new instance of the [`SqlLoginIdentity`](SqlLoginIdentity.md) class.

```csharp
public SqlLoginIdentity(string userName, string password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `userName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The user name of the login. |
| `password` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The password of the login. |

Source: [Api/Authentication/SqlLoginIdentity.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginIdentity.cs#L27)

## Fields

| Name | Description |
|---|---|
| [Type](#type) | Authentication type of the identity. |

<a id="type"></a>

### Type

Authentication type of the identity.

```csharp
public const string Type = "SqlLogin"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginIdentity.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginIdentity.cs#L16)

## Properties

| Name | Description |
|---|---|
| [Password](#password) | Gets the password of the login. |
| [UserName](#username) | Gets the user name of the login. |

<a id="password"></a>

### Password

Gets the password of the login.

```csharp
public string Password { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginIdentity.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginIdentity.cs#L46)

<a id="username"></a>

### UserName

Gets the user name of the login.

```csharp
public string UserName { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginIdentity.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginIdentity.cs#L41)
