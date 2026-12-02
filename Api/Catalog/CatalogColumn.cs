namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// A column of a table, a view or a table-valued function.
/// </summary>
public sealed class CatalogColumn
{
    #region Constants

    /// <summary>
    /// The separator that makes a column name a path into a nested object of the response.
    /// </summary>
    public const string NestingSeparator = "=>";

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogColumn"/> class.
    /// </summary>
    /// <param name="name">Name of the column in the database.</param>
    /// <param name="edmName">Name the column is exposed under.</param>
    /// <param name="type">Data type of the column.</param>
    /// <param name="isNullable">Whether the column accepts <c>NULL</c>.</param>
    /// <param name="properties">Extended properties of the column, by name.</param>
    public CatalogColumn(
        string name,
        string edmName,
        CatalogType type,
        bool isNullable,
        IReadOnlyDictionary<string, string> properties)
    {
        Name = name;
        EdmName = edmName;
        Type = type;
        IsNullable = isNullable;
        Properties = properties;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the column in the database.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the name the column is exposed under: its own name where that is a valid
    /// identifier, and otherwise that name with every other character replaced.
    /// </summary>
    public string EdmName { get; }

    /// <summary>
    /// Gets the data type of the column.
    /// </summary>
    public CatalogType Type { get; }

    /// <summary>
    /// Gets a value indicating whether the column accepts <c>NULL</c>.
    /// </summary>
    public bool IsNullable { get; }

    /// <summary>
    /// Gets the extended properties of the column, by name.
    /// </summary>
    public IReadOnlyDictionary<string, string> Properties { get; }

    /// <summary>
    /// Gets a value indicating whether the name of the column is a path into a nested object.
    /// Such a column is written to the response and takes no part in filtering, ordering or
    /// selection.
    /// </summary>
    public bool IsContent => Name.Contains(NestingSeparator, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the column can be named in a query option.
    /// </summary>
    public bool IsQueryable => !IsContent && Type.IsSupported;

    /// <summary>
    /// Gets the description of the column, or <c>null</c> when it has none.
    /// </summary>
    public string? Description => Properties.GetValueOrDefault(ExtendedProperty.Description);

    #endregion
}
