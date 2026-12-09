using System.Security.Claims;
using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// A caller authenticated with the user name and password of a SQL Server login. The password
/// is held by the credential only, never by a claim.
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
    /// <param name="credential">The credential the session of the caller is opened with.</param>
    /// <param name="cacheKey">The key under which the credential is held.</param>
    public SqlLoginIdentity(SqlCredential credential, string cacheKey)
        : base([new Claim(ClaimTypes.Name, credential.UserId)], Type)
    {
        Credential = credential;
        CacheKey = cacheKey;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the credential the session of the caller is opened with.
    /// </summary>
    public SqlCredential Credential { get; }

    /// <summary>
    /// Gets the key under which the credential is held, so a credential the database no longer
    /// accepts can be forgotten.
    /// </summary>
    public string CacheKey { get; }

    #endregion
}
