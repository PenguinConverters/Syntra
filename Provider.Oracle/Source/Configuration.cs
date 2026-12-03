using PenguinConverters.Keyra.Settings;
using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Provider.Oracle.Source;

/// <summary>
/// Configuration settings for the Oracle source provider.
/// </summary>
public class Configuration
{
    #region Properties

    /// <summary>
    /// Gets or sets the Oracle database connection string.
    /// Uses <see cref="Secret"/> for optional Keyra encryption support.
    /// </summary>
    /// <example>{ Value: "&lt;ciphertext&gt;", Protected: true }</example>
    public Secret? ConnectionString { get; set; }

    /// <summary>
    /// Gets or sets the name of the source table or view to query.
    /// </summary>
    /// <example>HR.EMPLOYEES</example>
    public string? TableName { get; set; }

    /// <summary>
    /// Gets or sets the SQL query to execute against the Oracle database.
    /// </summary>
    /// <example>"SELECT EMPLOYEE_ID, EMAIL, LAST_NAME FROM HR.EMPLOYEES WHERE STATUS = 'A'"</example>
    public string? Query { get; set; }

    #endregion
}
