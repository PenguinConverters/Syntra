using System.Security.Claims;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// A caller authenticated with the user name and password of a SQL Server login. The password
/// is held by the credential of the account only, never by a claim.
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
    /// <param name="account">The login the database accepted for the caller.</param>
    /// <param name="cacheKey">The key under which the account is held.</param>
    public SqlLoginIdentity(SqlLoginAccount account, string cacheKey)
        : base([new Claim(ClaimTypes.Name, account.Credential.UserId)], Type)
    {
        Account = account;
        CacheKey = cacheKey;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the login the database accepted for the caller.
    /// </summary>
    public SqlLoginAccount Account { get; }

    /// <summary>
    /// Gets the key under which the account is held, so an account the database no longer
    /// accepts can be forgotten.
    /// </summary>
    public string CacheKey { get; }

    #endregion
}
