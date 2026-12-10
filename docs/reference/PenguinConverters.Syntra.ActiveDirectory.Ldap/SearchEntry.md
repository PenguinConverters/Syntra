# PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchEntry record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L54)

One entry returned by a directory search, with every attribute value as the bytes the server sent.

```csharp
public sealed record SearchEntry : IEquatable<SearchEntry>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SearchEntry  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[SearchEntry](SearchEntry.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchEntry")&gt;  

## Constructors

| Name | Description |
|---|---|
| [SearchEntry(string, IReadOnlyDictionary&lt;string, byte\[\]\[\]&gt;)](#ctor-system-string-system-collections-generic-ireadonlydictionary-system-string-system-byte) | One entry returned by a directory search, with every attribute value as the bytes the server sent. |

<a id="ctor-system-string-system-collections-generic-ireadonlydictionary-system-string-system-byte"></a>

### SearchEntry(string, IReadOnlyDictionary&lt;string, byte\[\]\[\]&gt;)

One entry returned by a directory search, with every attribute value as the bytes the server sent.

```csharp
public SearchEntry(string DistinguishedName, IReadOnlyDictionary<string, byte[][]> Attributes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `DistinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the entry. |
| `Attributes` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][]&gt; | The attribute values keyed by attribute description, compared without regard to case. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L54)

## Properties

| Name | Description |
|---|---|
| [Attributes](#attributes) | The attribute values keyed by attribute description, compared without regard to case. |
| [DistinguishedName](#distinguishedname) | The distinguished name of the entry. |

<a id="attributes"></a>

### Attributes

The attribute values keyed by attribute description, compared without regard to case.

```csharp
public IReadOnlyDictionary<string, byte[][]> Attributes { get; init; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][]&gt;

Source: [ActiveDirectory/Ldap/LdapModel.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L56)

<a id="distinguishedname"></a>

### DistinguishedName

The distinguished name of the entry.

```csharp
public string DistinguishedName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L55)
