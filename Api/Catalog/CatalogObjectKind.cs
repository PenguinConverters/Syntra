namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// The kinds of database object the API exposes.
/// </summary>
public enum CatalogObjectKind
{
    /// <summary>
    /// A table.
    /// </summary>
    Table,

    /// <summary>
    /// A view.
    /// </summary>
    View,

    /// <summary>
    /// An inline table-valued function, which the optimiser merges into the statement reading it.
    /// </summary>
    InlineFunction,

    /// <summary>
    /// A multi-statement table-valued function, which materialises its result before it is read.
    /// </summary>
    MultiStatementFunction,

    /// <summary>
    /// A stored procedure.
    /// </summary>
    Procedure
}
