namespace PenguinConverters.Syntra.Api.Settings;

/// <summary>
/// Settings of the surface the API exposes.
/// </summary>
public sealed class ApiSettings
{
    #region Constants

    /// <summary>
    /// Name of the configuration section these settings are read from.
    /// </summary>
    public const string SectionName = "Api";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the database schemas whose objects are exposed. The first is the one an
    /// object name without a schema refers to.
    /// </summary>
    public string[] Schemas { get; set; } = ["dbo"];

    /// <summary>
    /// Gets or sets the number of rows in a page when the request states none.
    /// </summary>
    public int DefaultPageSize { get; set; } = 100;

    /// <summary>
    /// Gets or sets the largest number of rows a page may hold.
    /// </summary>
    public int MaxPageSize { get; set; } = 1500;

    /// <summary>
    /// Gets or sets the number of seconds the shape of a database object is held before it is
    /// read from the catalog again.
    /// </summary>
    public int CatalogRefreshSeconds { get; set; } = 60;

    /// <summary>
    /// Gets or sets a value indicating whether a multi-statement table-valued function may be
    /// read. Such a function materialises its whole result before any row is returned.
    /// </summary>
    public bool AllowMultiStatementFunctions { get; set; }

    /// <summary>
    /// Gets or sets the largest response, in bytes, a procedure may produce.
    /// </summary>
    public int MaxProcedureResponseBytes { get; set; } = 32 * 1024 * 1024;

    #endregion
}
