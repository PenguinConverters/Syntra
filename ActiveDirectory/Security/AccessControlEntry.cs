namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// One entry of the discretionary access control list of an Active Directory object.
/// </summary>
/// <param name="Type">Whether the entry grants or denies its rights.</param>
/// <param name="Rights">The access mask.</param>
/// <param name="TrusteeSid">The security identifier the entry applies to, as <c>S-1-…</c> text.</param>
/// <param name="ObjectType">
/// The property, property set, extended right, validated write or child class the rights are
/// limited to; <see cref="Guid.Empty"/> when they are not limited.
/// </param>
/// <param name="InheritedObjectType">
/// The class of the objects below that inherit the entry; <see cref="Guid.Empty"/> for every class.
/// </param>
/// <param name="Flags">The ACE flags: inheritance and whether the entry was inherited.</param>
public sealed record AccessControlEntry(
    AccessControlType Type,
    DirectoryRights Rights,
    string TrusteeSid,
    Guid ObjectType,
    Guid InheritedObjectType,
    byte Flags)
{
    #region Constants

    /// <summary>
    /// The ACE flag that passes the entry on to container objects below.
    /// </summary>
    public const byte ContainerInheritFlag = 0x02;

    /// <summary>
    /// The ACE flag that passes the entry on to the immediate children only.
    /// </summary>
    public const byte NoPropagateInheritFlag = 0x04;

    /// <summary>
    /// The ACE flag that keeps the entry from applying to the object holding it.
    /// </summary>
    public const byte InheritOnlyFlag = 0x08;

    /// <summary>
    /// The ACE flag that marks an entry inherited from an object above.
    /// </summary>
    public const byte InheritedFlag = 0x10;

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether the entry was inherited from an object above rather than
    /// set on the object itself.
    /// </summary>
    public bool IsInherited => (Flags & InheritedFlag) != 0;

    /// <summary>
    /// Gets the objects the entry applies to.
    /// </summary>
    public SecurityInheritance Inheritance
    {
        get
        {
            if ((Flags & ContainerInheritFlag) == 0)
            {
                return SecurityInheritance.None;
            }

            bool inheritOnly = (Flags & InheritOnlyFlag) != 0;

            if ((Flags & NoPropagateInheritFlag) != 0)
            {
                return inheritOnly ? SecurityInheritance.Children : SecurityInheritance.SelfAndChildren;
            }

            return inheritOnly ? SecurityInheritance.Descendents : SecurityInheritance.All;
        }
    }

    #endregion
}
