using System.Buffers.Text;
using System.Net.Http.Headers;
using System.Security;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// Authenticates a caller with the user name and password of a SQL Server login, sent with HTTP
/// Basic authentication. The database is the judge of the credentials: they are accepted when a
/// session opened with them succeeds, and the API keeps no list of users or passwords.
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
    /// The credentials the database has accepted.
    /// </summary>
    private readonly SqlLoginCredentialCache _credentials;

    /// <summary>
    /// The connection strings.
    /// </summary>
    private readonly SqlConnectionStrings _connectionStrings;

    /// <summary>
    /// The database settings.
    /// </summary>
    private readonly DatabaseSettings _database;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginAuthenticationHandler"/> class.
    /// </summary>
    /// <param name="options">The options of the scheme.</param>
    /// <param name="logger">The logger factory.</param>
    /// <param name="encoder">The URL encoder.</param>
    /// <param name="credentials">The credentials the database has accepted.</param>
    /// <param name="connectionStrings">The connection strings.</param>
    /// <param name="database">The database settings.</param>
    public SqlLoginAuthenticationHandler(
        IOptionsMonitor<SqlLoginAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        SqlLoginCredentialCache credentials,
        SqlConnectionStrings connectionStrings,
        IOptions<DatabaseSettings> database)
        : base(options, logger, encoder)
    {
        _credentials = credentials;
        _database = database.Value;
        _connectionStrings = connectionStrings;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <remarks>
    /// A credential the database accepted recently is taken from the cache. Any other is proved
    /// by opening a session with it; the session goes back to the pool and serves the request.
    /// A password never becomes a string: it is decoded into a buffer that is cleared once the
    /// credential is built.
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

        if (decoded is null)
            return AuthenticateResult.Fail("The Basic credentials are malformed.");

        SqlCredential credential;
        string key;

        try
        {
            if (!TrySplit(decoded, out string? userName, out char[]? password))
                return AuthenticateResult.Fail("The Basic credentials are malformed.");

            try
            {
                key = _credentials.GetKey(decoded);

                if (_credentials.TryGet(key, out SqlLoginAccount? held) && held is not null)
                    return Success(held, key);

                credential = CreateCredential(userName, password);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(AsBytes(password));
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(decoded);
        }

        (SqlLoginAccount? account, string? refusal) = await ProveAsync(credential);

        if (account is null)
            return AuthenticateResult.Fail(refusal ?? "The database refused the login.");

        _credentials.Add(key, account);
        return Success(account, key);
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

        byte[] buffer = new byte[Base64.GetMaxDecodedFromUtf8Length(parameter.Length)];

        if (!Convert.TryFromBase64String(parameter, buffer, out int written))
            return null;

        byte[] decoded = buffer[..written];
        CryptographicOperations.ZeroMemory(buffer);
        return decoded;
    }

    /// <summary>
    /// Splits decoded Basic credentials into the user name and the password. The user name ends
    /// at the first colon, as RFC 7617 states, and both are read as UTF-8.
    /// </summary>
    /// <param name="decoded">The decoded <c>user:password</c>.</param>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password, which the caller of this method clears.</param>
    /// <returns><c>true</c> when both are present, valid UTF-8 and within the limits of SQL Server.</returns>
    internal static bool TrySplit(byte[] decoded, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? userName,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out char[]? password)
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
            char[] secret = strict.GetChars(decoded, separator + 1, decoded.Length - separator - 1);

            if (name.Length > MaxLength || secret.Length is 0 or > MaxLength || name.Any(char.IsControl))
            {
                CryptographicOperations.ZeroMemory(AsBytes(secret));
                return false;
            }

            userName = name;
            password = secret;
            return true;
        }
        catch (DecoderFallbackException)
        {
            return false;
        }
    }

    /// <summary>
    /// Builds the credential the session of a caller is opened with.
    /// </summary>
    /// <param name="userName">The user name.</param>
    /// <param name="password">The password.</param>
    /// <returns>The credential.</returns>
    private static SqlCredential CreateCredential(string userName, char[] password)
    {
        SecureString secure = new SecureString();

        foreach (char character in password)
            secure.AppendChar(character);

        secure.MakeReadOnly();
        return new SqlCredential(userName, secure);
    }

    /// <summary>
    /// Views the characters of a buffer as bytes, so they can be cleared.
    /// </summary>
    /// <param name="characters">The buffer.</param>
    /// <returns>The bytes of the buffer.</returns>
    private static Span<byte> AsBytes(char[] characters)
    {
        return System.Runtime.InteropServices.MemoryMarshal.AsBytes(characters.AsSpan());
    }

    /// <summary>
    /// Proves a credential by opening a session with it, and reads the security identifier of
    /// the login the database bound that session to.
    /// </summary>
    /// <param name="credential">The credential.</param>
    /// <returns>
    /// The account when the database accepted the credential; otherwise no account and why.
    /// </returns>
    /// <exception cref="SqlException">The database could not be reached.</exception>
    private async Task<(SqlLoginAccount? Account, string? Refusal)> ProveAsync(SqlCredential credential)
    {
        await using SqlConnection connection = new SqlConnection(_connectionStrings.Get(false), credential);

        try
        {
            await connection.OpenAsync(Context.RequestAborted);
        }
        catch (SqlException exception) when (SqlLoginConnectionFactory.IsRefusedLogin(exception.Number))
        {
            return (null, $"The database refused the login (error {exception.Number}).");
        }

        byte[]? sid = await SqlLoginConnectionFactory.ReadSessionSidAsync(
            connection, _database.CommandTimeoutSeconds, Context.RequestAborted);

        return sid is { Length: > 0 }
            ? (new SqlLoginAccount(credential, sid), null)
            : (null, "The database reported no security identifier for the login.");
    }

    /// <summary>
    /// Creates the result of an authenticated caller.
    /// </summary>
    /// <param name="account">The account of the caller.</param>
    /// <param name="key">The key the account is held under.</param>
    /// <returns>The result.</returns>
    private AuthenticateResult Success(SqlLoginAccount account, string key)
    {
        ClaimsPrincipal principal = new ClaimsPrincipal(new SqlLoginIdentity(account, key));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    #endregion
}
