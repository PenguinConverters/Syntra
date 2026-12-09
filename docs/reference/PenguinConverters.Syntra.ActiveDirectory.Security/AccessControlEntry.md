# PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlEntry record

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/AccessControlEntry.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L17)

One entry of the discretionary access control list of an Active Directory object.

```csharp
public sealed record AccessControlEntry : IEquatable<AccessControlEntry>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AccessControlEntry  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[AccessControlEntry](AccessControlEntry.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlEntry")&gt;  

## Constructors

| Name | Description |
|---|---|
| [AccessControlEntry(AccessControlType, DirectoryRights, string, Guid, Guid, byte)](#ctor-penguinconverters-syntra-activedirectory-security-accesscontroltype-penguinconverters-syntra-activedirectory-security-directoryrights-system-string-system-guid-system-guid-system-byte) | One entry of the discretionary access control list of an Active Directory object. |

<a id="ctor-penguinconverters-syntra-activedirectory-security-accesscontroltype-penguinconverters-syntra-activedirectory-security-directoryrights-system-string-system-guid-system-guid-system-byte"></a>

### AccessControlEntry(AccessControlType, DirectoryRights, string, Guid, Guid, byte)

One entry of the discretionary access control list of an Active Directory object.

```csharp
public AccessControlEntry(AccessControlType Type, DirectoryRights Rights, string TrusteeSid, Guid ObjectType, Guid InheritedObjectType, byte Flags)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Type` | [AccessControlType](AccessControlType.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType") | Whether the entry grants or denies its rights. |
| `Rights` | [DirectoryRights](DirectoryRights.md "PenguinConverters.Syntra.ActiveDirectory.Security.DirectoryRights") | The access mask. |
| `TrusteeSid` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The security identifier the entry applies to, as `S-1-…` text. |
| `ObjectType` | [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid") | The property, property set, extended right, validated write or child class the rights are limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when they are not limited. |
| `InheritedObjectType` | [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid") | The class of the objects below that inherit the entry; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class. |
| `Flags` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte") | The ACE flags: inheritance and whether the entry was inherited. |

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L17)

## Fields

| Name | Description |
|---|---|
| [ContainerInheritFlag](#containerinheritflag) | The ACE flag that passes the entry on to container objects below. |
| [InheritOnlyFlag](#inheritonlyflag) | The ACE flag that keeps the entry from applying to the object holding it. |
| [InheritedFlag](#inheritedflag) | The ACE flag that marks an entry inherited from an object above. |
| [NoPropagateInheritFlag](#nopropagateinheritflag) | The ACE flag that passes the entry on to the immediate children only. |

<a id="containerinheritflag"></a>

### ContainerInheritFlag

The ACE flag that passes the entry on to container objects below.

```csharp
public const byte ContainerInheritFlag = 2
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L30)

<a id="inheritonlyflag"></a>

### InheritOnlyFlag

The ACE flag that keeps the entry from applying to the object holding it.

```csharp
public const byte InheritOnlyFlag = 8
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L40)

<a id="inheritedflag"></a>

### InheritedFlag

The ACE flag that marks an entry inherited from an object above.

```csharp
public const byte InheritedFlag = 16
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L45)

<a id="nopropagateinheritflag"></a>

### NoPropagateInheritFlag

The ACE flag that passes the entry on to the immediate children only.

```csharp
public const byte NoPropagateInheritFlag = 4
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L35)

## Properties

| Name | Description |
|---|---|
| [Flags](#flags) | The ACE flags: inheritance and whether the entry was inherited. |
| [Inheritance](#inheritance) | Gets the objects the entry applies to. |
| [InheritedObjectType](#inheritedobjecttype) | The class of the objects below that inherit the entry; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class. |
| [IsInherited](#isinherited) | Gets a value indicating whether the entry was inherited from an object above rather than set on the object itself. |
| [ObjectType](#objecttype) | The property, property set, extended right, validated write or child class the rights are limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when they are not limited. |
| [Rights](#rights) | The access mask. |
| [TrusteeSid](#trusteesid) | The security identifier the entry applies to, as `S-1-…` text. |
| [Type](#type) | Whether the entry grants or denies its rights. |

<a id="flags"></a>

### Flags

The ACE flags: inheritance and whether the entry was inherited.

```csharp
public byte Flags { get; init; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L23)

<a id="inheritance"></a>

### Inheritance

Gets the objects the entry applies to.

```csharp
public SecurityInheritance Inheritance { get; }
```

**Type:** [SecurityInheritance](SecurityInheritance.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityInheritance")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L60)

<a id="inheritedobjecttype"></a>

### InheritedObjectType

The class of the objects below that inherit the entry; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) for every class.

```csharp
public Guid InheritedObjectType { get; init; }
```

**Type:** [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L22)

<a id="isinherited"></a>

### IsInherited

Gets a value indicating whether the entry was inherited from an object above rather than set on the object itself.

```csharp
public bool IsInherited { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L55)

<a id="objecttype"></a>

### ObjectType

The property, property set, extended right, validated write or child class the rights are limited to; [`Guid.Empty`](https://learn.microsoft.com/dotnet/api/system.guid.empty) when they are not limited.

```csharp
public Guid ObjectType { get; init; }
```

**Type:** [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L21)

<a id="rights"></a>

### Rights

The access mask.

```csharp
public DirectoryRights Rights { get; init; }
```

**Type:** [DirectoryRights](DirectoryRights.md "PenguinConverters.Syntra.ActiveDirectory.Security.DirectoryRights")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L19)

<a id="trusteesid"></a>

### TrusteeSid

The security identifier the entry applies to, as `S-1-…` text.

```csharp
public string TrusteeSid { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L20)

<a id="type"></a>

### Type

Whether the entry grants or denies its rights.

```csharp
public AccessControlType Type { get; init; }
```

**Type:** [AccessControlType](AccessControlType.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType")

Source: [ActiveDirectory/Security/AccessControlEntry.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlEntry.cs#L18)
