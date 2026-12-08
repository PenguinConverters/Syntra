using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Provider.Oracle;

/// <summary>
/// The log messages of the Oracle provider.
/// </summary>
internal static partial class Log
{
    #region Methods

    /// <summary>
    /// Logs that the provider has no configuration.
    /// </summary>
    /// <param name="logger">The logger.</param>
    [LoggerMessage(Level = LogLevel.Error, Message = "Oracle provider configuration is not set.")]
    public static partial void ConfigurationMissing(ILogger logger);

    /// <summary>
    /// Logs the start of a retrieval.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="syncType">Whether the run is a full or a delta run.</param>
    /// <param name="tableName">The table or view that is read.</param>
    /// <param name="offset">The offset the run reads above, or <c>null</c> when it reads every row.</param>
    [LoggerMessage(Level = LogLevel.Information, Message = "Starting {SyncType} retrieval from '{TableName}', offset {Offset}.")]
    public static partial void RetrievalStarting(ILogger logger, string syncType, string? tableName, string? offset);

    /// <summary>
    /// Logs the query that is sent.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="query">The SQL text.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Oracle query: {Query}")]
    public static partial void Query(ILogger logger, string query);

    /// <summary>
    /// Logs that the result does not carry the offset column.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="offsetColumn">The configured offset column.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "The result carries no offset column '{OffsetColumn}'; no offset is stored.")]
    public static partial void OffsetColumnMissing(ILogger logger, string? offsetColumn);

    /// <summary>
    /// Logs that the result does not carry the deleted column.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="deletedColumn">The configured deleted column.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "The result carries no deleted column '{DeletedColumn}'; no row is delivered as deleted.")]
    public static partial void DeletedColumnMissing(ILogger logger, string? deletedColumn);

    /// <summary>
    /// Logs that the offset column holds values of a type an offset cannot be stored as.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="offsetColumn">The configured offset column.</param>
    /// <param name="type">The name of the .NET type of the values.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "The offset column '{OffsetColumn}' holds {Type} values, which cannot serve as an offset; no offset is stored.")]
    public static partial void OffsetTypeUnsupported(ILogger logger, string? offsetColumn, string type);

    /// <summary>
    /// Logs the end of a retrieval.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="rows">The number of rows read.</param>
    /// <param name="offset">The offset stored, or <c>null</c> when the stored offset is unchanged.</param>
    [LoggerMessage(Level = LogLevel.Information, Message = "Oracle retrieval completed: {Rows} rows, offset {Offset}.")]
    public static partial void RetrievalCompleted(ILogger logger, long rows, string? offset);

    /// <summary>
    /// Logs that the stored offset was read from another column than the configured one.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="storedColumn">The column the stored offset was read from.</param>
    /// <param name="offsetColumn">The configured offset column.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "The stored offset was read from '{StoredColumn}', not from '{OffsetColumn}'; every row is read.")]
    public static partial void OffsetColumnChanged(ILogger logger, string? storedColumn, string? offsetColumn);

    /// <summary>
    /// Logs that the stored offset cannot be read.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="offset">The stored offset.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "The stored offset '{Offset}' cannot be read; every row is read.")]
    public static partial void OffsetUnreadable(ILogger logger, string? offset);

    #endregion
}
