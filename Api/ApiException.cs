namespace PenguinConverters.Syntra.Api;

/// <summary>
/// A failure of a request that is reported to the caller with a status and a code.
/// </summary>
public sealed class ApiException : Exception
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="statusCode">HTTP status the request is answered with.</param>
    /// <param name="code">Code that names the failure.</param>
    /// <param name="message">Message for the caller.</param>
    public ApiException(int statusCode, string code, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the HTTP status the request is answered with.
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// Gets the code that names the failure.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets or sets the methods the addressed object answers to, sent in the <c>Allow</c> header.
    /// </summary>
    public string? Allow { get; init; }

    /// <summary>
    /// Gets or sets the number of seconds after which the caller may try again, sent in the
    /// <c>Retry-After</c> header.
    /// </summary>
    public int? RetryAfterSeconds { get; init; }

    /// <summary>
    /// Gets or sets the challenge sent in the <c>WWW-Authenticate</c> header, which tells a
    /// caller answered with status 401 how to authenticate.
    /// </summary>
    public string? WwwAuthenticate { get; init; }

    #endregion

    #region Methods

    /// <summary>
    /// Creates the failure of a request that is malformed.
    /// </summary>
    /// <param name="message">Message for the caller.</param>
    /// <returns>A failure answered with status 400.</returns>
    public static ApiException BadRequest(string message)
    {
        return new ApiException(StatusCodes.Status400BadRequest, "BadRequest", message);
    }

    /// <summary>
    /// Creates the failure of a request for an object that does not exist or that the caller
    /// may not reach. The two are not told apart, so the answer does not reveal which objects
    /// exist.
    /// </summary>
    /// <param name="name">Name the request addressed.</param>
    /// <returns>A failure answered with status 404.</returns>
    public static ApiException NotFound(string name)
    {
        return new ApiException(
            StatusCodes.Status404NotFound,
            "NotFound",
            $"'{name}' does not exist or is not accessible.");
    }

    /// <summary>
    /// Creates the failure of a request made with a method the addressed object does not
    /// answer to.
    /// </summary>
    /// <param name="name">Name the request addressed.</param>
    /// <param name="allow">The method the object answers to.</param>
    /// <returns>A failure answered with status 405.</returns>
    public static ApiException MethodNotAllowed(string name, string allow)
    {
        return new ApiException(
            StatusCodes.Status405MethodNotAllowed,
            "MethodNotAllowed",
            $"'{name}' answers to {allow}.")
        {
            Allow = allow
        };
    }

    /// <summary>
    /// Creates the failure of a request whose <c>Accept</c> header names no format the addressed
    /// resource is served in.
    /// </summary>
    /// <param name="message">Message for the caller, naming the formats that are served.</param>
    /// <returns>A failure answered with status 406.</returns>
    public static ApiException NotAcceptable(string message)
    {
        return new ApiException(StatusCodes.Status406NotAcceptable, "NotAcceptable", message);
    }

    #endregion
}
