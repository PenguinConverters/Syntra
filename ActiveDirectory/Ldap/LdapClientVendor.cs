namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// Identifies the LDAP client library a <see cref="Connection"/> talks to the directory with.
/// </summary>
public enum LdapClientVendor
{
    /// <summary>
    /// Chooses by operating system: <see cref="Microsoft"/> on Windows, <see cref="Novell"/>
    /// everywhere else.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// The <c>System.DirectoryServices.Protocols</c> client. On Windows it binds with Negotiate
    /// or Kerberos, including as the account the process runs under.
    /// </summary>
    Microsoft = 1,

    /// <summary>
    /// The managed <c>Novell.Directory.Ldap</c> client. It needs no native LDAP library and
    /// supports LDAPS on every platform, and binds with a user name and password only.
    /// </summary>
    Novell = 2
}
