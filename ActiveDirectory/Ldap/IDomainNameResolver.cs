namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// Answers what the domain name system knows about a configured directory server name: the domain
/// controllers a domain registers, and the hosts behind a host name or alias.
/// </summary>
public interface IDomainNameResolver
{
    #region Methods

    /// <summary>
    /// Returns the domain controllers a domain registers through service records, in the order
    /// their priority and weight ask for.
    /// </summary>
    /// <param name="domainName">The DNS name of the domain.</param>
    /// <param name="siteName">The site to restrict the answer to, or <c>null</c> for the whole domain.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>
    /// The host names of the domain controllers; empty when the name registers none, which is the
    /// case for a name that is not a domain.
    /// </returns>
    Task<IReadOnlyList<string>> GetDomainControllersAsync(
        string domainName, string? siteName, CancellationToken cancellationToken);

    /// <summary>
    /// Returns the host names behind a name: one per address the name resolves to.
    /// </summary>
    /// <param name="name">A host name, or an alias of several hosts.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>
    /// The host names in the order the addresses were returned; the name itself when it cannot be
    /// expanded.
    /// </returns>
    Task<IReadOnlyList<string>> GetHostNamesAsync(string name, CancellationToken cancellationToken);

    #endregion
}
