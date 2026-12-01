using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Consumer.AzureSQL.Target;

/// <summary>
/// Configuration settings for the Azure SQL consumer.
/// Defines MSSQL destination parameters including connection, table schema,
/// MERGE behavior, and parallel processing options.
/// </summary>
public class Configuration
{
    #region Constants

    /// <summary>
    /// Default maximum degree of parallelism for MERGE operations.
    /// </summary>
    public const int DefaultMaxDegreeOfParallelism = 4;

    /// <summary>
    /// Default number of rows staged before each bulk copy and MERGE.
    /// </summary>
    public const int DefaultBatchSize = 2000;

    /// <summary>
    /// Default SQL command timeout, in seconds. Bulk MERGE batches can be long-running.
    /// </summary>
    public const int DefaultCommandTimeoutSeconds = 300;

    /// <summary>
    /// Default name of the soft-delete column when <see cref="HasDeletedColumn"/> is set.
    /// </summary>
    public const string DefaultDeletedColumnName = "Deleted";

    /// <summary>
    /// Default largest share of rows, in percent, that one reconciliation may remove.
    /// </summary>
    public const int DefaultThreshold = 10;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the SQL Server connection string.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    public Secret? ConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the destination table name.
    /// </summary>
    public string? TableName { get; set; }

    /// <summary>
    /// Gets or sets the name identifying the synchronization this consumer runs for, as given by
    /// <c>ObjectNamespace</c> at the root of the job configuration.
    /// </summary>
    /// <remarks>
    /// The staging table is named after this value. The host supplies it and guarantees that only
    /// one run carrying a given name is active at a time. When it is empty the staging table is
    /// named after <see cref="TableName"/>.
    /// </remarks>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the primary key columns used for MERGE matching, each with the value it
    /// takes. This is the short form of stating a key under <see cref="Properties"/>.
    /// </summary>
    /// <remarks>
    /// Nothing written takes the source property named like the column. <c>&lt;%name%&gt;</c>
    /// takes another property, or a setting of the source written as
    /// <c>&lt;%Source:Name%&gt;</c>. A text with placeholders in it is composed from them. Any
    /// other text is a constant, and a constant marks the rows this synchronization owns: only
    /// rows carrying it are considered by reconciliation.
    /// </remarks>
    public Dictionary<string, string?>? PrimaryKeys { get; set; }

    /// <summary>
    /// Gets or sets the columns whose value is not simply the source property of the same name,
    /// keyed by column name. Every other writable column of the table is filled from the source
    /// property named like it and needs no entry.
    /// </summary>
    public Dictionary<string, PropertyDefinition?>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the columns that are never written, although the source may return a
    /// property of the same name. A column named after the table, which the database maintains
    /// itself, needs no entry: it is left alone unless it is stated under
    /// <see cref="PrimaryKeys"/> or <see cref="Properties"/>.
    /// </summary>
    public List<string>? ColumnsToIgnore { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a full synchronization removes the target rows
    /// whose key the source no longer returns.
    /// </summary>
    /// <remarks>
    /// Applies only when <see cref="Delta"/> is <c>false</c>, the source stream was read to its
    /// end and no error was recorded. The rows are deleted, or stamped in the soft-delete column
    /// when <see cref="HasDeletedColumn"/> is set. <see cref="DeletionConstraints"/> limits which
    /// rows are considered and <see cref="Threshold"/> limits how many may be removed.
    /// </remarks>
    public bool ReconcileDeletions { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the run is a delta synchronization, as given by
    /// <c>Delta</c> at the root of the job configuration.
    /// </summary>
    /// <remarks>
    /// A delta synchronization returns only what changed, so the keys it does not return say
    /// nothing about what was deleted and no reconciliation takes place.
    /// </remarks>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the column values a target row must carry to take part in reconciliation.
    /// Keys are target column names; a <c>null</c> value selects rows where the column is null.
    /// </summary>
    /// <remarks>
    /// Required when several synchronizations write the same table: each one names the values
    /// that mark its own rows, so that it never removes the rows of another.
    /// </remarks>
    public Dictionary<string, string?>? DeletionConstraints { get; set; }

    /// <summary>
    /// Gets or sets the largest share of the rows in scope, as a percentage from 0 to 100, that
    /// one reconciliation may remove. Defaults to <c>10</c> when not set.
    /// </summary>
    /// <remarks>
    /// When more rows would be removed, none is, and the run is recorded as failed.
    /// </remarks>
    public int? Threshold { get; set; }

    /// <summary>
    /// Gets or sets the maximum degree of parallelism for MERGE operations.
    /// Defaults to <c>4</c>.
    /// </summary>
    /// <remarks>
    /// No longer used by this consumer. Writes go through a session-scoped temporary staging
    /// table, which requires a single connection held open for the run, and
    /// <c>SqlConnection</c> is not thread-safe. Parallelism previously served to hide per-row
    /// round-trip latency; bulk loading removes the per-row round-trip, so there is nothing
    /// left to hide. Retained so existing configuration files continue to bind.
    /// Use <see cref="BatchSize"/> to tune throughput.
    /// </remarks>
    [Obsolete("Not used by the bulk write path. Tune throughput with BatchSize instead.")]
    public int MaxDegreeOfParallelism { get; set; } = DefaultMaxDegreeOfParallelism;

    /// <summary>
    /// Gets or sets the number of rows staged before each bulk copy and MERGE.
    /// Defaults to <c>2000</c>.
    /// </summary>
    /// <remarks>
    /// A batch locks the target rows it reads until its <c>MERGE</c> completes. Above roughly 3,000
    /// rows the server replaces those row locks with one exclusive lock on the whole
    /// table for the duration of the batch, which blocks every other writer of the table and,
    /// unless the database uses row versioning, its readers. Batches below that size lock
    /// only the rows they write. A larger value suits a table with a single writer and
    /// readers on row versioning, or a table whose lock escalation is disabled.
    /// </remarks>
    public int BatchSize { get; set; } = DefaultBatchSize;

    /// <summary>
    /// Gets or sets the SQL command timeout in seconds. Defaults to <c>300</c>.
    /// </summary>
    public int CommandTimeoutSeconds { get; set; } = DefaultCommandTimeoutSeconds;

    /// <summary>
    /// Gets or sets a value indicating whether the target table has a <c>Deleted</c> column
    /// for soft-delete tracking instead of physical row deletion.
    /// </summary>
    /// <remarks>
    /// When set, an entity the source reports as deleted is staged like any other row with
    /// <see cref="DeletedColumnName"/> stamped, and the MERGE applies it as an UPDATE. No
    /// separate delete staging table is created.
    /// </remarks>
    public bool HasDeletedColumn { get; set; }

    /// <summary>
    /// Gets or sets the name of the soft-delete column used when <see cref="HasDeletedColumn"/>
    /// is set. Defaults to <c>Deleted</c>.
    /// </summary>
    public string DeletedColumnName { get; set; } = DefaultDeletedColumnName;

    /// <summary>
    /// Gets or sets a value indicating whether a shadow column is used
    /// to store a JSON snapshot of the source entity for audit purposes.
    /// </summary>
    public bool ShadowColumn { get; set; }

    #endregion
}

/// <summary>
/// States where one column of the target table takes its value from.
/// </summary>
public class PropertyDefinition
{
    #region Properties

    /// <summary>
    /// Gets or sets the value of the column: nothing for the source property named like the
    /// column, <c>&lt;%name%&gt;</c> for another property or a setting, a text with placeholders
    /// to compose one, or any other text as a constant.
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column is part of the primary key.
    /// </summary>
    public bool PrimaryKey { get; set; }

    #endregion
}