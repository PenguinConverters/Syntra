using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// A SQL Server login the database has accepted: the credential its sessions are opened with,
/// and the security identifier the database reported for it. SqlClient pools a connection by
/// the instance of its credential, so one account is one instance, and a pooled session is
/// checked against the security identifier every time it is handed out.
/// </summary>
public sealed class SqlLoginAccount
{
    #region Fields

    /// <summary>
    /// The security identifier of the login, as <c>SUSER_SID()</c> returned it when the
    /// credential was accepted.
    /// </summary>
    private readonly byte[] _sid;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginAccount"/> class.
    /// </summary>
    /// <param name="credential">The credential the sessions of the login are opened with.</param>
    /// <param name="sid">The security identifier of the login.</param>
    public SqlLoginAccount(SqlCredential credential, ReadOnlySpan<byte> sid)
    {
        Credential = credential;
        _sid = sid.ToArray();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the credential the sessions of the login are opened with.
    /// </summary>
    public SqlCredential Credential { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Determines whether a session belongs to this login.
    /// </summary>
    /// <param name="sid">The security identifier of the login of the session.</param>
    /// <returns><c>true</c> when it is byte for byte the identifier of this login.</returns>
    public bool IsSid(ReadOnlySpan<byte> sid)
    {
        return _sid.Length > 0 && sid.SequenceEqual(_sid);
    }

    #endregion
}
