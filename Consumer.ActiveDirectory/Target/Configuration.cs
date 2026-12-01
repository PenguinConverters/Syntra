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

    /// <summary>
    /// Default largest share, in percent, of the values or objects in scope that one
    /// reconciliation may remove.
    /// </summary>
    public const int DefaultThreshold = 10;

    /// <summary>
    /// The operation name a threshold on removals is configured under.
    /// </summary>
    public const string DeleteOperation = "Delete";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the base distinguished name of the objects the consumer manages.
    /// </summary>
    public string? BaseDN { get; set; }

    /// <summary>
    /// Gets or sets the fully qualified domain name of the LDAP server.
    /// </summary>
    public string? ServerName { get; set; }

    /// <summary>
    /// Gets or sets the TCP port for the LDAP connection.
    /// Defaults to <c>636</c> (LDAPS).
    /// </summary>
    public int Port { get; set; } = DefaultPort;

    /// <summary>
    /// Gets or sets the LDAP search filter that scopes the objects the consumer manages. Together
    /// with <see cref="BaseDN"/> it is the boundary of every search and of deletion reconciliation.
    /// </summary>
    public string LdapFilter { get; set; } = DefaultLdapFilter;

    /// <summary>
    /// Gets or sets the username credential for LDAP authentication.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the password credential for LDAP authentication.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    public Secret? Password { get; set; }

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
    public string LdapClientVendor { get; set; } = "Auto";

    /// <summary>
    /// Gets or sets the LDAP search scope (Base, OneLevel, Subtree).
    /// Defaults to <c>Subtree</c>.
    /// </summary>
    public string SearchScope { get; set; } = "Subtree";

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
    /// Gets or sets a value indicating whether SSL is enabled.
    /// Defaults to <c>true</c>.
    /// </summary>
    public bool SecureSocketLayer { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether delta synchronization is enabled. A delta run
    /// applies each entity as it arrives and reconciles nothing at the end.
    /// </summary>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether what the source delivered is tracked and
    /// reconciled against the directory when a full synchronization ends. <c>null</c>, the
    /// default, reconciles every full synchronization and no delta.
    /// </summary>
    public bool? KeepCompositeKeys { get; set; }

    /// <summary>
    /// Gets or sets the template of the distinguished name a new object is created under, for
    /// example <c>CN=&lt;%displayName%&gt;,OU=Groups,DC=corp,DC=example,DC=com</c>. A property named
    /// <c>distinguishedName</c> in <see cref="Properties"/> serves the same purpose.
    /// </summary>
    public string? DistinguishedName { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an object the source delivers and the directory
    /// lacks is created. Defaults to <c>true</c>.
    /// </summary>
    public bool Create { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the attributes of an existing object are brought
    /// in line with the source. Defaults to <c>true</c>.
    /// </summary>
    public bool Update { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether objects are deleted from the directory: one the
    /// source reports as deleted, and, when a full synchronization ends, every object in scope
    /// the source did not deliver. Defaults to <c>false</c>.
    /// </summary>
    public bool DeleteObjects { get; set; }

    /// <summary>
    /// Gets or sets the name identifying the synchronization this consumer runs for, as given by
    /// <c>ObjectNamespace</c> at the root of the job configuration. A value may refer to it as
    /// <c>&lt;%Job:ObjectNamespace%&gt;</c>.
    /// </summary>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the primary key attributes, each with the value it takes. This is the short
    /// form of an entry under <see cref="Properties"/> marked as a primary key: nothing written
    /// takes the source property named like the attribute, and any other text is a value as
    /// <see cref="PropertyDefinition.Value"/> describes it.
    /// </summary>
    public Dictionary<string, string?>? PrimaryKeys { get; set; }

    /// <summary>
    /// Gets or sets the attributes written to the directory, keyed by attribute name.
    /// </summary>
    public Dictionary<string, PropertyDefinition>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the largest share, in percent, of the values or objects in scope that one
    /// reconciliation may remove. Defaults to <c>10</c>. When more would be removed, nothing is,
    /// and the run is recorded as failed.
    /// </summary>
    public int? Threshold { get; set; }

    /// <summary>
    /// Gets or sets thresholds per operation. An entry for the <c>Delete</c> operation takes
    /// precedence over <see cref="Threshold"/>.
    /// </summary>
    public List<ThresholdDefinition>? Thresholds { get; set; }

    /// <summary>
    /// Gets or sets additional LDAP attributes to load when searching for existing objects.
    /// </summary>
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
    /// Gets or sets the AD attribute name. Defaults to the key the definition is configured under.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the value template, which may include placeholders like
    /// <c>&lt;%sourceProperty%&gt;</c>. Without a template the source property named like the
    /// attribute is written.
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the attribute identifies the object. Every
    /// single-valued primary key becomes part of the filter an existing object is found with. A
    /// multi-valued primary key makes each source entity one value of that attribute, such as one
    /// member of a group.
    /// </summary>
    public bool PrimaryKey { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this is a multi-valued attribute.
    /// </summary>
    public bool Array { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the attribute is written only when the object is
    /// created and left alone afterwards.
    /// </summary>
    public bool Immutable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the value is a GUID, written and searched in its
    /// 16-byte binary form.
    /// </summary>
    public bool Guid { get; set; }

    #endregion
}

/// <summary>
/// Defines a threshold that guards an operation against running away.
/// </summary>
public class ThresholdDefinition
{
    #region Properties

    /// <summary>
    /// Gets or sets the operation type this threshold applies to (e.g., "Delete").
    /// </summary>
    public string? Operation { get; set; }

    /// <summary>
    /// Gets or sets the threshold percentage (0-100).
    /// </summary>
    public int Percentage { get; set; }

    #endregion
}
