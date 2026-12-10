using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.ActiveDirectory;

namespace PenguinConverters.Syntra.Consumer.ActiveDirectory.Target;

/// <summary>
/// Configuration settings for the Active Directory consumer.
/// Defines LDAP connection parameters, how a source entity is matched to a directory object, and
/// what the consumer is allowed to write.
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
    public const string DefaultLdapFilter = "(objectClass=*)";

    /// <summary>
    /// Default LDAP page size for paged result queries.
    /// </summary>
    public const int DefaultPageSize = 300;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the base distinguished name of the objects the consumer manages.
    /// </summary>
    /// <example>"OU=Groups,DC=contoso,DC=com"</example>
    public string? BaseDN { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified domain name of the LDAP server.
    /// </summary>
    /// <example>dc01.contoso.com</example>
    public string? ServerName { get; set; }

    /// <summary>
    /// Gets or sets the TCP port for the LDAP connection.
    /// Defaults to <c>636</c> (LDAPS).
    /// </summary>
    /// <example>636</example>
    public int Port { get; set; } = DefaultPort;

    /// <summary>
    /// Gets or sets the LDAP search filter that scopes the objects the consumer manages. Together
    /// with <see cref="BaseDN"/> it is the boundary of every search and of deletion reconciliation.
    /// Defaults to <c>(objectClass=*)</c>.
    /// </summary>
    /// <example>"(objectClass=group)"</example>
    public string LdapFilter { get; set; } = DefaultLdapFilter;

    /// <summary>
    /// Gets or sets the username credential for LDAP authentication.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the password credential for LDAP authentication.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? Password { get; set; }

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
    public string LdapClientVendor { get; set; } = "Auto";

    /// <summary>
    /// Gets or sets the LDAP search scope (Base, OneLevel, Subtree).
    /// Defaults to <c>Subtree</c>.
    /// </summary>
    /// <example>Subtree</example>
    public string SearchScope { get; set; } = "Subtree";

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
    /// Gets or sets a value indicating whether SSL is enabled.
    /// Defaults to <c>true</c>.
    /// </summary>
    /// <example>true</example>
    public bool SecureSocketLayer { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether delta synchronization is enabled. A delta run
    /// applies each entity as it arrives and reconciles nothing at the end.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>false</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether what the source delivered is tracked and
    /// reconciled against the directory when a full synchronization ends. Left unset, every full
    /// synchronization is reconciled and no delta.
    /// </summary>
    /// <example>true</example>
    public bool? KeepCompositeKeys { get; set; }

    /// <summary>
    /// Gets or sets the template of the distinguished name a new object is created under, for
    /// example <c>CN=&lt;%displayName%&gt;,OU=Groups,DC=contoso,DC=com</c>. A property named
    /// <c>distinguishedName</c> in <see cref="Properties"/> serves the same purpose.
    /// </summary>
    /// <example>"CN=&lt;%displayName%&gt;,OU=Groups,DC=contoso,DC=com"</example>
    public string? DistinguishedName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an object the source delivers and the directory
    /// lacks is created. Defaults to <c>true</c>.
    /// </summary>
    /// <example>true</example>
    public bool Create { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the attributes of an existing object are brought
    /// in line with the source. Defaults to <c>true</c>.
    /// </summary>
    /// <example>true</example>
    public bool Update { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether objects are deleted from the directory: one the
    /// source reports as deleted, and, when a full synchronization ends, every object in scope
    /// the source did not deliver. Defaults to <c>false</c>.
    /// </summary>
    /// <example>false</example>
    public bool DeleteObjects { get; set; }

    /// <summary>
    /// Gets or sets the name identifying the synchronization this consumer runs for, as given by
    /// <c>ObjectNamespace</c> at the root of the job configuration. A value may refer to it as
    /// <c>&lt;%Job:ObjectNamespace%&gt;</c>.
    /// </summary>
    /// <example>ActiveDirectory.ManagedGroups</example>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the primary key attributes, each with the value it takes. This is the short
    /// form of an entry under <see cref="Properties"/> marked as a primary key: nothing written
    /// takes the source property named like the attribute, and any other text is a value as
    /// <see cref="PropertyDefinition.Value"/> describes it.
    /// </summary>
    /// <example>{ sAMAccountName: "&lt;%mailNickname%&gt;" }</example>
    public Dictionary<string, string?>? PrimaryKeys { get; set; }

    /// <summary>
    /// Gets or sets the attributes written to the directory, keyed by attribute name.
    /// </summary>
    /// <example>{ sAMAccountName: { Value: "&lt;%mailNickname%&gt;", PrimaryKey: true }, description: { Value: "&lt;%description%&gt;" } }</example>
    public Dictionary<string, PropertyDefinition>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the limits on how many values or objects one reconciliation may remove. Keys are
    /// <c>DeletePercent</c>, the largest share of the values or objects in scope in percent (0 to 100,
    /// <c>10</c> when not stated), and <c>DeleteCount</c>, the largest number; when both apply the
    /// stricter one decides.
    /// </summary>
    /// <remarks>
    /// When a reconciliation would remove more, nothing is removed and the run is recorded as failed.
    /// </remarks>
    /// <example>{ DeletePercent: 10 }</example>
    public Dictionary<string, int>? Thresholds { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the delta state of a run that reported errors is
    /// stored for the next run. Defaults to <c>false</c>: a run with errors keeps the state it
    /// started from, so the next delta run reads the same changes again.
    /// </summary>
    /// <remarks>
    /// The host reads this setting, not the connector. When it is on, an object that failed to be
    /// written is not read again by the next delta run. A state the source withdrew because its
    /// own read failed, and the state of a run that stopped with an exception, are never stored.
    /// </remarks>
    /// <example>false</example>
    public bool SaveDeltaStateOnErrors { get; set; }

    /// <summary>
    /// Gets or sets additional LDAP attributes to load when searching for existing objects.
    /// </summary>
    /// <example>[ member, managedBy ]</example>
    public List<string>? PropertiesToLoad { get; set; }

    #endregion

    #region Methods

    /// <summary>
    /// Carries the entries of <see cref="PrimaryKeys"/> over into <see cref="Properties"/>, so that
    /// both forms of stating a key are read the same way. An attribute stated in both keeps what
    /// <see cref="Properties"/> says about it and becomes a primary key.
    /// </summary>
    public void ApplyPrimaryKeys()
    {
        if (PrimaryKeys is null)
        {
            return;
        }

        Properties ??= new Dictionary<string, PropertyDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (KeyValuePair<string, string?> key in PrimaryKeys)
        {
            if (!Properties.TryGetValue(key.Key, out PropertyDefinition? definition) || definition is null)
            {
                definition = new PropertyDefinition();
                Properties[key.Key] = definition;
            }

            definition.PrimaryKey = true;

            if (string.IsNullOrEmpty(definition.Value))
            {
                definition.Value = key.Value;
            }
        }
    }

    #endregion
}

/// <summary>
/// Defines a target AD attribute and its mapping from source entities.
/// </summary>
public class PropertyDefinition
{
    #region Properties

    /// <summary>
    /// Gets or sets the AD attribute name. Left unset, the key the definition is configured under
    /// is the attribute name.
    /// </summary>
    /// <example>sAMAccountName</example>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the value template, which may include placeholders like
    /// <c>&lt;%sourceProperty%&gt;</c>. Without a template the source property named like the
    /// attribute is written.
    /// </summary>
    /// <example>"&lt;%mailNickname%&gt;"</example>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the attribute identifies the object. Every
    /// single-valued primary key becomes part of the filter an existing object is found with. A
    /// multi-valued primary key makes each source entity one value of that attribute, such as one
    /// member of a group. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool PrimaryKey { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this is a multi-valued attribute.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Array { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the attribute is written only when the object is
    /// created and left alone afterwards. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Immutable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the value is a GUID, written and searched in its
    /// 16-byte binary form. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Guid { get; set; }

    #endregion
}
