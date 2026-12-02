using Microsoft.Extensions.Primitives;
using Microsoft.OData;
using Microsoft.OData.UriParser;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// The query options of a read, parsed against the shape of the object that is read.
/// </summary>
public sealed class QueryOptions
{
    #region Fields

    /// <summary>
    /// The system query options a read accepts.
    /// </summary>
    private static readonly HashSet<string> SupportedOptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "$filter", "$orderby", "$select", "$top", "$skip", "$count", "$skiptoken", "$format"
    };

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="QueryOptions"/> class.
    /// </summary>
    /// <param name="filter">The filter, or <c>null</c> when the request states none.</param>
    /// <param name="orderBy">The columns the request orders by, in order.</param>
    /// <param name="select">The columns the request selects, or <c>null</c> for every column.</param>
    /// <param name="top">The number of rows in a page.</param>
    /// <param name="skip">The number of rows to pass over, or <c>null</c> when the request states none.</param>
    /// <param name="count">Whether the number of matching rows is requested.</param>
    /// <param name="skipToken">The continuation token, or <c>null</c> when the request carries none.</param>
    public QueryOptions(
        FilterClause? filter,
        IReadOnlyList<SortColumn> orderBy,
        IReadOnlyList<CatalogColumn>? select,
        int top,
        long? skip,
        bool count,
        string? skipToken)
    {
        Filter = filter;
        OrderBy = orderBy;
        Select = select;
        Top = top;
        Skip = skip;
        Count = count;
        SkipToken = skipToken;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the filter, or <c>null</c> when the request states none.
    /// </summary>
    public FilterClause? Filter { get; }

    /// <summary>
    /// Gets the columns the request orders by, in order.
    /// </summary>
    public IReadOnlyList<SortColumn> OrderBy { get; }

    /// <summary>
    /// Gets the columns the request selects, or <c>null</c> for every column.
    /// </summary>
    public IReadOnlyList<CatalogColumn>? Select { get; }

    /// <summary>
    /// Gets the number of rows in a page.
    /// </summary>
    public int Top { get; }

    /// <summary>
    /// Gets the number of rows to pass over, or <c>null</c> when the request states none.
    /// </summary>
    public long? Skip { get; }

    /// <summary>
    /// Gets a value indicating whether the number of matching rows is requested.
    /// </summary>
    public bool Count { get; }

    /// <summary>
    /// Gets the continuation token, or <c>null</c> when the request carries none.
    /// </summary>
    public string? SkipToken { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Parses the query options of a request.
    /// </summary>
    /// <param name="catalogObject">The object that is read.</param>
    /// <param name="query">The query string of the request.</param>
    /// <param name="settings">The API settings.</param>
    /// <returns>The parsed options.</returns>
    /// <exception cref="ApiException">
    /// An option is not supported, names something the object does not have, or holds a value
    /// outside its range.
    /// </exception>
    public static QueryOptions Parse(CatalogObject catalogObject, IQueryCollection query, ApiSettings settings)
    {
        Dictionary<string, string> options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (KeyValuePair<string, StringValues> pair in query)
        {
            if (!pair.Key.StartsWith('$'))
                continue;

            if (!SupportedOptions.Contains(pair.Key))
                throw ApiException.BadRequest($"The query option '{pair.Key}' is not supported.");

            options[pair.Key.ToLowerInvariant()] = pair.Value.ToString();
        }

        try
        {
            ODataQueryOptionParser parser = new ODataQueryOptionParser(
                catalogObject.QueryModel, catalogObject.QueryType, null, options)
            {
                Resolver = new ODataUriResolver { EnableCaseInsensitive = true }
            };

            FilterClause? filter = parser.ParseFilter();
            List<SortColumn> orderBy = ReadOrderBy(catalogObject, parser.ParseOrderBy());
            IReadOnlyList<CatalogColumn>? select = ReadSelect(catalogObject, parser.ParseSelectAndExpand());
            long top = parser.ParseTop() ?? settings.DefaultPageSize;
            long? skip = parser.ParseSkip();

            if (top < 0 || top > settings.MaxPageSize)
                throw ApiException.BadRequest($"$top has to be between 0 and {settings.MaxPageSize}.");

            if (skip < 0)
                throw ApiException.BadRequest("$skip cannot be negative.");

            return new QueryOptions(
                filter,
                orderBy,
                select,
                (int)top,
                skip,
                parser.ParseCount() ?? false,
                options.GetValueOrDefault("$skiptoken"));
        }
        catch (ODataException exception)
        {
            throw ApiException.BadRequest(exception.Message);
        }
    }

    /// <summary>
    /// Reads the ordering of a request.
    /// </summary>
    /// <param name="catalogObject">The object that is read.</param>
    /// <param name="clause">The parsed ordering, or <c>null</c> when the request states none.</param>
    /// <returns>The columns ordered by, in order.</returns>
    /// <exception cref="ApiException">An item is not a column rows can be ordered by.</exception>
    private static List<SortColumn> ReadOrderBy(CatalogObject catalogObject, OrderByClause? clause)
    {
        List<SortColumn> result = new List<SortColumn>();

        for (OrderByClause? item = clause; item is not null; item = item.ThenBy)
        {
            CatalogColumn? column = item.Expression is SingleValuePropertyAccessNode property
                ? catalogObject.FindColumn(property.Property.Name)
                : null;

            if (column is null)
                throw ApiException.BadRequest("$orderby accepts column names only.");

            if (!column.Type.IsSortable)
                throw ApiException.BadRequest($"Rows cannot be ordered by '{column.EdmName}'.");

            if (result.All(existing => existing.Column != column))
                result.Add(new SortColumn(column, item.Direction == OrderByDirection.Descending));
        }

        return result;
    }

    /// <summary>
    /// Reads the selection of a request.
    /// </summary>
    /// <param name="catalogObject">The object that is read.</param>
    /// <param name="clause">The parsed selection, or <c>null</c> when the request states none.</param>
    /// <returns>The selected columns, or <c>null</c> for every column.</returns>
    /// <exception cref="ApiException">An item is not a column of the object.</exception>
    private static IReadOnlyList<CatalogColumn>? ReadSelect(CatalogObject catalogObject, SelectExpandClause? clause)
    {
        if (clause is null || clause.AllSelected)
            return null;

        List<CatalogColumn> result = new List<CatalogColumn>();

        foreach (SelectItem item in clause.SelectedItems)
        {
            CatalogColumn? column = item is PathSelectItem { SelectedPath.FirstSegment: PropertySegment segment }
                ? catalogObject.FindColumn(segment.Property.Name)
                : null;

            if (column is null)
                throw ApiException.BadRequest("$select accepts column names only.");

            if (!result.Contains(column))
                result.Add(column);
        }

        return result;
    }

    #endregion
}
