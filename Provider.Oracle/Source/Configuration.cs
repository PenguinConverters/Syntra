using PenguinConverters.Keyra.Settings;

namespace PenguinConverters.Syntra.Provider.Oracle.Source;

/// <summary>
/// Configuration settings for the Oracle source provider: the connection, the table or view that
/// is read, and the columns that drive delta synchronization and deletion.
/// </summary>
public class Configuration
{
    #region Constants

    /// <summary>
    /// The condition used when <see cref="Clause"/> is not set: every row.
    /// </summary>
    public const string DefaultClause = "1=1";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the Oracle connection string. It may carry <c>User Id</c> and
    /// <c>Password</c> itself, or leave them to <see cref="Username"/> and <see cref="Password"/>.
    /// </summary>
    /// <example>{ Value: "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.example.com)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCLPDB1)))", Protected: false }</example>
    public Secret? ConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the database user the connection signs in as. Sent as a credential beside the
    /// connection string, so it never becomes part of it. Requires <see cref="Password"/>.
    /// </summary>
    /// <example>{ Value: "SYNTRA_READER", Protected: false }</example>
    public Secret? Username { get; set; }

    /// <summary>
    /// Gets or sets the password of <see cref="Username"/>.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? Password { get; set; }

    /// <summary>
    /// Gets or sets the table or view that is read, written as Oracle reads it: an unquoted name
    /// is upper-cased by the database, a quoted one is taken as written.
    /// </summary>
    /// <example>HR.EMPLOYEES</example>
    public string? TableName { get; set; }

    /// <summary>
    /// Gets or sets the column whose highest value marks how far a run has read, such as a
    /// modification time or a change number. A run stores the highest value it read; a delta run
    /// reads only the rows above the value the previous run stored.
    /// </summary>
    /// <example>MODIFIED</example>
    public string? OffsetColumn { get; set; }

    /// <summary>
    /// Gets or sets the column that marks a row as deleted. A row with a value in it is delivered
    /// as deleted, a row without as updated.
    /// </summary>
    /// <example>DELETED_AT</example>
    public string? DeletedColumn { get; set; }

    /// <summary>
    /// Gets or sets the condition of the <c>WHERE</c> clause. <c>&lt;%OffsetColumn%&gt;</c> stands
    /// for the name of <see cref="OffsetColumn"/> as configured, which the condition quotes where
    /// it needs to, and <c>&lt;%Metadata%&gt;</c> for a bind variable holding the offset of the
    /// previous run, <c>NULL</c> when there is none. A delta run whose condition does not name
    /// <c>&lt;%Metadata%&gt;</c> reads the rows whose offset column is greater than that offset.
    /// Defaults to <c>1=1</c>.
    /// </summary>
    /// <example>"STATUS = 'A'"</example>
    public string Clause { get; set; } = DefaultClause;

    /// <summary>
    /// Gets or sets a value indicating whether the run is a delta synchronization. The host sets
    /// it from the <c>Delta</c> setting of the job. Defaults to <c>false</c>.
    /// </summary>
    /// <example>true</example>
    public bool Delta { get; set; }

    /// <summary>
    /// Gets or sets the number of seconds the query may run before it is cancelled; <c>0</c> waits
    /// without limit. Defaults to <c>0</c>.
    /// </summary>
    /// <example>600</example>
    public int CommandTimeoutSeconds { get; set; }

    #endregion
}
