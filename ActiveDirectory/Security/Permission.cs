namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// One right a security descriptor gives a trustee on an object: the subject, the predicate and,
/// with the object holding the descriptor, a complete statement such as "a group may reset the
/// password of the users below an organizational unit".
/// </summary>
/// <param name="TrusteeSid">The security identifier the right is given to, as <c>S-1-…</c> text.</param>
/// <param name="Type">Whether the right is granted or denied.</param>
/// <param name="Right">
/// The name of one <see cref="DirectoryRights"/> bit, <see cref="GenericAllRight"/> for full
/// control, or <see cref="OwnerRight"/> for the owner of the object.
/// </param>
/// <param name="ObjectType">The property, property set, extended right, validated write or child class the right is limited to; <see cref="Guid.Empty"/> when it is not limited.</param>
/// <param name="InheritedObjectType">The class of the objects below the right applies to; <see cref="Guid.Empty"/> for every class.</param>
/// <param name="Inheritance">The objects the right applies to.</param>
/// <param name="IsInherited">Whether the right was inherited from an object above.</param>
public sealed record Permission(
    string TrusteeSid,
    AccessControlType Type,
    string Right,
    Guid ObjectType,
    Guid InheritedObjectType,
    SecurityInheritance Inheritance,
    bool IsInherited)
{
    #region Constants

    /// <summary>
    /// The right of the owner of an object, who may always read and change its access control list.
    /// </summary>
    public const string OwnerRight = "Owner";

    /// <summary>
    /// The right standing for every standard and directory right: full control.
    /// </summary>
    public const string GenericAllRight = nameof(DirectoryRights.GenericAll);

    #endregion
}
