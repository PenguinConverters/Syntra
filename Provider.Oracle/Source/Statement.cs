using PenguinConverters.Syntra.Core.Mapping;
using PenguinConverters.Syntra.Core.Source;

namespace PenguinConverters.Syntra.Provider.Oracle.Source;

/// <summary>
/// The query a run sends to Oracle: the columns asked for, the table of the configuration and the
/// condition that scopes the rows, with the offset of the previous run as a bind variable.
/// </summary>
internal sealed class Statement
{
    #region Constants

    /// <summary>
    /// The name of the bind variable holding the offset of the previous run.
    /// </summary>
    public const string MetadataParameter = "metadata";

    /// <summary>
    /// The placeholder of <see cref="Configuration.Clause"/> standing for the name of the offset
    /// column as configured, without quotes.
    /// </summary>
    public const string OffsetColumnPlaceholder = "OffsetColumn";

    /// <summary>
    /// The placeholder of <see cref="Configuration.Clause"/> standing for the offset bind variable.
    /// </summary>
    public const string MetadataPlaceholder = "Metadata";

    /// <summary>
    /// The projection that selects every column.
    /// </summary>
    private const string AllColumns = "*";

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Statement"/> class.
    /// </summary>
    /// <param name="text">The SQL text.</param>
    /// <param name="bindsMetadata">Whether the text refers to the offset bind variable.</param>
    private Statement(string text, bool bindsMetadata)
    {
        Text = text;
        BindsMetadata = bindsMetadata;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the SQL text.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// Gets a value indicating whether the text refers to the bind variable
    /// <c>:</c><see cref="MetadataParameter"/>, which the command then has to bind.
    /// </summary>
    public bool BindsMetadata { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Builds the query of a run.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="properties">
    /// The properties asked for. Names of a scope such as <c>Source:TableName</c> are not columns
    /// and are left out; <see cref="PropertySelection.All"/>, or no column at all, selects every
    /// column. The offset and deleted columns are always selected.
    /// </param>
    /// <param name="hasOffset">
    /// Whether an offset of a previous run is known, so a delta run can read only what is above it.
    /// </param>
    /// <returns>The statement.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when no table is configured, when a column name cannot be quoted, or when the clause
    /// carries a placeholder that is not known or refers to an offset column that is not configured.
    /// </exception>
    public static Statement Build(Configuration configuration, IEnumerable<string> properties, bool hasOffset)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(properties);

        if (string.IsNullOrWhiteSpace(configuration.TableName))
        {
            throw new InvalidOperationException("The Oracle provider requires a TableName.");
        }

        string projection = Project(configuration, properties);
        bool bindsMetadata = false;
        string clause = Template.Render(
            string.IsNullOrWhiteSpace(configuration.Clause) ? Configuration.DefaultClause : configuration.Clause.Trim(),
            name => Resolve(configuration, name, ref bindsMetadata));

        string condition = $"({clause})";

        if (!bindsMetadata && configuration.Delta && hasOffset && !string.IsNullOrWhiteSpace(configuration.OffsetColumn))
        {
            condition = $"""
                {condition}
                    AND {Quote(configuration.OffsetColumn)} > :{MetadataParameter}
                """;
            bindsMetadata = true;
        }

        string text = $"""
            SELECT
                {projection}
            FROM
                {configuration.TableName.Trim()}
            WHERE
                {condition}
            """;

        return new Statement(text.ReplaceLineEndings("\n"), bindsMetadata);
    }

    /// <summary>
    /// Quotes a column name as an Oracle identifier, which keeps its case as written.
    /// </summary>
    /// <param name="name">The column name.</param>
    /// <returns>The quoted name.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the name is empty or holds a character a quoted identifier cannot hold.
    /// </exception>
    public static string Quote(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Contains('"', StringComparison.Ordinal) || name.Contains('\0', StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"'{name}' is not a column name Oracle can quote.");
        }

        return string.Concat("\"", name, "\"");
    }

    /// <summary>
    /// Returns the projection of the query: the quoted columns asked for with the offset and
    /// deleted columns, or every column.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="properties">The properties asked for.</param>
    /// <returns>The projection, one column per line.</returns>
    private static string Project(Configuration configuration, IEnumerable<string> properties)
    {
        List<string> columns = [];

        foreach (string name in properties)
        {
            if (string.Equals(name, PropertySelection.All, StringComparison.Ordinal))
            {
                return AllColumns;
            }

            if (!string.IsNullOrWhiteSpace(name) && !Template.IsScoped(name) && !Template.IsFunction(name) && !columns.Contains(name, StringComparer.Ordinal))
            {
                columns.Add(name);
            }
        }

        if (columns.Count == 0)
        {
            return AllColumns;
        }

        foreach (string? name in new[] { configuration.OffsetColumn, configuration.DeletedColumn })
        {
            if (!string.IsNullOrWhiteSpace(name) && !columns.Contains(name, StringComparer.Ordinal))
            {
                columns.Add(name);
            }
        }

        return string.Join(",\n    ", columns.Select(Quote));
    }

    /// <summary>
    /// Returns what a placeholder of the clause stands for.
    /// </summary>
    /// <param name="configuration">The provider configuration.</param>
    /// <param name="name">The placeholder name.</param>
    /// <param name="bindsMetadata">Set when the placeholder is the offset bind variable.</param>
    /// <returns>The text the placeholder is replaced with.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the placeholder is not known, or names the offset column that is not configured.
    /// </exception>
    private static string Resolve(Configuration configuration, string name, ref bool bindsMetadata)
    {
        if (string.Equals(name, OffsetColumnPlaceholder, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(configuration.OffsetColumn))
            {
                throw new InvalidOperationException(
                    $"The clause refers to {Template.Prefix}{OffsetColumnPlaceholder}{Template.Suffix}, but no OffsetColumn is configured.");
            }

            Quote(configuration.OffsetColumn);

            return configuration.OffsetColumn;
        }

        if (string.Equals(name, MetadataPlaceholder, StringComparison.OrdinalIgnoreCase))
        {
            bindsMetadata = true;
            return $":{MetadataParameter}";
        }

        throw new InvalidOperationException(
            $"The clause refers to {Template.Prefix}{name}{Template.Suffix}; only {Template.Prefix}{OffsetColumnPlaceholder}{Template.Suffix} and {Template.Prefix}{MetadataPlaceholder}{Template.Suffix} are known.");
    }

    #endregion
}
