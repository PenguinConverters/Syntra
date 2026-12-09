using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;
using Microsoft.Data.SqlClient;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Validation;
using Microsoft.OpenApi;
using Microsoft.OpenApi.OData;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Serves the descriptions of the service. Every description is built from what the database
/// catalog shows the caller, so it lists the objects that caller may reach and no others.
/// </summary>
public sealed class MetadataHandler
{
    #region Fields

    /// <summary>
    /// The services of the request.
    /// </summary>
    private readonly RequestServices _services;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MetadataHandler"/> class.
    /// </summary>
    /// <param name="services">The services of the request.</param>
    public MetadataHandler(RequestServices services)
    {
        _services = services;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Serves the service document: the list of what the caller can address.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>A task that completes when the response is written.</returns>
    public async Task HandleServiceDocumentAsync(HttpContext context)
    {
        IReadOnlyList<CatalogObject> objects = await ReadObjectsAsync(context);

        using MemoryStream stream = new MemoryStream();

        using (Utf8JsonWriter writer = new Utf8JsonWriter(stream, JsonOutput.WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteString("@odata.context", $"{RequestServices.GetBaseUrl(context)}/$metadata");
            writer.WriteStartArray("value");

            foreach (CatalogObject catalogObject in objects)
            {
                writer.WriteStartObject();
                writer.WriteString("name", catalogObject.TypeName);
                writer.WriteString("kind", GetServiceKind(catalogObject));
                writer.WriteString("url", catalogObject.ExposedName);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        await WriteAsync(context, stream, "application/json; charset=utf-8");
    }

    /// <summary>
    /// Serves the entity data model of the service as CSDL.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="InvalidOperationException">The model cannot be written.</exception>
    public async Task HandleCsdlAsync(HttpContext context)
    {
        IEdmModel model = EdmModelFactory.CreateServiceModel(
            await ReadObjectsAsync(context), _services.Api.AllowMultiStatementFunctions);

        using MemoryStream stream = new MemoryStream();

        using (XmlWriter writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false) }))
        {
            if (!CsdlWriter.TryWriteCsdl(model, writer, CsdlTarget.OData, out IEnumerable<EdmError> errors))
                throw new InvalidOperationException("The model could not be written: " + string.Join("; ", errors.Select(error => error.ErrorMessage)));
        }

        await WriteAsync(context, stream, "application/xml; charset=utf-8");
    }

    /// <summary>
    /// Serves the OpenAPI 3.0 description of the service, converted from its entity data model,
    /// as JSON or YAML.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="format">
    /// The format to write, or <c>null</c> to take it from the <c>Accept</c> header of the
    /// request; the response then varies by that header.
    /// </param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="context"/> is <c>null</c>.</exception>
    /// <exception cref="ApiException">
    /// <paramref name="format"/> is <c>null</c> and the <c>Accept</c> header names neither JSON
    /// nor YAML.
    /// </exception>
    public async Task HandleOpenApiAsync(HttpContext context, OpenApiFormat? format)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (format is null)
        {
            context.Response.Headers.Vary = "Accept";
            format = OpenApiFormat.Negotiate(context.Request.Headers.Accept);
        }

        IReadOnlyList<CatalogObject> objects = await ReadObjectsAsync(context);
        IEdmModel model = EdmModelFactory.CreateServiceModel(objects, _services.Api.AllowMultiStatementFunctions);

        OpenApiConvertSettings settings = new OpenApiConvertSettings
        {
            ServiceRoot = new Uri(RequestServices.GetBaseUrl(context)),
            EnableKeyAsSegment = true,
            EnableOperationId = true,
            EnableDollarCountPath = false
        };
        OpenApiDocument document = model.ConvertToOpenApi(settings);
        document.Info.Title = "Syntra API";
        document.Info.Description = "Generated from the database objects the caller may reach.";

        Dictionary<string, string> procedureMethods = objects
            .Where(catalogObject => catalogObject.Kind == CatalogObjectKind.Procedure)
            .GroupBy(catalogObject => "/" + catalogObject.TypeName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().HttpMethod, StringComparer.OrdinalIgnoreCase);

        foreach (KeyValuePair<string, IOpenApiPathItem> path in document.Paths)
            AlignOperations(path.Value, procedureMethods.GetValueOrDefault(path.Key));

        document.Components?.Parameters?.Remove("search");

        using MemoryStream stream = new MemoryStream();
        if (format == OpenApiFormat.Yaml)
            await document.SerializeAsYamlAsync(stream, OpenApiSpecVersion.OpenApi3_0, context.RequestAborted);
        else
            await document.SerializeAsJsonAsync(stream, OpenApiSpecVersion.OpenApi3_0, context.RequestAborted);

        await WriteAsync(context, stream, format.ContentType);
    }

    /// <summary>
    /// Serves the description of one object: its kind, the method it answers to, its key, its
    /// columns and its parameters.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="name">Name of the object.</param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="ApiException">The object does not exist or the caller cannot see it.</exception>
    public async Task HandleDescribeAsync(HttpContext context, string name)
    {
        ResourcePath path = ResourcePath.Parse(name);
        CatalogObject catalogObject;

        await using (SqlConnection connection = await _services.OpenAsync(context, true))
            catalogObject = await _services.ResolveAsync(connection, path, context.RequestAborted);

        using MemoryStream stream = new MemoryStream();

        using (Utf8JsonWriter writer = new Utf8JsonWriter(stream, JsonOutput.WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteString("name", catalogObject.TypeName);
            writer.WriteString("url", catalogObject.ExposedName);
            writer.WriteString("schema", catalogObject.Schema);
            writer.WriteString("object", catalogObject.Name);
            writer.WriteString("kind", catalogObject.Kind.ToString());
            writer.WriteString("method", catalogObject.HttpMethod);
            WriteProperties(writer, catalogObject.Properties);

            writer.WriteStartArray("key");

            foreach (CatalogColumn column in catalogObject.Key)
                writer.WriteStringValue(column.EdmName);

            writer.WriteEndArray();
            writer.WriteStartArray("columns");

            foreach (CatalogColumn column in catalogObject.Columns)
            {
                writer.WriteStartObject();
                writer.WriteString("name", column.IsContent ? column.Name : column.EdmName);
                writer.WriteString("column", column.Name);
                WriteType(writer, column.Type);
                writer.WriteBoolean("nullable", column.IsNullable);
                writer.WriteBoolean("queryable", column.IsQueryable);
                writer.WriteBoolean("content", column.IsContent);
                WriteProperties(writer, column.Properties);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteStartArray("parameters");

            foreach (CatalogParameter parameter in catalogObject.Parameters)
            {
                writer.WriteStartObject();
                writer.WriteString("name", parameter.EdmName);
                writer.WriteString("parameter", "@" + parameter.Name);
                WriteType(writer, parameter.Type);
                writer.WriteBoolean("output", parameter.IsOutput);
                writer.WriteBoolean("required", parameter.IsRequired);
                writer.WriteBoolean("supported", parameter.IsSupported);
                WriteProperties(writer, parameter.Properties);
                writer.WriteEndObject();
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        await WriteAsync(context, stream, "application/json; charset=utf-8");
    }

    /// <summary>
    /// Reads every object the caller can see and the API serves.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>The objects.</returns>
    private async Task<IReadOnlyList<CatalogObject>> ReadObjectsAsync(HttpContext context)
    {
        await using SqlConnection connection = await _services.OpenAsync(context, true);

        IReadOnlyList<CatalogObject> objects = await CatalogReader.ReadAllAsync(
            connection, _services.Api.Schemas, _services.Database.CommandTimeoutSeconds, context.RequestAborted);

        return _services.Api.AllowMultiStatementFunctions
            ? objects
            : objects.Where(catalogObject => catalogObject.Kind != CatalogObjectKind.MultiStatementFunction).ToList();
    }

    /// <summary>
    /// Reduces the operations the conversion wrote for one address to those the API serves.
    /// </summary>
    /// <param name="item">The address.</param>
    /// <param name="procedureMethod">
    /// The method of the stored procedure at the address, or <c>null</c> when the address is
    /// read.
    /// </param>
    /// <remarks>
    /// The conversion describes a full OData service: it lets entity sets be written and offers
    /// search and expansion. Here an address that is read only answers to <c>GET</c>, without
    /// those two options, and a stored procedure answers to its one method.
    /// </remarks>
    private static void AlignOperations(IOpenApiPathItem item, string? procedureMethod)
    {
        if (item.Operations is null)
            return;

        if (procedureMethod is not null)
        {
            if (item.Operations.Remove(HttpMethod.Post, out OpenApiOperation? operation))
                item.Operations[new HttpMethod(procedureMethod)] = operation;

            return;
        }

        foreach (HttpMethod method in item.Operations.Keys.Where(method => method != HttpMethod.Get).ToList())
            item.Operations.Remove(method);

        if (item.Operations.TryGetValue(HttpMethod.Get, out OpenApiOperation? read) && read.Parameters is not null)
        {
            foreach (IOpenApiParameter parameter in read.Parameters
                .Where(parameter => parameter.Name is "$search" or "$expand").ToList())
            {
                read.Parameters.Remove(parameter);
            }
        }
    }

    /// <summary>
    /// Gets the kind an object has in the service document.
    /// </summary>
    /// <param name="catalogObject">The object.</param>
    /// <returns>The kind.</returns>
    private static string GetServiceKind(CatalogObject catalogObject)
    {
        return catalogObject.Kind switch
        {
            CatalogObjectKind.Procedure => "ActionImport",
            CatalogObjectKind.Table or CatalogObjectKind.View when catalogObject.Key.Count > 0 => "EntitySet",
            _ => "FunctionImport"
        };
    }

    /// <summary>
    /// Writes the type of a column or a parameter.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="type">The type.</param>
    private static void WriteType(Utf8JsonWriter writer, CatalogType type)
    {
        writer.WriteString("type", type.TypeName);

        if (type.IsSupported)
            writer.WriteString("edmType", "Edm." + type.EdmKind);

        if (type.IsText || type.EdmKind == EdmPrimitiveTypeKind.Binary)
            writer.WriteNumber("maxLength", type.MaxLength);

        if (type.EdmKind == EdmPrimitiveTypeKind.Decimal)
        {
            writer.WriteNumber("precision", type.Precision);
            writer.WriteNumber("scale", type.Scale);
        }
    }

    /// <summary>
    /// Writes the extended properties of an object, a column or a parameter.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="properties">The properties by name.</param>
    private static void WriteProperties(Utf8JsonWriter writer, IReadOnlyDictionary<string, string> properties)
    {
        if (properties.TryGetValue(ExtendedProperty.Description, out string? description))
            writer.WriteString("description", description);

        if (properties.TryGetValue(ExtendedProperty.DisplayName, out string? displayName))
            writer.WriteString("displayName", displayName);

        if (properties.TryGetValue(ExtendedProperty.Pattern, out string? pattern))
            writer.WriteString("pattern", pattern);
    }

    /// <summary>
    /// Writes a description with an entity tag, or answers that the caller already holds it.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="stream">The description.</param>
    /// <param name="contentType">The media type of the description.</param>
    /// <returns>A task that completes when the response is written.</returns>
    private static async Task WriteAsync(HttpContext context, MemoryStream stream, string contentType)
    {
        ReadOnlyMemory<byte> content = stream.GetBuffer().AsMemory(0, (int)stream.Length);
        string entityTag = "\"" + Convert.ToHexString(SHA256.HashData(content.Span), 0, 16) + "\"";

        context.Response.Headers.ETag = entityTag;
        context.Response.Headers.CacheControl = "private, no-cache";

        if (context.Request.Headers.IfNoneMatch.ToString() == entityTag)
        {
            context.Response.StatusCode = StatusCodes.Status304NotModified;
            return;
        }

        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = contentType;
        await context.Response.Body.WriteAsync(content, context.RequestAborted);
    }

    #endregion
}
