using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Web;
using Microsoft.OData;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Runs a request and turns every failure into one answer format.
/// </summary>
public static class RequestPipeline
{
    #region Constants

    /// <summary>
    /// Key under which a request records that it began writing a streamed body.
    /// </summary>
    private const string StreamingKey = "Syntra.Streaming";

    #endregion

    #region Methods

    /// <summary>
    /// Runs a request.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="target">Name the request addresses.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="action">The work of the request.</param>
    /// <returns>A task that completes when the request is answered.</returns>
    /// <remarks>
    /// A failure before the body is begun is answered with a status and an error object. A
    /// failure after that cannot change the status any more, so the connection is aborted and
    /// the caller sees an incomplete answer instead of a truncated one that looks complete.
    /// </remarks>
    public static async Task RunAsync(HttpContext context, string target, ILogger logger, Func<Task> action)
    {
        ApiException failure;

        try
        {
            await action();
            return;
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            return;
        }
        catch (ApiException exception)
        {
            failure = exception;
        }
        catch (ODataException exception)
        {
            failure = ApiException.BadRequest(exception.Message);
        }
        catch (SqlException exception)
        {
            failure = SqlErrorMapper.Map(exception, target);
            LogLevel level = failure.StatusCode >= StatusCodes.Status500InternalServerError ? LogLevel.Error : LogLevel.Information;
            logger.Log(level, exception, "Database error {Number} for {Target} answered with {Status}.",
                exception.Number, Sanitize(target), failure.StatusCode);
        }
        catch (MicrosoftIdentityWebChallengeUserException exception)
        {
            string claims = exception.MsalUiRequiredException.Claims ?? string.Empty;
            context.Response.Headers.WWWAuthenticate = string.IsNullOrEmpty(claims)
                ? "Bearer error=\"interaction_required\""
                : $"Bearer error=\"insufficient_claims\", claims=\"{Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(claims))}\"";
            failure = new ApiException(
                StatusCodes.Status401Unauthorized,
                "InteractionRequired",
                "The identity provider requires the caller to sign in again.");
        }
        catch (JsonException exception)
        {
            failure = ApiException.BadRequest("The request body is not valid JSON. " + exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Request for {Target} failed.", Sanitize(target));
            failure = new ApiException(
                StatusCodes.Status500InternalServerError, "ServerError", "The request could not be completed.");
        }

        if (context.Response.HasStarted || context.Items.ContainsKey(StreamingKey))
        {
            logger.LogWarning("Request for {Target} failed after its answer was begun; the connection is aborted.", Sanitize(target));
            context.Abort();
            return;
        }

        await WriteErrorAsync(context, failure);
    }

    /// <summary>
    /// Records that the request begins writing a streamed body.
    /// </summary>
    /// <param name="context">The request.</param>
    public static void BeginStreaming(HttpContext context)
    {
        context.Items[StreamingKey] = true;
    }

    /// <summary>
    /// Makes a caller-supplied value safe to log: control characters are replaced, so a value
    /// cannot forge a log entry, and the length is capped.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>A single line of at most 256 characters.</returns>
    public static string Sanitize(string? value)
    {
        const int maxLength = 256;

        if (string.IsNullOrEmpty(value))
            return "(none)";

        string trimmed = value.Length > maxLength ? value[..maxLength] : value;

        return string.Create(trimmed.Length, trimmed, static (span, source) =>
        {
            for (int index = 0; index < source.Length; index++)
                span[index] = char.IsControl(source[index]) ? '_' : source[index];
        });
    }

    /// <summary>
    /// Writes the answer of a failed request.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="failure">The failure.</param>
    /// <returns>A task that completes when the answer is written.</returns>
    private static async Task WriteErrorAsync(HttpContext context, ApiException failure)
    {
        context.Response.StatusCode = failure.StatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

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

    #endregion
}
