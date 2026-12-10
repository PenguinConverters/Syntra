# PenguinConverters.Syntra.ActiveDirectory.Security.SecurityDescriptor class

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L18)

The security descriptor of an Active Directory object, read from the self-relative binary form the directory returns for `nTSecurityDescriptor` and for every other attribute of security descriptor syntax, such as `msDS-AllowedToActOnBehalfOfOtherIdentity`.

```csharp
public sealed class SecurityDescriptor
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SecurityDescriptor  

## Remarks

The binary form is read against its wire format rather than through `System.Security.AccessControl.RawSecurityDescriptor`, which rests on the Windows-only `SecurityIdentifier` and would throw on Linux hosts. The owner, the group and the discretionary access control list are read; the system access control list is not, since the directory returns it only to holders of the security privilege.

## Constructors

| Name | Description |
|---|---|
| [SecurityDescriptor(string, string, ushort, IReadOnlyList&lt;AccessControlEntry&gt;)](#ctor-system-string-system-string-system-uint16-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-security-accesscontrolentry) | Initializes a new instance of the [`SecurityDescriptor`](SecurityDescriptor.md) class. |

<a id="ctor-system-string-system-string-system-uint16-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-security-accesscontrolentry"></a>

### SecurityDescriptor(string, string, ushort, IReadOnlyList&lt;AccessControlEntry&gt;)

Initializes a new instance of the [`SecurityDescriptor`](SecurityDescriptor.md) class.

```csharp
public SecurityDescriptor(string? ownerSid, string? groupSid, ushort control, IReadOnlyList<AccessControlEntry> entries)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ownerSid` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The owner, or `null` when the descriptor names none. |
| `groupSid` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The primary group, or `null` when the descriptor names none. |
| `control` | [ushort](https://learn.microsoft.com/dotnet/api/system.uint16 "System.UInt16") | The control flags. |
| `entries` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AccessControlEntry](AccessControlEntry.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlEntry")&gt; | The entries of the discretionary access control list, in order. |

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 136](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L136)

## Fields

| Name | Description |
|---|---|
| [AttributeName](#attributename) | The attribute holding the security descriptor of every directory object. |
| [AttributeSyntax](#attributesyntax) | The attribute syntax of an attribute holding a security descriptor. |
| [DaclPresentFlag](#daclpresentflag) | The control flag stating that a discretionary access control list is present. |
| [DaclProtectedFlag](#daclprotectedflag) | The control flag stating that the discretionary access control list takes nothing from the objects above. |
| [ReadableParts](#readableparts) | The parts of `nTSecurityDescriptor` any account that may read the object is given: owner, group and discretionary access control list. Requesting the system access control list as well makes the directory withhold the whole attribute from an account without the security privilege. |

<a id="attributename"></a>

### AttributeName

The attribute holding the security descriptor of every directory object.

```csharp
public const string AttributeName = "nTSecurityDescriptor"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L25)

<a id="attributesyntax"></a>

### AttributeSyntax

The attribute syntax of an attribute holding a security descriptor.

```csharp
public const string AttributeSyntax = "2.5.5.15"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L30)

<a id="daclpresentflag"></a>

### DaclPresentFlag

The control flag stating that a discretionary access control list is present.

```csharp
public const ushort DaclPresentFlag = 4
```

**Type:** [ushort](https://learn.microsoft.com/dotnet/api/system.uint16 "System.UInt16")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L43)

<a id="daclprotectedflag"></a>

### DaclProtectedFlag

The control flag stating that the discretionary access control list takes nothing from the objects above.

```csharp
public const ushort DaclProtectedFlag = 4096
```

**Type:** [ushort](https://learn.microsoft.com/dotnet/api/system.uint16 "System.UInt16")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L48)

<a id="readableparts"></a>

### ReadableParts

The parts of `nTSecurityDescriptor` any account that may read the object is given: owner, group and discretionary access control list. Requesting the system access control list as well makes the directory withhold the whole attribute from an account without the security privilege.

```csharp
public const SecurityMasks ReadableParts = Owner | Group | Dacl
```

**Type:** [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L38)

## Properties

| Name | Description |
|---|---|
| [Control](#control) | Gets the control flags. |
| [Entries](#entries) | Gets the entries of the discretionary access control list in the order the descriptor holds them. Entries that neither grant nor deny access are not included. |
| [GroupSid](#groupsid) | Gets the primary group of the object, or `null` when the descriptor names none. |
| [IsDaclProtected](#isdaclprotected) | Gets a value indicating whether the discretionary access control list takes nothing from the objects above. |
| [OwnerSid](#ownersid) | Gets the owner of the object, or `null` when the descriptor names none. |

<a id="control"></a>

### Control

Gets the control flags.

```csharp
public ushort Control { get; }
```

**Type:** [ushort](https://learn.microsoft.com/dotnet/api/system.uint16 "System.UInt16")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L161)

<a id="entries"></a>

### Entries

Gets the entries of the discretionary access control list in the order the descriptor holds them. Entries that neither grant nor deny access are not included.

```csharp
public IReadOnlyList<AccessControlEntry> Entries { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AccessControlEntry](AccessControlEntry.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlEntry")&gt;

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 173](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L173)

<a id="groupsid"></a>

### GroupSid

Gets the primary group of the object, or `null` when the descriptor names none.

```csharp
public string? GroupSid { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 156](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L156)

<a id="isdaclprotected"></a>

### IsDaclProtected

Gets a value indicating whether the discretionary access control list takes nothing from the objects above.

```csharp
public bool IsDaclProtected { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 167](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L167)

<a id="ownersid"></a>

### OwnerSid

Gets the owner of the object, or `null` when the descriptor names none.

```csharp
public string? OwnerSid { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 151](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L151)

## Methods

| Name | Description |
|---|---|
| [GetPermissions(bool)](#getpermissions-system-boolean) | Returns the rights the descriptor gives, one per trustee, grant or denial, right, object type, inherited object type and inheritance: the owner first, then every right of every entry in the order of the list. |
| [GetRightNames(DirectoryRights)](#getrightnames-penguinconverters-syntra-activedirectory-security-directoryrights) | Splits an access mask into the names of its rights, one per bit, reporting a mask that holds every standard and directory right once as [`Permission.GenericAllRight`](Permission.md#genericallright). |
| [GetSearchFlags(IEnumerable&lt;string&gt;, SecurityMasks)](#getsearchflags-system-collections-generic-ienumerable-system-string-system-directoryservices-protocols-securitymasks) | Returns the security descriptor flags a search requesting the given attributes sends: `parts` when `nTSecurityDescriptor` is among them, and none otherwise. |
| [Parse(ReadOnlySpan&lt;byte&gt;)](#parse-system-readonlyspan-system-byte) | Reads a security descriptor from its self-relative binary form. |

<a id="getpermissions-system-boolean"></a>

### GetPermissions(bool)

Returns the rights the descriptor gives, one per trustee, grant or denial, right, object type, inherited object type and inheritance: the owner first, then every right of every entry in the order of the list.

```csharp
public IReadOnlyList<Permission> GetPermissions(bool includeInherited = false)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `includeInherited` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to include the rights inherited from the objects above; `false` for the rights set on the object itself, which is where a delegation is made. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[Permission](Permission.md "PenguinConverters.Syntra.ActiveDirectory.Security.Permission")&gt; - The rights.

**Remarks**

An access mask is split into its rights, one per bit; a mask holding every standard and directory right is reported once as [`Permission.GenericAllRight`](Permission.md#genericallright). A right that two entries give alike is reported once, as set on the object when one of them is.

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 250](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L250)

<a id="getrightnames-penguinconverters-syntra-activedirectory-security-directoryrights"></a>

### GetRightNames(DirectoryRights)

Splits an access mask into the names of its rights, one per bit, reporting a mask that holds every standard and directory right once as [`Permission.GenericAllRight`](Permission.md#genericallright).

```csharp
public static IEnumerable<string> GetRightNames(DirectoryRights rights)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `rights` | [DirectoryRights](DirectoryRights.md "PenguinConverters.Syntra.ActiveDirectory.Security.DirectoryRights") | The access mask. |

**Returns:** [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The names of the rights, from the lowest bit up.

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 301](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L301)

<a id="getsearchflags-system-collections-generic-ienumerable-system-string-system-directoryservices-protocols-securitymasks"></a>

### GetSearchFlags(IEnumerable&lt;string&gt;, SecurityMasks)

Returns the security descriptor flags a search requesting the given attributes sends: `parts` when `nTSecurityDescriptor` is among them, and none otherwise.

```csharp
public static SecurityMasks GetSearchFlags(IEnumerable<string>? attributes, SecurityMasks parts = Owner | Group | Dacl)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributes` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The requested attributes; an attribute may carry options such as `;range=`. |
| `parts` | [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks") | The parts of the security descriptor to request. |

**Returns:** [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks") - The flags to send.

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 186](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L186)

<a id="parse-system-readonlyspan-system-byte"></a>

### Parse(ReadOnlySpan&lt;byte&gt;)

Reads a security descriptor from its self-relative binary form.

```csharp
public static SecurityDescriptor Parse(ReadOnlySpan<byte> bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1 "System.ReadOnlySpan<T>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")&gt; | The binary form. |

**Returns:** [SecurityDescriptor](SecurityDescriptor.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityDescriptor") - The security descriptor.

**Exceptions**

| Exception | Condition |
|---|---|
| [FormatException](https://learn.microsoft.com/dotnet/api/system.formatexception "System.FormatException") | Thrown when the bytes are not a well-formed security descriptor. |

Source: [ActiveDirectory/Security/SecurityDescriptor.cs line 213](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityDescriptor.cs#L213)
