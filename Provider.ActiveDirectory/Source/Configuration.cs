using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;

namespace PenguinConverters.Syntra.Provider.ActiveDirectory.Source;

/// <summary>
/// Configuration settings for the Active Directory source provider.
/// Defines LDAP connection parameters, search filters, and authentication options.
/// </summary>
public class Configuration
{
    #region Constants

    /// <summary>
    /// Default LDAP port for SSL connections.
    /// </summary>
    public const int DefaultPort = 636;

    /// <summary>
    /// Default LDAP filter for deleted objects.
    /// </summary>
    public const string DefaultLdapFilterDeleted = "isDeleted=*";

    /// <summary>
    /// LDAP filter pattern restricting a filter to deleted objects.
    /// </summary>
    public const string LdapFilterDeletedPattern = "(&({0})(isDeleted=*))";

    /// <summary>
    /// Default LDAP page size for paged result queries.
    /// </summary>
    public const int DefaultPageSize = 300;

    /// <summary>
    /// Default number of hours the domain controller of the previous run is waited for before
    /// another one is selected.
    /// </summary>
    public const int DefaultDomainControllerFailoverHours = 48;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the base distinguished name for LDAP queries.
    /// </summary>
    /// <example>"DC=contoso,DC=com"</example>
    public string? BaseDN { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified domain name of the LDAP server, or of the domain, which
    /// resolves to every domain controller behind it.
    /// </summary>
    /// <example>contoso.com</example>
    public string? ServerName { get; set; }

    /// <summary>
    /// Gets or sets the TCP port for the LDAP connection.
    /// Defaults to <c>636</c> (LDAPS).
    /// </summary>
    /// <example>636</example>
    public int Port { get; set; } = DefaultPort;

    /// <summary>
    /// Gets or sets the LDAP search filter selecting the objects to synchronize. It is required:
    /// a search without one would read every object below <see cref="BaseDN"/>.
    /// </summary>
    /// <example>"(objectCategory=group)"</example>
    public string? LdapFilter { get; set; }

    /// <summary>
    /// Gets or sets the LDAP search filter selecting deleted objects when
    /// <see cref="DeltaDeletions"/> is enabled. A filter that does not mention <c>isDeleted</c> is
    /// restricted to deleted objects. A tombstone keeps only a few attributes, so a filter on
    /// <c>objectCategory</c> matches none; filter on <c>objectClass</c> instead.
    /// Defaults to <c>isDeleted=*</c>.
    /// </summary>
    /// <example>"(objectClass=group)"</example>
    public string LdapFilterDeleted { get; set; } = DefaultLdapFilterDeleted;

    /// <summary>
    /// Gets or sets a value indicating whether a delta run also reports the objects deleted since
    /// the previous run, read from the deleted objects container of the domain. The account needs
    /// permission to read that container. A full run reports no deletions; the consumer
    /// reconciles them. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool DeltaDeletions { get; set; }

    /// <summary>
    /// Gets or sets the LDAP username credential.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the LDAP password credential.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? Password { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether delta synchronization is enabled.
    /// When <c>true</c>, only objects changed since the last synchronization are retrieved.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the LDAP search scope (Base, OneLevel, Subtree).
    /// Defaults to <c>Subtree</c>.
    /// </summary>
    /// <example>Subtree</example>
    public string SearchScope { get; set; } = "Subtree";

    /// <summary>
    /// Gets or sets the LDAP authentication type (Negotiate, Basic, etc.).
    /// Defaults to <c>Negotiate</c>. The Novell client binds with user name and password
    /// whatever this is set to.
    /// </summary>
    /// <example>Negotiate</example>
    public string AuthType { get; set; } = "Negotiate";

    /// <summary>
    /// Gets or sets the LDAP client library: <c>Auto</c>, <c>Microsoft</c> or <c>Novell</c>.
    /// <c>Auto</c> uses the Microsoft client on Windows and the Novell client on Linux and Unix.
    /// Defaults to <c>Auto</c>.
    /// </summary>
    /// <example>Auto</example>
    public string LdapClientVendor { get; set; } = nameof(PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor.Auto);

    /// <summary>
    /// Gets or sets the LDAP query page size.
    /// Defaults to <c>300</c>.
    /// </summary>
    /// <example>300</example>
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>
    /// Gets or sets the longest a single LDAP request may take, in seconds.
    /// Defaults to <c>600</c>.
    /// </summary>
    /// <example>600</example>
    public int TimeoutSeconds { get; set; } = Connection.DefaultTimeoutSeconds;

    /// <summary>
    /// Gets or sets the number of hours the domain controller of the previous run is waited for.
    /// A delta continues only on the domain controller that issued its watermark. While that
    /// domain controller cannot be found and the last successful synchronization is younger than
    /// this, a run fails and the state is kept. Once it is older, the state is discarded, a domain
    /// controller is selected anew and the run is a full pass. <c>0</c> selects anew at once.
    /// Defaults to <c>48</c>.
    /// </summary>
    /// <example>48</example>
    public int DomainControllerFailoverHours { get; set; } = DefaultDomainControllerFailoverHours;

    /// <summary>
    /// Gets or sets a value indicating whether SSL is enabled on the LDAP connection.
    /// Defaults to <c>true</c>.
    /// </summary>
    /// <example>true</example>
    public bool SecureSocketLayer { get; set; } = true;

    /// <summary>
    /// Gets or sets the per-attribute overrides of what the directory schema declares, keyed by
    /// attribute name. An override decides whether an attribute is surfaced as a scalar or as an
    /// array, and which type its values are cast to.
    /// </summary>
    /// <example>{ description: { MultiValue: false } }</example>
    public Dictionary<string, AttributeOverride>? Attributes { get; set; }

    /// <summary>
    /// Gets or sets the attributes loaded for each object, in place of what would be loaded
    /// otherwise: the attributes the consumer asks for, and those <see cref="Properties"/> is
    /// made from. Leave it unset unless the search must load something neither refers to.
    /// </summary>
    /// <example>[ objectGUID, sAMAccountName, mail ]</example>
    public List<string>? PropertiesToLoad { get; set; }

    /// <summary>
    /// Gets or sets what the objects of the search declare: values added to each object and
    /// handed to the levels below it, which see nothing of an object except what is declared here.
    /// </summary>
    /// <remarks>
    /// A value written as <c>&lt;%attribute%&gt;</c> is that attribute of the object, or a setting
    /// of the connector written as <c>&lt;%Source:Name%&gt;</c>. A text with placeholders in it is
    /// composed from them. Any other value is a constant.
    /// </remarks>
    /// <example>{ objectGUID: "&lt;%objectGUID%&gt;", domain: "&lt;%Source:ServerName%&gt;" }</example>
    public SortedList<string, object>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the levels read for each object of the search. When it is set, the values of
    /// those levels are streamed and the objects themselves are not.
    /// </summary>
    /// <example>[ { Property: member } ]</example>
    public List<Child>? Children { get; set; }

    #endregion
}

/// <summary>
/// A level below the objects of the search: the values of one multi-valued attribute of each
/// object, such as the members of a group, or the rights of the security descriptor an attribute
/// of security descriptor syntax holds, such as <c>nTSecurityDescriptor</c>.
/// </summary>
/// <remarks>
/// A full pass reads the values the attribute holds. A delta pass reads the replication metadata
/// of the attribute instead, which also reports the values removed since the previous run.
/// A security descriptor is read with the object in the search itself, on a full and a delta pass
/// alike; it keeps no replication metadata per right, so a right removed since the previous run
/// is reconciled by a full pass only.
/// </remarks>
public class Child
{
    #region Properties

    /// <summary>
    /// Gets or sets the attribute whose values are the objects of this level. Each value is held
    /// under the name of the attribute. For an attribute of security descriptor syntax each right
    /// is one object of the level, described by the properties the provider names
    /// (<c>trusteeSid</c>, <c>accessControlType</c>, <c>accessRight</c> and the others), and the
    /// attribute name is held under <c>securityAttribute</c>.
    /// </summary>
    /// <example>member</example>
    public string? Property { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the rights a security descriptor inherited from the
    /// objects above are returned as well. <c>false</c> returns the rights set on the object
    /// itself, where a delegation is made. Ignored for an attribute that does not hold a security
    /// descriptor. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Inherited { get; set; }

    /// <summary>
    /// Gets or sets what each value declares in addition to what the object above it declared.
    /// A placeholder names the attribute of this level, a value declared above, or a setting of
    /// the connector.
    /// </summary>
    /// <example>{ memberDistinguishedName: "&lt;%member%&gt;" }</example>
    public SortedList<string, object>? Properties { get; set; }

    #endregion
}