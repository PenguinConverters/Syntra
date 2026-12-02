using System.Globalization;
using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// Collects the parameters of a statement while it is composed and names them.
/// </summary>
public sealed class SqlParameterList
{
    #region Fields

    /// <summary>
    /// The parameters added so far.
    /// </summary>
    private readonly List<SqlParameter> _parameters = new List<SqlParameter>();

    #endregion

    #region Properties

    /// <summary>
    /// Gets the parameters added so far, in order.
    /// </summary>
    public IReadOnlyList<SqlParameter> Parameters => _parameters;

    #endregion

    #region Methods

    /// <summary>
    /// Adds a parameter of a declared type.
    /// </summary>
    /// <param name="type">The declared type.</param>
    /// <param name="value">The value, already of that type.</param>
    /// <returns>The name of the parameter, for use in the statement.</returns>
    public string Add(CatalogType type, object? value)
    {
        string name = "@p" + _parameters.Count.ToString(CultureInfo.InvariantCulture);
        _parameters.Add(SqlValueConverter.CreateParameter(name, type, value));
        return name;
    }

    /// <summary>
    /// Adds a whole-number parameter.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The name of the parameter, for use in the statement.</returns>
    public string Add(long value)
    {
        string name = "@p" + _parameters.Count.ToString(CultureInfo.InvariantCulture);
        _parameters.Add(new SqlParameter(name, System.Data.SqlDbType.BigInt) { Value = value });
        return name;
    }

    #endregion
}
