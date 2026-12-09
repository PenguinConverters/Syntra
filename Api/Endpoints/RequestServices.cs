using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.OData;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// What every handler needs to serve a request: the session of the caller and the shape of the
/// object the request addresses.
/// </summary>
public sealed class RequestServices
{
    #region Fields

    /// <summary>
    /// Opens the session of the caller.
    /// </summary>
    private readonly ISqlConnectionFactory _connectionFactory;

    /// <summary>
    /// The logger.
    /// </summary>
    private readonly ILogger<RequestServices> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestServices"/> class.
    /// </summary>
    /// <param name="connectionFactory">Opens the session of the caller.</param>
    /// <param name="catalog">Holds the shapes of database objects.</param>
    /// <param name="api">The API settings.</param>
    /// <param name="database">The database settings.</param>
    /// <param name="logger">The logger.</param>
    public RequestServices(
        ISqlConnectionFactory connectionFactory,
        CatalogCache catalog,
        IOptions<ApiSettings> api,
        IOptions<DatabaseSettings> database,
        ILogger<RequestServices> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
        Catalog = catalog;
        Api = api.Value;
        Database = database.Value;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the holder of the shapes of database objects.
    /// </summary>
    public CatalogCache Catalog { get; }

    /// <summary>
    /// Gets the API settings.
    /// </summary>
    public ApiSettings Api { get; }

    /// <summary>
    /// Gets the database settings.
    /// </summary>
    public DatabaseSettings Database { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Opens the session of the caller of a request.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="readOnly">Whether the request only reads.</param>
    /// <returns>An open connection, which the handler disposes.</returns>
    /// <exception cref="ApiException">
    /// No connection became free in time: every pooled connection of the caller is in use.
    /// </exception>
    public async Task<SqlConnection> OpenAsync(HttpContext context, bool readOnly)
    {
        try
        {
            return await _connectionFactory.OpenAsync(context.User, readOnly, context.RequestAborted);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogWarning(exception, "No database connection could be opened for {Caller}, trace {TraceId}.",
                RequestPipeline.Sanitize(context.User.Identity?.Name), context.TraceIdentifier);

            throw new ApiException(
                StatusCodes.Status503ServiceUnavailable,
                "DatabaseBusy",
                "Too many requests of this caller are running at once. Try again.")
            {
                RetryAfterSeconds = 1
            };
        }
    }

    /// <summary>
    /// Resolves the object a request addresses.
    /// </summary>
    /// <param name="connection">The session of the caller.</param>
    /// <param name="path">The parsed address.</param>
    /// <param name="cancellationToken">Token that cancels the resolution.</param>
    /// <returns>The shape of the object.</returns>
    /// <exception cref="ApiException">The object does not exist or the caller cannot see it.</exception>
    public async Task<CatalogObject> ResolveAsync(SqlConnection connection, ResourcePath path, CancellationToken cancellationToken)
    {
        string schema = path.Schema ?? Api.Schemas[0];
        CatalogObject? catalogObject = await Catalog.GetAsync(connection, schema, path.Name, cancellationToken);

        if (catalogObject is null
            || (catalogObject.Kind == CatalogObjectKind.MultiStatementFunction && !Api.AllowMultiStatementFunctions))
        {
            throw ApiException.NotFound(path.Schema is null ? path.Name : path.Schema + "." + path.Name);
        }

        return catalogObject;
    }

    /// <summary>
    /// Gets the address of the root of the API as the caller reached it.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>The address, without a trailing slash.</returns>
    public static string GetBaseUrl(HttpContext context)
    {
        return $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}/{ApiEndpoints.Root}";
    }

    #endregion
}
