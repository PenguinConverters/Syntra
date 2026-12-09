# PenguinConverters.Syntra.ActiveDirectory.Security.Permission record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/Permission.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L18)

One right a security descriptor gives a trustee on an object: the subject, the predicate and, with the object holding the descriptor, a complete statement such as "a group may reset the password of the users below an organizational unit".

```csharp
public sealed record Permission : IEquatable<Permission>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Permission  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[Permission](Permission.md "PenguinConverters.Syntra.ActiveDirectory.Security.Permission")&gt;  

## Constructors

| Name | Description |
|---|---|
| [Permission(string, AccessControlType, string, Guid, Guid, SecurityInheritance, bool)](#ctor-system-string-penguinconverters-syntra-activedirectory-security-accesscontroltype-system-string-system-guid-system-guid-penguinconverters-syntra-activedirectory-security-securityinheritance-system-boolean) | One right a security descriptor gives a trustee on an object: the subject, the predicate and, with the object holding the descriptor, a complete statement such as "a group may reset the password of the users below an organizational unit". |

<a id="ctor-system-string-penguinconverters-syntra-activedirectory-security-accesscontroltype-system-string-system-guid-system-guid-penguinconverters-syntra-activedirectory-security-securityinheritance-system-boolean"></a>

### Permission(string, AccessControlType, string, Guid, Guid, SecurityInheritance, bool)

One right a security descriptor gives a trustee on an object: the subject, the predicate and, with the object holding the descriptor, a complete statement such as "a group may reset the password of the users below an organizational unit".

```csharp
public Permission(string TrusteeSid, AccessControlType Type, string Right, Guid ObjectType, Guid InheritedObjectType, SecurityInheritance Inheritance, bool IsInherited)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `TrusteeSid` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The security identifier the right is given to, as `S-1-…` text. |
| `Type` | [AccessControlType](AccessControlType.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType") | Whether the right is granted or denied. |
| `Right` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of one [`DirectoryRights`](DirectoryRights.md) bit, [`Permission.GenericAllRight`](#genericallright) for full control, or [`Permission.OwnerRight`](#ownerright) for the owner of the object. |
| `ObjectType` | [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid") | The property, property set, extended right, validated write or child class the right is limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when it is not limited. |
| `InheritedObjectType` | [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid") | The class of the objects below the right applies to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class. |
| `Inheritance` | [SecurityInheritance](SecurityInheritance.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityInheritance") | The objects the right applies to. |
| `IsInherited` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the right was inherited from an object above. |

Source: [ActiveDirectory/Security/Permission.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L18)

## Fields

| Name | Description |
|---|---|
| [GenericAllRight](#genericallright) | The right standing for every standard and directory right: full control. |
| [OwnerRight](#ownerright) | The right of the owner of an object, who may always read and change its access control list. |

<a id="genericallright"></a>

### GenericAllRight

The right standing for every standard and directory right: full control.

```csharp
public const string GenericAllRight = "GenericAll"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/Permission.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L37)

<a id="ownerright"></a>

### OwnerRight

The right of the owner of an object, who may always read and change its access control list.

```csharp
public const string OwnerRight = "Owner"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/Permission.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L32)

## Properties

| Name | Description |
|---|---|
| [Inheritance](#inheritance) | The objects the right applies to. |
| [InheritedObjectType](#inheritedobjecttype) | The class of the objects below the right applies to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class. |
| [IsInherited](#isinherited) | Whether the right was inherited from an object above. |
| [ObjectType](#objecttype) | The property, property set, extended right, validated write or child class the right is limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when it is not limited. |
| [Right](#right) | The name of one [`DirectoryRights`](DirectoryRights.md) bit, [`Permission.GenericAllRight`](#genericallright) for full control, or [`Permission.OwnerRight`](#ownerright) for the owner of the object. |
| [TrusteeSid](#trusteesid) | The security identifier the right is given to, as `S-1-…` text. |
| [Type](#type) | Whether the right is granted or denied. |

<a id="inheritance"></a>

### Inheritance

The objects the right applies to.

```csharp
public SecurityInheritance Inheritance { get; init; }
```

**Type:** [SecurityInheritance](SecurityInheritance.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityInheritance")

Source: [ActiveDirectory/Security/Permission.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L24)

<a id="inheritedobjecttype"></a>

### InheritedObjectType

The class of the objects below the right applies to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class.

```csharp
public Guid InheritedObjectType { get; init; }
```

**Type:** [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid")

Source: [ActiveDirectory/Security/Permission.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L23)

<a id="isinherited"></a>

### IsInherited

Whether the right was inherited from an object above.

```csharp
public bool IsInherited { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Security/Permission.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L25)

<a id="objecttype"></a>

### ObjectType

The property, property set, extended right, validated write or child class the right is limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when it is not limited.

```csharp
public Guid ObjectType { get; init; }
```

**Type:** [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid")

Source: [ActiveDirectory/Security/Permission.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L22)

<a id="right"></a>

### Right

The name of one [`DirectoryRights`](DirectoryRights.md) bit, [`Permission.GenericAllRight`](#genericallright) for full control, or [`Permission.OwnerRight`](#ownerright) for the owner of the object.

```csharp
public string Right { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/Permission.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L21)

<a id="trusteesid"></a>

### TrusteeSid

The security identifier the right is given to, as `S-1-…` text.

```csharp
public string TrusteeSid { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/Permission.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L19)

<a id="type"></a>

### Type

Whether the right is granted or denied.

```csharp
public AccessControlType Type { get; init; }
```

**Type:** [AccessControlType](AccessControlType.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType")

Source: [ActiveDirectory/Security/Permission.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/Permission.cs#L20)
