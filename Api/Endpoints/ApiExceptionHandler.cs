using Microsoft.AspNetCore.Diagnostics;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// Answers an exception that was raised outside the work of an address - while the caller is
/// authenticated, or in any other part of the request before or after it - in the same format,
/// and with the same logging, as a failure of the work itself.
/// </summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    #region Fields

    /// <summary>
    /// The logger.
    /// </summary>
    private readonly ILogger<ApiExceptionHandler> _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiExceptionHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
            return false;

        string target = httpContext.Request.Path.Value ?? string.Empty;
        ApiException failure = ApiErrors.From(exception, target);

        ApiErrors.Log(_logger, httpContext, target, failure, exception);
        await ApiErrors.WriteAsync(httpContext, failure);

        return true;
    }

    #endregion
}
