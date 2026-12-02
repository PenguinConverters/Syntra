using System.Globalization;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Output;

/// <summary>
/// Writes a proposal as a report for a person: what the source delivered, property by property,
/// and the type recommended for each, named without reference to any target system.
/// </summary>
public static class ReportWriter
{
    #region Constants

    /// <summary>
    /// The widest a property name is printed before the columns after it shift.
    /// </summary>
    private const int MaxNameWidth = 40;

    #endregion

    #region Methods

    /// <summary>
    /// Writes the report.
    /// </summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="writer">Where to write.</param>
    public static void Write(TableProposal proposal, TextWriter writer)
    {
        SourceProfile profile = proposal.Profile;
        string title = $"Schema proposal: {proposal.Name}";

        writer.WriteLine(title);
        writer.WriteLine(new string('=', title.Length));
        writer.WriteLine($"Entities analysed : {profile.EntityCount.ToString("N0", CultureInfo.InvariantCulture)}");

        if (profile.DeletedCount > 0)
            writer.WriteLine($"Deleted, skipped  : {profile.DeletedCount.ToString("N0", CultureInfo.InvariantCulture)}");

        writer.WriteLine($"Properties        : {profile.Properties.Count}");
        writer.WriteLine($"Anchor            : {DescribeKey(proposal)}");

        List<string> others = proposal.KeyCandidates
            .Where(name => !proposal.Key.Any(column => string.Equals(column.Name, name, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (others.Count > 0)
            writer.WriteLine($"Also unique       : {string.Join(", ", others)}");

        foreach (string note in proposal.Notes)
        {
            writer.WriteLine($"Note              : {note}");
        }

        writer.WriteLine();

        if (proposal.Columns.Count == 0)
        {
            writer.WriteLine("The source delivered no entity, so there is nothing to recommend.");
            return;
        }

        string[][] rows = proposal.Columns.Select(column => Describe(column, profile.EntityCount)).ToArray();
        string[] headers = ["Property", "Filled", "Kinds seen", "Length", "Range", "Recommended"];
        int[] widths = new int[headers.Length];

        for (int index = 0; index < headers.Length; index++)
        {
            widths[index] = Math.Max(headers[index].Length, rows.Max(row => row[index].Length));
        }

        widths[0] = Math.Min(widths[0], MaxNameWidth);

        WriteRow(writer, headers, widths);
        WriteRow(writer, widths.Select(width => new string('-', width)).ToArray(), widths);

        for (int index = 0; index < rows.Length; index++)
        {
            ColumnProposal column = proposal.Columns[index];
            WriteRow(writer, rows[index], widths);

            foreach (string note in column.Notes)
            {
                writer.WriteLine($"    - {note}");
            }

            if (column.Profile is not null && column.Profile.Samples.Count > 0)
                writer.WriteLine($"    e.g. {string.Join(" | ", column.Profile.Samples)}");
        }

        writer.WriteLine();
        writer.WriteLine("* part of the anchor: the key of the source that ties an entity to its row in the target. It has to");
        writer.WriteLine("  be immutable in the source and is indexed in the target. Being unique in this data does not show");
        writer.WriteLine("  that a property never changes, so a suggested anchor needs confirming.");
        writer.WriteLine("  'Filled' is the share of entities with a value. Kinds are judged by content:");
        writer.WriteLine("  text holding a date counts as a date. Plain 'text' means only ASCII characters were seen so far;");
        writer.WriteLine("  choose unicode text where names or free text may arrive. Recommendations leave room above what");
        writer.WriteLine("  was seen; review them against what the source may deliver later.");
    }

    /// <summary>
    /// Says which key the proposal uses and where it comes from.
    /// </summary>
    /// <param name="proposal">The proposal.</param>
    /// <returns>The key in words.</returns>
    private static string DescribeKey(TableProposal proposal)
    {
        string names = string.Join(" + ", proposal.Key.Select(column => column.Name));

        return proposal.KeyOrigin switch
        {
            KeyOrigin.CommandLine => $"{names} (given on the command line)",
            KeyOrigin.Configuration => $"{names} (stated by the job configuration)",
            KeyOrigin.Suggested => $"{names} (suggested: none was stated, and this property identified every entity; confirm the source never changes it)",
            _ => "none stated, and no single property identified every entity; state one with --key"
        };
    }

    /// <summary>
    /// Describes one column as the cells of a report row.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <param name="entityCount">The number of entities analysed.</param>
    /// <returns>The cells.</returns>
    private static string[] Describe(ColumnProposal column, long entityCount)
    {
        PropertyProfile? profile = column.Profile;
        string name = column.IsKey ? column.Name + " *" : column.Name;
        string recommended = $"{column.Describe()}, {(column.Nullable ? "optional" : "required")}";

        if (profile is null)
            return [name, "-", "stated", "-", "-", recommended];

        string filled = DescribeShare(profile.Values, entityCount);

        IReadOnlyList<ValueKind> kinds = profile.Kinds;

        string seen = kinds.Count switch
        {
            0 => "none",
            1 => kinds[0].ToString(),
            _ => string.Join(", ", kinds
                .OrderByDescending(kind => profile.Count(kind))
                .Select(kind => $"{kind} {(100.0 * profile.Count(kind) / profile.Values).ToString("0.#", CultureInfo.InvariantCulture)}%"))
        };

        string length = profile.MinLength is null
            ? "-"
            : profile.MinLength == profile.MaxLength
                ? profile.MaxLength.ToString(CultureInfo.InvariantCulture)
                : $"{profile.MinLength}-{profile.MaxLength}";

        return [name, filled, seen, length, DescribeRange(profile), recommended];
    }

    /// <summary>
    /// Writes a share as a percentage that reads 100 or 0 only when it is exactly that.
    /// </summary>
    /// <param name="part">The number of entities with a value.</param>
    /// <param name="whole">The number of entities analysed.</param>
    /// <returns>The percentage.</returns>
    private static string DescribeShare(long part, long whole)
    {
        if (whole == 0)
            return "-";

        if (part == whole)
            return "100%";

        if (part == 0)
            return "0%";

        double share = Math.Floor(1000.0 * part / whole) / 10;

        return share < 0.1 ? "<0.1%" : share.ToString("0.0", CultureInfo.InvariantCulture) + "%";
    }

    /// <summary>
    /// Describes the span of the values of a property.
    /// </summary>
    /// <param name="profile">The profile of the property.</param>
    /// <returns>The smallest and largest value, or what else bounds the property.</returns>
    private static string DescribeRange(PropertyProfile profile)
    {
        if (profile.MinInstant is not null && profile.MaxInstant is not null)
        {
            string format = profile.Count(ValueKind.DateTime) > 0 ? "yyyy-MM-dd HH:mm" : "yyyy-MM-dd";

            return $"{profile.MinInstant.Value.ToString(format, CultureInfo.InvariantCulture)} .. {profile.MaxInstant.Value.ToString(format, CultureInfo.InvariantCulture)}";
        }

        if (profile.MinReal is not null && profile.MaxReal is not null)
        {
            double low = Math.Min(profile.MinReal.Value, (double)(profile.MinNumber ?? decimal.MaxValue));
            double high = Math.Max(profile.MaxReal.Value, (double)(profile.MaxNumber ?? decimal.MinValue));

            return $"{low.ToString("R", CultureInfo.InvariantCulture)} .. {high.ToString("R", CultureInfo.InvariantCulture)}";
        }

        if (profile.MinNumber is not null && profile.MaxNumber is not null)
            return $"{profile.MinNumber.Value.ToString(CultureInfo.InvariantCulture)} .. {profile.MaxNumber.Value.ToString(CultureInfo.InvariantCulture)}";

        if (profile.MaxBinaryLength > 0)
            return $"up to {profile.MaxBinaryLength.ToString("N0", CultureInfo.InvariantCulture)} bytes";

        if (profile.MaxElements > 0)
            return profile.MaxElements == 1 ? "1 value at most" : $"up to {profile.MaxElements.ToString("N0", CultureInfo.InvariantCulture)} values";

        if (profile.DistinctCount is not null && profile.Values > 0)
            return $"{profile.DistinctCount.Value.ToString("N0", CultureInfo.InvariantCulture)} distinct";

        return "-";
    }

    /// <summary>
    /// Writes the cells of one row, padded to the column widths.
    /// </summary>
    /// <param name="writer">Where to write.</param>
    /// <param name="cells">The cells.</param>
    /// <param name="widths">The width of each column.</param>
    private static void WriteRow(TextWriter writer, string[] cells, int[] widths)
    {
        for (int index = 0; index < cells.Length; index++)
        {
            bool last = index == cells.Length - 1;
            writer.Write(last ? cells[index] : cells[index].PadRight(widths[index]) + "  ");
        }

        writer.WriteLine();
    }

    #endregion
}
