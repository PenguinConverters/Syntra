using System.Globalization;
using System.Text.RegularExpressions;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// Turns the profile of a source into a recommendation: a type for every property, a key, and what
/// in the data a reader should look at before taking either over.
/// </summary>
/// <remarks>
/// The recommendation is made for the lifetime of a table, not for the sample it was made from.
/// A whole number is never recommended below 32 bits, however small the values seen, and a length
/// leaves room above the longest value: the cost of a few spare bytes is nothing against a
/// synchronization that fails the day a larger value arrives.
/// </remarks>
public static partial class SchemaAdvisor
{
    #region Constants

    /// <summary>
    /// The length recommended for a value the designer saw nothing of.
    /// </summary>
    private const int PlaceholderLength = 256;

    /// <summary>
    /// The most digits a decimal holds.
    /// </summary>
    private const int MaxPrecision = 38;

    /// <summary>
    /// The digits a recommended decimal leaves above the largest number seen.
    /// </summary>
    private const int PrecisionHeadroom = 2;

    /// <summary>
    /// The number of different values at or below which a text property is pointed out as a
    /// possible lookup.
    /// </summary>
    private const int FewValues = 12;

    #endregion

    #region Fields

    /// <summary>
    /// The lengths a recommended text or binary length is rounded up to.
    /// </summary>
    private static readonly int[] Lengths = [16, 32, 64, 128, 256, 512, 1024, 2048, 4000, 8000];

    #endregion

    #region Methods

    /// <summary>
    /// Recommends a schema for the entities of a source.
    /// </summary>
    /// <param name="profile">What the entities looked like.</param>
    /// <param name="configuration">The settings of the designer.</param>
    /// <returns>The recommendation.</returns>
    public static TableProposal Propose(SourceProfile profile, Configuration configuration)
    {
        TableProposal proposal = new TableProposal(GetName(configuration), profile);
        Dictionary<string, ColumnProposal> byName = new Dictionary<string, ColumnProposal>(StringComparer.OrdinalIgnoreCase);

        foreach (PropertyProfile property in profile.Properties)
        {
            ColumnProposal column = ProposeColumn(property.Name, property, profile.EntityCount, configuration.LengthMargin);
            proposal.Columns.Add(column);
            byName[column.Name] = column;

            if (property.IsUnique(profile.EntityCount))
                proposal.KeyCandidates.Add(property.Name);
        }

        IReadOnlyList<StatedColumn> stated = StatedColumn.Resolve(configuration);

        foreach (StatedColumn statedColumn in stated)
        {
            if (!byName.TryGetValue(statedColumn.Name, out ColumnProposal? column))
            {
                column = ProposeStated(statedColumn, profile, configuration.LengthMargin);
                proposal.Columns.Add(column);
                byName[column.Name] = column;
            }

            if (statedColumn.IsKey)
                MarkKey(proposal, column);
        }

        if (proposal.Key.Count > 0)
        {
            proposal.KeyOrigin = string.IsNullOrWhiteSpace(configuration.Key) ? KeyOrigin.Configuration : KeyOrigin.CommandLine;
            DescribeKey(proposal);
        }
        else if (proposal.KeyCandidates.Count > 0)
        {
            ColumnProposal best = proposal.KeyCandidates
                .Select(name => byName[name])
                .OrderBy(RankCandidate)
                .ThenBy(column => column.Profile!.MaxLength)
                .First();

            MarkKey(proposal, best);
            proposal.KeyOrigin = KeyOrigin.Suggested;
        }

        return proposal;
    }

    /// <summary>
    /// Rounds a length up to the next step, after leaving room above the longest value seen.
    /// </summary>
    /// <param name="longest">The longest value seen.</param>
    /// <param name="marginPercent">The room to leave, in percent.</param>
    /// <returns>The recommended length, or <c>null</c> when the value is longer than any bounded length.</returns>
    public static int? RoundLength(int longest, int marginPercent)
    {
        long needed = (long)Math.Ceiling(Math.Max(longest, 1) * (100 + Math.Max(marginPercent, 0)) / 100.0);

        foreach (int length in Lengths)
        {
            if (needed <= length)
                return length;
        }

        return null;
    }

    /// <summary>
    /// Recommends a type for one property.
    /// </summary>
    /// <param name="name">The name of the column.</param>
    /// <param name="property">The profile of the property.</param>
    /// <param name="entityCount">The number of entities analysed.</param>
    /// <param name="marginPercent">The room a length leaves above the longest value seen.</param>
    /// <returns>The recommendation.</returns>
    private static ColumnProposal ProposeColumn(string name, PropertyProfile property, long entityCount, int marginPercent)
    {
        ColumnProposal column = new ColumnProposal(name, property);
        HashSet<ValueKind> kinds = property.Kinds.ToHashSet();
        bool typed = true;

        if (kinds.Count == 0)
        {
            column.Type = LogicalType.Text;
            column.Length = PlaceholderLength;
            column.Notes.Add("No value was seen, so the type is a placeholder.");
            typed = false;
        }
        else if (kinds.SetEquals([ValueKind.Boolean]))
        {
            column.Type = LogicalType.Boolean;
        }
        else if (kinds.SetEquals([ValueKind.Integer]))
        {
            bool beyond = property.MinNumber < int.MinValue || property.MaxNumber > int.MaxValue;
            column.Type = beyond || property.Wide > 0 ? LogicalType.Integer64 : LogicalType.Integer32;

            if (beyond)
                column.Notes.Add("A value lies outside the 32-bit range.");
            else if (property.Wide > 0)
                column.Notes.Add("The provider delivers 64-bit integers, so 64 bits are recommended although every value seen fits 32.");
        }
        else if (kinds.IsSubsetOf([ValueKind.Integer, ValueKind.Decimal]) && property.MaxIntegerDigits + property.MaxScale <= MaxPrecision)
        {
            column.Type = LogicalType.Decimal;
            column.Scale = property.MaxScale;
            column.Precision = Math.Min(MaxPrecision, Math.Max(1, property.MaxIntegerDigits + property.MaxScale + PrecisionHeadroom));
            column.Notes.Add($"Up to {property.MaxIntegerDigits} digits before and {property.MaxScale} after the decimal point were seen; the precision leaves room for {column.Precision - column.Scale - property.MaxIntegerDigits} more before it.");
        }
        else if (kinds.Contains(ValueKind.Float) && kinds.IsSubsetOf([ValueKind.Integer, ValueKind.Decimal, ValueKind.Float]))
        {
            column.Type = LogicalType.Float;
            column.Notes.Add("Binary floating point: decimal places are not exact. Choose a decimal where the values are amounts.");
        }
        else if (kinds.SetEquals([ValueKind.Date]))
        {
            column.Type = LogicalType.Date;
        }
        else if (kinds.IsSubsetOf([ValueKind.Date, ValueKind.DateTime]))
        {
            column.Type = property.AnyOffset ? LogicalType.TimestampWithOffset : LogicalType.Timestamp;
            column.Scale = property.MaxFractionDigits == 0 ? 0 : property.MaxFractionDigits <= 3 ? 3 : 7;

            if (property.AnyOffset)
                column.Notes.Add("Values state an offset from UTC other than zero; a timestamp without offset would store them converted to UTC.");
        }
        else if (kinds.SetEquals([ValueKind.Time]))
        {
            column.Type = LogicalType.Time;
        }
        else if (kinds.SetEquals([ValueKind.Guid]))
        {
            column.Type = LogicalType.Uuid;
        }
        else if (kinds.SetEquals([ValueKind.Binary]))
        {
            column.Type = LogicalType.Binary;
            column.Length = RoundLength(property.MaxBinaryLength, marginPercent);
        }
        else
        {
            column.Type = LogicalType.Text;
            column.Unicode = property.NonAscii;
            column.Length = RoundLength(property.MaxLength, marginPercent);
            typed = false;
            DescribeText(column, property, kinds);
        }

        if (typed && property.FromText == property.Values)
            column.Notes.Add($"Delivered as text; every value reads as {Describe(kinds)}.");

        column.Nullable = property.Present < entityCount || property.Nulls > 0 || (typed && property.Empties > 0);

        if (property.Present < entityCount)
            column.Notes.Add($"Absent from {entityCount - property.Present:N0} of {entityCount:N0} entities.");

        if (typed && property.Empties > 0)
            column.Notes.Add($"{property.Empties:N0} empty strings would be stored as missing values.");

        return column;
    }

    /// <summary>
    /// Says why text is recommended and what the text holds.
    /// </summary>
    /// <param name="column">The recommendation.</param>
    /// <param name="property">The profile of the property.</param>
    /// <param name="kinds">The kinds of value seen.</param>
    private static void DescribeText(ColumnProposal column, PropertyProfile property, HashSet<ValueKind> kinds)
    {
        if (kinds.Count > 1)
        {
            string mix = string.Join(", ", kinds.Select(kind => $"{kind} {property.Count(kind):N0}"));
            column.Notes.Add($"Values are of mixed kinds ({mix}), so text is recommended.");
        }

        if (kinds.Contains(ValueKind.Array) && property.MaxElements <= 1)
            column.Notes.Add("Delivered as a list that never held more than one value: stored as a JSON array, unless the source is told it is single-valued.");
        else if (kinds.Contains(ValueKind.Array))
            column.Notes.Add($"Multi-valued, up to {property.MaxElements:N0} values at once: stored as a JSON array, or better in a table of its own.");

        if (kinds.Contains(ValueKind.Json))
            column.Notes.Add("Holds JSON documents: stored as text, or split into columns or a table of its own.");

        if (column.Length is null)
            column.Notes.Add($"The longest value has {property.MaxLength:N0} characters, more than a bounded length holds.");

        if (kinds.SetEquals([ValueKind.Text]) && property.DistinctCount == 1 && property.Values >= 100)
            column.Notes.Add($"The same value in all {property.Values:N0} entities that have one.");
        else if (kinds.SetEquals([ValueKind.Text]) && property.DistinctCount is not null && property.DistinctCount <= FewValues && property.Values >= 100)
            column.Notes.Add($"Only {property.DistinctCount} different values in {property.Values:N0}: a candidate for a lookup.");
    }

    /// <summary>
    /// Names the kinds of value a typed recommendation rests on.
    /// </summary>
    /// <param name="kinds">The kinds of value seen.</param>
    /// <returns>The kinds in words.</returns>
    private static string Describe(HashSet<ValueKind> kinds)
    {
        return string.Join(" or ", kinds.Select(kind => kind switch
        {
            ValueKind.Boolean => "a boolean",
            ValueKind.Integer => "a whole number",
            ValueKind.Decimal => "a decimal number",
            ValueKind.Float => "a floating-point number",
            ValueKind.Date => "a date",
            ValueKind.DateTime => "a date and time",
            ValueKind.Guid => "a GUID",
            _ => kind.ToString().ToLowerInvariant()
        }));
    }

    /// <summary>
    /// Recommends a type for a column only the job configuration states.
    /// </summary>
    /// <param name="stated">The stated column.</param>
    /// <param name="profile">What the entities looked like.</param>
    /// <param name="marginPercent">The room a length leaves above the longest value seen.</param>
    /// <returns>The recommendation.</returns>
    private static ColumnProposal ProposeStated(StatedColumn stated, SourceProfile profile, int marginPercent)
    {
        if (stated.Property is not null && profile.Find(stated.Property) is PropertyProfile source)
        {
            ColumnProposal mapped = ProposeColumn(stated.Name, source, profile.EntityCount, marginPercent);
            mapped.Notes.Insert(0, $"Filled from the property '{source.Name}'.");
            return mapped;
        }

        ColumnProposal column = new ColumnProposal(stated.Name, null)
        {
            Type = LogicalType.Text,
            Length = PlaceholderLength,
            Nullable = true
        };

        if (stated.Constant is not null)
        {
            column.Length = RoundLength(stated.Constant.Length, marginPercent);
            column.Unicode = stated.Constant.Any(character => character > 127);
            column.Nullable = false;
            column.Notes.Add($"Always the constant '{stated.Constant}', as the job configuration states.");
        }
        else if (stated.Composed)
        {
            column.Notes.Add("Composed by the job configuration; the length is a placeholder.");
        }
        else
        {
            column.Notes.Add($"The source delivered no property '{stated.Property}'; the type is a placeholder.");
        }

        return column;
    }

    /// <summary>
    /// Makes a column part of the key and says what in the data speaks against it.
    /// </summary>
    /// <param name="proposal">The proposal the column belongs to.</param>
    /// <param name="column">The column.</param>
    private static void MarkKey(TableProposal proposal, ColumnProposal column)
    {
        long entityCount = proposal.Profile.EntityCount;

        if (!column.IsKey)
            proposal.Key.Add(column);

        column.IsKey = true;

        if (column.Profile is null)
        {
            column.Nullable = false;
            return;
        }

        long without = entityCount - column.Profile.Values;

        if (without > 0)
        {
            column.Notes.Add($"Part of the anchor, yet {without:N0} entities have no value for it.");
        }
        else
        {
            column.Nullable = false;
        }

        if (column.Type == LogicalType.Text && column.Length is null)
            column.Notes.Add("Part of the anchor, yet too long to be indexed.");
    }

    /// <summary>
    /// Says how well a stated key told the entities apart.
    /// </summary>
    /// <param name="proposal">The proposal.</param>
    private static void DescribeKey(TableProposal proposal)
    {
        SourceProfile profile = proposal.Profile;

        if (proposal.Key.All(column => column.Profile is null))
        {
            proposal.Notes.Add("The anchor is made of values the job configuration states, so the data could not be checked against it.");
        }
        else if (!profile.KeyChecked)
        {
            proposal.Notes.Add("The anchor was not checked against every entity: more different values were seen than are counted.");
        }
        else if (profile.KeyDuplicates == 0 && profile.KeyMissing == 0)
        {
            proposal.Notes.Add($"The anchor identified every one of the {profile.EntityCount:N0} entities.");
        }
        else
        {
            if (profile.KeyDuplicates > 0)
                proposal.Notes.Add($"The anchor does not identify the entities: {profile.KeyDuplicates:N0} share theirs with an earlier one.");

            if (profile.KeyMissing > 0)
                proposal.Notes.Add($"{profile.KeyMissing:N0} entities lack a value for part of the anchor.");
        }
    }

    /// <summary>
    /// Ranks a property that identified every entity as an anchor: an identifier before a number
    /// before text, and behind all of them a property whose name says the source changes it.
    /// </summary>
    /// <param name="column">The recommendation for the property.</param>
    /// <returns>The rank, lower being better.</returns>
    private static int RankCandidate(ColumnProposal column)
    {
        int byName = IdentifierName().IsMatch(column.Name) ? 0 : 1;

        if (MutableName().IsMatch(column.Name))
            byName += 10;

        int byType = column.Type switch
        {
            LogicalType.Uuid => 0,
            LogicalType.Integer32 or LogicalType.Integer64 => 2,
            LogicalType.Text => 4,
            _ => 6
        };

        return byType + byName;
    }

    /// <summary>
    /// Names the proposal after the table the job states, or after the synchronization.
    /// </summary>
    /// <param name="configuration">The settings of the designer.</param>
    /// <returns>The name.</returns>
    private static string GetName(Configuration configuration)
    {
        if (!string.IsNullOrWhiteSpace(configuration.TableName))
            return configuration.TableName.Trim();

        string name = NotNameCharacter().Replace(configuration.ObjectNamespace ?? string.Empty, string.Empty);

        return name.Length == 0 ? "Entity" : name;
    }

    /// <summary>
    /// Matches a property name that reads as an identifier.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("(^id$|id$|guid$|key$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex IdentifierName();

    /// <summary>
    /// Matches a property name that says the source changes the value: a counter, a stamp, a name,
    /// an address or a path.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("(usn|changed|modified|updated|version|stamp|count|name|mail|path|dn$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MutableName();

    /// <summary>
    /// Matches a character that does not belong in a table name.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("[^A-Za-z0-9_]")]
    private static partial Regex NotNameCharacter();

    #endregion
}
