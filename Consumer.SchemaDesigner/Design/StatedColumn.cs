using System.Text.RegularExpressions;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// A column a job configuration or the command line states, resolved to where its value comes from.
/// </summary>
public partial class StatedColumn
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="StatedColumn"/> class.
    /// </summary>
    /// <param name="name">The name of the column.</param>
    /// <param name="value">The value the column is stated to be filled with; empty for the property named like the column.</param>
    /// <param name="isKey">Whether the column is part of the key.</param>
    public StatedColumn(string name, string? value, bool isKey)
    {
        Name = name;
        IsKey = isKey;

        if (string.IsNullOrEmpty(value))
        {
            Property = name;
            return;
        }

        Match single = SinglePlaceholder().Match(value);

        if (single.Success && !single.Groups["name"].Value.Contains(':'))
        {
            Property = single.Groups["name"].Value.Trim();
        }
        else if (value.Contains("<%", StringComparison.Ordinal))
        {
            Composed = true;
        }
        else
        {
            Constant = value;
        }
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the column.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets a value indicating whether the column is part of the key.
    /// </summary>
    public bool IsKey { get; }

    /// <summary>
    /// Gets the property the column takes its value from, or <c>null</c> when the value is a
    /// constant or composed.
    /// </summary>
    public string? Property { get; }

    /// <summary>
    /// Gets the constant the column is filled with, or <c>null</c>.
    /// </summary>
    public string? Constant { get; }

    /// <summary>
    /// Gets a value indicating whether the value is composed of placeholders and text, or taken
    /// from the job rather than from the entity.
    /// </summary>
    public bool Composed { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Resolves the columns a configuration states.
    /// </summary>
    /// <param name="configuration">The settings of the designer.</param>
    /// <returns>
    /// The stated columns. A key given on the command line replaces the key of the target section,
    /// whose columns are then stated without being part of a key.
    /// </returns>
    public static IReadOnlyList<StatedColumn> Resolve(Configuration configuration)
    {
        Dictionary<string, (string? Value, bool IsKey)> stated = new Dictionary<string, (string? Value, bool IsKey)>(StringComparer.OrdinalIgnoreCase);
        List<string> order = new List<string>();

        string[] commandLineKey = (configuration.Key ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (KeyValuePair<string, StatedProperty?> property in configuration.Properties ?? [])
        {
            stated[property.Key] = (property.Value?.Value, commandLineKey.Length == 0 && property.Value?.PrimaryKey == true);
            order.Add(property.Key);
        }

        foreach (KeyValuePair<string, string?> key in configuration.PrimaryKeys ?? [])
        {
            string? value = string.IsNullOrEmpty(key.Value) && stated.TryGetValue(key.Key, out (string? Value, bool IsKey) existing)
                ? existing.Value
                : key.Value;

            if (!stated.ContainsKey(key.Key))
                order.Add(key.Key);

            stated[key.Key] = (value, commandLineKey.Length == 0);
        }

        foreach (string name in commandLineKey)
        {
            if (!stated.TryGetValue(name, out (string? Value, bool IsKey) existing))
                order.Add(name);

            stated[name] = (existing.Value, true);
        }

        return order.Select(name => new StatedColumn(name, stated[name].Value, stated[name].IsKey)).ToList();
    }

    /// <summary>
    /// Matches a value that is exactly one placeholder.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"^\s*<%(?<name>[^%]+)%>\s*$")]
    private static partial Regex SinglePlaceholder();

    #endregion
}
