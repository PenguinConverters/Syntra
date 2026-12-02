namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// Names of the extended properties that describe a database object to the API.
/// </summary>
public static class ExtendedProperty
{
    #region Constants

    /// <summary>
    /// Description of an object, a column or a parameter.
    /// </summary>
    public const string Description = "MS_Description";

    /// <summary>
    /// Name an object, a column or a parameter is shown under.
    /// </summary>
    public const string DisplayName = "Syntra.DisplayName";

    /// <summary>
    /// Regular expression a value of a column or a parameter has to match.
    /// </summary>
    public const string Pattern = "Syntra.Pattern";

    /// <summary>
    /// Comma-separated names of the columns that identify a row of a view or a function.
    /// </summary>
    public const string Key = "Syntra.Key";

    /// <summary>
    /// HTTP method a stored procedure answers to.
    /// </summary>
    public const string Method = "Syntra.Method";

    /// <summary>
    /// States, with <c>1</c> or <c>true</c>, that a parameter has to be supplied.
    /// </summary>
    public const string Required = "Syntra.Required";

    #endregion
}
