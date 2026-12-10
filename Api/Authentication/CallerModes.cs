using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// The ways a caller may authenticate in this deployment, and the way the caller of a request
/// did. Each way carries the caller into the database in the one way that belongs with it, so a
/// person can sign in with Windows or Entra while a scheduled job signs in with its own SQL Server
/// login, on the same API.
/// </summary>
public sealed class CallerModes
{
    #region Constants

    /// <summary>
    /// Key under which a request records the way its caller authenticated. Only
    /// <see cref="CallerAuthenticationHandler"/> writes it.
    /// </summary>
    private const string ItemKey = "Syntra.CallerMode";

    #endregion

    #region Fields

    /// <summary>
    /// The order in which ways are offered to a caller that has not authenticated: those a
    /// browser completes without asking first, Basic last, so a browser prompts for a password
    /// only when it can do nothing else.
    /// </summary>
    internal static readonly AuthenticationMode[] ChallengeOrder =
        [AuthenticationMode.Negotiate, AuthenticationMode.Entra, AuthenticationMode.Basic];

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CallerModes"/> class.
    /// </summary>
    /// <param name="modes">The enabled ways, at least one, none twice.</param>
    /// <exception cref="InvalidOperationException">The list is empty or names a way twice.</exception>
    public CallerModes(IEnumerable<AuthenticationMode> modes)
    {
        List<AuthenticationMode> given = modes.ToList();

        if (given.Count == 0)
            throw new InvalidOperationException("Authentication:Modes must name at least one way to authenticate.");

        if (given.Distinct().Count() != given.Count)
            throw new InvalidOperationException("Authentication:Modes names a way to authenticate twice.");

        Modes = ChallengeOrder.Where(given.Contains).ToList();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the enabled ways, in the order they are offered to a caller.
    /// </summary>
    public IReadOnlyList<AuthenticationMode> Modes { get; }

    /// <summary>
    /// Gets a value indicating whether the Swagger UI can be served. The page loads the OpenAPI
    /// description without a token, so it needs a way a browser completes on its own: Windows,
    /// or the Basic prompt. Entra alone offers neither.
    /// </summary>
    public bool CanServeSwaggerUI => Modes.Any(mode => mode != AuthenticationMode.Entra);

    /// <summary>
    /// Gets the message a caller that has not authenticated receives: every enabled way, and
    /// how to send the credentials of a SQL Server login without waiting for a prompt.
    /// </summary>
    public string Instruction
    {
        get
        {
            List<string> ways = Modes.Select(mode => mode switch
            {
                AuthenticationMode.Negotiate => "sign in with Windows (Negotiate)",
                AuthenticationMode.Entra => "send 'Authorization: Bearer <token>' with a Microsoft Entra ID token for this API",
                _ => "send 'Authorization: Basic <base64 of login:password>' with a SQL Server login, over HTTPS"
            }).ToList();

            string list = ways.Count == 1
                ? ways[0]
                : string.Join(", ", ways.Take(ways.Count - 1)) + ", or " + ways[^1];

            return "The request carries no valid credentials. " + char.ToUpperInvariant(list[0]) + list[1..] + ".";
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Reads the enabled ways from the configuration.
    /// </summary>
    /// <param name="authentication">The authentication settings.</param>
    /// <param name="database">The database settings.</param>
    /// <returns>The enabled ways.</returns>
    /// <exception cref="InvalidOperationException">
    /// The ways are not valid, or a single <c>Authentication:Mode</c> does not belong with
    /// <c>Database:Mode</c>.
    /// </exception>
    /// <remarks>
    /// <c>Authentication:Modes</c> names every way and wins over <c>Authentication:Mode</c>;
    /// <c>Database:Mode</c> is then not read, because each way decides it. A single
    /// <c>Authentication:Mode</c> still has to belong with <c>Database:Mode</c>, as it always had.
    /// </remarks>
    public static CallerModes Resolve(AuthenticationSettings authentication, DatabaseSettings database)
    {
        ArgumentNullException.ThrowIfNull(authentication);
        ArgumentNullException.ThrowIfNull(database);

        if (authentication.Modes is { Count: > 0 } modes)
            return new CallerModes(modes);

        if (database.Mode != GetDatabaseMode(authentication.Mode))
        {
            throw new InvalidOperationException(
                "Authentication:Mode 'Entra' belongs with Database:Mode 'EntraOnBehalfOf', 'Negotiate' with "
                + "'KerberosDelegation', and 'Basic' with 'SqlPassword'.");
        }

        return new CallerModes([authentication.Mode]);
    }

    /// <summary>
    /// Gets the way a caller is carried into the database that belongs with the way it
    /// authenticates.
    /// </summary>
    /// <param name="mode">How a caller authenticates.</param>
    /// <returns>How the caller is carried into the database.</returns>
    public static DatabaseAuthenticationMode GetDatabaseMode(AuthenticationMode mode)
    {
        return mode switch
        {
            AuthenticationMode.Negotiate => DatabaseAuthenticationMode.KerberosDelegation,
            AuthenticationMode.Basic => DatabaseAuthenticationMode.SqlPassword,
            _ => DatabaseAuthenticationMode.EntraOnBehalfOf
        };
    }

    /// <summary>
    /// Determines whether a way is enabled.
    /// </summary>
    /// <param name="mode">The way.</param>
    /// <returns><c>true</c> when callers may authenticate that way.</returns>
    public bool Contains(AuthenticationMode mode)
    {
        return Modes.Contains(mode);
    }

    /// <summary>
    /// Gets the way the caller of a request authenticated.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>The way, or <c>null</c> when the caller has not authenticated.</returns>
    public static AuthenticationMode? Of(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.Items.TryGetValue(ItemKey, out object? value) && value is AuthenticationMode mode ? mode : null;
    }

    /// <summary>
    /// Records the way the caller of a request authenticated.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <param name="mode">The way.</param>
    internal static void Set(HttpContext context, AuthenticationMode mode)
    {
        context.Items[ItemKey] = mode;
    }

    #endregion
}
