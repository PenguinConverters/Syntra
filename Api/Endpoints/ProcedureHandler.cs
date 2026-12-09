using System.Buffers;
using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Primitives;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Serves the execution of a stored procedure. The procedure is called as a procedure, with a
/// typed parameter for every value, and its whole outcome is read before the answer is begun,
/// so an error the procedure raises at any point is answered with a status.
/// </summary>
public sealed class ProcedureHandler
{
    #region Constants

    /// <summary>
    /// Name of the parameter that receives the return value of the procedure.
    /// </summary>
    private const string ReturnValueParameter = "@__ReturnValue";

    /// <summary>
    /// Number of seconds the rollback after a failed procedure may take.
    /// </summary>
    private const int RollbackTimeoutSeconds = 15;

    /// <summary>
    /// Statement that rolls back a transaction left open on a session.
    /// </summary>
    private const string RollbackStatement = """
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        """;

    #endregion

    #region Fields

    /// <summary>
    /// The services of the request.
    /// </summary>
    private readonly RequestServices _services;

    /// <summary>
    /// The logger.
    /// </summary>
    private readonly ILogger<ProcedureHandler> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcedureHandler"/> class.
    /// </summary>
    /// <param name="services">The services of the request.</param>
    /// <param name="logger">The logger.</param>
    public ProcedureHandler(RequestServices services, ILogger<ProcedureHandler> logger)
    {
        _services = services;
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Serves the execution of a stored procedure.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="path">The part of the address that follows the root of the API.</param>
    /// <returns>A task that completes when the response is written.</returns>
    /// <exception cref="ApiException">The request cannot be served.</exception>
    public async Task HandleAsync(HttpContext context, string path)
    {
        CancellationToken cancellationToken = context.RequestAborted;
        ResourcePath resourcePath = ResourcePath.Parse(path);

        if (resourcePath.HasArguments)
            throw ApiException.BadRequest("The parameters of a procedure are given in the request body.");

        await using SqlConnection connection = await _services.OpenAsync(context, false);
        CatalogObject catalogObject = await _services.ResolveAsync(connection, resourcePath, cancellationToken);

        if (!string.Equals(context.Request.Method, catalogObject.HttpMethod, StringComparison.OrdinalIgnoreCase))
            throw ApiException.MethodNotAllowed(catalogObject.ExposedName, catalogObject.HttpMethod);

        await using SqlCommand command = new SqlCommand(catalogObject.QuotedName, connection)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = _services.Database.CommandTimeoutSeconds
        };

        await AddParametersAsync(context, catalogObject, command);

        ArrayBufferWriter<byte> buffer = new ArrayBufferWriter<byte>();

        try
        {
            await ExecuteAsync(context, catalogObject, command, buffer);
        }
        catch (Exception exception)
        {
            if (exception is SqlException)
                _services.Catalog.Invalidate(catalogObject.Schema, catalogObject.Name);

            await RollbackAsync(connection);
            throw;
        }

        context.Response.StatusCode = StatusCodes.Status200OK;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Headers["OData-Version"] = "4.0";
        await context.Response.Body.WriteAsync(buffer.WrittenMemory, cancellationToken);
    }

    /// <summary>
    /// Executes the procedure and writes its outcome into a buffer.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="catalogObject">The procedure.</param>
    /// <param name="command">The command, with its parameters.</param>
    /// <param name="buffer">The buffer the outcome is written into.</param>
    /// <returns>A task that completes when the procedure has finished.</returns>
    /// <remarks>
    /// The outcome holds the rows of the first result under <c>value</c>, the output parameters
    /// under <c>@syntra.output</c> and the return value under <c>@syntra.returnValue</c>. Further
    /// results are read to their end, so an error raised after the first is not lost, and left
    /// out of the answer.
    /// </remarks>
    /// <exception cref="ApiException">The outcome is larger than the configured limit.</exception>
    private async Task ExecuteAsync(
        HttpContext context,
        CatalogObject catalogObject,
        SqlCommand command,
        ArrayBufferWriter<byte> buffer)
    {
        CancellationToken cancellationToken = context.RequestAborted;

        using Utf8JsonWriter writer = new Utf8JsonWriter(buffer, JsonOutput.WriterOptions);
        writer.WriteStartObject();
        writer.WriteString("@odata.context", $"{RequestServices.GetBaseUrl(context)}/$metadata#{catalogObject.TypeName}");
        writer.WriteStartArray("value");

        await using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (reader.FieldCount > 0)
            {
                List<string?> names = new List<string?>(reader.FieldCount);

                for (int ordinal = 0; ordinal < reader.FieldCount; ordinal++)
                    names.Add(reader.GetName(ordinal));

                RowShape shape = new RowShape(names);
                object?[] values = new object?[reader.FieldCount];

                while (await reader.ReadAsync(cancellationToken))
                {
                    reader.GetValues(values!);
                    shape.Write(writer, values);

                    if (buffer.WrittenCount + writer.BytesPending > _services.Api.MaxProcedureResponseBytes)
                    {
                        throw new ApiException(
                            StatusCodes.Status500InternalServerError,
                            "ResponseTooLarge",
                            $"'{catalogObject.ExposedName}' returned more than a procedure may. Read large results through a view or a function.");
                    }
                }
            }

            while (await reader.NextResultAsync(cancellationToken))
            {
            }
        }

        writer.WriteEndArray();

        List<SqlParameter> outputs = command.Parameters.Cast<SqlParameter>()
            .Where(parameter => parameter.Direction is ParameterDirection.Output or ParameterDirection.InputOutput)
            .ToList();

        if (outputs.Count > 0)
        {
            writer.WriteStartObject("@syntra.output");

            foreach (SqlParameter output in outputs)
            {
                writer.WritePropertyName(output.ParameterName.TrimStart('@'));
                SqlValueConverter.WriteJson(writer, output.Value);
            }

            writer.WriteEndObject();
        }

        if (command.Parameters[ReturnValueParameter].Value is int returnValue)
            writer.WriteNumber("@syntra.returnValue", returnValue);

        writer.WriteEndObject();
        writer.Flush();
    }

    /// <summary>
    /// Rolls back a transaction a failed or abandoned procedure left open.
    /// </summary>
    /// <param name="connection">The session the procedure ran on.</param>
    /// <returns>A task that completes when the session holds no transaction.</returns>
    /// <remarks>
    /// A pooled connection is only reset when it is next used. Until then a transaction left
    /// open on it keeps its locks, and other callers wait on them. The rollback therefore
    /// happens before the connection returns to the pool. When it cannot be done, the pool of
    /// the connection is cleared, which closes the session and releases the locks with it.
    /// </remarks>
    private async Task RollbackAsync(SqlConnection connection)
    {
        try
        {
            if (connection.State != ConnectionState.Open)
                return;

            await using SqlCommand command = new SqlCommand(RollbackStatement, connection)
            {
                CommandTimeout = RollbackTimeoutSeconds
            };

            await command.ExecuteNonQueryAsync(CancellationToken.None);
        }
        catch (Exception exception) when (exception is SqlException or InvalidOperationException)
        {
            _logger.LogWarning(exception, "A session could not be rolled back after a failed procedure; its pool is cleared.");
            SqlConnection.ClearPool(connection);
        }
    }

    /// <summary>
    /// Adds the parameters of the procedure to the command.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="catalogObject">The procedure.</param>
    /// <param name="command">The command.</param>
    /// <returns>A task that completes when the request body is read.</returns>
    /// <remarks>
    /// A value is taken from the JSON object of the request body, by parameter name, or from a
    /// query string entry whose name starts with <c>@</c>. A parameter the request leaves out is
    /// not passed, so the procedure applies its default.
    /// </remarks>
    /// <exception cref="ApiException">
    /// A name is not a parameter of the procedure, is given twice, or carries a value that is
    /// not of the type of the parameter.
    /// </exception>
    private static async Task AddParametersAsync(HttpContext context, CatalogObject catalogObject, SqlCommand command)
    {
        HashSet<CatalogParameter> supplied = new HashSet<CatalogParameter>();

        if (context.Request.ContentLength is > 0 || context.Request.Headers.TransferEncoding.Count > 0)
        {
            using JsonDocument document = await JsonDocument.ParseAsync(
                context.Request.Body, cancellationToken: context.RequestAborted);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw ApiException.BadRequest("The request body has to be a JSON object of parameter names and values.");

            foreach (JsonProperty property in document.RootElement.EnumerateObject())
            {
                CatalogParameter parameter = Find(catalogObject, property.Name, supplied);
                command.Parameters.Add(Create(parameter, () => SqlValueConverter.FromJson(property.Value, parameter.Type)));
            }
        }

        foreach (KeyValuePair<string, StringValues> pair in context.Request.Query)
        {
            if (!pair.Key.StartsWith('@'))
                continue;

            CatalogParameter parameter = Find(catalogObject, pair.Key, supplied);
            string literal = pair.Value.ToString();
            command.Parameters.Add(Create(parameter, () => SqlValueConverter.FromLiteral(literal, parameter.Type)));
        }

        foreach (CatalogParameter parameter in catalogObject.Parameters)
        {
            if (!parameter.IsOutput || !parameter.IsSupported || supplied.Contains(parameter))
                continue;

            SqlParameter output = SqlValueConverter.CreateParameter("@" + parameter.Name, parameter.Type, null);
            output.Direction = ParameterDirection.Output;
            command.Parameters.Add(output);
        }

        command.Parameters.Add(new SqlParameter(ReturnValueParameter, SqlDbType.Int)
        {
            Direction = ParameterDirection.ReturnValue
        });
    }

    /// <summary>
    /// Finds the parameter a supplied name stands for.
    /// </summary>
    /// <param name="catalogObject">The procedure.</param>
    /// <param name="name">The supplied name.</param>
    /// <param name="supplied">The parameters supplied so far; the found one is added.</param>
    /// <returns>The parameter.</returns>
    /// <exception cref="ApiException">
    /// The name is not a parameter of the procedure, cannot be supplied, or is given twice.
    /// </exception>
    private static CatalogParameter Find(CatalogObject catalogObject, string name, HashSet<CatalogParameter> supplied)
    {
        CatalogParameter parameter = catalogObject.FindParameter(name)
            ?? throw ApiException.BadRequest($"'{name}' is not a parameter of '{catalogObject.ExposedName}'.");

        if (!parameter.IsSupported)
            throw ApiException.BadRequest($"The parameter '{parameter.EdmName}' cannot be supplied through the API.");

        if (!supplied.Add(parameter))
            throw ApiException.BadRequest($"The parameter '{parameter.EdmName}' is given more than once.");

        return parameter;
    }

    /// <summary>
    /// Creates the command parameter for a supplied value.
    /// </summary>
    /// <param name="parameter">The parameter of the procedure.</param>
    /// <param name="convert">Converts the supplied value to the type of the parameter.</param>
    /// <returns>The command parameter.</returns>
    /// <exception cref="ApiException">The value is not of the type of the parameter.</exception>
    private static SqlParameter Create(CatalogParameter parameter, Func<object?> convert)
    {
        object? value;

        try
        {
            value = convert();
            SqlValueConverter.EnsureFits(value, parameter.Type, false);
        }
        catch (FormatException exception)
        {
            throw ApiException.BadRequest($"The value of '{parameter.EdmName}' is not valid. {exception.Message}");
        }

        SqlParameter result = SqlValueConverter.CreateParameter("@" + parameter.Name, parameter.Type, value);

        if (parameter.IsOutput)
            result.Direction = ParameterDirection.InputOutput;

        return result;
    }

    #endregion
}
