using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// Authenticates a caller with the user name and password of a SQL Server login, sent with HTTP
/// Basic authentication. The database is the judge of the credentials: they are accepted when a
/// session opened with them succeeds. The API keeps no list of users or passwords and no
/// credential between requests.
/// </summary>
public sealed class SqlLoginAuthenticationHandler : AuthenticationHandler<SqlLoginAuthenticationOptions>
{
    #region Constants

    /// <summary>
    /// Name of the scheme.
    /// </summary>
    public const string SchemeName = "Basic";

    /// <summary>
    /// The longest user name or password SQL Server accepts, in characters.
    /// </summary>
    private const int MaxLength = 128;

    /// <summary>
    /// The longest Base64 parameter that can hold a user name and a password within
    /// <see cref="MaxLength"/>: four UTF-8 bytes a character, a colon, and the Base64 overhead.
    /// </summary>
    private const int MaxParameterLength = ((MaxLength * 4 * 2) + 1 + 2) / 3 * 4;

    #endregion

    #region Fields

    /// <summary>
    /// The connection strings.
    /// </summary>
    private readonly SqlConnectionStrings _connectionStrings;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginAuthenticationHandler"/> class.
    /// </summary>
    /// <param name="options">The options of the scheme.</param>
    /// <param name="logger">The logger factory.</param>
    /// <param name="encoder">The URL encoder.</param>
    /// <param name="connectionStrings">The connection strings.</param>
    public SqlLoginAuthenticationHandler(
        IOptionsMonitor<SqlLoginAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        SqlConnectionStrings connectionStrings)
        : base(options, logger, encoder)
    {
        _connectionStrings = connectionStrings;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// The credentials are proved by opening a session with them. With pooling on, SqlClient
    /// hands out the pooled session of that login and password when there is one, and the same
    /// session then serves the request; a login or password without a pool is checked by the
    /// database.
    /// </remarks>
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? header = Request.Headers.Authorization;

        if (string.IsNullOrEmpty(header) || !AuthenticationHeaderValue.TryParse(header, out AuthenticationHeaderValue? value)
            || !string.Equals(value.Scheme, SchemeName, StringComparison.OrdinalIgnoreCase))
        {
            return AuthenticateResult.NoResult();
        }

        if (Options.RequireHttps && !Request.IsHttps)
            return AuthenticateResult.Fail("Basic credentials are accepted over HTTPS only.");

        byte[]? decoded = Decode(value.Parameter);

        if (decoded is null || !TrySplit(decoded, out string? userName, out string? password))
            return AuthenticateResult.Fail("The Basic credentials are malformed.");

        await using SqlConnection connection = new SqlConnection(_connectionStrings.Get(false, userName, password));

        try
        {
            await connection.OpenAsync(Context.RequestAborted);
        }
        catch (SqlException exception) when (SqlLoginConnectionFactory.IsRefusedLogin(exception.Number))
        {
            return AuthenticateResult.Fail($"The database refused the login (error {exception.Number}).");
        }

        ClaimsPrincipal principal = new ClaimsPrincipal(new SqlLoginIdentity(userName, password));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    /// <inheritdoc />
    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.Append(HeaderNames.WWWAuthenticate, GetChallenge(Options.Realm));
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets the challenge that asks a caller for the credentials of a SQL Server login.
    /// </summary>
    /// <param name="realm">The realm.</param>
    /// <returns>The value of the <c>WWW-Authenticate</c> header.</returns>
    public static string GetChallenge(string realm)
    {
        return $"Basic realm=\"{realm.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\", charset=\"UTF-8\"";
    }

    /// <summary>
    /// Decodes the parameter of a Basic authorization header.
    /// </summary>
    /// <param name="parameter">The Base64 text after the scheme.</param>
    /// <returns>The decoded bytes, or <c>null</c> when the text is not Base64.</returns>
    internal static byte[]? Decode(string? parameter)
    {
        if (string.IsNullOrEmpty(parameter) || parameter.Length > MaxParameterLength)
            return null;

        byte[] buffer = new byte[parameter.Length];

        return Convert.TryFromBase64String(parameter, buffer, out int written) ? buffer[..written] : null;
    }

    /// <summary>
    /// Splits decoded Basic credentials into the user name and the password. The user name ends
    /// at the first colon, as RFC 7617 states, and both are read as UTF-8.
    /// </summary>
    /// <param name="decoded">The decoded <c>user:password</c>.</param>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password.</param>
    /// <returns><c>true</c> when both are present, valid UTF-8 and within the limits of SQL Server.</returns>
    internal static bool TrySplit(byte[] decoded, [NotNullWhen(true)] out string? userName, [NotNullWhen(true)] out string? password)
    {
        userName = null;
        password = null;

        int separator = Array.IndexOf(decoded, (byte)':');

        if (separator <= 0)
            return false;

        UTF8Encoding strict = new UTF8Encoding(false, true);

        try
        {
            string name = strict.GetString(decoded, 0, separator);
            string secret = strict.GetString(decoded, separator + 1, decoded.Length - separator - 1);

            if (name.Length > MaxLength || secret.Length is 0 or > MaxLength || name.Any(char.IsControl))
                return false;

            userName = name;
            password = secret;
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }

    #endregion
}
