using System.DirectoryServices.Protocols;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// Describes how an <see cref="ILdapClient"/> reaches and authenticates against one directory server.
/// </summary>
/// <param name="Server">The host name of the directory server.</param>
/// <param name="Port">The TCP port to connect to.</param>
/// <param name="SecureSocketLayer">Whether the session is protected with TLS from the first byte (LDAPS).</param>
/// <param name="AuthenticationType">The bind method requested. A client that cannot honour it binds with the method it supports.</param>
/// <param name="ReferralChasing">Whether and how referrals returned by the server are followed.</param>
/// <param name="Timeout">The longest a single request may take before it is abandoned.</param>
/// <param name="FullyQualifiedDnsHostName">
/// Whether <paramref name="Server"/> names one host. <c>false</c> lets a client that can locate domain
/// controllers treat the name as a domain and connect to one of its controllers.
/// </param>
public sealed record LdapClientSettings(
    string Server,
    int Port,
    bool SecureSocketLayer,
    AuthType AuthenticationType,
    ReferralChasingOptions ReferralChasing,
    TimeSpan Timeout,
    bool FullyQualifiedDnsHostName = true);

/// <summary>
/// Describes one directory search.
/// </summary>
/// <param name="BaseDn">The distinguished name the search starts at; empty addresses the RootDSE.</param>
/// <param name="Filter">The LDAP search filter.</param>
/// <param name="Scope">How far below <paramref name="BaseDn"/> the search reaches.</param>
/// <param name="Attributes">The attributes to return; <c>null</c> or empty returns every user attribute.</param>
/// <param name="PageSize">The number of entries per page; <c>0</c> requests the result in a single response.</param>
/// <param name="ShowDeleted">Whether tombstones and recycled objects are included in the result.</param>
/// <param name="SecurityDescriptorFlags">
/// The parts of <c>nTSecurityDescriptor</c> the server returns, sent as the security descriptor
/// flags control; <see cref="SecurityMasks.None"/> sends no control.
/// </param>
public sealed record SearchQuery(
    string BaseDn,
    string Filter,
    SearchScope Scope,
    IReadOnlyList<string>? Attributes,
    int PageSize,
    bool ShowDeleted,
    SecurityMasks SecurityDescriptorFlags = SecurityMasks.None);

/// <summary>
/// One entry returned by a directory search, with every attribute value as the bytes the server sent.
/// </summary>
/// <param name="DistinguishedName">The distinguished name of the entry.</param>
/// <param name="Attributes">The attribute values keyed by attribute description, compared without regard to case.</param>
public sealed record SearchEntry(
    string DistinguishedName,
    IReadOnlyDictionary<string, byte[][]> Attributes);

/// <summary>
/// One page of a directory search.
/// </summary>
/// <param name="Entries">The entries of the page.</param>
/// <param name="Cookie">The cookie that continues the search, or <c>null</c> when the page is the last.</param>
public sealed record SearchPage(
    IReadOnlyList<SearchEntry> Entries,
    byte[]? Cookie);

/// <summary>
/// Identifies what a change does to the values of one attribute.
/// </summary>
public enum AttributeOperation
{
    /// <summary>
    /// Adds the values to those the attribute already holds.
    /// </summary>
    Add = 0,

    /// <summary>
    /// Replaces every value of the attribute; with no values the attribute is removed.
    /// </summary>
    Replace = 1,

    /// <summary>
    /// Removes the values from the attribute; with no values the attribute is removed.
    /// </summary>
    Delete = 2
}

/// <summary>
/// One attribute and the values written to it, either as part of a new entry or as a change to an existing one.
/// </summary>
/// <param name="Name">The attribute name.</param>
/// <param name="Operation">What the change does to the attribute. Ignored when the entry is being created.</param>
/// <param name="Values">The values, each a <see cref="string"/> or a <see cref="T:byte[]"/>.</param>
public sealed record AttributeChange(
    string Name,
    AttributeOperation Operation,
    IReadOnlyList<object> Values);

/// <summary>
/// The failure of a directory operation, independent of the LDAP client library that reported it.
/// </summary>
public class DirectoryRequestException : Exception
{
    #region Constants

    /// <summary>
    /// The LDAP result code reported when a requested attribute or value does not exist.
    /// </summary>
    public const int NoSuchAttribute = 16;

    /// <summary>
    /// The LDAP result code reported when a value being added is already present.
    /// </summary>
    public const int AttributeOrValueExists = 20;

    /// <summary>
    /// The LDAP result code reported when the addressed entry does not exist.
    /// </summary>
    public const int NoSuchObject = 32;

    /// <summary>
    /// The LDAP result code reported when an entry being created already exists.
    /// </summary>
    public const int EntryAlreadyExists = 68;

    /// <summary>
    /// The result code used when the failure carries no LDAP result code of its own.
    /// </summary>
    public const int Unknown = -1;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DirectoryRequestException"/> class.
    /// </summary>
    /// <param name="message">The description of the failure.</param>
    /// <param name="resultCode">The LDAP result code, or <see cref="Unknown"/>.</param>
    /// <param name="innerException">The exception raised by the LDAP client library.</param>
    public DirectoryRequestException(string message, int resultCode, Exception? innerException = null)
        : base(message, innerException)
    {
        ResultCode = resultCode;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the LDAP result code of the failure, or <see cref="Unknown"/> when none was reported.
    /// </summary>
    public int ResultCode { get; }

    #endregion
}
