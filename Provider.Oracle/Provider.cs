using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Text.Json;
using Oracle.ManagedDataAccess.Client;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Types;
using PenguinConverters.Syntra.Provider.Oracle.Settings;
using PenguinConverters.Syntra.Provider.Oracle.Source;

namespace PenguinConverters.Syntra.Provider.Oracle;

/// <summary>
/// Oracle source provider that reads the rows of a table or view, one entity per row.
/// A full run reads every row the clause admits. A delta run reads the rows whose offset column
/// lies above the highest value the previous run read. Every run stores the highest value it read,
/// and a configured deleted column delivers the rows it marks as deleted.
/// </summary>
public class Provider : Core.Source.Provider
{
    #region Fields

    private Configuration? _configuration;
    private State _state = new();
    private Dictionary<string, object?> _requestedSettings = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the provider configuration.
    /// </summary>
    internal Configuration? Configuration
    {
        get => _configuration;
        set => _configuration = value;
    }

    /// <summary>
    /// Gets or sets the synchronization state: the offset of the previous run when one was
    /// supplied, the offset of this run once it has completed.
    /// </summary>
    internal State State
    {
        get => _state;
        set => _state = value;
    }

    /// <inheritdoc />
    protected override object? SourceSettings => _configuration;

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configuration has no table or connection string, when a secret cannot be
    /// disclosed, or when the clause carries an unknown placeholder.
    /// </exception>
    /// <exception cref="OracleException">Thrown when Oracle fails the connection or the query.</exception>
    [SuppressMessage(
        "Security",
        "CA2100:Review SQL queries for security vulnerabilities",
        Justification = "The text holds the table and clause of the configuration and quoted column names; the offset is a bind variable.")]
    public override async IAsyncEnumerable<IEntity> RetrieveAsync(
        IEnumerable<string> properties,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_configuration is null)
        {
            HadErrors = true;
            Log.ConfigurationMissing(Logger);
            yield break;
        }

        string[] requested = properties as string[] ?? properties?.ToArray() ?? [];

        _requestedSettings = ResolveSourceProperties(requested);

        bool hasOffset = TryGetPreviousOffset(out object? previous, out OracleDbType? previousType);
        Statement statement = Statement.Build(_configuration, requested, hasOffset);

        Log.RetrievalStarting(Logger, hasOffset ? "delta" : "full", _configuration.TableName, hasOffset ? _state.Offset : null);
        Log.Query(Logger, statement.Text);

        SecureString? password = null;

        try
        {
            OracleConnection connection = CreateConnection(out password);

            await using (connection.ConfigureAwait(false))
            {
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

                using OracleCommand command = connection.CreateCommand();
                command.CommandText = statement.Text;
                command.BindByName = true;
                command.CommandTimeout = Math.Max(0, _configuration.CommandTimeoutSeconds);

                if (statement.BindsMetadata)
                {
                    command.Parameters.Add(CreateMetadataParameter(previous, previousType));
                }

                DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);

                await using (reader.ConfigureAwait(false))
                {
                    if (reader is OracleDataReader oracleReader)
                    {
                        oracleReader.SuppressGetDecimalInvalidCastException = true;
                    }

                    await foreach (IEntity entity in ReadAsync(reader, cancellationToken).ConfigureAwait(false))
                    {
                        yield return entity;
                    }
                }
            }
        }
        finally
        {
            password?.Dispose();
        }
    }

    /// <summary>
    /// Deserializes the raw configuration bytes and applies them to this provider.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when deserialization fails.</exception>
    internal void DeserializeAndApplyConfiguration()
    {
        _configuration = DeserializeConfiguration<Configuration>()
            ?? throw new InvalidOperationException("Failed to deserialize Oracle provider configuration.");
    }

    /// <summary>
    /// Initializes the synchronization state from the raw metadata bytes.
    /// </summary>
    internal void InitializeState()
    {
        _state = RawMetadata is not null && Deserializer is not null
            ? DeserializeMetadata<State>() ?? new State()
            : new State();
    }

    /// <summary>
    /// Reads the rows of a query result into entities and, once every row has been read, stores
    /// the highest value of the offset column as the metadata of the run. A run that read no
    /// offset keeps the metadata it was given.
    /// </summary>
    /// <param name="reader">The query result.</param>
    /// <param name="cancellationToken">A token to signal cancellation of the retrieval.</param>
    /// <returns>An entity per row.</returns>
    internal async IAsyncEnumerable<IEntity> ReadAsync(
        DbDataReader reader,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);

        Configuration configuration = _configuration
            ?? throw new InvalidOperationException("Oracle provider configuration is not set.");

        int offsetOrdinal = FindOrdinal(reader, configuration.OffsetColumn);
        int deletedOrdinal = FindOrdinal(reader, configuration.DeletedColumn);

        if (!string.IsNullOrWhiteSpace(configuration.OffsetColumn) && offsetOrdinal < 0)
        {
            Log.OffsetColumnMissing(Logger, configuration.OffsetColumn);
        }

        if (!string.IsNullOrWhiteSpace(configuration.DeletedColumn) && deletedOrdinal < 0)
        {
            Log.DeletedColumnMissing(Logger, configuration.DeletedColumn);
        }

        string[] names = new string[reader.FieldCount];

        for (int ordinal = 0; ordinal < names.Length; ordinal++)
        {
            names[ordinal] = reader.GetName(ordinal);
        }

        string? oracleType = offsetOrdinal < 0 ? null : reader.GetDataTypeName(offsetOrdinal);
        object? highest = null;
        bool unsupportedOffset = false;
        long rows = 0;

        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            QuickDictionary properties = new QuickDictionary(names.Length + _requestedSettings.Count, StringComparer.OrdinalIgnoreCase);
            object? deleted = null;
            object? offset = null;

            for (int ordinal = 0; ordinal < names.Length; ordinal++)
            {
                object? value = reader.GetValue(ordinal);

                if (value is DBNull)
                {
                    value = null;
                }

                properties[names[ordinal]] = value;

                if (ordinal == deletedOrdinal)
                {
                    deleted = value;
                }

                if (ordinal == offsetOrdinal)
                {
                    offset = value;
                }
            }

            foreach (KeyValuePair<string, object?> setting in _requestedSettings)
            {
                properties[setting.Key] = setting.Value;
            }

            Entity entity = new Entity(properties);

            if (deletedOrdinal >= 0)
            {
                entity.State = deleted is null ? EntityState.Updated : EntityState.Deleted;
            }

            if (offset is not null && !unsupportedOffset)
            {
                if (!Offset.IsSupported(offset))
                {
                    unsupportedOffset = true;
                    Log.OffsetTypeUnsupported(Logger, configuration.OffsetColumn, offset.GetType().Name);
                }
                else if (Offset.IsGreater(offset, highest))
                {
                    highest = offset;
                }
            }

            rows++;

            yield return entity;
        }

        bool stored = highest is not null && !unsupportedOffset;

        if (stored)
        {
            _state = Offset.Describe(configuration.OffsetColumn!, highest!, oracleType);
            RawMetadata = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(_state));
        }

        Log.RetrievalCompleted(Logger, rows, stored ? _state.Offset : null);
    }

    /// <summary>
    /// Returns the offset of the previous run when this is a delta run and the stored state was
    /// read from the configured offset column.
    /// </summary>
    /// <param name="value">When this method returns <c>true</c>, the offset.</param>
    /// <param name="oracleType">When this method returns <c>true</c>, the Oracle type to bind it with, if known.</param>
    /// <returns><c>true</c> when the run reads only what lies above an offset.</returns>
    private bool TryGetPreviousOffset(out object? value, out OracleDbType? oracleType)
    {
        value = null;
        oracleType = null;

        Configuration configuration = _configuration!;

        if (!configuration.Delta || string.IsNullOrWhiteSpace(configuration.OffsetColumn) || _state.Offset is null)
        {
            return false;
        }

        if (!string.Equals(_state.OffsetColumn, configuration.OffsetColumn, StringComparison.Ordinal))
        {
            Log.OffsetColumnChanged(Logger, _state.OffsetColumn, configuration.OffsetColumn);
            return false;
        }

        if (!Offset.TryRead(_state, out value, out oracleType))
        {
            Log.OffsetUnreadable(Logger, _state.Offset);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Creates the bind variable holding the offset of the previous run, typed as the offset column
    /// when its type is known so that the comparison does not convert the column.
    /// </summary>
    /// <param name="value">The offset, or <c>null</c> when none is known.</param>
    /// <param name="oracleType">The Oracle type of the offset column, or <c>null</c> when not known.</param>
    /// <returns>The parameter.</returns>
    private static OracleParameter CreateMetadataParameter(object? value, OracleDbType? oracleType)
    {
        OracleParameter parameter = oracleType is null
            ? new OracleParameter { ParameterName = Statement.MetadataParameter }
            : new OracleParameter(Statement.MetadataParameter, oracleType.Value);

        parameter.Value = value ?? DBNull.Value;

        return parameter;
    }

    /// <summary>
    /// Creates the connection of the configuration. A configured user and password are sent as a
    /// credential beside the connection string.
    /// </summary>
    /// <param name="password">
    /// When a user is configured, the password of the credential; the caller disposes it once the
    /// connection is closed.
    /// </param>
    /// <returns>The connection, not yet opened.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no connection string is configured, a secret cannot be disclosed, or only one
    /// of user and password is configured.
    /// </exception>
    private OracleConnection CreateConnection(out SecureString? password)
    {
        Configuration configuration = _configuration!;
        password = null;

        if (!TryDisclose(configuration.ConnectionString, out char[] connectionString) || connectionString.Length == 0)
        {
            throw new InvalidOperationException("The Oracle provider requires a ConnectionString that can be disclosed.");
        }

        try
        {
            if (configuration.Username is null && configuration.Password is null)
            {
                return new OracleConnection(new string(connectionString));
            }

            if (configuration.Username is null || configuration.Password is null)
            {
                throw new InvalidOperationException("The Oracle provider requires both Username and Password, or neither.");
            }

            OracleCredential credential = CreateCredential(configuration, out password);

            return new OracleConnection(new string(connectionString), credential);
        }
        finally
        {
            Array.Clear(connectionString);
        }
    }

    /// <summary>
    /// Discloses the configured user and password into an Oracle credential.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="password">The read-only password of the credential; the caller disposes it.</param>
    /// <returns>The credential.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a secret cannot be disclosed.</exception>
    private OracleCredential CreateCredential(Configuration configuration, out SecureString? password)
    {
        password = null;
        char[] username = [];
        char[] secret = [];

        try
        {
            if (!TryDisclose(configuration.Username, out username) || !TryDisclose(configuration.Password, out secret))
            {
                throw new InvalidOperationException("The Oracle provider could not disclose Username and Password.");
            }

            SecureString secure = new SecureString();

            foreach (char character in secret)
            {
                secure.AppendChar(character);
            }

            secure.MakeReadOnly();
            password = secure;

            return new OracleCredential(new string(username), secure);
        }
        finally
        {
            Array.Clear(username);
            Array.Clear(secret);
        }
    }

    /// <summary>
    /// Returns the position of a column in a query result, comparing names without regard to case.
    /// </summary>
    /// <param name="reader">The query result.</param>
    /// <param name="column">The column name, or <c>null</c>.</param>
    /// <returns>The position, or <c>-1</c> when no column is named or the result does not carry it.</returns>
    private static int FindOrdinal(DbDataReader reader, string? column)
    {
        if (string.IsNullOrWhiteSpace(column))
        {
            return -1;
        }

        for (int ordinal = 0; ordinal < reader.FieldCount; ordinal++)
        {
            if (string.Equals(reader.GetName(ordinal), column, StringComparison.OrdinalIgnoreCase))
            {
                return ordinal;
            }
        }

        return -1;
    }

    #endregion
}
