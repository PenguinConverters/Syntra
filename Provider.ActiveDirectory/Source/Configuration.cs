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
    /// Default LDAP search filter.
    /// </summary>
    public const string DefaultLdapFilter = "objectClass=*";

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
    public string? BaseDN { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified domain name of the LDAP server, or of the domain, which
    /// resolves to every domain controller behind it.
    /// </summary>
    public string? ServerName { get; set; }

    /// <summary>
    /// Gets or sets the TCP port for the LDAP connection.
    /// Defaults to <c>636</c> (LDAPS).
    /// </summary>
    public int Port { get; set; } = DefaultPort;

    /// <summary>
    /// Gets or sets the LDAP search filter selecting the objects to synchronize.
    /// </summary>
    public string LdapFilter { get; set; } = DefaultLdapFilter;

    /// <summary>
    /// Gets or sets the LDAP search filter selecting deleted objects when
    /// <see cref="DeltaDeletions"/> is enabled. A filter that does not mention <c>isDeleted</c> is
    /// restricted to deleted objects. A tombstone keeps only a few attributes, so a filter on
    /// <c>objectCategory</c> matches none; filter on <c>objectClass</c> instead.
    /// </summary>
    public string LdapFilterDeleted { get; set; } = DefaultLdapFilterDeleted;

    /// <summary>
    /// Gets or sets a value indicating whether a delta run also reports the objects deleted since
    /// the previous run, read from the deleted objects container of the domain. The account needs
    /// permission to read that container. A full run reports no deletions; the consumer
    /// reconciles them.
    /// </summary>
    public bool DeltaDeletions { get; set; }

    /// <summary>
    /// Gets or sets the LDAP username credential.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the LDAP password credential.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    public Secret? Password { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether delta synchronization is enabled.
    /// When <c>true</c>, only objects changed since the last synchronization are retrieved.
    /// </summary>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the LDAP search scope (Base, OneLevel, Subtree).
    /// Defaults to <c>Subtree</c>.
    /// </summary>
    public string SearchScope { get; set; } = "Subtree";

    /// <summary>
    /// Gets or sets the LDAP authentication type (Negotiate, Basic, etc.).
    /// Defaults to <c>Negotiate</c>. The Novell client binds with user name and password
    /// whatever this is set to.
    /// </summary>
    public string AuthType { get; set; } = "Negotiate";

    /// <summary>
    /// Gets or sets the LDAP client library: <c>Auto</c>, <c>Microsoft</c> or <c>Novell</c>.
    /// <c>Auto</c>, the default, uses the Microsoft client on Windows and the Novell client on
    /// Linux and Unix.
    /// </summary>
    public string LdapClientVendor { get; set; } = nameof(PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor.Auto);

    /// <summary>
    /// Gets or sets the LDAP query page size.
    /// Defaults to <c>300</c>.
    /// </summary>
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>
    /// Gets or sets the longest a single LDAP request may take, in seconds.
    /// Defaults to <c>600</c>.
    /// </summary>
    public int TimeoutSeconds { get; set; } = Connection.DefaultTimeoutSeconds;

    /// <summary>
    /// Gets or sets the number of hours the domain controller of the previous run is waited for.
    /// A delta continues only on the domain controller that issued its watermark. While that
    /// domain controller cannot be found and the last successful synchronization is younger than
    /// this, a run fails and the state is kept. Once it is older, the state is discarded, a domain
    /// controller is selected anew and the run is a full pass. <c>0</c> selects anew at once.
    /// Defaults to <c>48</c>.
    /// </summary>
    public int DomainControllerFailoverHours { get; set; } = DefaultDomainControllerFailoverHours;

    /// <summary>
    /// Gets or sets a value indicating whether SSL is enabled on the LDAP connection.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool SecureSocketLayer { get; set; } = true;

    /// <summary>
    /// Gets or sets the per-attribute overrides of what the directory schema declares, keyed by
    /// attribute name. An override decides whether an attribute is surfaced as a scalar or as an
    /// array, and which type its values are cast to.
    /// </summary>
    public Dictionary<string, AttributeOverride>? Attributes { get; set; }

    /// <summary>
    /// Gets or sets the relationship definitions for resolving nested group memberships
    /// or other multi-valued attributes.
    /// </summary>
    public List<Relationship>? Relationships { get; set; }

    #endregion
}

/// <summary>
/// Defines a relationship between LDAP objects for nested retrieval.
/// </summary>
public class Relationship
{
    #region Properties

    /// <summary>
    /// Gets or sets the LDAP filter template for resolving the relationship.
    /// </summary>
    public string? LdapFilter { get; set; }

    /// <summary>
    /// Gets or sets the name of the link attribute whose values are resolved into relationships.
    /// </summary>
    public string? Attribute { get; set; }

    #endregion
}
