# PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientSettings record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L18)

Describes how an [`ILdapClient`](ILdapClient.md) reaches and authenticates against one directory server.

```csharp
public sealed record LdapClientSettings : IEquatable<LdapClientSettings>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → LdapClientSettings  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[LdapClientSettings](LdapClientSettings.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientSettings")&gt;  

## Constructors

| Name | Description |
|---|---|
| [LdapClientSettings(string, int, bool, AuthType, ReferralChasingOptions, TimeSpan, bool)](#ctor-system-string-system-int32-system-boolean-system-directoryservices-protocols-authtype-system-directoryservices-protocols-referralchasingoptions-system-timespan-system-boolean) | Describes how an [`ILdapClient`](ILdapClient.md) reaches and authenticates against one directory server. |

<a id="ctor-system-string-system-int32-system-boolean-system-directoryservices-protocols-authtype-system-directoryservices-protocols-referralchasingoptions-system-timespan-system-boolean"></a>

### LdapClientSettings(string, int, bool, AuthType, ReferralChasingOptions, TimeSpan, bool)

Describes how an [`ILdapClient`](ILdapClient.md) reaches and authenticates against one directory server.

```csharp
public LdapClientSettings(string Server, int Port, bool SecureSocketLayer, AuthType AuthenticationType, ReferralChasingOptions ReferralChasing, TimeSpan Timeout, bool FullyQualifiedDnsHostName = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Server` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The host name of the directory server. |
| `Port` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The TCP port to connect to. |
| `SecureSocketLayer` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the session is protected with TLS from the first byte (LDAPS). |
| `AuthenticationType` | [AuthType](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.authtype "System.DirectoryServices.Protocols.AuthType") | The bind method requested. A client that cannot honour it binds with the method it supports. |
| `ReferralChasing` | [ReferralChasingOptions](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.referralchasingoptions "System.DirectoryServices.Protocols.ReferralChasingOptions") | Whether and how referrals returned by the server are followed. |
| `Timeout` | [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan") | The longest a single request may take before it is abandoned. |
| `FullyQualifiedDnsHostName` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether `Server` names one host. `false` lets a client that can locate domain controllers treat the name as a domain and connect to one of its controllers. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L18)

## Properties

| Name | Description |
|---|---|
| [AuthenticationType](#authenticationtype) | The bind method requested. A client that cannot honour it binds with the method it supports. |
| [FullyQualifiedDnsHostName](#fullyqualifieddnshostname) | Whether `Server` names one host. `false` lets a client that can locate domain controllers treat the name as a domain and connect to one of its controllers. |
| [Port](#port) | The TCP port to connect to. |
| [ReferralChasing](#referralchasing) | Whether and how referrals returned by the server are followed. |
| [SecureSocketLayer](#securesocketlayer) | Whether the session is protected with TLS from the first byte (LDAPS). |
| [Server](#server) | The host name of the directory server. |
| [Timeout](#timeout) | The longest a single request may take before it is abandoned. |

<a id="authenticationtype"></a>

### AuthenticationType

The bind method requested. A client that cannot honour it binds with the method it supports.

```csharp
public AuthType AuthenticationType { get; init; }
```

**Type:** [AuthType](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.authtype "System.DirectoryServices.Protocols.AuthType")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L22)

<a id="fullyqualifieddnshostname"></a>

### FullyQualifiedDnsHostName

Whether `Server` names one host. `false` lets a client that can locate domain controllers treat the name as a domain and connect to one of its controllers.

```csharp
public bool FullyQualifiedDnsHostName { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L25)

<a id="port"></a>

### Port

The TCP port to connect to.

```csharp
public int Port { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L20)

<a id="referralchasing"></a>

### ReferralChasing

Whether and how referrals returned by the server are followed.

```csharp
public ReferralChasingOptions ReferralChasing { get; init; }
```

**Type:** [ReferralChasingOptions](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.referralchasingoptions "System.DirectoryServices.Protocols.ReferralChasingOptions")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L23)

<a id="securesocketlayer"></a>

### SecureSocketLayer

Whether the session is protected with TLS from the first byte (LDAPS).

```csharp
public bool SecureSocketLayer { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L21)

<a id="server"></a>

### Server

The host name of the directory server.

```csharp
public string Server { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L19)

<a id="timeout"></a>

### Timeout

The longest a single request may take before it is abandoned.

```csharp
public TimeSpan Timeout { get; init; }
```

**Type:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L24)
