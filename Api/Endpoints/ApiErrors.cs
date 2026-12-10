using System.Data.SqlTypes;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using MsalException = Microsoft.Identity.Client.MsalException;
using Microsoft.Identity.Web;
using Microsoft.OData;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// The one place a failure becomes an answer. Whatever went wrong, the caller receives a
/// status, a code that names the kind of failure, a message written for the caller and a trace
/// identifier; the cause, with the error of the database, goes to the log under that same
/// identifier and never into the answer.
/// </summary>
public static class ApiErrors
{
    #region Constants

    /// <summary>
    /// Message of a supplied value that does not fit its parameter or column.
    /// </summary>
    private const string InvalidValueMessage =
        "A supplied value is not of the type of the parameter or column it is meant for, or is outside its range.";

    #endregion

    #region Methods

    /// <summary>
    /// Turns an exception into the failure reported to the caller.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="target">Name the request addressed.</param>
    /// <returns>The failure.</returns>
    public static ApiException From(Exception exception, string target)
    {
        switch (exception)
        {
            case ApiException failure:
                return failure;

            case ODataException:
                return ApiException.BadRequest(exception.Message);

            case SqlException database:
                return SqlErrorMapper.Map(database, target);

            case MicrosoftIdentityWebChallengeUserException challenge:
                string claims = challenge.MsalUiRequiredException.Claims ?? string.Empty;

                return new ApiException(
                    StatusCodes.Status401Unauthorized,
                    "InteractionRequired",
                    "The identity provider requires the caller to sign in again.")
                {
                    WwwAuthenticate = string.IsNullOrEmpty(claims)
                        ? "Bearer error=\"interaction_required\""
                        : $"Bearer error=\"insufficient_claims\", claims=\"{Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(claims))}\""
                };

            case MsalException:
                return new ApiException(
                    StatusCodes.Status502BadGateway,
                    "IdentityProviderError",
                    "The identity provider did not issue the token the database needs. Try again later.");

            case JsonException:
                return ApiException.BadRequest("The request body is not valid JSON. " + exception.Message);

            case BadHttpRequestException request:
                return new ApiException(request.StatusCode, GetCode(request.StatusCode), GetMessage(request.StatusCode));

            case SqlTypeException or FormatException or OverflowException:
                return new ApiException(StatusCodes.Status400BadRequest, "InvalidValue", InvalidValueMessage);

            case TimeoutException or OperationCanceledException:
                return new ApiException(
                    StatusCodes.Status504GatewayTimeout, "Timeout", "The request did not complete in time.");

            default:
                return new ApiException(
                    StatusCodes.Status500InternalServerError, SqlErrorMapper.ServerErrorCode, SqlErrorMapper.ServerErrorMessage);
        }
    }

    /// <summary>
    /// Creates the failure of a status that was set without a body, such as a challenge of the
    /// authentication or an address nothing answers to.
    /// </summary>
    /// <param name="statusCode">The status.</param>
    /// <returns>The failure.</returns>
    public static ApiException FromStatus(int statusCode)
    {
        return new ApiException(statusCode, GetCode(statusCode), GetMessage(statusCode));
    }

    /// <summary>
    /// Creates the failure of a caller that has not authenticated.
    /// </summary>
    /// <param name="instruction">How to authenticate, naming every way this deployment accepts.</param>
    /// <returns>The failure, answered with status 401.</returns>
    public static ApiException Unauthorized(string instruction)
    {
        return new ApiException(StatusCodes.Status401Unauthorized, GetCode(StatusCodes.Status401Unauthorized), instruction);
    }

    /// <summary>
    /// Writes a failure to the log, with everything the answer leaves out.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="context">The request.</param>
    /// <param name="target">Name the request addressed.</param>
    /// <param name="failure">The failure reported to the caller.</param>
    /// <param name="cause">The exception behind the failure.</param>
    /// <remarks>
    /// A failure of the server is logged as an error with its exception. A refused caller is
    /// logged as a warning, and any other failure of a request as information. An error of the
    /// database is logged with its number, state, severity, procedure and line, and with its
    /// own message, at every level.
    /// </remarks>
    public static void Log(ILogger logger, HttpContext context, string target, ApiException failure, Exception cause)
    {
        LogLevel level = failure.StatusCode switch
        {
            >= StatusCodes.Status500InternalServerError => LogLevel.Error,
            StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden => LogLevel.Warning,
            _ => LogLevel.Information
        };

        if (!logger.IsEnabled(level))
            return;

        Exception? logged = level == LogLevel.Error ? cause : null;
        string method = context.Request.Method;
        string caller = RequestPipeline.Sanitize(context.User.Identity?.Name);
        string mode = CallerModes.Of(context)?.ToString() ?? "none";
        string name = RequestPipeline.Sanitize(target);

        if (cause is SqlException database)
        {
            logger.Log(level, logged,
                "{Method} {Target} for {Caller} ({CallerMode}) answered with {Status} {Code}, trace {TraceId}. Database error {Number}, "
                + "state {State}, severity {Severity}, procedure {Procedure}, line {Line}: {DatabaseMessage}",
                method, name, caller, mode, failure.StatusCode, failure.Code, context.TraceIdentifier, database.Number,
                database.State, database.Class, RequestPipeline.Sanitize(database.Procedure), database.LineNumber,
                Describe(database));
            return;
        }

        logger.Log(level, logged,
            "{Method} {Target} for {Caller} ({CallerMode}) answered with {Status} {Code}, trace {TraceId}: {Reason}",
            method, name, caller, mode, failure.StatusCode, failure.Code, context.TraceIdentifier,
            RequestPipeline.Sanitize(cause is ApiException ? failure.Message : cause.GetType().Name + ": " + cause.Message));
    }

    /// <summary>
    /// Writes the answer of a failed request.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="failure">The failure.</param>
    /// <returns>A task that completes when the answer is written.</returns>
    public static async Task WriteAsync(HttpContext context, ApiException failure)
    {
        context.Response.StatusCode = failure.StatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Headers.CacheControl = "no-store";

        if (failure.Allow is not null)
            context.Response.Headers.Allow = failure.Allow;

        if (failure.WwwAuthenticate is not null)
            context.Response.Headers.WWWAuthenticate = failure.WwwAuthenticate;

        if (failure.RetryAfterSeconds is int retryAfter)
            context.Response.Headers.RetryAfter = retryAfter.ToString(System.Globalization.CultureInfo.InvariantCulture);

        using MemoryStream stream = new MemoryStream();

        using (Utf8JsonWriter writer = new Utf8JsonWriter(stream, JsonOutput.WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteStartObject("error");
            writer.WriteString("code", failure.Code);
            writer.WriteString("message", failure.Message);
            writer.WriteStartObject("innererror");
            writer.WriteString("traceId", context.TraceIdentifier);
            writer.WriteEndObject();
            writer.WriteEndObject();
            writer.WriteEndObject();
        }

        await context.Response.Body.WriteAsync(stream.GetBuffer().AsMemory(0, (int)stream.Length), context.RequestAborted);
    }

    /// <summary>
    /// Gets the code that names a status.
    /// </summary>
    /// <param name="statusCode">The status.</param>
    /// <returns>The code.</returns>
    private static string GetCode(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "BadRequest",
            StatusCodes.Status401Unauthorized => "Unauthorized",
            StatusCodes.Status403Forbidden => "Forbidden",
            StatusCodes.Status404NotFound => "NotFound",
            StatusCodes.Status405MethodNotAllowed => "MethodNotAllowed",
            StatusCodes.Status406NotAcceptable => "NotAcceptable",
            StatusCodes.Status408RequestTimeout => "RequestTimeout",
            StatusCodes.Status413PayloadTooLarge => "RequestTooLarge",
            StatusCodes.Status415UnsupportedMediaType => "UnsupportedMediaType",
            StatusCodes.Status429TooManyRequests => "TooManyRequests",
            >= StatusCodes.Status500InternalServerError => SqlErrorMapper.ServerErrorCode,
            _ => "RequestRefused"
        };
    }

    /// <summary>
    /// Gets the message for the caller of a status.
    /// </summary>
    /// <param name="statusCode">The status.</param>
    /// <returns>The message.</returns>
    private static string GetMessage(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "The request is malformed.",
            StatusCodes.Status401Unauthorized => "The request carries no valid credentials. Sign in and try again.",
            StatusCodes.Status403Forbidden => "The caller is not allowed to use this API.",
            StatusCodes.Status404NotFound => "Nothing answers at this address.",
            StatusCodes.Status405MethodNotAllowed => "The address does not answer to this method.",
            StatusCodes.Status406NotAcceptable => "The address does not serve the format the Accept header asks for.",
            StatusCodes.Status408RequestTimeout => "The request was not received in time.",
            StatusCodes.Status413PayloadTooLarge => "The request is too large.",
            StatusCodes.Status415UnsupportedMediaType => "The body of the request has to be JSON.",
            StatusCodes.Status429TooManyRequests => "Too many requests. Try again later.",
            >= StatusCodes.Status500InternalServerError => SqlErrorMapper.ServerErrorMessage,
            _ => ReasonPhrases.GetReasonPhrase(statusCode) is { Length: > 0 } phrase ? phrase + "." : "The request was refused."
        };
    }

    /// <summary>
    /// Describes every error a database exception carries, on one line.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The errors, each with its number.</returns>
    private static string Describe(SqlException exception)
    {
        if (exception.Errors.Count == 0)
            return RequestPipeline.Sanitize(exception.Message);

        IEnumerable<string> errors = exception.Errors.Cast<SqlError>().Select(error => $"[{error.Number}] {error.Message}");

        return RequestPipeline.Sanitize(string.Join(" | ", errors), 2048);
    }

    #endregion
}
