namespace PenguinConverters.Syntra.ActiveDirectory;

/// <summary>
/// Identifies the .NET representation an attribute value is cast to.
/// </summary>
public enum AttributeType
{
    /// <summary>
    /// UTF-8 text, surfaced as a <see cref="string"/>.
    /// </summary>
    String = 0,

    /// <summary>
    /// <c>TRUE</c> or <c>FALSE</c>, surfaced as a <see cref="bool"/>.
    /// </summary>
    Boolean = 1,

    /// <summary>
    /// A 32-bit number, surfaced as an <see cref="int"/>.
    /// </summary>
    Integer = 2,

    /// <summary>
    /// A 64-bit number, surfaced as a <see cref="long"/>.
    /// </summary>
    LargeInteger = 3,

    /// <summary>
    /// A generalized or UTC time, surfaced as a UTC <see cref="System.DateTime"/>.
    /// </summary>
    DateTime = 4,

    /// <summary>
    /// A 64-bit count of 100-nanosecond intervals since 1601, such as <c>lastLogonTimestamp</c>,
    /// surfaced as a UTC <see cref="System.DateTime"/>, or <c>null</c> for the values that mean never.
    /// </summary>
    FileTime = 5,

    /// <summary>
    /// A 16-byte GUID, surfaced as its canonical text.
    /// </summary>
    Guid = 6,

    /// <summary>
    /// A binary security identifier, surfaced as its <c>S-1-…</c> text.
    /// </summary>
    Sid = 7,

    /// <summary>
    /// Arbitrary bytes, surfaced as Base64 text.
    /// </summary>
    Base64 = 8,

    /// <summary>
    /// Arbitrary bytes, surfaced unchanged as a <see cref="T:byte[]"/>.
    /// </summary>
    Bytes = 9
}

/// <summary>
/// The definition of one attribute as the directory schema declares it.
/// </summary>
/// <param name="Name">The LDAP display name of the attribute.</param>
/// <param name="AttributeSyntax">The <c>attributeSyntax</c> object identifier.</param>
/// <param name="OMSyntax">The <c>oMSyntax</c> number that refines the attribute syntax.</param>
/// <param name="IsSingleValued">Whether the schema allows the attribute one value only.</param>
/// <param name="Type">The representation the syntax pair maps to.</param>
public sealed record AttributeSchema(
    string Name,
    string AttributeSyntax,
    int OMSyntax,
    bool IsSingleValued,
    AttributeType Type);

/// <summary>
/// Overrides how one attribute is cast, taking precedence over what the directory schema declares.
/// </summary>
public class AttributeOverride
{
    #region Properties

    /// <summary>
    /// Gets or sets whether the attribute is surfaced as an array. <c>false</c> surfaces the first
    /// value of an attribute the schema declares multi-valued as a scalar; <c>true</c> surfaces a
    /// single-valued attribute as an array. <c>null</c> keeps what the schema declares.
    /// </summary>
    /// <example>false</example>
    public bool? MultiValue { get; set; }

    /// <summary>
    /// Gets or sets the name of the <see cref="AttributeType"/> the values are cast to.
    /// <c>null</c> keeps the type the schema declares.
    /// </summary>
    /// <example>String</example>
    public string? Type { get; set; }

    #endregion
}
