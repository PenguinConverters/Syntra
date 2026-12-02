namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// A parameter of a table-valued function or a stored procedure.
/// </summary>
public sealed class CatalogParameter
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogParameter"/> class.
    /// </summary>
    /// <param name="name">Name of the parameter without its leading <c>@</c>.</param>
    /// <param name="edmName">Name the parameter is exposed under.</param>
    /// <param name="type">Data type of the parameter.</param>
    /// <param name="isOutput">Whether the parameter returns a value.</param>
    /// <param name="isTableValued">Whether the parameter takes a table.</param>
    /// <param name="properties">Extended properties of the parameter, by name.</param>
    public CatalogParameter(
        string name,
        string edmName,
        CatalogType type,
        bool isOutput,
        bool isTableValued,
        IReadOnlyDictionary<string, string> properties)
    {
        Name = name;
        EdmName = edmName;
        Type = type;
        IsOutput = isOutput;
        IsTableValued = isTableValued;
        Properties = properties;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the parameter without its leading <c>@</c>.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the name the parameter is exposed under.
    /// </summary>
    public string EdmName { get; }

    /// <summary>
    /// Gets the data type of the parameter.
    /// </summary>
    public CatalogType Type { get; }

    /// <summary>
    /// Gets a value indicating whether the parameter returns a value.
    /// </summary>
    public bool IsOutput { get; }

    /// <summary>
    /// Gets a value indicating whether the parameter takes a table.
    /// </summary>
    public bool IsTableValued { get; }

    /// <summary>
    /// Gets the extended properties of the parameter, by name.
    /// </summary>
    public IReadOnlyDictionary<string, string> Properties { get; }

    /// <summary>
    /// Gets a value indicating whether the API can pass a value for the parameter.
    /// </summary>
    public bool IsSupported => !IsTableValued && Type.IsSupported;

    /// <summary>
    /// Gets the description of the parameter, or <c>null</c> when it has none.
    /// </summary>
    public string? Description => Properties.GetValueOrDefault(ExtendedProperty.Description);

    /// <summary>
    /// Gets a value indicating whether the parameter is declared as one a caller has to supply.
    /// </summary>
    public bool IsRequired => Properties.TryGetValue(ExtendedProperty.Required, out string? value)
        && (value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase));

    #endregion
}
