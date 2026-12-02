namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Maps the addresses of the API to their handlers.
/// </summary>
public static class ApiEndpoints
{
    #region Constants

    /// <summary>
    /// The path every address of the API starts with.
    /// </summary>
    public const string Root = "api";

    /// <summary>
    /// Name of the authorization policy a caller has to meet.
    /// </summary>
    public const string CallerPolicy = "SyntraCaller";

    #endregion

    #region Fields

    /// <summary>
    /// The methods a stored procedure may answer to.
    /// </summary>
    private static readonly string[] ProcedureMethods = ["POST", "PATCH", "PUT", "DELETE"];

    #endregion

    #region Methods

    /// <summary>
    /// Maps the addresses of the API.
    /// </summary>
    /// <param name="endpoints">The route builder of the application.</param>
    /// <returns>The group the addresses were mapped into.</returns>
    /// <remarks>
    /// A <c>GET</c> reaches a table, a view or a table-valued function, and never a stored
    /// procedure. <c>POST</c>, <c>PATCH</c>, <c>PUT</c> and <c>DELETE</c> reach a stored
    /// procedure, and nothing else.
    /// </remarks>
    public static RouteGroupBuilder MapSyntraApi(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup(Root).RequireAuthorization(CallerPolicy);

        group.MapGet("", (HttpContext context, MetadataHandler handler, ILogger<MetadataHandler> logger) =>
            RequestPipeline.RunAsync(context, Root, logger, () => handler.HandleServiceDocumentAsync(context)));

        group.MapGet("$metadata", (HttpContext context, MetadataHandler handler, ILogger<MetadataHandler> logger) =>
            RequestPipeline.RunAsync(context, "$metadata", logger, () => handler.HandleCsdlAsync(context)));

        group.MapGet("$metadata/{name}", (HttpContext context, string name, MetadataHandler handler, ILogger<MetadataHandler> logger) =>
            RequestPipeline.RunAsync(context, name, logger, () => handler.HandleDescribeAsync(context, name)));

        group.MapGet("openapi.json", (HttpContext context, MetadataHandler handler, ILogger<MetadataHandler> logger) =>
            RequestPipeline.RunAsync(context, "openapi.json", logger, () => handler.HandleOpenApiAsync(context)));

        group.MapGet("{**path}", (HttpContext context, string path, ReadHandler handler, ILogger<ReadHandler> logger) =>
            RequestPipeline.RunAsync(context, path, logger, () => handler.HandleAsync(context, path)));

        group.MapMethods("{**path}", ProcedureMethods, (HttpContext context, string path, ProcedureHandler handler, ILogger<ProcedureHandler> logger) =>
            RequestPipeline.RunAsync(context, path, logger, () => handler.HandleAsync(context, path)));

        return group;
    }

    #endregion
}
