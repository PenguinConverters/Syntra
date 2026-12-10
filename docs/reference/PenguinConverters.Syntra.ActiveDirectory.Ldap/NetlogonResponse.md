# PenguinConverters.Syntra.ActiveDirectory.Ldap.NetlogonResponse record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L16)

The answer of a domain controller to an LDAP ping: who it is, which site it serves from, and which site the directory assigns to the address the question came from.

```csharp
public sealed record NetlogonResponse : IEquatable<NetlogonResponse>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NetlogonResponse  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[NetlogonResponse](NetlogonResponse.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.NetlogonResponse")&gt;  

## Constructors

| Name | Description |
|---|---|
| [NetlogonResponse(string, string, string, string)](#ctor-system-string-system-string-system-string-system-string) | The answer of a domain controller to an LDAP ping: who it is, which site it serves from, and which site the directory assigns to the address the question came from. |

<a id="ctor-system-string-system-string-system-string-system-string"></a>

### NetlogonResponse(string, string, string, string)

The answer of a domain controller to an LDAP ping: who it is, which site it serves from, and which site the directory assigns to the address the question came from.

```csharp
public NetlogonResponse(string? DnsDomainName, string? DnsHostName, string? DomainControllerSiteName, string? ClientSiteName)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `DnsDomainName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The DNS name of the domain. |
| `DnsHostName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The DNS host name of the domain controller. |
| `DomainControllerSiteName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The site the domain controller belongs to. |
| `ClientSiteName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The site of the client, or `null` when the address of the client lies in no subnet the directory knows. |

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L16)

## Fields

| Name | Description |
|---|---|
| [AttributeName](#attributename) | The RootDSE attribute an LDAP ping reads. |
| [FilterPattern](#filterpattern) | The filter pattern of an LDAP ping asking for the extended response; the placeholder takes the DNS name of the domain. |

<a id="attributename"></a>

### AttributeName

The RootDSE attribute an LDAP ping reads.

```csharp
public const string AttributeName = "netlogon"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L27)

<a id="filterpattern"></a>

### FilterPattern

The filter pattern of an LDAP ping asking for the extended response; the placeholder takes the DNS name of the domain.

```csharp
public const string FilterPattern = "(&(DnsDomain={0})(NtVer=\\06\\00\\00\\00))"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L33)

## Properties

| Name | Description |
|---|---|
| [ClientSiteName](#clientsitename) | The site of the client, or `null` when the address of the client lies in no subnet the directory knows. |
| [DnsDomainName](#dnsdomainname) | The DNS name of the domain. |
| [DnsHostName](#dnshostname) | The DNS host name of the domain controller. |
| [DomainControllerSiteName](#domaincontrollersitename) | The site the domain controller belongs to. |

<a id="clientsitename"></a>

### ClientSiteName

The site of the client, or `null` when the address of the client lies in no subnet the directory knows.

```csharp
public string? ClientSiteName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L20)

<a id="dnsdomainname"></a>

### DnsDomainName

The DNS name of the domain.

```csharp
public string? DnsDomainName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L17)

<a id="dnshostname"></a>

### DnsHostName

The DNS host name of the domain controller.

```csharp
public string? DnsHostName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L18)

<a id="domaincontrollersitename"></a>

### DomainControllerSiteName

The site the domain controller belongs to.

```csharp
public string? DomainControllerSiteName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L19)

## Methods

| Name | Description |
|---|---|
| [TryParse(byte\[\], out NetlogonResponse)](#tryparse-system-byte-penguinconverters-syntra-activedirectory-ldap-netlogonresponse) | Reads the extended response of an LDAP ping. |

<a id="tryparse-system-byte-penguinconverters-syntra-activedirectory-ldap-netlogonresponse"></a>

### TryParse(byte\[\], out NetlogonResponse)

Reads the extended response of an LDAP ping.

```csharp
public static bool TryParse(byte[]? value, out NetlogonResponse? response)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The value of the `netlogon` attribute. |
| `response` | [NetlogonResponse](NetlogonResponse.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.NetlogonResponse")? | The response, or `null` when the value is not an extended response. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the value was read.

Source: [ActiveDirectory/Ldap/NetlogonResponse.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/NetlogonResponse.cs#L75)
