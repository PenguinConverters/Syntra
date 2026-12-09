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
    /// Every failure is logged with its cause and answered through <see cref="ApiErrors"/>. A
    /// failure before the body is begun is answered with a status and an error object. A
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
        catch (Exception exception)
        {
            failure = ApiErrors.From(exception, target);
            ApiErrors.Log(logger, context, target, failure, exception);
        }

        if (context.Response.HasStarted || context.Items.ContainsKey(StreamingKey))
        {
            logger.LogWarning(
                "Request for {Target} failed after its answer was begun; the connection is aborted. Trace {TraceId}.",
                Sanitize(target), context.TraceIdentifier);
            context.Abort();
            return;
        }

        await ApiErrors.WriteAsync(context, failure);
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
    /// Makes a value safe to log: control characters are replaced, so a value cannot forge a
    /// log entry, and the length is capped.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="maxLength">The largest number of characters kept.</param>
    /// <returns>A single line of at most <paramref name="maxLength"/> characters.</returns>
    public static string Sanitize(string? value, int maxLength = 256)
    {
        if (string.IsNullOrEmpty(value))
            return "(none)";

        string trimmed = value.Length > maxLength ? value[..maxLength] : value;

        return string.Create(trimmed.Length, trimmed, static (span, source) =>
        {
            for (int index = 0; index < source.Length; index++)
                span[index] = char.IsControl(source[index]) ? '_' : source[index];
        });
    }

    #endregion
}
