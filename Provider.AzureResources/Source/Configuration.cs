using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Provider.RESTful.Source;

namespace PenguinConverters.Syntra.Provider.AzureResources.Source;

/// <summary>
/// Configuration for the Azure Resources source provider, which reads Azure Resource Manager.
/// </summary>
/// <remarks>
/// Azure resources are reached from the top: a management group leads to its subscriptions, a
/// subscription to its resource groups, a resource group to its resources. That walk is
/// <see cref="RESTful.Source.Configuration.Children"/>, to any depth. The identifier Azure gives
/// an object is the path it is addressed by, so a level names its endpoint relative to the object
/// above it: <c>&lt;%id%&gt;/resourcegroups</c>.
/// <para>
/// Every level answers in the same shape, so the collection path, the identity property, the
/// paging and the API version are defaulted here for the root and for every level below it. A
/// level states only what differs - usually its endpoint and, where the resource type asks for
/// another one, its <c>api-version</c> under
/// <see cref="RESTful.Source.Configuration.Parameters"/>. An endpoint that answers with a single
/// object rather than a collection sets <see cref="RESTful.Source.Configuration.ResultPath"/> to
/// an empty text.
/// </para>
/// </remarks>
public class Configuration : RESTful.Source.Configuration
{
    #region Constants

    /// <summary>
    /// Service root of Azure Resource Manager in the public cloud.
    /// </summary>
    public const string DefaultBaseUrl = "https://management.azure.com";

    /// <summary>
    /// API version sent to a level that names none.
    /// </summary>
    public const string DefaultApiVersion = "2020-01-01";

    /// <summary>
    /// Query parameter carrying the API version.
    /// </summary>
    public const string ApiVersionParameter = "api-version";

    /// <summary>
    /// Path to the collection within a response.
    /// </summary>
    public const string DefaultResultPath = "value";

    /// <summary>
    /// Property holding the identity of an Azure object, which is also the path it is addressed by.
    /// </summary>
    public const string DefaultIdentityProperty = "id";

    /// <summary>
    /// Path to the URL of the next page within a response.
    /// </summary>
    public const string DefaultNextLinkPath = "nextLink";

    /// <summary>
    /// Format of the endpoint a token is requested from, where <c>{0}</c> is the tenant.
    /// </summary>
    public const string TokenEndPointFormat = "https://login.microsoftonline.com/{0}/oauth2/v2.0/token";

    /// <summary>
    /// Format of the scope a token is requested for, where <c>{0}</c> is the service root.
    /// </summary>
    public const string ScopeFormat = "{0}/.default";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the identifier of the Entra ID tenant the application is registered in.
    /// </summary>
    /// <example>contoso.onmicrosoft.com</example>
    public string? TenantId { get; set; }

    /// <summary>
    /// Gets or sets the application (client) identifier.
    /// </summary>
    /// <example>00000000-0000-0000-0000-000000000000</example>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the client secret of the application.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the API version sent to every level that does not name one itself.
    /// Defaults to <c>2020-01-01</c>.
    /// </summary>
    /// <example>"2022-12-01"</example>
    public string ApiVersion { get; set; } = DefaultApiVersion;

    #endregion

    #region Methods

    /// <summary>
    /// Fills in whatever the configuration file left unset: the service root, the client
    /// credentials grant against the configured tenant, and the response shape of every level.
    /// </summary>
    /// <remarks>
    /// Several defaults follow from what the file states - the token scope from the service
    /// root, the token endpoint from the tenant, the API version of a level from
    /// <see cref="ApiVersion"/> - so they are applied here, once the file has been read, and not
    /// when the instance is created. Every assignment is conditional and leaves a stated value alone.
    /// </remarks>
    public override void ApplyDefaults()
    {
        base.ApplyDefaults();

        if (string.IsNullOrWhiteSpace(BaseUrl) && string.IsNullOrWhiteSpace(Host))
        {
            BaseUrl = DefaultBaseUrl;
        }

        Authentication ??= new AuthenticationSettings();

        if (Authentication.Mode == AuthenticationMode.None)
        {
            Authentication.Mode = AuthenticationMode.ClientCredentials;
        }

        if (ClientId is not null)
        {
            Authentication.ClientId ??= new Secret { Value = ClientId };
        }

        Authentication.ClientSecret ??= ClientSecret;
        Authentication.Scope ??= string.Format(System.Globalization.CultureInfo.InvariantCulture, ScopeFormat, GetBaseUrl());
        Authentication.TokenPath ??= "access_token";
        Authentication.ExpiresInPath ??= "expires_in";

        if (!string.IsNullOrWhiteSpace(TenantId))
        {
            Authentication.TokenEndPoint ??= string.Format(
                System.Globalization.CultureInfo.InvariantCulture, TokenEndPointFormat, TenantId.Trim());
        }

        ApplyLevelDefaults(this);
    }

    /// <summary>
    /// Gives one level, and every level below it, the shape all of Azure Resource Manager answers in.
    /// </summary>
    /// <param name="level">The level.</param>
    private void ApplyLevelDefaults(RESTful.Source.Configuration level)
    {
        level.ResultPath ??= DefaultResultPath;
        level.IdentityProperty ??= DefaultIdentityProperty;
        level.Pagination ??= new PaginationSettings
        {
            Mode = PaginationMode.NextLink,
            NextLinkPath = DefaultNextLinkPath
        };

        level.AddParameter(ApiVersionParameter, ApiVersion, false);

        foreach (RESTful.Source.Configuration child in level.Children ?? [])
        {
            ApplyLevelDefaults(child);
        }
    }

    #endregion
}
