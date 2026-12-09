# PenguinConverters.Syntra.ActiveDirectory.Security namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [AccessControlEntry](AccessControlEntry.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlEntry") | record | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | One entry of the discretionary access control list of an Active Directory object. |
| [AccessControlType](AccessControlType.md "PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType") | enum | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | Whether an access control entry grants or denies its rights. |
| [DirectoryRights](DirectoryRights.md "PenguinConverters.Syntra.ActiveDirectory.Security.DirectoryRights") | enum | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | The access rights an access control entry of an Active Directory object grants or denies, as the bits of its access mask. |
| [Permission](Permission.md "PenguinConverters.Syntra.ActiveDirectory.Security.Permission") | record | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | One right a security descriptor gives a trustee on an object: the subject, the predicate and, with the object holding the descriptor, a complete statement such as "a group may reset the password of the users below an organizational unit". |
| [SecurityDescriptor](SecurityDescriptor.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityDescriptor") | class | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | The security descriptor of an Active Directory object, read from the self-relative binary form the directory returns for `nTSecurityDescriptor` and for every other attribute of security descriptor syntax, such as `msDS-AllowedToActOnBehalfOfOtherIdentity`. |
| [SecurityInheritance](SecurityInheritance.md "PenguinConverters.Syntra.ActiveDirectory.Security.SecurityInheritance") | enum | [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md) | The objects an access control entry applies to: the object holding it, the objects below it, or both. |
