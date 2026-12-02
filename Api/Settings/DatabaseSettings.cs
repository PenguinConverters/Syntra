namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// Settings of the database the API serves and of how a caller is carried into it.
/// </summary>
public sealed class DatabaseSettings
{
    #region Constants

    /// <summary>
    /// Name of the configuration section these settings are read from.
    /// </summary>
    public const string SectionName = "Database";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the connection string. It names the server and the database only; a user
    /// name, a password or an authentication keyword in it is refused at start.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets how the identity of the caller reaches the database.
    /// </summary>
    public DatabaseAuthenticationMode Mode { get; set; } = DatabaseAuthenticationMode.EntraOnBehalfOf;

    /// <summary>
    /// Gets or sets the scope requested when a token for the database is acquired.
    /// </summary>
    public string SqlScope { get; set; } = "https://database.windows.net/.default";

    /// <summary>
    /// Gets or sets a value indicating whether a caller that is an application, and therefore
    /// carries no user, is served on a session opened with the identity of the API. When it is
    /// off such a caller is refused.
    /// </summary>
    public bool AllowApplicationCallers { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a caller authenticated with NTLM is refused in
    /// <see cref="DatabaseAuthenticationMode.KerberosDelegation"/>. NTLM credentials cannot be
    /// delegated to a database on another host.
    /// </summary>
    public bool RequireKerberos { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether a read is opened with read-only application
    /// intent, which lets an availability group route it to a readable secondary.
    /// </summary>
    public bool ReadOnlyIntentForReads { get; set; }

    /// <summary>
    /// Gets or sets the number of seconds a command may run.
    /// </summary>
    public int CommandTimeoutSeconds { get; set; } = 120;

    /// <summary>
    /// Gets or sets the number of seconds a connection may wait to be opened.
    /// </summary>
    public int ConnectTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Gets or sets the largest number of pooled connections per caller.
    /// </summary>
    public int MaxPoolSize { get; set; } = 100;

    /// <summary>
    /// Gets or sets the number of seconds after which a pooled connection is closed instead of
    /// reused. It bounds how long a session outlives the token it was opened with.
    /// </summary>
    public int ConnectionLifetimeSeconds { get; set; } = 300;

    #endregion
}
