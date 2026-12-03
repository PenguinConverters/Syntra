namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// The objects an access control entry applies to: the object holding it, the objects below it,
/// or both.
/// </summary>
public enum SecurityInheritance
{
    /// <summary>
    /// The object itself only.
    /// </summary>
    None = 0,

    /// <summary>
    /// The object and every object below it.
    /// </summary>
    All = 1,

    /// <summary>
    /// Every object below the object, but not the object itself.
    /// </summary>
    Descendents = 2,

    /// <summary>
    /// The object and its immediate children.
    /// </summary>
    SelfAndChildren = 3,

    /// <summary>
    /// The immediate children of the object, but not the object itself.
    /// </summary>
    Children = 4
}
