using System.Globalization;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Output;

/// <summary>
/// Writes a proposal as a Microsoft SQL Server table definition a person takes over and adapts:
/// the table with the standard columns of a synchronized table, its internal primary key, the
/// unique constraint on the anchor, the trigger that keeps its update stamp, and the target
/// section that fills it.
/// </summary>
public static class SqlServerWriter
{
    #region Constants

    /// <summary>
    /// The assembly name of the consumer that writes to the table.
    /// </summary>
    private const string ConsumerType = "PenguinConverters.Syntra.Consumer.AzureSQL";

    /// <summary>
    /// The longest character column, in characters, that takes Unicode text with a bound.
    /// </summary>
    private const int MaxUnicodeLength = 4000;

    /// <summary>
    /// The most bytes the key of a nonclustered index holds.
    /// </summary>
    private const int MaxIndexBytes = 1700;

    #endregion

    #region Fields

    /// <summary>
    /// The suffixes of the columns every synchronized table carries, each named after its table.
    /// </summary>
    private static readonly string[] StandardSuffixes = ["Id", "Identity", "Updated", "UpdatedBy", "Inserted", "InsertedBy", "Deleted", "RowVersion"];

    #endregion

    #region Methods

    /// <summary>
    /// Writes the table definition.
    /// </summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="defaultSchema">The schema of the table when the table name states none.</param>
    /// <param name="writer">Where to write.</param>
    public static void Write(TableProposal proposal, string defaultSchema, TextWriter writer)
    {
        (string schema, string table) = SplitName(proposal.Name, defaultSchema);
        string qualified = $"{Quote(schema)}.{Quote(table)}";

        HashSet<string> standard = new HashSet<string>(StandardSuffixes.Select(suffix => table + suffix), StringComparer.OrdinalIgnoreCase);
        List<ColumnProposal> columns = proposal.Columns.Where(column => !standard.Contains(column.Name)).ToList();
        List<ColumnProposal> taken = proposal.Columns.Where(column => standard.Contains(column.Name)).ToList();

        writer.WriteLine($"-- Microsoft SQL Server definition proposed for {qualified}.");
        writer.WriteLine($"-- Derived from {proposal.Profile.EntityCount.ToString("N0", CultureInfo.InvariantCulture)} entities. Review every type and length before use.");
        writer.WriteLine($"-- {Consumer.Caveat}");

        foreach (ColumnProposal column in taken)
        {
            writer.WriteLine($"-- The property '{column.Name}' is left out: a standard column of the table has that name.");
        }

        writer.WriteLine($"-- {Quote(table + "Id")} is the internal primary key. The anchor between source and target is the");
        writer.WriteLine("-- immutable key of the source, held unique by a constraint of its own, which creates its index.");
        writer.WriteLine($"CREATE TABLE {qualified}");
        writer.WriteLine("(");
        writer.WriteLine($"\t{Quote(table + "Id")} UNIQUEIDENTIFIER NOT NULL CONSTRAINT {Quote($"DF_{table}_{table}Id")} DEFAULT NEWSEQUENTIALID(),");
        writer.WriteLine($"\t{Quote(table + "Identity")} INT IDENTITY(0, 1) NOT NULL,");
        writer.WriteLine($"\t{Quote(table + "Updated")} DATETIME2 NULL CONSTRAINT {Quote($"DF_{table}_{table}Updated")} DEFAULT SYSUTCDATETIME(),");
        writer.WriteLine($"\t{Quote(table + "UpdatedBy")} VARCHAR(200) NULL CONSTRAINT {Quote($"DF_{table}_{table}UpdatedBy")} DEFAULT SUSER_SNAME(),");
        writer.WriteLine($"\t{Quote(table + "Inserted")} DATETIME2 NULL CONSTRAINT {Quote($"DF_{table}_{table}Inserted")} DEFAULT SYSUTCDATETIME(),");
        writer.WriteLine($"\t{Quote(table + "InsertedBy")} VARCHAR(200) NULL CONSTRAINT {Quote($"DF_{table}_{table}InsertedBy")} DEFAULT SUSER_SNAME(),");
        writer.WriteLine($"\t{Quote(table + "Deleted")} DATETIME2 NULL,");
        writer.Write($"\t{Quote(table + "RowVersion")} ROWVERSION NOT NULL");

        foreach (ColumnProposal column in columns)
        {
            writer.WriteLine(",");
            writer.Write($"\t{Quote(column.Name)} {GetType(column)} {(column.Nullable ? "NULL" : "NOT NULL")}");
        }

        IReadOnlyList<ColumnProposal> key = proposal.Key.Where(column => !standard.Contains(column.Name)).ToList();
        string? anchorProblem = GetAnchorProblem(key);

        writer.WriteLine(",");
        writer.Write($"\tCONSTRAINT {Quote("PK_" + table)} PRIMARY KEY CLUSTERED ({Quote(table + "Id")} ASC)");

        if (key.Count > 0 && anchorProblem is null)
        {
            writer.WriteLine(",");
            writer.Write($"\tCONSTRAINT {GetAnchorName(table, key)} UNIQUE NONCLUSTERED ({GetAnchorColumns(key)})");
        }

        writer.WriteLine();
        writer.WriteLine(")");
        writer.WriteLine("GO");
        writer.WriteLine($"CREATE TRIGGER {Quote(schema)}.{Quote($"Trigger_{table}_{table}Updated-UPDATE")} ON {qualified} FOR UPDATE");
        writer.WriteLine("AS BEGIN SET NOCOUNT ON; IF NOT EXISTS (SELECT 1 FROM Inserted) RETURN;");
        writer.WriteLine($"\tUPDATE DST SET DST.{Quote(table + "Updated")} = SYSUTCDATETIME(), DST.{Quote(table + "UpdatedBy")} = SUSER_SNAME()");
        writer.WriteLine($"\tFROM {qualified} DST JOIN Inserted SRC ON SRC.{Quote(table + "Id")} = DST.{Quote(table + "Id")} END");
        writer.WriteLine("GO");

        if (key.Count == 0)
        {
            writer.WriteLine("-- No anchor is known, so no unique constraint is proposed. The consumer needs the immutable key of the");
            writer.WriteLine("-- source as its anchor, unique on the table. State it with --key.");
        }
        else if (anchorProblem is not null)
        {
            writer.WriteLine($"-- The anchor is too long for an index ({anchorProblem}, {MaxIndexBytes} bytes allowed): shorten its columns, then run");
            writer.WriteLine($"-- ALTER TABLE {qualified} ADD CONSTRAINT {GetAnchorName(table, key)} UNIQUE NONCLUSTERED ({GetAnchorColumns(key)})");
        }

        WriteTargetSection(writer, table, proposal, key, columns);
    }

    /// <summary>
    /// Renders the SQL Server type of a column.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>The type declaration.</returns>
    public static string GetType(ColumnProposal column)
    {
        string length = column.Length is null ? "MAX" : column.Length.Value.ToString(CultureInfo.InvariantCulture);

        return column.Type switch
        {
            LogicalType.Boolean => "BIT",
            LogicalType.Integer32 => "INT",
            LogicalType.Integer64 => "BIGINT",
            LogicalType.Decimal => $"DECIMAL({column.Precision}, {column.Scale})",
            LogicalType.Float => "FLOAT",
            LogicalType.Date => "DATE",
            LogicalType.Timestamp => $"DATETIME2({column.Scale})",
            LogicalType.TimestampWithOffset => $"DATETIMEOFFSET({column.Scale})",
            LogicalType.Time => "TIME(7)",
            LogicalType.Uuid => "UNIQUEIDENTIFIER",
            LogicalType.Binary => $"VARBINARY({length})",
            _ => column.Unicode
                ? $"NVARCHAR({(column.Length is null || column.Length > MaxUnicodeLength ? "MAX" : length)})"
                : $"VARCHAR({length})"
        };
    }

    /// <summary>
    /// Says why the anchor cannot carry a unique constraint, whose index bounds the size of its key.
    /// </summary>
    /// <param name="key">The columns of the anchor.</param>
    /// <returns>The reason, or <c>null</c> when the anchor fits an index.</returns>
    private static string? GetAnchorProblem(IReadOnlyList<ColumnProposal> key)
    {
        int bytes = 0;

        foreach (ColumnProposal column in key)
        {
            int? size = GetIndexBytes(column);

            if (size is null)
                return "a column without a bound";

            bytes += size.Value;
        }

        return bytes > MaxIndexBytes ? bytes + " bytes" : null;
    }

    /// <summary>
    /// Names the unique constraint on the anchor.
    /// </summary>
    /// <param name="table">The name of the table.</param>
    /// <param name="key">The columns of the anchor.</param>
    /// <returns>The quoted constraint name.</returns>
    private static string GetAnchorName(string table, IReadOnlyList<ColumnProposal> key)
    {
        return Quote($"UQ_{table}_{string.Join("_", key.Select(column => column.Name))}");
    }

    /// <summary>
    /// Lists the columns of the anchor for a constraint.
    /// </summary>
    /// <param name="key">The columns of the anchor.</param>
    /// <returns>The quoted columns, in the order the anchor was stated.</returns>
    private static string GetAnchorColumns(IReadOnlyList<ColumnProposal> key)
    {
        return string.Join(", ", key.Select(column => $"{Quote(column.Name)} ASC"));
    }
    /// <summary>
    /// Writes the target section that fills the table, as a comment.
    /// </summary>
    /// <param name="writer">Where to write.</param>
    /// <param name="table">The name of the table.</param>
    /// <param name="proposal">The proposal.</param>
    /// <param name="key">The columns of the key.</param>
    /// <param name="columns">The columns of the table that hold data.</param>
    private static void WriteTargetSection(TextWriter writer, string table, TableProposal proposal, IReadOnlyList<ColumnProposal> key, List<ColumnProposal> columns)
    {
        List<ColumnProposal> prefixed = columns
            .Where(column => column.Name.StartsWith(table, StringComparison.OrdinalIgnoreCase) && !key.Contains(column))
            .ToList();

        writer.WriteLine("/*");
        writer.WriteLine("Target section of the job configuration that fills this table:");
        writer.WriteLine();
        writer.WriteLine("target:");
        writer.WriteLine($"  type: \"{ConsumerType}\"");
        writer.WriteLine($"  tableName: \"{table}\"");
        writer.WriteLine("  connectionString:");
        writer.WriteLine("    value: \"<connection string>\"");
        writer.WriteLine("    protected: false");
        writer.WriteLine("  primaryKeys:");

        if (key.Count == 0)
            writer.WriteLine("    <key column>:");

        foreach (ColumnProposal column in key)
        {
            writer.WriteLine($"    {QuoteYaml(column.Name)}:");
        }

        writer.WriteLine("  hasDeletedColumn: true");
        writer.WriteLine($"  deletedColumnName: \"{table}Deleted\"");

        if (prefixed.Count > 0)
        {
            writer.WriteLine("  properties:");

            foreach (ColumnProposal column in prefixed)
            {
                writer.WriteLine($"    {QuoteYaml(column.Name)}:");
            }

            writer.WriteLine();
            writer.WriteLine($"The columns under 'properties' start with the table name. The consumer leaves such columns to the");
            writer.WriteLine("database unless they are stated, so they are stated here.");
        }

        if (proposal.KeyOrigin == KeyOrigin.Suggested)
        {
            writer.WriteLine();
            writer.WriteLine("The anchor under 'primaryKeys' is a suggestion drawn from the data. Confirm that the source never");
            writer.WriteLine("changes it, or state another with --key.");
        }

        writer.WriteLine("*/");
    }

    /// <summary>
    /// Gets the bytes a column takes in an index key.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>The bytes, or <c>null</c> for a column without a bound.</returns>
    private static int? GetIndexBytes(ColumnProposal column)
    {
        return column.Type switch
        {
            LogicalType.Boolean => 1,
            LogicalType.Integer32 => 4,
            LogicalType.Integer64 or LogicalType.Float or LogicalType.Timestamp => 8,
            LogicalType.Decimal => 17,
            LogicalType.Date => 3,
            LogicalType.TimestampWithOffset => 10,
            LogicalType.Time => 5,
            LogicalType.Uuid => 16,
            LogicalType.Text when column.Unicode => column.Length is null || column.Length > MaxUnicodeLength ? null : column.Length * 2,
            _ => column.Length
        };
    }

    /// <summary>
    /// Splits a table name into schema and table.
    /// </summary>
    /// <param name="name">The name, with or without a schema and brackets.</param>
    /// <param name="defaultSchema">The schema when the name states none.</param>
    /// <returns>The schema and the table, without brackets.</returns>
    private static (string Schema, string Table) SplitName(string name, string defaultSchema)
    {
        string[] parts = name.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => part.Trim('[', ']'))
            .ToArray();

        return parts.Length switch
        {
            0 => (defaultSchema, "Entity"),
            1 => (defaultSchema, parts[0]),
            _ => (parts[^2], parts[^1])
        };
    }

    /// <summary>
    /// Quotes an identifier.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <returns>The identifier in brackets.</returns>
    private static string Quote(string identifier)
    {
        return "[" + identifier.Replace("]", "]]", StringComparison.Ordinal) + "]";
    }

    /// <summary>
    /// Quotes a YAML key where its characters need it.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <returns>The key, in double quotes unless it is made of letters, digits, hyphens and underscores.</returns>
    private static string QuoteYaml(string key)
    {
        bool plain = key.Length > 0 && key.All(character => char.IsAsciiLetterOrDigit(character) || character == '_' || character == '-');

        return plain ? key : "\"" + key.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";
    }

    #endregion
}
