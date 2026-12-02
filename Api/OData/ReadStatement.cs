using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// A composed read: the statement, its parameters, and what is needed to turn its result into a
/// page and the links to the neighbouring pages.
/// </summary>
public sealed class ReadStatement
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ReadStatement"/> class.
    /// </summary>
    /// <param name="text">The statement text.</param>
    /// <param name="parameters">The parameters of the statement.</param>
    /// <param name="columns">The selected columns, in the order of the result.</param>
    /// <param name="visibleCount">Number of leading columns that are written to the response.</param>
    /// <param name="sort">The ordering the statement applies.</param>
    /// <param name="sortOrdinals">Position in the result of each ordering column.</param>
    /// <param name="hasCount">Whether a first result holding the number of matching rows precedes the rows.</param>
    /// <param name="seek">Whether the page continues from a row rather than from a number of rows.</param>
    /// <param name="backward">Whether the page lies before its position.</param>
    /// <param name="pageSize">Number of rows in a page.</param>
    /// <param name="skip">Number of rows passed over.</param>
    /// <param name="isSingle">Whether the statement reads one row by its key.</param>
    public ReadStatement(
        string text,
        IReadOnlyList<SqlParameter> parameters,
        IReadOnlyList<CatalogColumn> columns,
        int visibleCount,
        IReadOnlyList<SortColumn> sort,
        IReadOnlyList<int> sortOrdinals,
        bool hasCount,
        bool seek,
        bool backward,
        int pageSize,
        long skip,
        bool isSingle)
    {
        Text = text;
        Parameters = parameters;
        Columns = columns;
        VisibleCount = visibleCount;
        Sort = sort;
        SortOrdinals = sortOrdinals;
        HasCount = hasCount;
        Seek = seek;
        Backward = backward;
        PageSize = pageSize;
        Skip = skip;
        IsSingle = isSingle;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the statement text.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// Gets the parameters of the statement.
    /// </summary>
    public IReadOnlyList<SqlParameter> Parameters { get; }

    /// <summary>
    /// Gets the selected columns, in the order of the result.
    /// </summary>
    public IReadOnlyList<CatalogColumn> Columns { get; }

    /// <summary>
    /// Gets the number of leading columns that are written to the response. The columns after
    /// them are selected only to continue a page.
    /// </summary>
    public int VisibleCount { get; }

    /// <summary>
    /// Gets the ordering the statement applies.
    /// </summary>
    public IReadOnlyList<SortColumn> Sort { get; }

    /// <summary>
    /// Gets the position in the result of each ordering column.
    /// </summary>
    public IReadOnlyList<int> SortOrdinals { get; }

    /// <summary>
    /// Gets a value indicating whether a first result holding the number of matching rows
    /// precedes the rows.
    /// </summary>
    public bool HasCount { get; }

    /// <summary>
    /// Gets a value indicating whether the page continues from a row rather than from a number
    /// of rows.
    /// </summary>
    public bool Seek { get; }

    /// <summary>
    /// Gets a value indicating whether the page lies before its position. The last column of
    /// the result then numbers the rows from the position outwards.
    /// </summary>
    public bool Backward { get; }

    /// <summary>
    /// Gets the number of rows in a page. The statement reads one row more, to learn whether a
    /// further page exists.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Gets the number of rows passed over.
    /// </summary>
    public long Skip { get; }

    /// <summary>
    /// Gets a value indicating whether the statement reads one row by its key.
    /// </summary>
    public bool IsSingle { get; }

    #endregion
}
