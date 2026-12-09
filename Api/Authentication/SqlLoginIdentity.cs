using System.Security.Claims;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// A caller authenticated with the user name and password of a SQL Server login. The password
/// is held for the request only, to open the session of the caller, and never by a claim.
/// </summary>
public sealed class SqlLoginIdentity : ClaimsIdentity
{
    #region Constants

    /// <summary>
    /// Authentication type of the identity.
    /// </summary>
    public const string Type = "SqlLogin";

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginIdentity"/> class.
    /// </summary>
    /// <param name="userName">The user name of the login.</param>
    /// <param name="password">The password of the login.</param>
    public SqlLoginIdentity(string userName, string password)
        : base([new Claim(ClaimTypes.Name, userName)], Type)
    {
        UserName = userName;
        Password = password;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the user name of the login.
    /// </summary>
    public string UserName { get; }

    /// <summary>
    /// Gets the password of the login.
    /// </summary>
    public string Password { get; }

    #endregion
}
