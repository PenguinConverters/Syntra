# PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchPage record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L63)

One page of a directory search.

```csharp
public sealed record SearchPage : IEquatable<SearchPage>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SearchPage  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[SearchPage](SearchPage.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchPage")&gt;  

## Constructors

| Name | Description |
|---|---|
| [SearchPage(IReadOnlyList&lt;SearchEntry&gt;, byte\[\])](#ctor-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-searchentry-system-byte) | One page of a directory search. |

<a id="ctor-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-searchentry-system-byte"></a>

### SearchPage(IReadOnlyList&lt;SearchEntry&gt;, byte\[\])

One page of a directory search.

```csharp
public SearchPage(IReadOnlyList<SearchEntry> Entries, byte[]? Cookie)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Entries` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SearchEntry](SearchEntry.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchEntry")&gt; | The entries of the page. |
| `Cookie` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The cookie that continues the search, or `null` when the page is the last. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L63)

## Properties

| Name | Description |
|---|---|
| [Cookie](#cookie) | The cookie that continues the search, or `null` when the page is the last. |
| [Entries](#entries) | The entries of the page. |

<a id="cookie"></a>

### Cookie

The cookie that continues the search, or `null` when the page is the last.

```csharp
public byte[]? Cookie { get; init; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [ActiveDirectory/Ldap/LdapModel.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L65)

<a id="entries"></a>

### Entries

The entries of the page.

```csharp
public IReadOnlyList<SearchEntry> Entries { get; init; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[SearchEntry](SearchEntry.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchEntry")&gt;

Source: [ActiveDirectory/Ldap/LdapModel.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L64)
