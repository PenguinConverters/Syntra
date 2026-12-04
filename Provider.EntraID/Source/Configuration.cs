using PenguinConverters.Keyra.Settings;

namespace PenguinConverters.Syntra.Provider.EntraID.Source;

/// <summary>
/// Configuration settings for the Entra ID (Azure AD) source provider.
/// Defines Microsoft Graph API connection parameters, the OData query to issue, and the
/// levels below it whose objects are streamed instead of the objects themselves.
/// </summary>
/// <remarks>
/// The type is self-referential: <see cref="Children"/> holds further
/// <see cref="Configuration"/> instances, so a nested level carries its own property projection,
/// query parameters and headers. Only the fields that make sense on a nested read are
/// consulted there; credentials and <see cref="BaseUrl"/> always come from the outer instance.
/// </remarks>
public class Configuration
{
    #region Constants

    /// <summary>
    /// Microsoft Graph service root used when <see cref="BaseUrl"/> is not configured.
    /// </summary>
    public const string DefaultBaseUrl = "https://graph.microsoft.com/v1.0";

    /// <summary>
    /// Graph endpoint used when <see cref="EndPoint"/> is not configured.
    /// </summary>
    public const string DefaultEndPoint = "directoryObjects";

    /// <summary>
    /// Number of retries a throttled or failed read is given. Default: <c>1</c>.
    /// </summary>
    public const int DefaultReadRetryMaxCount = 1;

    /// <summary>
    /// Base delay in seconds between retries of a throttled or failed read. Default: <c>5</c>.
    /// </summary>
    public const int DefaultReadRetryDelaySeconds = 5;

    /// <summary>
    /// Number of relationship endpoints read concurrently. Default: <c>5</c>.
    /// </summary>
    public const int DefaultMaxDegreeOfParallelism = 5;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the Microsoft Graph service root, which selects the API version.
    /// Defaults to <c>https://graph.microsoft.com/v1.0</c>; set it to the <c>/beta</c> root to
    /// reach endpoints that have not reached general availability.
    /// </summary>
    /// <example>https://graph.microsoft.com/beta</example>
    public string BaseUrl { get; set; } = DefaultBaseUrl;

    /// <summary>
    /// Gets or sets the Azure AD tenant identifier.
    /// </summary>
    /// <example>"00000000-0000-0000-0000-000000000000"</example>
    public string? TenantId { get; set; }

    /// <summary>
    /// Gets or sets the application (client) identifier for the Graph API service principal.
    /// Leaving it unset falls back to the ambient identity of the host, which is the managed
    /// identity when running in Azure.
    /// </summary>
    /// <example>"00000000-0000-0000-0000-000000000000"</example>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the client secret credential for the Graph API service principal.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the Microsoft Graph API endpoint path relative to <see cref="BaseUrl"/>
    /// (for example <c>users</c>, <c>groups</c>, <c>auditLogs/directoryAudits</c>).
    /// Defaults to <c>directoryObjects</c> on a level that names no <see cref="Property"/>.
    /// </summary>
    /// <example>users</example>
    public string? EndPoint { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether delta synchronization is enabled.
    /// When <c>true</c> the <c>delta</c> segment is appended to <see cref="EndPoint"/> and the
    /// delta token of the previous run, if any, scopes the query to what has changed since.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets what the objects of this level declare: values added to each object and
    /// handed to the level below, which sees nothing of an object except what is declared here.
    /// </summary>
    /// <remarks>
    /// A value written as <c>&lt;%property%&gt;</c> is that property of the object, a value the
    /// level above declared, or a setting of the connector written as
    /// <c>&lt;%Source:Name%&gt;</c>, such as <c>&lt;%Source:TenantId%&gt;</c>. A text with
    /// placeholders in it is composed from them. Any other value is a constant.
    /// </remarks>
    /// <example>{ EntraUserTenantId: "&lt;%Source:TenantId%&gt;", groupId: "&lt;%id%&gt;" }</example>
    public SortedList<string, object>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the levels read for each object of <see cref="EndPoint"/>. When it is set,
    /// the objects of those levels are streamed and the objects of the endpoint are not.
    /// </summary>
    /// <remarks>
    /// A child is either requested - <see cref="EndPoint"/> names its address relative to
    /// <see cref="BaseUrl"/>, such as <c>groups/&lt;%objectId%&gt;/members</c> - or read from the
    /// object above it, when <see cref="Property"/> names the property carrying it. Only the
    /// second form reports single additions and removals on a delta pass.
    /// </remarks>
    /// <example>[ { EndPoint: "groups/&lt;%id%&gt;/members", Property: members } ]</example>
    public Configuration[]? Children { get; set; }

    /// <summary>
    /// Gets or sets the property of the object above this level whose values are the objects of
    /// this level, such as <c>members@delta</c> on a delta response. No request is made.
    /// Consulted on a child, and takes the place of <see cref="EndPoint"/> there.
    /// </summary>
    /// <example>members@delta</example>
    public string? Property { get; set; }

    /// <summary>
    /// Gets or sets the properties to project through <c>$select</c>.
    /// When unset, what the level loads follows from what refers to it - the properties the
    /// consumer asks for on the level that is streamed, and what <see cref="Properties"/> and
    /// the children are made from on the level above - less
    /// <see cref="PropertiesToIgnore"/>.
    /// </summary>
    /// <example>[ id, displayName, mail ]</example>
    public string[]? PropertiesToLoad { get; set; }

    /// <summary>
    /// Gets or sets the properties to withhold from <c>$select</c> when the projection is
    /// derived from the properties the consumer requested. Ignored when
    /// <see cref="PropertiesToLoad"/> is set.
    /// </summary>
    /// <example>[ signInActivity, onPremisesExtensionAttributes ]</example>
    public string[]? PropertiesToIgnore { get; set; }

    /// <summary>
    /// Gets or sets the OData query parameters sent with the request, such as <c>$filter</c>
    /// or <c>$count</c>. <c>$select</c> and <c>$deltatoken</c> are added by the provider.
    /// </summary>
    /// <example>{ $filter: "accountEnabled eq true", $count: true }</example>
    public SortedList<string, object>? Parameters { get; set; }

    /// <summary>
    /// Gets or sets additional HTTP request headers. Advanced queries need
    /// <c>ConsistencyLevel: eventual</c> here.
    /// </summary>
    /// <example>{ ConsistencyLevel: eventual }</example>
    public SortedList<string, string>? HttpHeaders { get; set; }

    /// <summary>
    /// Gets or sets the number of retries a throttled or failed read is given.
    /// Projected onto the Kiota retry handler, which honours the <c>Retry-After</c> header
    /// Graph sends with an HTTP 429. Defaults to <c>1</c>.
    /// </summary>
    /// <example>3</example>
    public int ReadRetryMaxCount { get; set; } = DefaultReadRetryMaxCount;

    /// <summary>
    /// Gets or sets the base delay in seconds between retries. The retry handler backs off
    /// exponentially from it, and a <c>Retry-After</c> header overrides it.
    /// Defaults to <c>5</c>.
    /// </summary>
    /// <example>10</example>
    public int ReadRetryDelaySeconds { get; set; } = DefaultReadRetryDelaySeconds;

    /// <summary>
    /// Gets or sets the number of relationship endpoints read concurrently during a full pass.
    /// Defaults to <c>5</c>.
    /// </summary>
    /// <example>8</example>
    public int MaxDegreeOfParallelism { get; set; } = DefaultMaxDegreeOfParallelism;

    #endregion

    #region Methods

    /// <summary>
    /// Adds an OData query parameter.
    /// </summary>
    /// <param name="key">The parameter name, including its leading <c>$</c> where applicable.</param>
    /// <param name="value">The parameter value.</param>
    /// <param name="overwrite">
    /// <c>true</c> to replace a value already configured under <paramref name="key"/>;
    /// <c>false</c> to leave the configured value in place. Defaults to <c>true</c>.
    /// </param>
    public void AddParameter(string key, object value, bool overwrite = true)
    {
        Parameters ??= new SortedList<string, object>(StringComparer.OrdinalIgnoreCase);

        if (!Parameters.ContainsKey(key))
        {
            Parameters.Add(key, value);
            return;
        }

        if (overwrite)
        {
            Parameters[key] = value;
        }
    }

    #endregion
}
