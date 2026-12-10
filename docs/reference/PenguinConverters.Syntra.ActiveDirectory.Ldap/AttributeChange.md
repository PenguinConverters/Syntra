# PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L94)

One attribute and the values written to it, either as part of a new entry or as a change to an existing one.

```csharp
public sealed record AttributeChange : IEquatable<AttributeChange>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AttributeChange  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[AttributeChange](AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt;  

## Constructors

| Name | Description |
|---|---|
| [AttributeChange(string, AttributeOperation, IReadOnlyList&lt;object&gt;)](#ctor-system-string-penguinconverters-syntra-activedirectory-ldap-attributeoperation-system-collections-generic-ireadonlylist-system-object) | One attribute and the values written to it, either as part of a new entry or as a change to an existing one. |

<a id="ctor-system-string-penguinconverters-syntra-activedirectory-ldap-attributeoperation-system-collections-generic-ireadonlylist-system-object"></a>

### AttributeChange(string, AttributeOperation, IReadOnlyList&lt;object&gt;)

One attribute and the values written to it, either as part of a new entry or as a change to an existing one.

```csharp
public AttributeChange(string Name, AttributeOperation Operation, IReadOnlyList<object> Values)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name. |
| `Operation` | [AttributeOperation](AttributeOperation.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeOperation") | What the change does to the attribute. Ignored when the entry is being created. |
| `Values` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | The values, each a [`string`](https://learn.microsoft.com/dotnet/api/system.string) or a `byte[]`. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L94)

## Properties

| Name | Description |
|---|---|
| [Name](#name) | The attribute name. |
| [Operation](#operation) | What the change does to the attribute. Ignored when the entry is being created. |
| [Values](#values) | The values, each a [`string`](https://learn.microsoft.com/dotnet/api/system.string) or a `byte[]`. |

<a id="name"></a>

### Name

The attribute name.

```csharp
public string Name { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L95)

<a id="operation"></a>

### Operation

What the change does to the attribute. Ignored when the entry is being created.

```csharp
public AttributeOperation Operation { get; init; }
```

**Type:** [AttributeOperation](AttributeOperation.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeOperation")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L96)

<a id="values"></a>

### Values

The values, each a [`string`](https://learn.microsoft.com/dotnet/api/system.string) or a `byte[]`.

```csharp
public IReadOnlyList<object> Values { get; init; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;

Source: [ActiveDirectory/Ldap/LdapModel.cs line 97](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L97)
