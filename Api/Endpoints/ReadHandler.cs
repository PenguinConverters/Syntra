using System.Text.Json;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Primitives;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Serves a read of a table, a view or a table-valued function. Rows are written to the
/// response as they arrive from the database; the result is never held in memory as a whole.
/// </summary>
public sealed class ReadHandler
{
    #region Constants

    /// <summary>
    /// Number of bytes written before the response is flushed to the caller.
    /// </summary>
    private const int FlushThreshold = 16 * 1024;

    #endregion

    #region Fields

    /// <summary>
    /// The services of the request.
    /// </summary>
    private readonly RequestServices _services;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ReadHandler"/> class.
    /// </summary>
    /// <param name="services">The services of the request.</param>
    public ReadHandler(RequestServices services)
    {
        _services = services;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Serves a read.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="path">The part of the address that follows the root of the API.</param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="ApiException">The request cannot be served.</exception>
    public async Task HandleAsync(HttpContext context, string path)
    {
        CancellationToken cancellationToken = context.RequestAborted;
        ResourcePath resourcePath = ResourcePath.Parse(path);

        await using SqlConnection connection = await _services.OpenAsync(context, true);
        CatalogObject catalogObject = await _services.ResolveAsync(connection, resourcePath, cancellationToken);

        if (!catalogObject.IsReadable)
            throw ApiException.MethodNotAllowed(catalogObject.ExposedName, catalogObject.HttpMethod);

        QueryOptions options = QueryOptions.Parse(catalogObject, context.Request.Query, _services.Api);
        ReadStatement statement = ReadStatementBuilder.Build(catalogObject, resourcePath, context.Request.Query, options);

        await using SqlCommand command = new SqlCommand(statement.Text, connection)
        {
            CommandTimeout = _services.Database.CommandTimeoutSeconds
        };
        command.Parameters.AddRange(statement.Parameters.ToArray());

        try
        {
            await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            long? count = null;

            if (statement.HasCount)
            {
                if (await reader.ReadAsync(cancellationToken))
                    count = reader.GetInt64(0);

                await reader.NextResultAsync(cancellationToken);
            }

            if (statement.IsSingle)
                await WriteSingleAsync(context, catalogObject, statement, reader);
            else
                await WritePageAsync(context, catalogObject, statement, reader, count);
        }
        catch (SqlException)
        {
            _services.Catalog.Invalidate(catalogObject.Schema, catalogObject.Name);
            throw;
        }
    }

    /// <summary>
    /// Writes one row addressed by its key.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="catalogObject">The object that is read.</param>
    /// <param name="statement">The composed read.</param>
    /// <param name="reader">The reader of the result.</param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="ApiException">No row has the key.</exception>
    private static async Task WriteSingleAsync(
        HttpContext context,
        CatalogObject catalogObject,
        ReadStatement statement,
        SqlDataReader reader)
    {
        if (!await reader.ReadAsync(context.RequestAborted))
            throw ApiException.NotFound(catalogObject.ExposedName);

        object?[] values = new object?[reader.FieldCount];
        reader.GetValues(values!);

        Utf8JsonWriter writer = Begin(context);
        writer.WriteStartObject();

        if (WantsContext(context))
            writer.WriteString("@odata.context", $"{RequestServices.GetBaseUrl(context)}/$metadata#{catalogObject.TypeName}/$entity");

        new RowShape(GetNames(statement, reader.FieldCount)).WriteMembers(writer, values);
        writer.WriteEndObject();
        await CompleteAsync(context, writer);
    }

    /// <summary>
    /// Writes a page of rows and the links to the neighbouring pages.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="catalogObject">The object that is read.</param>
    /// <param name="statement">The composed read.</param>
    /// <param name="reader">The reader of the result.</param>
    /// <param name="count">The number of matching rows, or <c>null</c> when it was not requested.</param>
    /// <returns>A task that completes when the response is written.</returns>
    private static async Task WritePageAsync(
        HttpContext context,
        CatalogObject catalogObject,
        ReadStatement statement,
        SqlDataReader reader,
        long? count)
    {
        CancellationToken cancellationToken = context.RequestAborted;
        RowShape shape = new RowShape(GetNames(statement, reader.FieldCount));
        object?[] values = new object?[reader.FieldCount];
        object?[]? first = null;
        int written = 0;
        bool moreAfter = false;
        bool moreBefore = false;

        Utf8JsonWriter writer = Begin(context);
        writer.WriteStartObject();

        if (WantsContext(context))
            writer.WriteString("@odata.context", $"{RequestServices.GetBaseUrl(context)}/$metadata#{catalogObject.TypeName}");

        if (count is long total)
            writer.WriteNumber("@odata.count", total);

        writer.WriteStartArray("value");

        while (await reader.ReadAsync(cancellationToken))
        {
            if (statement.Backward)
            {
                reader.GetValues(values!);

                if ((long)values[^1]! > statement.PageSize)
                {
                    moreBefore = true;
                    continue;
                }
            }
            else if (written == statement.PageSize)
            {
                moreAfter = true;
                break;
            }
            else
            {
                reader.GetValues(values!);
            }

            first ??= (object?[])values.Clone();
            shape.Write(writer, values);
            written++;

            if (writer.BytesPending >= FlushThreshold)
            {
                writer.Flush();
                await context.Response.BodyWriter.FlushAsync(cancellationToken);
            }
        }

        writer.WriteEndArray();
        WriteLinks(context, writer, statement, first, written == 0 ? null : values, moreBefore, moreAfter);
        writer.WriteEndObject();
        await CompleteAsync(context, writer);
    }

    /// <summary>
    /// Writes the links to the neighbouring pages.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="statement">The composed read.</param>
    /// <param name="first">The values of the first row written, or <c>null</c> when none was written.</param>
    /// <param name="last">The values of the last row written, or <c>null</c> when none was written.</param>
    /// <param name="moreBefore">Whether the read found a row before the page.</param>
    /// <param name="moreAfter">Whether the read found a row after the page.</param>
    private static void WriteLinks(
        HttpContext context,
        Utf8JsonWriter writer,
        ReadStatement statement,
        object?[]? first,
        object?[]? last,
        bool moreBefore,
        bool moreAfter)
    {
        if (statement.PageSize == 0)
            return;

        string signature = ContinuationToken.Sign(statement.Sort);
        ContinuationToken? next = null;
        ContinuationToken? previous = null;

        if (!statement.Seek)
        {
            if (moreAfter)
                next = new ContinuationToken(false, signature, null, statement.Skip + statement.PageSize);

            if (statement.Skip > 0)
                previous = new ContinuationToken(false, signature, null, Math.Max(0, statement.Skip - statement.PageSize));
        }
        else if (first is not null && last is not null)
        {
            bool continued = context.Request.Query.ContainsKey("$skiptoken");

            if (statement.Backward || moreAfter)
                next = new ContinuationToken(false, signature, Position(statement, last), null);

            if (statement.Backward ? moreBefore : continued)
                previous = new ContinuationToken(true, signature, Position(statement, first), null);
        }

        if (next is not null)
            writer.WriteString("@odata.nextLink", BuildLink(context, next));

        if (previous is not null)
            writer.WriteString("@syntra.previousLink", BuildLink(context, previous));
    }

    /// <summary>
    /// Reads the position of a row in the ordering of a read.
    /// </summary>
    /// <param name="statement">The composed read.</param>
    /// <param name="values">The values of the row.</param>
    /// <returns>The value of each ordering column, as text.</returns>
    private static List<string?> Position(ReadStatement statement, object?[] values)
    {
        return statement.SortOrdinals.Select(ordinal => SqlValueConverter.ToText(values[ordinal])).ToList();
    }

    /// <summary>
    /// Builds the link to a neighbouring page: the address of the request with its filter,
    /// ordering and selection, and the position of the page.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="token">The position of the page.</param>
    /// <returns>The link.</returns>
    /// <remarks>
    /// The count is left out of the link, so the number of matching rows is computed for the
    /// page that asked for it and not again for every page after it.
    /// </remarks>
    private static string BuildLink(HttpContext context, ContinuationToken token)
    {
        QueryBuilder query = new QueryBuilder();

        foreach (KeyValuePair<string, StringValues> pair in context.Request.Query)
        {
            if (pair.Key.Equals("$skiptoken", StringComparison.OrdinalIgnoreCase)
                || pair.Key.Equals("$skip", StringComparison.OrdinalIgnoreCase)
                || pair.Key.Equals("$count", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            query.Add(pair.Key, pair.Value.ToString());
        }

        query.Add("$skiptoken", token.Encode());

        return $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}{context.Request.Path}{query.ToQueryString()}";
    }

    /// <summary>
    /// Gets the name each column of a result is written under.
    /// </summary>
    /// <param name="statement">The composed read.</param>
    /// <param name="fieldCount">Number of columns of the result.</param>
    /// <returns>
    /// The exposed name of each column that is written, and <c>null</c> for each column that is
    /// only read to continue a page.
    /// </returns>
    private static List<string?> GetNames(ReadStatement statement, int fieldCount)
    {
        List<string?> names = new List<string?>(fieldCount);

        for (int ordinal = 0; ordinal < fieldCount; ordinal++)
        {
            if (ordinal >= statement.VisibleCount)
            {
                names.Add(null);
                continue;
            }

            CatalogColumn column = statement.Columns[ordinal];
            names.Add(column.IsContent ? column.Name : column.EdmName);
        }

        return names;
    }

    /// <summary>
    /// Determines whether the caller wants the context annotation in the response.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns><c>false</c> when the request accepts <c>odata.metadata=none</c>.</returns>
    private static bool WantsContext(HttpContext context)
    {
        return !context.Request.Headers.Accept.ToString().Contains("odata.metadata=none", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Begins a streamed response.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>The writer of the response.</returns>
    private static Utf8JsonWriter Begin(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Headers["OData-Version"] = "4.0";
        RequestPipeline.BeginStreaming(context);

        return new Utf8JsonWriter(context.Response.BodyWriter, JsonOutput.WriterOptions);
    }

    /// <summary>
    /// Completes a streamed response.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="writer">The writer of the response.</param>
    /// <returns>A task that completes when the response has reached the caller.</returns>
    private static async Task CompleteAsync(HttpContext context, Utf8JsonWriter writer)
    {
        writer.Flush();
        await context.Response.BodyWriter.FlushAsync(context.RequestAborted);
    }

    #endregion
}
