using System.Collections.Frozen;
using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Turns an error raised by the database into the failure reported to the caller: a status, a
/// code that names the kind of failure, and a message written for the caller. The message of
/// the database itself reaches the caller only for an error a procedure raised on purpose; any
/// other stays in the log.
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
    /// Code of an error a procedure raised itself.
    /// </summary>
    public const string DatabaseErrorCode = "DatabaseError";

    /// <summary>
    /// Code of a failure the caller can do nothing about.
    /// </summary>
    public const string ServerErrorCode = "ServerError";

    /// <summary>
    /// Message of a failure the caller can do nothing about.
    /// </summary>
    public const string ServerErrorMessage =
        "The request could not be completed. Quote the trace identifier when you report this.";

    /// <summary>
    /// Severity from which an error is a fault of the server rather than of the request.
    /// </summary>
    private const byte FatalSeverity = 17;

    #endregion

    #region Fields

    /// <summary>
    /// The known errors by number.
    /// </summary>
    private static readonly FrozenDictionary<int, Rule> Rules = BuildRules();

    #endregion

    #region Methods

    /// <summary>
    /// Maps a database exception.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="target">Name the request addressed.</param>
    /// <returns>The failure reported to the caller.</returns>
    /// <remarks>
    /// An exception can carry several errors. The first decides the failure, and only its
    /// message can reach the caller: the joined message of the exception could carry the text
    /// of a later error, with the names of tables, columns and constraints.
    /// </remarks>
    public static ApiException Map(SqlException exception, string target)
    {
        ArgumentNullException.ThrowIfNull(exception);

        string message = exception.Errors.Count > 0 ? exception.Errors[0].Message : exception.Message;

        return Map(exception.Number, exception.Class, message, target);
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
    /// missing object are both reported as not found. A known error of the database is reported
    /// with a status, a code and a message of the API. The message of any other error stays in
    /// the log.
    /// </returns>
    public static ApiException Map(int number, byte severity, string message, string target)
    {
        if (number >= FirstUserError && severity < FatalSeverity)
        {
            int status = number is >= FirstStatusError and <= LastStatusError
                ? number - FirstUserError
                : StatusCodes.Status400BadRequest;

            return new ApiException(status, DatabaseErrorCode, message);
        }

        if (!Rules.TryGetValue(number, out Rule? rule))
            return new ApiException(StatusCodes.Status500InternalServerError, ServerErrorCode, ServerErrorMessage);

        if (rule.Status == StatusCodes.Status404NotFound)
            return ApiException.NotFound(target);

        return new ApiException(rule.Status, rule.Code, rule.Message)
        {
            RetryAfterSeconds = rule.RetryAfterSeconds
        };
    }

    /// <summary>
    /// Builds the table of known errors.
    /// </summary>
    /// <returns>The known errors by number.</returns>
    private static FrozenDictionary<int, Rule> BuildRules()
    {
        Dictionary<int, Rule> rules = new Dictionary<int, Rule>();

        Add(rules, new Rule(StatusCodes.Status404NotFound, "NotFound", string.Empty),
            208, 229, 230, 262, 297, 300, 2812, 15151, 15247);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "BadRequest",
                "The request does not supply the parameters the object takes."),
            201, 206, 214, 8144, 8145, 8146, 8162);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "InvalidValue",
                "A supplied value is not of the type of the parameter or column it is meant for."),
            241, 245, 248, 293, 295, 296, 8114, 8169, 9420);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "ValueOutOfRange",
                "A supplied value is outside the range of the parameter or column it is meant for."),
            220, 232, 242, 517, 8115);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "ValueTooLong",
                "A supplied value is longer than the parameter or column it is meant for."),
            2628, 8152);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "ValueRequired",
                "A value that is required was not supplied."),
            515);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "NotComparable",
                "A column of this type cannot be used in a filter or an ordering."),
            305, 306, 402, 403);

        Add(rules, new Rule(StatusCodes.Status400BadRequest, "TooManyValues",
                "The request holds more values than one statement can take."),
            8003);

        Add(rules, new Rule(StatusCodes.Status409Conflict, "Duplicate",
                "A row with the same key or the same unique value already exists."),
            2601, 2627);

        Add(rules, new Rule(StatusCodes.Status409Conflict, "ConstraintViolation",
                "The change is refused by a rule of the data: it refers to a row that does not exist, a row it removes is "
                + "still referred to, or a value is not among those allowed."),
            547);

        Add(rules, new Rule(StatusCodes.Status409Conflict, "ConcurrentChange",
                "The data was changed by somebody else while the request ran. Read it again and repeat the change."),
            3960, 3961, 41302, 41305, 41325);

        Add(rules, new Rule(StatusCodes.Status403Forbidden, "DatabaseAccessDenied",
                "The caller has no access to the database."),
            916, 4060, 18452, 18456, 18470, 18486, 18487, 18488);

        Add(rules, new Rule(StatusCodes.Status503ServiceUnavailable, "Deadlock",
                "The request was chosen as a deadlock victim. Try again.", 1),
            1205);

        Add(rules, new Rule(StatusCodes.Status503ServiceUnavailable, "LockTimeout",
                "The data the request needs is locked by another request. Try again.", 1),
            1222);

        Add(rules, new Rule(StatusCodes.Status503ServiceUnavailable, "DatabaseUnavailable",
                "The database cannot be reached at the moment. Try again later.", 10),
            -1, 2, 53, 64, 121, 233, 258, 1225, 4221, 6005, 10053, 10054, 10060, 10061, 11001, 18401,
            26, 40, 40197, 40501, 40540, 40613, 40615, 49918, 49919, 49920, 10928, 10929);

        Add(rules, new Rule(StatusCodes.Status503ServiceUnavailable, "DatabaseReadOnly",
                "The database does not accept changes at the moment. Try again later.", 10),
            3906, 3908, 978);

        Add(rules, new Rule(StatusCodes.Status504GatewayTimeout, "Timeout",
                "The database did not answer in time."),
            -2);

        Add(rules, new Rule(StatusCodes.Status507InsufficientStorage, "InsufficientStorage",
                "The database has no room for the change. Report this to the operator."),
            1101, 1105, 9002, 40544, 40552);

        return rules.ToFrozenDictionary();
    }

    /// <summary>
    /// Adds a rule for several error numbers.
    /// </summary>
    /// <param name="rules">The table.</param>
    /// <param name="rule">The rule.</param>
    /// <param name="numbers">The error numbers the rule applies to.</param>
    private static void Add(Dictionary<int, Rule> rules, Rule rule, params int[] numbers)
    {
        foreach (int number in numbers)
            rules.Add(number, rule);
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// What a known error of the database is reported as.
    /// </summary>
    /// <param name="Status">The HTTP status.</param>
    /// <param name="Code">The code that names the failure.</param>
    /// <param name="Message">The message for the caller.</param>
    /// <param name="RetryAfterSeconds">The number of seconds after which the caller may try again.</param>
    private sealed record Rule(int Status, string Code, string Message, int? RetryAfterSeconds = null);

    #endregion
}
