namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// Whether an access control entry grants or denies its rights.
/// </summary>
public enum AccessControlType
{
    /// <summary>
    /// The rights are granted.
    /// </summary>
    Allow = 0,

    /// <summary>
    /// The rights are denied.
    /// </summary>
    Deny = 1
}
