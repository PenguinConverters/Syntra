namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// The ways the identity of a caller is carried into the database session.
/// </summary>
public enum DatabaseAuthenticationMode
{
    /// <summary>
    /// The bearer token of the caller is exchanged for a database token on behalf of that
    /// caller, and the session is opened with it.
    /// </summary>
    EntraOnBehalfOf,

    /// <summary>
    /// The Windows identity of the caller is impersonated while the session is opened, and
    /// Kerberos constrained delegation issues the ticket for the database.
    /// </summary>
    KerberosDelegation,

    /// <summary>
    /// The session is opened with the user name and password of the SQL Server login the
    /// caller presented.
    /// </summary>
    SqlPassword
}
