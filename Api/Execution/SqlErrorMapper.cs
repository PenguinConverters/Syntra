using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Turns an error raised by the database into the failure reported to the caller.
/// </summary>
public static class SqlErrorMapper
{
    #region Constants

    /// <summary>
    /// First error number a procedure raises itself.
    /// </summary>
    public const int FirstUserError = 50000;

    /// <summary>
    /// First error number that states the HTTP status of the failure: the number minus
    /// <see cref="FirstUserError"/> is the status.
    /// </summary>
    public const int FirstStatusError = 50400;

    /// <summary>
    /// Last error number that states the HTTP status of the failure.
    /// </summary>
    public const int LastStatusError = 50599;

    /// <summary>
    /// Severity from which an error is a fault of the server rather than of the request.
    /// </summary>
    private const byte FatalSeverity = 17;

    #endregion

    #region Methods

    /// <summary>
    /// Maps a database exception.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="target">Name the request addressed.</param>
    /// <returns>The failure reported to the caller.</returns>
    public static ApiException Map(SqlException exception, string target)
    {
        return Map(exception.Number, exception.Class, exception.Message, target);
    }

    /// <summary>
    /// Maps a database error.
    /// </summary>
    /// <param name="number">Number of the error.</param>
    /// <param name="severity">Severity of the error.</param>
    /// <param name="message">Message of the error.</param>
    /// <param name="target">Name the request addressed.</param>
    /// <returns>
    /// The failure reported to the caller. An error a procedure raises itself carries its
    /// message to the caller: a number from 50400 to 50599 sets the status to that number minus
    /// 50000, and any other number from 50000 is a bad request. A denied permission and a
    /// missing object are both reported as not found. The message of any other error stays in
    /// the log.
    /// </returns>
    public static ApiException Map(int number, byte severity, string message, string target)
    {
        if (number is >= FirstStatusError and <= LastStatusError)
            return new ApiException(number - FirstUserError, "DatabaseError", message);

        if (number >= FirstUserError && severity < FatalSeverity)
            return new ApiException(StatusCodes.Status400BadRequest, "DatabaseError", message);

        switch (number)
        {
            case 208 or 229 or 230 or 262 or 297 or 300 or 2812 or 15247:
                return ApiException.NotFound(target);

            case 201 or 206 or 214 or 241 or 242 or 245 or 248 or 293 or 295 or 296 or 8114 or 8115 or 8144 or 8145
                or 8146 or 8152 or 2628 or 515 or 8162:
                return ApiException.BadRequest("A supplied value does not fit the parameter or column it is meant for.");

            case 547 or 2601 or 2627:
                return new ApiException(
                    StatusCodes.Status409Conflict, "Conflict", "The request conflicts with the data that exists.");

            case 1205:
                return new ApiException(
                    StatusCodes.Status503ServiceUnavailable, "Deadlock", "The request was chosen as a deadlock victim. Try again.")
                {
                    RetryAfterSeconds = 1
                };

            case -2:
                return new ApiException(
                    StatusCodes.Status504GatewayTimeout, "Timeout", "The database did not answer in time.");

            default:
                return new ApiException(
                    StatusCodes.Status500InternalServerError, "ServerError", "The request could not be completed.");
        }
    }

    #endregion
}
