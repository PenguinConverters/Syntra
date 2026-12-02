using Microsoft.OData.Edm;
using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// The shape of a database object the API exposes, as the database catalog declares it.
/// </summary>
public sealed class CatalogObject
{
    #region Fields

    /// <summary>
    /// The prefixes a view or function name carries in front of the name of its entity.
    /// </summary>
    private static readonly string[] EntityPrefixes = ["VW_", "VA_", "VX_", "VC_", "FN_"];

    /// <summary>
    /// The columns by exposed name.
    /// </summary>
    private readonly Dictionary<string, CatalogColumn> _columnsByExposedName;

    /// <summary>
    /// The parameters by exposed name and by database name.
    /// </summary>
    private readonly Dictionary<string, CatalogParameter> _parametersByName;

    /// <summary>
    /// The entity data model the query options of a request for this object are parsed against.
    /// </summary>
    private readonly Lazy<(IEdmModel Model, IEdmStructuredType Type)> _queryModel;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogObject"/> class.
    /// </summary>
    /// <param name="schema">Name of the schema of the object.</param>
    /// <param name="name">Name of the object.</param>
    /// <param name="kind">Kind of the object.</param>
    /// <param name="modifiedOn">When the object was last altered.</param>
    /// <param name="columns">Columns of the object, in order.</param>
    /// <param name="parameters">Parameters of the object, in order.</param>
    /// <param name="primaryKey">Names of the primary key columns, in order.</param>
    /// <param name="properties">Extended properties of the object, by name.</param>
    /// <param name="defaultSchema">The schema an object name without a schema refers to.</param>
    public CatalogObject(
        string schema,
        string name,
        CatalogObjectKind kind,
        DateTime modifiedOn,
        IReadOnlyList<CatalogColumn> columns,
        IReadOnlyList<CatalogParameter> parameters,
        IReadOnlyList<string> primaryKey,
        IReadOnlyDictionary<string, string> properties,
        string defaultSchema)
    {
        Schema = schema;
        Name = name;
        Kind = kind;
        ModifiedOn = modifiedOn;
        Columns = columns;
        Parameters = parameters;
        Properties = properties;

        ExposedName = string.Equals(schema, defaultSchema, StringComparison.OrdinalIgnoreCase)
            ? name
            : schema + "." + name;
        TypeName = SqlIdentifier.ToExposedName(ExposedName);
        HttpMethod = kind == CatalogObjectKind.Procedure
            ? ProcedureMethod.Resolve(name, properties.GetValueOrDefault(ExtendedProperty.Method))
            : "GET";

        _columnsByExposedName = new Dictionary<string, CatalogColumn>(StringComparer.OrdinalIgnoreCase);

        foreach (CatalogColumn column in columns)
            _columnsByExposedName.TryAdd(column.EdmName, column);

        _parametersByName = new Dictionary<string, CatalogParameter>(StringComparer.OrdinalIgnoreCase);

        foreach (CatalogParameter parameter in parameters)
        {
            _parametersByName.TryAdd(parameter.Name, parameter);
            _parametersByName.TryAdd(parameter.EdmName, parameter);
        }

        Key = ResolveKey(primaryKey);
        _queryModel = new Lazy<(IEdmModel Model, IEdmStructuredType Type)>(() => EdmModelFactory.CreateQueryModel(this));
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the schema of the object.
    /// </summary>
    public string Schema { get; }

    /// <summary>
    /// Gets the name of the object.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the kind of the object.
    /// </summary>
    public CatalogObjectKind Kind { get; }

    /// <summary>
    /// Gets when the object was last altered.
    /// </summary>
    public DateTime ModifiedOn { get; }

    /// <summary>
    /// Gets the columns of the object, in order. A stored procedure has none.
    /// </summary>
    public IReadOnlyList<CatalogColumn> Columns { get; }

    /// <summary>
    /// Gets the parameters of the object, in order. A table or a view has none.
    /// </summary>
    public IReadOnlyList<CatalogParameter> Parameters { get; }

    /// <summary>
    /// Gets the extended properties of the object, by name.
    /// </summary>
    public IReadOnlyDictionary<string, string> Properties { get; }

    /// <summary>
    /// Gets the columns that identify a row, in order; empty when the object has no key.
    /// </summary>
    public IReadOnlyList<CatalogColumn> Key { get; }

    /// <summary>
    /// Gets the name the object is addressed by: its name, with the schema in front where the
    /// schema is not the default one.
    /// </summary>
    public string ExposedName { get; }

    /// <summary>
    /// Gets the name of the type that describes a row of the object in the entity data model.
    /// </summary>
    public string TypeName { get; }

    /// <summary>
    /// Gets the HTTP method the object answers to.
    /// </summary>
    public string HttpMethod { get; }

    /// <summary>
    /// Gets the schema-qualified name of the object, quoted for use in a statement.
    /// </summary>
    public string QuotedName => SqlIdentifier.Quote(Schema, Name);

    /// <summary>
    /// Gets a value indicating whether the object is read rather than executed.
    /// </summary>
    public bool IsReadable => Kind != CatalogObjectKind.Procedure;

    /// <summary>
    /// Gets a value indicating whether the object is a table-valued function.
    /// </summary>
    public bool IsFunction => Kind is CatalogObjectKind.InlineFunction or CatalogObjectKind.MultiStatementFunction;

    /// <summary>
    /// Gets the description of the object, or <c>null</c> when it has none.
    /// </summary>
    public string? Description => Properties.GetValueOrDefault(ExtendedProperty.Description);

    /// <summary>
    /// Gets the entity data model the query options of a request for this object are parsed
    /// against.
    /// </summary>
    internal IEdmModel QueryModel => _queryModel.Value.Model;

    /// <summary>
    /// Gets the type of a row of this object in <see cref="QueryModel"/>.
    /// </summary>
    internal IEdmStructuredType QueryType => _queryModel.Value.Type;

    #endregion

    #region Methods

    /// <summary>
    /// Finds a column by the name it is exposed under.
    /// </summary>
    /// <param name="exposedName">The exposed name, in any casing.</param>
    /// <returns>The column, or <c>null</c> when the object has none of that name.</returns>
    public CatalogColumn? FindColumn(string exposedName)
    {
        return _columnsByExposedName.GetValueOrDefault(exposedName);
    }

    /// <summary>
    /// Finds a parameter by name.
    /// </summary>
    /// <param name="name">
    /// The database name or the exposed name, in any casing, with or without a leading <c>@</c>.
    /// </param>
    /// <returns>The parameter, or <c>null</c> when the object has none of that name.</returns>
    public CatalogParameter? FindParameter(string name)
    {
        return _parametersByName.GetValueOrDefault(name.TrimStart('@'));
    }

    /// <summary>
    /// Resolves the columns that identify a row.
    /// </summary>
    /// <param name="primaryKey">Names of the primary key columns, in order.</param>
    /// <returns>
    /// The primary key columns; failing those, the columns the <see cref="ExtendedProperty.Key"/>
    /// property names; failing that, the column named after the entity followed by <c>Id</c>.
    /// Empty when none of these yields columns a page can be continued from.
    /// </returns>
    private IReadOnlyList<CatalogColumn> ResolveKey(IReadOnlyList<string> primaryKey)
    {
        if (!IsReadable)
            return [];

        IEnumerable<string> names = primaryKey;

        if (primaryKey.Count == 0 && Properties.TryGetValue(ExtendedProperty.Key, out string? declared))
            names = declared.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        else if (primaryKey.Count == 0)
            names = [GetEntityName() + "Id"];

        List<CatalogColumn> key = new List<CatalogColumn>();

        foreach (string name in names)
        {
            CatalogColumn? column = Columns.FirstOrDefault(candidate =>
                string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase));

            if (column is null || !column.IsQueryable || !column.Type.IsSortable)
                return [];

            key.Add(column);
        }

        return key;
    }

    /// <summary>
    /// Gets the name of the entity the object is named after.
    /// </summary>
    /// <returns>The name of the object without the prefix of a view or a function.</returns>
    private string GetEntityName()
    {
        foreach (string prefix in EntityPrefixes)
        {
            if (Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return Name[prefix.Length..];
        }

        return Name;
    }

    #endregion
}
