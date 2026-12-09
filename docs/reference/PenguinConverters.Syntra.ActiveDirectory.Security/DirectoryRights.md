# PenguinConverters.Syntra.ActiveDirectory.Security.DirectoryRights enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/DirectoryRights.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/DirectoryRights.cs#L8)

The access rights an access control entry of an Active Directory object grants or denies, as the bits of its access mask.

```csharp
public enum DirectoryRights : uint
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | No right. |
| <a id="createchild"></a>`CreateChild` | `1` | Create child objects, of the class the object type names or of any class. |
| <a id="deletechild"></a>`DeleteChild` | `2` | Delete child objects, of the class the object type names or of any class. |
| <a id="listchildren"></a>`ListChildren` | `4` | List the child objects. |
| <a id="self"></a>`Self` | `8` | Perform the validated write the object type names. |
| <a id="readproperty"></a>`ReadProperty` | `16` | Read the property or property set the object type names, or every property. |
| <a id="writeproperty"></a>`WriteProperty` | `32` | Write the property or property set the object type names, or every property. |
| <a id="deletetree"></a>`DeleteTree` | `64` | Delete the object and every object below it. |
| <a id="listobject"></a>`ListObject` | `128` | List the object. |
| <a id="extendedright"></a>`ExtendedRight` | `256` | Perform the extended right the object type names, or every extended right. |
| <a id="delete"></a>`Delete` | `65536` | Delete the object. |
| <a id="readcontrol"></a>`ReadControl` | `131072` | Read the security descriptor, apart from the system access control list. |
| <a id="writedacl"></a>`WriteDacl` | `262144` | Change the discretionary access control list. |
| <a id="writeowner"></a>`WriteOwner` | `524288` | Take ownership of the object. |
| <a id="synchronize"></a>`Synchronize` | `1048576` | Synchronize; not used by the directory. |
| <a id="accesssystemsecurity"></a>`AccessSystemSecurity` | `16777216` | Read and change the system access control list. |
| <a id="genericallbit"></a>`GenericAllBit` | `268435456` | Every right; the generic form, which the directory stores expanded to [`DirectoryRights.GenericAll`](#genericall). |
| <a id="genericexecute"></a>`GenericExecute` | `536870912` | Execute; the generic form. |
| <a id="genericwrite"></a>`GenericWrite` | `1073741824` | Write; the generic form. |
| <a id="genericread"></a>`GenericRead` | `2147483648` | Read; the generic form. |
| <a id="genericall"></a>`GenericAll` | `983551` | Every standard and directory right: full control of the object. |
