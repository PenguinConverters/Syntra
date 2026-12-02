namespace PenguinConverters.Syntra.Consumer.SchemaDesigner;

/// <summary>
/// The settings of the schema designer. It reads the target section of a job configuration, so the
/// table name and key a job already states are used, and takes its own settings from the command
/// line of the host.
/// </summary>
public class Configuration
{
    #region Constants

    /// <summary>
    /// The dialect name that asks for a Microsoft SQL Server table definition.
    /// </summary>
    public const string DialectSqlServer = "mssql";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the name of the table or object the entities are meant for.
    /// </summary>
    public string? TableName { get; set; }

    /// <summary>
    /// Gets or sets the name of the synchronization, which names the proposal when no table name
    /// is stated.
    /// </summary>
    public string? ObjectNamespace { get; set; }

    /// <summary>
    /// Gets or sets the key columns the target section states, each with the value it is filled
    /// with; an empty value stands for the property named like the column.
    /// </summary>
    public Dictionary<string, string?>? PrimaryKeys { get; set; }

    /// <summary>
    /// Gets or sets the columns the target section states whose value is not the property named
    /// like the column.
    /// </summary>
    public Dictionary<string, StatedProperty?>? Properties { get; set; }

    /// <summary>
    /// Gets or sets the properties that identify an entity, separated by commas, as given on the
    /// command line. Takes precedence over the key of the target section.
    /// </summary>
    public string? Key { get; set; }

    /// <summary>
    /// Gets or sets the target system a table definition is written for, in addition to the
    /// report; <c>null</c> for the report alone.
    /// </summary>
    public string? Dialect { get; set; }

    /// <summary>
    /// Gets or sets the schema a table definition is written for.
    /// </summary>
    public string Schema { get; set; } = "dbo";

    /// <summary>
    /// Gets or sets the number of entities analysed before the analysis stops; zero for all.
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// Gets or sets the room, in percent, a recommended length leaves above the longest value seen.
    /// </summary>
    public int LengthMargin { get; set; } = 25;

    /// <summary>
    /// Gets or sets the number of values of each property a report shows; zero for none.
    /// </summary>
    public int Samples { get; set; } = 3;

    /// <summary>
    /// Gets or sets the number of different values of a property counted before counting stops,
    /// which bounds the memory an analysis takes.
    /// </summary>
    public int DistinctLimit { get; set; } = 1000000;

    #endregion
}
