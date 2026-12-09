using System.Collections.Concurrent;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// Holds the shape of database objects between requests. A shape is the same for every caller;
/// whether a caller may use the object is decided by the database on each execution, so a held
/// shape grants nothing. A held shape is only handed to a caller the database lets see the
/// object, so it never reveals an object, its columns or its parameters to anyone else.
/// </summary>
public sealed class CatalogCache
{
    #region Constants

    /// <summary>
    /// Statement that returns the identifier of an object, or <c>NULL</c> when the caller of the
    /// session cannot see it.
    /// </summary>
    private const string VisibilityStatement = """
        SELECT
            OBJECT_ID(@Name);
        """;

    #endregion

    #region Fields

    /// <summary>
    /// The held shapes by schema-qualified name.
    /// </summary>
    private readonly ConcurrentDictionary<string, Entry> _entries =
        new ConcurrentDictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The API settings.
    /// </summary>
    private readonly ApiSettings _settings;

    /// <summary>
    /// The database settings.
    /// </summary>
    private readonly DatabaseSettings _database;

    /// <summary>
    /// Supplies the current time.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogCache"/> class.
    /// </summary>
    /// <param name="settings">The API settings.</param>
    /// <param name="database">The database settings.</param>
    /// <param name="timeProvider">Supplies the current time.</param>
    public CatalogCache(IOptions<ApiSettings> settings, IOptions<DatabaseSettings> database, TimeProvider timeProvider)
    {
        _settings = settings.Value;
        _database = database.Value;
        _timeProvider = timeProvider;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets the shape of an object, reading it from the catalog when it is not held or was held
    /// for longer than the refresh interval.
    /// </summary>
    /// <param name="connection">An open connection of the caller.</param>
    /// <param name="schema">Name of the schema of the object.</param>
    /// <param name="name">Name of the object.</param>
    /// <param name="cancellationToken">Token that cancels the read.</param>
    /// <returns>
    /// The shape, or <c>null</c> when the schema is not exposed or the object is unknown and the
    /// caller can see none of that name.
    /// </returns>
    public async Task<CatalogObject?> GetAsync(
        SqlConnection connection,
        string schema,
        string name,
        CancellationToken cancellationToken)
    {
        if (!_settings.Schemas.Contains(schema, StringComparer.OrdinalIgnoreCase))
            return null;

        string key = schema + "." + name;
        DateTimeOffset now = _timeProvider.GetUtcNow();

        if (_entries.TryGetValue(key, out Entry? entry)
            && now - entry.ReadOn < TimeSpan.FromSeconds(_settings.CatalogRefreshSeconds))
        {
            return await IsVisibleAsync(connection, entry.Object, cancellationToken) ? entry.Object : null;
        }

        CatalogObject? read = await CatalogReader.ReadAsync(
            connection, _settings.Schemas, schema, name, _database.CommandTimeoutSeconds, cancellationToken);

        if (read is null)
        {
            _entries.TryRemove(key, out _);
            return null;
        }

        _entries[key] = new Entry(read, now);
        return read;
    }

    /// <summary>
    /// Determines whether the caller of a session may see an object. SQL Server shows an object
    /// in its catalog only to a principal that holds a permission on it, and <c>OBJECT_ID</c>
    /// follows the same rule.
    /// </summary>
    /// <param name="connection">An open connection of the caller.</param>
    /// <param name="catalogObject">The held shape of the object.</param>
    /// <param name="cancellationToken">Token that cancels the check.</param>
    /// <returns><c>true</c> when the caller can see the object.</returns>
    private async Task<bool> IsVisibleAsync(SqlConnection connection, CatalogObject catalogObject, CancellationToken cancellationToken)
    {
        await using SqlCommand command = new SqlCommand(VisibilityStatement, connection)
        {
            CommandTimeout = _database.CommandTimeoutSeconds
        };
        command.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 520)
        {
            Value = SqlIdentifier.Quote(catalogObject.Schema, catalogObject.Name)
        });

        return await command.ExecuteScalarAsync(cancellationToken) is int;
    }

    /// <summary>
    /// Forgets the held shape of an object, so the next request reads it from the catalog.
    /// </summary>
    /// <param name="schema">Name of the schema of the object.</param>
    /// <param name="name">Name of the object.</param>
    public void Invalidate(string schema, string name)
    {
        _entries.TryRemove(schema + "." + name, out _);
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// A held shape and when it was read.
    /// </summary>
    /// <param name="Object">The shape.</param>
    /// <param name="ReadOn">When the shape was read from the catalog.</param>
    private sealed record Entry(CatalogObject Object, DateTimeOffset ReadOn);

    #endregion
}
