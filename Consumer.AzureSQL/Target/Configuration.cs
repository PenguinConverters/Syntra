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

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the SQL Server connection string.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "Server=sql.contoso.com;Database=Syntra;Integrated Security=true;Encrypt=true", Protected: false }</example>
    public Secret? ConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the destination table name.
    /// </summary>
    /// <example>ADUser</example>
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
    /// <example>ActiveDirectory.ADUser</example>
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
    /// <example>{ objectGUID: , ADUserDomainFQDN: "&lt;%Source:ServerName%&gt;" }</example>
    public Dictionary<string, string?>? PrimaryKeys { get; set; }

    /// <summary>
    /// Gets or sets the columns whose value is not simply the source property of the same name,
    /// keyed by column name. Every other writable column of the table is filled from the source
    /// property named like it and needs no entry.
    /// </summary>
    /// <example>{ mail: { Value: "&lt;%proxyMail%&gt;" } }</example>
    public Dictionary<string, PropertyDefinition?>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the columns that are never written, although the source may return a
    /// property of the same name. A column named after the table, which the database maintains
    /// itself, needs no entry: it is left alone unless it is stated under
    /// <see cref="PrimaryKeys"/> or <see cref="Properties"/>.
    /// </summary>
    /// <example>[ thumbnailPhoto, userCertificate ]</example>
    public List<string>? ColumnsToIgnore { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a full synchronization removes the target rows
    /// whose key the source no longer returns. Defaults to <c>false</c>.
    /// </summary>
    /// <remarks>
    /// Applies only when <see cref="Delta"/> is <c>false</c>, the source stream was read to its
    /// end and no error was recorded. The rows are deleted, or stamped in the soft-delete column
    /// when <see cref="HasDeletedColumn"/> is set. <see cref="DeletionConstraints"/> limits which
    /// rows are considered and <see cref="Thresholds"/> limits how many may be removed.
    /// </remarks>
    /// <example>true</example>
    public bool ReconcileDeletions { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the run is a delta synchronization, as given by
    /// <c>Delta</c> at the root of the job configuration. Defaults to <c>false</c>.
    /// </summary>
    /// <remarks>
    /// A delta synchronization returns only what changed, so the keys it does not return say
    /// nothing about what was deleted and no reconciliation takes place.
    /// </remarks>
    /// <example>true</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the column values a target row must carry to take part in reconciliation.
    /// Keys are target column names; a <c>null</c> value selects rows where the column is null.
    /// </summary>
    /// <remarks>
    /// Required when several synchronizations write the same table: each one names the values
    /// that mark its own rows, so that it never removes the rows of another.
    /// </remarks>
    /// <example>{ ADUserDomainFQDN: contoso.com }</example>
    public Dictionary<string, string?>? DeletionConstraints { get; set; }

    /// <summary>
    /// Gets or sets the limits on how many rows one reconciliation may remove. Keys are
    /// <c>DeletePercent</c>, the largest share of the rows in scope in percent (0 to 100, default
    /// <c>10</c>), and <c>DeleteCount</c>, the largest number of rows; when both apply the stricter one decides.
    /// </summary>
    /// <remarks>
    /// When a reconciliation would remove more, none is removed and the run is recorded as failed.
    /// </remarks>
    /// <example>{ DeletePercent: 10 }</example>
    public Dictionary<string, int>? Thresholds { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the delta state of a run that reported errors is
    /// stored for the next run. Defaults to <c>false</c>: a run with errors keeps the state it
    /// started from, so the next delta run reads the same changes again.
    /// </summary>
    /// <remarks>
    /// The host reads this setting, not the connector. When it is on, a row that failed to be
    /// written is not read again by the next delta run. A state the source withdrew because its
    /// own read failed, and the state of a run that stopped with an exception, are never stored.
    /// </remarks>
    /// <example>false</example>
    public bool SaveDeltaStateOnErrors { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether each batch is merged under
    /// <c>SET ANSI_WARNINGS OFF</c>, so a text or binary value longer than its column is cut to
    /// fit instead of failing the whole batch and the run. Defaults to <c>true</c>.
    /// </summary>
    /// <remarks>
    /// The text and binary columns of the staging table are declared <c>MAX</c>, because the bulk
    /// copy into it refuses an over-long value whatever <c>ANSI_WARNINGS</c> says; primary key
    /// columns keep their declaration. <c>ANSI_WARNINGS</c> is set back on after every merge.
    /// A value is cut without a message. Triggers on the target run under the same setting. A
    /// target with a filtered index, an indexed view or an index on a computed column refuses
    /// the merge under it (error 1934): set this to <c>false</c> for such a table.
    /// </remarks>
    /// <example>true</example>
    public bool TruncateText { get; set; } = true;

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
    /// <example>4</example>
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
    /// <example>2000</example>
    public int BatchSize { get; set; } = DefaultBatchSize;

    /// <summary>
    /// Gets or sets the SQL command timeout in seconds. Defaults to <c>300</c>.
    /// </summary>
    /// <example>600</example>
    public int CommandTimeoutSeconds { get; set; } = DefaultCommandTimeoutSeconds;

    /// <summary>
    /// Gets or sets a value indicating whether the target table has a soft-delete column, named
    /// by <see cref="DeletedColumnName"/>, instead of physical row deletion.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <remarks>
    /// When set, an entity the source reports as deleted is staged like any other row with
    /// <see cref="DeletedColumnName"/> stamped, and the MERGE applies it as an UPDATE. No
    /// separate delete staging table is created.
    /// </remarks>
    /// <example>true</example>
    public bool HasDeletedColumn { get; set; }

    /// <summary>
    /// Gets or sets the name of the soft-delete column used when <see cref="HasDeletedColumn"/>
    /// is set. Defaults to <c>Deleted</c>.
    /// </summary>
    /// <example>ADUserDeleted</example>
    public string DeletedColumnName { get; set; } = DefaultDeletedColumnName;

    /// <summary>
    /// Gets or sets a value indicating whether a shadow column is used
    /// to store a JSON snapshot of the source entity for audit purposes.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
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
    /// <example>"&lt;%proxyMail%&gt;"</example>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column is part of the primary key.
    /// Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool PrimaryKey { get; set; }

    #endregion
}