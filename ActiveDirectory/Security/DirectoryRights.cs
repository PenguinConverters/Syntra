namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// The access rights an access control entry of an Active Directory object grants or denies, as
/// the bits of its access mask.
/// </summary>
[Flags]
public enum DirectoryRights : uint
{
    /// <summary>
    /// No right.
    /// </summary>
    None = 0,

    /// <summary>
    /// Create child objects, of the class the object type names or of any class.
    /// </summary>
    CreateChild = 0x00000001,

    /// <summary>
    /// Delete child objects, of the class the object type names or of any class.
    /// </summary>
    DeleteChild = 0x00000002,

    /// <summary>
    /// List the child objects.
    /// </summary>
    ListChildren = 0x00000004,

    /// <summary>
    /// Perform the validated write the object type names.
    /// </summary>
    Self = 0x00000008,

    /// <summary>
    /// Read the property or property set the object type names, or every property.
    /// </summary>
    ReadProperty = 0x00000010,

    /// <summary>
    /// Write the property or property set the object type names, or every property.
    /// </summary>
    WriteProperty = 0x00000020,

    /// <summary>
    /// Delete the object and every object below it.
    /// </summary>
    DeleteTree = 0x00000040,

    /// <summary>
    /// List the object.
    /// </summary>
    ListObject = 0x00000080,

    /// <summary>
    /// Perform the extended right the object type names, or every extended right.
    /// </summary>
    ExtendedRight = 0x00000100,

    /// <summary>
    /// Delete the object.
    /// </summary>
    Delete = 0x00010000,

    /// <summary>
    /// Read the security descriptor, apart from the system access control list.
    /// </summary>
    ReadControl = 0x00020000,

    /// <summary>
    /// Change the discretionary access control list.
    /// </summary>
    WriteDacl = 0x00040000,

    /// <summary>
    /// Take ownership of the object.
    /// </summary>
    WriteOwner = 0x00080000,

    /// <summary>
    /// Synchronize; not used by the directory.
    /// </summary>
    Synchronize = 0x00100000,

    /// <summary>
    /// Read and change the system access control list.
    /// </summary>
    AccessSystemSecurity = 0x01000000,

    /// <summary>
    /// Every right; the generic form, which the directory stores expanded to <see cref="GenericAll"/>.
    /// </summary>
    GenericAllBit = 0x10000000,

    /// <summary>
    /// Execute; the generic form.
    /// </summary>
    GenericExecute = 0x20000000,

    /// <summary>
    /// Write; the generic form.
    /// </summary>
    GenericWrite = 0x40000000,

    /// <summary>
    /// Read; the generic form.
    /// </summary>
    GenericRead = 0x80000000,

    /// <summary>
    /// Every standard and directory right: full control of the object.
    /// </summary>
    GenericAll = CreateChild | DeleteChild | ListChildren | Self | ReadProperty | WriteProperty | DeleteTree
        | ListObject | ExtendedRight | Delete | ReadControl | WriteDacl | WriteOwner
}
