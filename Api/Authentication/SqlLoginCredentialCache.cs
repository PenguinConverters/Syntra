using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Authentication;

/// <summary>
/// Holds the SQL Server logins the database has accepted, each with its credential and the
/// security identifier the database reported for it. SqlClient pools a
/// connection by the instance of its credential, so a caller has to present the same instance
/// on every request for a pooled session to be reused. A credential is held under a keyed hash
/// of the user name and the password, never under the password itself, and only after the
/// database accepted it.
/// </summary>
public sealed class SqlLoginCredentialCache : IDisposable
{
    #region Constants

    /// <summary>
    /// The largest number of credentials held at once.
    /// </summary>
    private const int Capacity = 10_000;

    #endregion

    #region Fields

    /// <summary>
    /// Key of the hash that names a credential. It is drawn when the process starts and never
    /// leaves it.
    /// </summary>
    private readonly byte[] _hashKey = RandomNumberGenerator.GetBytes(32);

    /// <summary>
    /// The credentials.
    /// </summary>
    private readonly MemoryCache _cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = Capacity });

    /// <summary>
    /// How long a credential is held after the database accepted it.
    /// </summary>
    private readonly TimeSpan _lifetime;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginCredentialCache"/> class.
    /// </summary>
    /// <param name="settings">The database settings.</param>
    /// <remarks>
    /// A credential is held as long as a pooled connection lives. When it is forgotten the next
    /// request creates a new instance, which opens a new physical session, so the database
    /// checks the password again at least that often.
    /// </remarks>
    public SqlLoginCredentialCache(IOptions<DatabaseSettings> settings)
    {
        _lifetime = TimeSpan.FromSeconds(Math.Max(1, settings.Value.ConnectionLifetimeSeconds));
    }

    #endregion

    #region Methods

    /// <summary>
    /// Computes the key a credential is held under.
    /// </summary>
    /// <param name="credentials">The decoded <c>user:password</c> of the request.</param>
    /// <returns>The key.</returns>
    public string GetKey(ReadOnlySpan<byte> credentials)
    {
        return Convert.ToBase64String(HMACSHA256.HashData(_hashKey, credentials));
    }

    /// <summary>
    /// Gets an account the database accepted.
    /// </summary>
    /// <param name="key">The key of the account.</param>
    /// <param name="account">The account, when it is held.</param>
    /// <returns><c>true</c> when the account is held.</returns>
    public bool TryGet(string key, out SqlLoginAccount? account)
    {
        return _cache.TryGetValue(key, out account);
    }

    /// <summary>
    /// Holds an account the database accepted.
    /// </summary>
    /// <param name="key">The key of the account.</param>
    /// <param name="account">The account.</param>
    public void Add(string key, SqlLoginAccount account)
    {
        _cache.Set(key, account, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _lifetime,
            Size = 1
        });
    }

    /// <summary>
    /// Forgets a credential the database no longer accepts.
    /// </summary>
    /// <param name="key">The key of the credential.</param>
    public void Remove(string key)
    {
        _cache.Remove(key);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _cache.Dispose();
    }

    #endregion
}
