using System.Reflection;
using PenguinConverters.Syntra.Core.Mapping;

namespace PenguinConverters.Syntra.Provider.RESTful.Source;

/// <summary>
/// Describes one REST endpoint: where it is, how it is authenticated, how its response is shaped
/// and how it is continued past the first page.
/// </summary>
/// <remarks>
/// The type is self-referential through <see cref="Children"/>, so an endpoint whose objects are
/// only the keys to a second endpoint - policies behind devices, members behind groups - is
/// expressed without code. A child carries its own endpoint, parameters and result shape; the
/// connection settings, credentials and base URL always come from the root.
/// <para>
/// A connector for a specific API derives from this type and sets its defaults in the
/// constructor, so that a configuration file carries only what actually varies per installation.
/// </para>
/// </remarks>
public class Configuration
{
    #region Constants

    /// <summary>
    /// HTTP method used when none is configured.
    /// </summary>
    public const string DefaultHttpMethod = "GET";

    /// <summary>
    /// Media type requested and sent when none is configured.
    /// </summary>
    public const string DefaultMediaType = "application/json";

    /// <summary>
    /// Separator joining the projected property names when none is configured.
    /// </summary>
    public const string DefaultPropertiesSeparator = ",";

    /// <summary>
    /// Format the projected property names are wrapped in when none is configured, which passes
    /// the joined list through unchanged.
    /// </summary>
    public const string DefaultPropertiesFormat = "{0}";

    /// <summary>
    /// Format a delta filter is combined with an already configured filter by, where <c>{0}</c>
    /// is the configured filter and <c>{1}</c> is the delta filter.
    /// </summary>
    public const string DefaultFilterCombineFormat = "({0}) AND {1}";

    /// <summary>
    /// Format a delta watermark is rendered with when none is configured.
    /// </summary>
    public const string DefaultOffsetFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";

    /// <summary>
    /// Value that marks an object as deleted when none is configured.
    /// </summary>
    public const string DefaultDeletedValue = "true";

    /// <summary>
    /// Retries a failed read is given when none is configured.
    /// </summary>
    public const int DefaultReadRetryMaxCount = 3;

    /// <summary>
    /// Base delay in seconds between retries when none is configured.
    /// </summary>
    public const int DefaultReadRetryDelaySeconds = 5;

    /// <summary>
    /// Child endpoints read concurrently when no degree of parallelism is configured.
    /// </summary>
    public const int DefaultMaxDegreeOfParallelism = 5;

    /// <summary>
    /// Seconds a connection attempt is given when none is configured.
    /// </summary>
    public const int DefaultConnectTimeoutSeconds = 120;

    /// <summary>
    /// Seconds a whole request is given when none is configured. It bounds the retries the
    /// pipeline performs as well as the request itself.
    /// </summary>
    public const int DefaultRequestTimeoutSeconds = 600;

    /// <summary>
    /// Connections opened per server when none is configured.
    /// </summary>
    public const int DefaultMaxConnectionsPerServer = 10;

    /// <summary>
    /// Seconds a pooled connection is kept when none is configured.
    /// </summary>
    public const int DefaultPooledConnectionLifetimeSeconds = 120;

    /// <summary>
    /// Opening delimiter of a placeholder resolved against the parent object.
    /// </summary>
    public const string PlaceholderPrefix = Template.Prefix;

    /// <summary>
    /// Closing delimiter of a placeholder resolved against the parent object.
    /// </summary>
    public const string PlaceholderSuffix = Template.Suffix;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the absolute service root, such as <c>https://api.example.com/v2</c>.
    /// It takes precedence over <see cref="Host"/>. Consulted on the root configuration only.
    /// </summary>
    /// <example>https://api.contoso.com/v2</example>
    public string? BaseUrl { get; set; }

    /// <summary>
    /// Gets or sets the host name the service root is composed from when <see cref="BaseUrl"/>
    /// is not configured. Consulted on the root configuration only.
    /// </summary>
    /// <example>api.contoso.com</example>
    public string? Host { get; set; }

    /// <summary>
    /// Gets or sets the scheme the service root is composed with.
    /// Defaults to <c>https</c>.
    /// </summary>
    /// <example>https</example>
    public string Scheme { get; set; } = Uri.UriSchemeHttps;

    /// <summary>
    /// Gets or sets the port the service root is composed with.
    /// Defaults to <c>-1</c>, which uses the default port of <see cref="Scheme"/>.
    /// </summary>
    /// <example>8443</example>
    public int Port { get; set; } = -1;

    /// <summary>
    /// Gets or sets the endpoint path relative to the service root.
    /// A placeholder written as <c>&lt;%property%&gt;</c> is replaced with that property of the
    /// parent object, which is how a child endpoint is addressed per parent. The value is escaped
    /// segment by segment, so an identifier that is itself a path extends the path.
    /// </summary>
    /// <example>api/v1/devices</example>
    public string? EndPoint { get; set; }

    /// <summary>
    /// Gets or sets the HTTP method the endpoint is read with.
    /// Defaults to <c>GET</c>.
    /// </summary>
    /// <example>POST</example>
    public string HttpMethod { get; set; } = DefaultHttpMethod;

    /// <summary>
    /// Gets or sets the request body, for an API that takes its query as a posted document.
    /// It accepts the same <c>&lt;%property%&gt;</c> placeholders as <see cref="EndPoint"/>.
    /// </summary>
    /// <example>"{\"filter\": \"active\", \"limit\": 500}"</example>
    public string? Body { get; set; }

    /// <summary>
    /// Gets or sets the media type of <see cref="Body"/>.
    /// Defaults to <c>application/json</c>.
    /// </summary>
    /// <example>application/x-www-form-urlencoded</example>
    public string ContentType { get; set; } = DefaultMediaType;

    /// <summary>
    /// Gets or sets the media type requested. Defaults to <c>application/json</c>.
    /// </summary>
    /// <example>application/json</example>
    public string Accept { get; set; } = DefaultMediaType;

    /// <summary>
    /// Gets or sets the query parameters sent with the request. The provider adds the property
    /// projection, the delta filter and the paging parameters to whatever is configured here.
    /// A value accepts the same <c>&lt;%property%&gt;</c> placeholders as <see cref="EndPoint"/>.
    /// </summary>
    /// <example>{ "api-version": "2023-01-01", status: active }</example>
    public SortedList<string, object>? Parameters { get; set; }

    /// <summary>
    /// Gets or sets additional request headers.
    /// </summary>
    /// <example>{ X-Tenant: contoso, User-Agent: Syntra }</example>
    public SortedList<string, string>? HttpHeaders { get; set; }

    /// <summary>
    /// Gets or sets the properties to project. When unset, the properties the consumer asked for
    /// are projected instead, less <see cref="PropertiesToIgnore"/>.
    /// </summary>
    /// <example>[ id, name, mail ]</example>
    public string[]? PropertiesToLoad { get; set; }

    /// <summary>
    /// Gets or sets the properties to withhold from a projection derived from what the consumer
    /// asked for. Ignored when <see cref="PropertiesToLoad"/> is set.
    /// </summary>
    /// <example>[ links, thumbnail ]</example>
    public string[]? PropertiesToIgnore { get; set; }

    /// <summary>
    /// Gets or sets the query parameter the projection is sent under, such as <c>fields</c>,
    /// <c>_return_fields</c> or <c>$select</c>. Leaving it unset sends no projection, so the API
    /// returns whatever it returns by default.
    /// </summary>
    /// <example>fields</example>
    public string? PropertiesParameter { get; set; }

    /// <summary>
    /// Gets or sets the format the joined projection is wrapped in, where <c>{0}</c> is the
    /// joined list - <c>values({0})</c> for an API that expects a function call.
    /// Defaults to <c>{0}</c>.
    /// </summary>
    /// <example>"values({0})"</example>
    public string PropertiesFormat { get; set; } = DefaultPropertiesFormat;

    /// <summary>
    /// Gets or sets the separator the projected property names are joined with.
    /// Defaults to <c>,</c>.
    /// </summary>
    /// <example>";"</example>
    public string PropertiesSeparator { get; set; } = DefaultPropertiesSeparator;

    /// <summary>
    /// Gets or sets the path to the collection within the response, such as <c>entries</c>,
    /// <c>result</c> or <c>response.usable</c>. Leaving it unset takes the response itself,
    /// which covers an endpoint answering with a bare array and one answering with a single
    /// object.
    /// </summary>
    /// <example>entries</example>
    public string? ResultPath { get; set; }

    /// <summary>
    /// Gets or sets the path within each element of the collection to the object carrying the
    /// properties, such as <c>values</c> for an API that wraps every record alongside its links.
    /// </summary>
    /// <example>values</example>
    public string? EntryPath { get; set; }

    /// <summary>
    /// Gets or sets the property holding the unique identity of an object. It becomes the entity
    /// identifier and addresses the object when a child endpoint is read.
    /// </summary>
    /// <example>id</example>
    public string? IdentityProperty { get; set; }

    /// <summary>
    /// Gets or sets what this level declares: values added to each of its objects and handed to
    /// every level below. A level below sees nothing of a level above except what was declared
    /// here, so this is how an endpoint further down is addressed and how a value from further up
    /// reaches the objects that are streamed.
    /// </summary>
    /// <remarks>
    /// A value written as <c>&lt;%property%&gt;</c> is that property of the object, or a value a
    /// level above declared, or a setting of the connector written as
    /// <c>&lt;%Source:Name%&gt;</c>. A text with placeholders in it is composed from them. Any
    /// other value is a constant.
    /// </remarks>
    /// <example>{ deviceId: "&lt;%id%&gt;", tenant: "&lt;%Source:Host%&gt;" }</example>
    public SortedList<string, object>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the levels read for each object this one returns. When it is set, the objects
    /// of the deepest level are streamed and the objects of this one are not. A child is either a
    /// request of its own, named by <see cref="EndPoint"/>, or a property of the object above it,
    /// named by <see cref="Property"/>.
    /// </summary>
    /// <example>[ { EndPoint: "devices/&lt;%id%&gt;/policies", IdentityProperty: id } ]</example>
    public Configuration[]? Children { get; set; }

    /// <summary>
    /// Gets or sets the property of the object above this level whose values are the objects of
    /// this level. No request is made: the values were returned with that object. A value that is
    /// an object brings its own properties; any other value is held under the name of the property.
    /// Consulted on a child, and takes the place of <see cref="EndPoint"/> there.
    /// </summary>
    /// <example>members</example>
    public string? Property { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether only what changed since the previous run is
    /// retrieved. It needs <see cref="OffsetProperty"/> and <see cref="FilterParameter"/> to
    /// have anything to filter on. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the property carrying the modification timestamp a delta run watermarks on.
    /// </summary>
    /// <example>lastModifiedDateTime</example>
    public string? OffsetProperty { get; set; }

    /// <summary>
    /// Gets or sets the query parameter the delta filter is sent under, such as <c>q</c> or
    /// <c>$filter</c>.
    /// </summary>
    /// <example>$filter</example>
    public string? FilterParameter { get; set; }

    /// <summary>
    /// Gets or sets the format of the delta filter, where <c>{0}</c> is
    /// <see cref="OffsetProperty"/> and <c>{1}</c> is the watermark of the previous run.
    /// </summary>
    /// <example>"{0} gt {1}"</example>
    public string? FilterFormat { get; set; }

    /// <summary>
    /// Gets or sets the format the delta filter is combined with a filter already present in
    /// <see cref="Parameters"/> by, where <c>{0}</c> is the configured filter and <c>{1}</c> is
    /// the delta filter. Defaults to <c>({0}) AND {1}</c>.
    /// </summary>
    /// <example>"({0}) and {1}"</example>
    public string FilterCombineFormat { get; set; } = DefaultFilterCombineFormat;

    /// <summary>
    /// Gets or sets the format the watermark is rendered with.
    /// Defaults to <c>yyyy-MM-ddTHH:mm:ss.fffZ</c>.
    /// </summary>
    /// <example>yyyy-MM-ddTHH:mm:ssZ</example>
    public string OffsetFormat { get; set; } = DefaultOffsetFormat;

    /// <summary>
    /// Gets or sets the property that marks an object as deleted.
    /// </summary>
    /// <example>isDeleted</example>
    public string? DeletedProperty { get; set; }

    /// <summary>
    /// Gets or sets the value of <see cref="DeletedProperty"/> that marks an object as deleted,
    /// compared case-insensitively. Defaults to <c>true</c>.
    /// </summary>
    /// <example>"1"</example>
    public string DeletedValue { get; set; } = DefaultDeletedValue;

    /// <summary>
    /// Gets or sets the credentials and the protocol they are presented with.
    /// Consulted on the root configuration only.
    /// </summary>
    /// <example>{ Mode: Basic, Username: { Value: "svc-syntra", Protected: false }, Password: { Value: "&lt;ciphertext&gt;", Protected: true } }</example>
    public AuthenticationSettings? Authentication { get; set; }

    /// <summary>
    /// Gets or sets how this endpoint is continued past its first page.
    /// </summary>
    /// <example>{ Mode: NextLink, NextLinkPath: "@odata.nextLink" }</example>
    public PaginationSettings? Pagination { get; set; }

    /// <summary>
    /// Gets or sets the forward proxy requests are routed through.
    /// Consulted on the root configuration only.
    /// </summary>
    /// <example>{ Enabled: true, Address: "http://proxy.contoso.com:8080" }</example>
    public ProxySettings? Proxy { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the server certificate is verified. Defaults to
    /// <c>true</c>; turning it off accepts any certificate and is only defensible against an
    /// appliance with a self-signed certificate on a trusted network.
    /// Consulted on the root configuration only.
    /// </summary>
    /// <example>true</example>
    public bool RemoteCertificateValidation { get; set; } = true;

    /// <summary>
    /// Gets or sets the retries a failed read is given. Projected onto the Kiota retry handler,
    /// which honours a <c>Retry-After</c> header.
    /// Defaults to <c>3</c>.
    /// </summary>
    /// <example>5</example>
    public int ReadRetryMaxCount { get; set; } = DefaultReadRetryMaxCount;

    /// <summary>
    /// Gets or sets the base delay in seconds between retries, which the handler backs off
    /// exponentially from. Defaults to <c>5</c>.
    /// </summary>
    /// <example>10</example>
    public int ReadRetryDelaySeconds { get; set; } = DefaultReadRetryDelaySeconds;

    /// <summary>
    /// Gets or sets the child endpoints read concurrently.
    /// Defaults to <c>5</c>.
    /// </summary>
    /// <example>10</example>
    public int MaxDegreeOfParallelism { get; set; } = DefaultMaxDegreeOfParallelism;

    /// <summary>
    /// Gets or sets the seconds a connection attempt is given.
    /// Defaults to <c>120</c>.
    /// </summary>
    /// <example>60</example>
    public int ConnectTimeoutSeconds { get; set; } = DefaultConnectTimeoutSeconds;

    /// <summary>
    /// Gets or sets the seconds a whole request is given, retries included.
    /// Defaults to <c>600</c>.
    /// </summary>
    /// <example>900</example>
    public int RequestTimeoutSeconds { get; set; } = DefaultRequestTimeoutSeconds;

    /// <summary>
    /// Gets or sets the connections opened per server.
    /// Defaults to <c>10</c>.
    /// </summary>
    /// <example>20</example>
    public int MaxConnectionsPerServer { get; set; } = DefaultMaxConnectionsPerServer;

    /// <summary>
    /// Gets or sets the seconds a pooled connection is kept before it is re-established, which
    /// bounds how long a stale DNS answer stays in use.
    /// Defaults to <c>120</c>.
    /// </summary>
    /// <example>300</example>
    public int PooledConnectionLifetimeSeconds { get; set; } = DefaultPooledConnectionLifetimeSeconds;

    #endregion

    #region Methods

    /// <summary>
    /// Re-applies this connector's defaults after a configuration file has been deserialized
    /// over it.
    /// </summary>
    /// <remarks>
    /// A deserializer fills an object it is given rather than merging into one, so a nested
    /// section a configuration file mentions arrives whole and replaces what the constructor put
    /// there. A file naming nothing but a username and a password under
    /// <see cref="Authentication"/> would therefore also silently discard the authentication mode
    /// the connector defaults to, and its requests would go out anonymous.
    /// <para>
    /// A derived configuration overrides this to restore the defaults of any nested section it
    /// sets, filling in only what is still unset so that a configured value always wins. It runs
    /// once, after deserialization, whichever serializer the host uses.
    /// </para>
    /// </remarks>
    public virtual void ApplyDefaults()
    {
    }

    /// <summary>
    /// Returns this endpoint addressed for one object of the level above: the placeholders in
    /// <see cref="EndPoint"/>, <see cref="Parameters"/>, <see cref="HttpHeaders"/> and
    /// <see cref="Body"/> are filled with what the levels above declared.
    /// </summary>
    /// <remarks>
    /// A value put into <see cref="EndPoint"/> is escaped segment by segment, so an identifier
    /// that is itself a path - <c>/subscriptions/…/resourceGroups/…</c> - extends the path it is
    /// put into. A value put into <see cref="Body"/> is escaped for a JSON string. The endpoint
    /// itself is left as configured, because it is addressed again for every object. A
    /// placeholder that calls a function of the connector is left as written for the connector.
    /// </remarks>
    /// <param name="resolve">Resolves a placeholder name against what is in scope.</param>
    /// <returns>The addressed endpoint, or this instance when it carries no placeholder.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a placeholder names nothing a level above declared.
    /// </exception>
    public Configuration Bind(PlaceholderResolver resolve)
    {
        return Bind(resolve, true);
    }

    /// <summary>
    /// Returns this endpoint with its placeholders filled, optionally leaving those that cannot
    /// be resolved as written.
    /// </summary>
    /// <param name="resolve">Resolves a placeholder name against what is in scope.</param>
    /// <param name="strict">
    /// <c>true</c> to fail on a placeholder that cannot be resolved; <c>false</c> to leave it as
    /// written, which is how the root level hands it to the connector.
    /// </param>
    /// <returns>The addressed endpoint, or this instance when it carries no placeholder.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <paramref name="strict"/> is set and a placeholder cannot be resolved.
    /// </exception>
    public Configuration Bind(PlaceholderResolver resolve, bool strict)
    {
        ArgumentNullException.ThrowIfNull(resolve);

        bool parameters = Parameters is not null && Parameters.Values.Any(value => Template.HasPlaceholder(value as string));
        bool headers = HttpHeaders is not null && HttpHeaders.Values.Any(Template.HasPlaceholder);

        if (!parameters && !headers && !Template.HasPlaceholder(EndPoint) && !Template.HasPlaceholder(Body))
        {
            return this;
        }

        bool Resolve(string name, out object? value)
        {
            if (resolve(name, out value))
            {
                return true;
            }

            if (!strict || Template.IsFunction(name))
            {
                return false;
            }

            throw new InvalidOperationException(
                $"Placeholder '{PlaceholderPrefix}{name}{PlaceholderSuffix}' of endpoint '{EndPoint}' names nothing a level above declared under Properties.");
        }

        Configuration bound = (Configuration)MemberwiseClone();

        if (EndPoint is not null)
        {
            bound.EndPoint = Template.Render(EndPoint, Resolve, Template.EncodePath);
        }

        if (Body is not null)
        {
            bound.Body = Template.Render(Body, Resolve, Template.EncodeJson);
        }

        if (parameters)
        {
            bound.Parameters = new SortedList<string, object>(Parameters!.Comparer);

            foreach (KeyValuePair<string, object> parameter in Parameters)
            {
                bound.Parameters.Add(
                    parameter.Key,
                    parameter.Value is string text ? Template.Render(text, Resolve) : parameter.Value);
            }
        }

        if (headers)
        {
            bound.HttpHeaders = new SortedList<string, string>(HttpHeaders!.Comparer);

            foreach (KeyValuePair<string, string> header in HttpHeaders)
            {
                bound.HttpHeaders.Add(header.Key, Template.Render(header.Value, Resolve));
            }
        }

        return bound;
    }

    /// <summary>
    /// Adds a query parameter.
    /// </summary>
    /// <param name="key">The parameter name.</param>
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

    /// <summary>
    /// Adds a request header.
    /// </summary>
    /// <param name="key">The header name.</param>
    /// <param name="value">The header value.</param>
    /// <param name="overwrite">
    /// <c>true</c> to replace a value already configured under <paramref name="key"/>;
    /// <c>false</c> to leave the configured value in place. Defaults to <c>true</c>.
    /// </param>
    public void AddHttpHeader(string key, string value, bool overwrite = true)
    {
        HttpHeaders ??= new SortedList<string, string>(StringComparer.OrdinalIgnoreCase);

        if (!HttpHeaders.ContainsKey(key))
        {
            HttpHeaders.Add(key, value);
            return;
        }

        if (overwrite)
        {
            HttpHeaders[key] = value;
        }
    }

    /// <summary>
    /// Returns the service root this configuration addresses, composed from
    /// <see cref="BaseUrl"/> or from <see cref="Host"/>, <see cref="Scheme"/> and
    /// <see cref="Port"/>.
    /// </summary>
    /// <returns>
    /// The service root without a trailing slash, or <c>null</c> when neither is configured.
    /// </returns>
    public string? GetBaseUrl()
    {
        if (!string.IsNullOrWhiteSpace(BaseUrl))
        {
            return BaseUrl.TrimEnd('/');
        }

        if (string.IsNullOrWhiteSpace(Host))
        {
            return null;
        }

        UriBuilder builder = new UriBuilder
        {
            Scheme = string.IsNullOrWhiteSpace(Scheme) ? Uri.UriSchemeHttps : Scheme,
            Host = Host,
            Port = Port
        };

        return builder.Uri.GetLeftPart(UriPartial.Authority);
    }

    /// <summary>
    /// Returns the HTTP method named by <see cref="HttpMethod"/>.
    /// </summary>
    /// <returns>
    /// The method, falling back to <see cref="System.Net.Http.HttpMethod.Get"/> when the
    /// configured name does not name one.
    /// </returns>
    public HttpMethod GetHttpMethod()
    {
        if (string.IsNullOrWhiteSpace(HttpMethod))
        {
            return System.Net.Http.HttpMethod.Get;
        }

        PropertyInfo? property = typeof(HttpMethod).GetProperty(
            HttpMethod,
            BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);

        return property?.GetValue(null) as HttpMethod ?? System.Net.Http.HttpMethod.Get;
    }

    #endregion
}
