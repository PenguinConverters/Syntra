using System.Net;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// One authenticated session with a directory server, independent of the LDAP client library
/// that carries it. Every failure of a directory operation surfaces as a
/// <see cref="DirectoryRequestException"/>.
/// </summary>
public interface ILdapClient : IAsyncDisposable
{
    #region Methods

    /// <summary>
    /// Connects to the directory server and binds.
    /// </summary>
    /// <param name="settings">Where and how to connect.</param>
    /// <param name="credential">
    /// The account to bind as, or <c>null</c> to bind as the account the process runs under where
    /// the client supports that.
    /// </param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the session is bound.</returns>
    Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken);

    /// <summary>
    /// Returns one page of a search.
    /// </summary>
    /// <param name="query">The search to run.</param>
    /// <param name="cookie">The cookie of the previous page, or <c>null</c> for the first page.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The entries of the page and the cookie that continues the search.</returns>
    Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken);

    /// <summary>
    /// Creates an entry.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the new entry.</param>
    /// <param name="attributes">The attributes of the new entry.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the entry exists.</returns>
    Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken);

    /// <summary>
    /// Applies changes to the attributes of one entry as a single operation.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="changes">The changes to apply.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the changes are applied.</returns>
    Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes an entry.
    /// </summary>
    /// <param name="distinguishedName">The distinguished name of the entry.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the entry is deleted.</returns>
    Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken);

    #endregion
}
