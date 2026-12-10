# PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchQuery record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L40)

Describes one directory search.

```csharp
public sealed record SearchQuery : IEquatable<SearchQuery>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SearchQuery  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[SearchQuery](SearchQuery.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchQuery")&gt;  

## Constructors

| Name | Description |
|---|---|
| [SearchQuery(string, string, SearchScope, IReadOnlyList&lt;string&gt;, int, bool, SecurityMasks)](#ctor-system-string-system-string-system-directoryservices-protocols-searchscope-system-collections-generic-ireadonlylist-system-string-system-int32-system-boolean-system-directoryservices-protocols-securitymasks) | Describes one directory search. |

<a id="ctor-system-string-system-string-system-directoryservices-protocols-searchscope-system-collections-generic-ireadonlylist-system-string-system-int32-system-boolean-system-directoryservices-protocols-securitymasks"></a>

### SearchQuery(string, string, SearchScope, IReadOnlyList&lt;string&gt;, int, bool, SecurityMasks)

Describes one directory search.

```csharp
public SearchQuery(string BaseDn, string Filter, SearchScope Scope, IReadOnlyList<string>? Attributes, int PageSize, bool ShowDeleted, SecurityMasks SecurityDescriptorFlags = None)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `BaseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name the search starts at; empty addresses the RootDSE. |
| `Filter` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The LDAP search filter. |
| `Scope` | [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope") | How far below `BaseDn` the search reaches. |
| `Attributes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The attributes to return; `null` or empty returns every user attribute. |
| `PageSize` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of entries per page; `0` requests the result in a single response. |
| `ShowDeleted` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether tombstones and recycled objects are included in the result. |
| `SecurityDescriptorFlags` | [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks") | The parts of `nTSecurityDescriptor` the server returns, sent as the security descriptor flags control; [`SecurityMasks.None`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks.none) sends no control. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L40)

## Properties

| Name | Description |
|---|---|
| [Attributes](#attributes) | The attributes to return; `null` or empty returns every user attribute. |
| [BaseDn](#basedn) | The distinguished name the search starts at; empty addresses the RootDSE. |
| [Filter](#filter) | The LDAP search filter. |
| [PageSize](#pagesize) | The number of entries per page; `0` requests the result in a single response. |
| [Scope](#scope) | How far below `BaseDn` the search reaches. |
| [SecurityDescriptorFlags](#securitydescriptorflags) | The parts of `nTSecurityDescriptor` the server returns, sent as the security descriptor flags control; [`SecurityMasks.None`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks.none) sends no control. |
| [ShowDeleted](#showdeleted) | Whether tombstones and recycled objects are included in the result. |

<a id="attributes"></a>

### Attributes

The attributes to return; `null` or empty returns every user attribute.

```csharp
public IReadOnlyList<string>? Attributes { get; init; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

Source: [ActiveDirectory/Ldap/LdapModel.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L44)

<a id="basedn"></a>

### BaseDn

The distinguished name the search starts at; empty addresses the RootDSE.

```csharp
public string BaseDn { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L41)

<a id="filter"></a>

### Filter

The LDAP search filter.

```csharp
public string Filter { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L42)

<a id="pagesize"></a>

### PageSize

The number of entries per page; `0` requests the result in a single response.

```csharp
public int PageSize { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L45)

<a id="scope"></a>

### Scope

How far below `BaseDn` the search reaches.

```csharp
public SearchScope Scope { get; init; }
```

**Type:** [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L43)

<a id="securitydescriptorflags"></a>

### SecurityDescriptorFlags

The parts of `nTSecurityDescriptor` the server returns, sent as the security descriptor flags control; [`SecurityMasks.None`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks.none) sends no control.

```csharp
public SecurityMasks SecurityDescriptorFlags { get; init; }
```

**Type:** [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L47)

<a id="showdeleted"></a>

### ShowDeleted

Whether tombstones and recycled objects are included in the result.

```csharp
public bool ShowDeleted { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L46)
