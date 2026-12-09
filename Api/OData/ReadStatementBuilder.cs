using Microsoft.Extensions.Primitives;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// Composes the statement of a read. The statement is one parameterised <c>SELECT</c> over the
/// table, view or table-valued function: names come from the catalog and are quoted, values are
/// parameters of the type of the column or parameter they belong to.
/// </summary>
public static class ReadStatementBuilder
{
    #region Constants

    /// <summary>
    /// Alias of the object that is read.
    /// </summary>
    public const string SourceAlias = "SRC";

    /// <summary>
    /// Alias of the page read in reverse before it is put back in order.
    /// </summary>
    public const string PageAlias = "PAGE";

    /// <summary>
    /// Name of the column that numbers the rows of a page read in reverse.
    /// </summary>
    public const string RowNumberColumn = "__S1Row";

    /// <summary>
    /// Name of the variable that holds the lowest row version a transaction still open has
    /// taken. A read that orders or filters by a row version returns only rows below it.
    /// </summary>
    public const string CommittedBoundVariable = "@S1Committed";

    #endregion

    #region Methods

    /// <summary>
    /// Composes the statement of a read.
    /// </summary>
    /// <param name="catalogObject">The table, view or table-valued function that is read.</param>
    /// <param name="path">The parsed address of the request.</param>
    /// <param name="query">The query string of the request.</param>
    /// <param name="options">The parsed query options.</param>
    /// <returns>The composed read.</returns>
    /// <exception cref="ApiException">The request cannot be turned into a statement.</exception>
    /// <remarks>
    /// A read that orders or filters by a row version column is a read of changes. A change
    /// made by a transaction that is still open carries a lower row version than changes
    /// committed after it began, and is not visible yet; a caller that remembered the highest
    /// row version it saw would pass that change and never read it. Such a read therefore
    /// returns only rows below <c>MIN_ACTIVE_ROWVERSION()</c>: the rows at and above the oldest
    /// open change are held back until it is committed. The bound is taken by a statement of
    /// its own in front of the read, so the read sees every change committed below it also when
    /// the database reads from row versions (read committed snapshot).
    /// </remarks>
    public static ReadStatement Build(
        CatalogObject catalogObject,
        ResourcePath path,
        IQueryCollection query,
        QueryOptions options)
    {
        SqlParameterList parameters = new SqlParameterList();
        string source = catalogObject.QuotedName
            + (catalogObject.IsFunction ? BuildArguments(catalogObject, path, query, parameters) : string.Empty)
            + " As " + SourceAlias;

        List<CatalogColumn> columns = (options.Select ?? catalogObject.Columns.Where(column => column.Type.IsSupported)).ToList();
        int visibleCount = columns.Count;

        if (visibleCount == 0)
            throw ApiException.BadRequest($"'{catalogObject.ExposedName}' has no column that can be returned.");

        if (!catalogObject.IsFunction && path.HasArguments)
            return BuildSingle(catalogObject, path, source, columns, parameters);

        List<SortColumn> sort = new List<SortColumn>(options.OrderBy);
        IEnumerable<CatalogColumn> tieBreakers = catalogObject.Key.Count > 0
            ? catalogObject.Key
            : columns.Where(column => column.IsQueryable && column.Type.IsSortable);

        foreach (CatalogColumn column in tieBreakers)
        {
            if (sort.All(item => item.Column != column))
                sort.Add(new SortColumn(column, false));
        }

        ContinuationToken? token = options.SkipToken is null ? null : ContinuationToken.Decode(options.SkipToken);

        if (token is not null && options.Skip is not null)
            throw ApiException.BadRequest("$skip and $skiptoken cannot be combined.");

        if (token is not null && token.Signature != ContinuationToken.Sign(sort))
            throw ApiException.BadRequest("$skiptoken does not belong to the ordering of this request.");

        bool seek = catalogObject.Key.Count > 0 && options.Skip is null && token?.Skip is null;
        bool backward = seek && token is { Backward: true };
        long skip = seek ? 0 : token?.Skip ?? options.Skip ?? 0;

        if (!seek && token is { Values: not null })
            throw ApiException.BadRequest("$skiptoken is not valid for this object.");

        List<int> sortOrdinals = new List<int>();

        if (seek)
        {
            foreach (SortColumn item in sort)
            {
                int ordinal = columns.IndexOf(item.Column);

                if (ordinal < 0)
                {
                    columns.Add(item.Column);
                    ordinal = columns.Count - 1;
                }

                sortOrdinals.Add(ordinal);
            }
        }

        SqlFilterTranslator translator = new SqlFilterTranslator(catalogObject, parameters, SourceAlias);
        string? filter = options.Filter is null ? null : translator.Translate(options.Filter);
        string? position = seek && token?.Values is not null
            ? BuildSeekPredicate(sort, ReadPosition(sort, token.Values), backward, SourceAlias, parameters)
            : null;

        List<CatalogColumn> rowVersions = options.OrderBy
            .Select(item => item.Column)
            .Where(column => column.Type.DbType == System.Data.SqlDbType.Timestamp)
            .Union(translator.RowVersionColumns)
            .ToList();
        string? committed = rowVersions.Count == 0
            ? null
            : string.Join(" AND ", rowVersions.Select(column =>
                $"{SourceAlias}.{SqlIdentifier.Quote(column.Name)} < {CommittedBoundVariable}"));
        string bound = committed is null
            ? string.Empty
            : $"""
                DECLARE {CommittedBoundVariable} BINARY(8) = MIN_ACTIVE_ROWVERSION();


                """;

        string count = options.Count
            ? $"""
                SELECT
                    COUNT_BIG(*)
                FROM
                    {source}{BuildWhere("", filter, committed)};


                """
            : string.Empty;

        string take = parameters.Add((long)options.Top + 1);
        string text = backward
            ? BuildBackwardPage(source, columns, sort, BuildWhere("        ", filter, committed, position), take)
            : BuildForwardPage(source, columns, sort, BuildWhere("", filter, committed, position), parameters.Add(skip), take);

        return new ReadStatement(
            bound + count + text,
            parameters.Parameters,
            columns,
            visibleCount,
            sort,
            sortOrdinals,
            options.Count,
            seek,
            backward,
            options.Top,
            skip,
            false);
    }

    /// <summary>
    /// Builds the condition that selects the rows after, or before, a position in an ordering.
    /// </summary>
    /// <param name="sort">The ordering.</param>
    /// <param name="values">The value of each ordering column at the position.</param>
    /// <param name="backward">Whether the rows before the position are selected.</param>
    /// <param name="alias">The alias of the object in the statement.</param>
    /// <param name="parameters">The parameters of the statement.</param>
    /// <returns>
    /// A condition with one branch per ordering column: the columns in front of it equal their
    /// values and the column itself lies beyond its value. A <c>NULL</c> is ordered in front of
    /// every value, and each branch is written for whether its value is one, so no branch tests
    /// a parameter for <c>NULL</c>.
    /// </returns>
    public static string BuildSeekPredicate(
        IReadOnlyList<SortColumn> sort,
        IReadOnlyList<object?> values,
        bool backward,
        string alias,
        SqlParameterList parameters)
    {
        string?[] names = new string?[sort.Count];
        List<string> branches = new List<string>();

        for (int index = 0; index < sort.Count; index++)
        {
            string reference = alias + "." + SqlIdentifier.Quote(sort[index].Column.Name);
            bool towardsSmaller = sort[index].Descending != backward;
            string? beyond;

            if (values[index] is null)
                beyond = towardsSmaller ? null : $"{reference} Is NOT NULL";
            else if (towardsSmaller)
                beyond = sort[index].Column.IsNullable
                    ? $"({reference} < {Name(index)} OR {reference} Is NULL)"
                    : $"{reference} < {Name(index)}";
            else
                beyond = $"{reference} > {Name(index)}";

            if (beyond is null)
                continue;

            List<string> terms = new List<string>();

            for (int previous = 0; previous < index; previous++)
            {
                string previousReference = alias + "." + SqlIdentifier.Quote(sort[previous].Column.Name);
                terms.Add(values[previous] is null
                    ? $"{previousReference} Is NULL"
                    : $"{previousReference} = {Name(previous)}");
            }

            terms.Add(beyond);
            branches.Add("(" + string.Join(" AND ", terms) + ")");
        }

        return branches.Count == 0 ? "1 = 0" : "(" + string.Join(" OR ", branches) + ")";

        string Name(int index)
        {
            return names[index] ??= parameters.Add(sort[index].Column.Type, values[index]);
        }
    }

    /// <summary>
    /// Builds the argument list of a table-valued function.
    /// </summary>
    /// <param name="catalogObject">The function.</param>
    /// <param name="path">The parsed address of the request.</param>
    /// <param name="query">The query string of the request.</param>
    /// <param name="parameters">The parameters of the statement.</param>
    /// <returns>
    /// The list in parentheses, with a parameter for each argument the request supplies and
    /// <c>DEFAULT</c> for each it leaves out.
    /// </returns>
    /// <exception cref="ApiException">An argument is unknown, repeated or not a value of its type.</exception>
    private static string BuildArguments(
        CatalogObject catalogObject,
        ResourcePath path,
        IQueryCollection query,
        SqlParameterList parameters)
    {
        if (path.PositionalArguments.Count > catalogObject.Parameters.Count)
            throw ApiException.BadRequest($"'{catalogObject.ExposedName}' takes {catalogObject.Parameters.Count} arguments.");

        foreach (string name in path.NamedArguments.Keys)
        {
            if (catalogObject.FindParameter(name) is null)
                throw ApiException.BadRequest($"'{name}' is not a parameter of '{catalogObject.ExposedName}'.");
        }

        HashSet<string> aliases = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        List<string> arguments = new List<string>();

        for (int index = 0; index < catalogObject.Parameters.Count; index++)
        {
            CatalogParameter parameter = catalogObject.Parameters[index];
            string? literal = index < path.PositionalArguments.Count
                ? path.PositionalArguments[index]
                : path.NamedArguments.GetValueOrDefault(parameter.Name)
                    ?? path.NamedArguments.GetValueOrDefault(parameter.EdmName);

            if (literal is null && query.TryGetValue("@" + parameter.Name, out StringValues direct))
                literal = direct.ToString();

            if (literal is not null && literal.StartsWith('@'))
            {
                if (!query.TryGetValue(literal, out StringValues aliased))
                    throw ApiException.BadRequest($"The parameter alias '{literal}' has no value in the query string.");

                aliases.Add(literal);
                literal = aliased.ToString();
            }

            if (literal is null)
            {
                arguments.Add("DEFAULT");
                continue;
            }

            if (!parameter.IsSupported)
                throw ApiException.BadRequest($"The parameter '{parameter.EdmName}' cannot be supplied through the API.");

            arguments.Add(parameters.Add(parameter.Type, ConvertLiteral(literal, parameter.Type, parameter.EdmName, false)));
        }

        foreach (string key in query.Keys)
        {
            if (key.StartsWith('@') && !aliases.Contains(key) && catalogObject.FindParameter(key) is null)
                throw ApiException.BadRequest($"'{key}' is not a parameter of '{catalogObject.ExposedName}'.");
        }

        return "(" + string.Join(", ", arguments) + ")";
    }

    /// <summary>
    /// Composes the read of one row by its key.
    /// </summary>
    /// <param name="catalogObject">The table or view.</param>
    /// <param name="path">The parsed address of the request.</param>
    /// <param name="source">The source of the statement.</param>
    /// <param name="columns">The selected columns.</param>
    /// <param name="parameters">The parameters of the statement.</param>
    /// <returns>The composed read.</returns>
    /// <exception cref="ApiException">The object has no key, or the key given does not fit it.</exception>
    private static ReadStatement BuildSingle(
        CatalogObject catalogObject,
        ResourcePath path,
        string source,
        List<CatalogColumn> columns,
        SqlParameterList parameters)
    {
        IReadOnlyList<CatalogColumn> key = catalogObject.Key;

        if (key.Count == 0)
            throw ApiException.BadRequest($"'{catalogObject.ExposedName}' has no key, so a single row cannot be addressed.");

        List<string> conditions = new List<string>();

        for (int index = 0; index < key.Count; index++)
        {
            string? literal = path.PositionalArguments.Count > 0
                ? (path.PositionalArguments.Count == key.Count ? path.PositionalArguments[index] : null)
                : path.NamedArguments.GetValueOrDefault(key[index].EdmName)
                    ?? path.NamedArguments.GetValueOrDefault(key[index].Name);

            if (literal is null || path.NamedArguments.Count > key.Count)
                throw ApiException.BadRequest($"The key of '{catalogObject.ExposedName}' is ({string.Join(", ", key.Select(column => column.EdmName))}).");

            object? value = ConvertLiteral(literal, key[index].Type, key[index].EdmName, true);
            conditions.Add($"{SourceAlias}.{SqlIdentifier.Quote(key[index].Name)} = {parameters.Add(key[index].Type, value)}");
        }

        string text = $"""
            SELECT
                {BuildColumns(SourceAlias, columns, "    ")}
            FROM
                {source}
            WHERE
                {string.Join("\nAND\n    ", conditions)};
            """;

        return new ReadStatement(text, parameters.Parameters, columns, columns.Count, [], [], false, false, false, 1, 0, true);
    }

    /// <summary>
    /// Composes a page read in the order of the request.
    /// </summary>
    /// <param name="source">The source of the statement.</param>
    /// <param name="columns">The selected columns.</param>
    /// <param name="sort">The ordering.</param>
    /// <param name="where">The <c>WHERE</c> clause, or an empty text.</param>
    /// <param name="skip">Name of the parameter holding the number of rows to pass over.</param>
    /// <param name="take">Name of the parameter holding the number of rows to read.</param>
    /// <returns>The statement text.</returns>
    private static string BuildForwardPage(
        string source,
        IReadOnlyList<CatalogColumn> columns,
        IReadOnlyList<SortColumn> sort,
        string where,
        string skip,
        string take)
    {
        return $"""
            SELECT
                {BuildColumns(SourceAlias, columns, "    ")}
            FROM
                {source}{where}
            ORDER By
                {BuildOrder(SourceAlias, sort, false, "    ")}
            OFFSET
                {skip}
            ROWS FETCH NEXT
                {take}
            ROWS ONLY;
            """;
    }

    /// <summary>
    /// Composes a page that lies before its position: the rows are read in reverse from the
    /// position outwards and numbered, then put back in the order of the request.
    /// </summary>
    /// <param name="source">The source of the statement.</param>
    /// <param name="columns">The selected columns.</param>
    /// <param name="sort">The ordering.</param>
    /// <param name="where">The <c>WHERE</c> clause of the inner statement, or an empty text.</param>
    /// <param name="take">Name of the parameter holding the number of rows to read.</param>
    /// <returns>The statement text.</returns>
    private static string BuildBackwardPage(
        string source,
        IReadOnlyList<CatalogColumn> columns,
        IReadOnlyList<SortColumn> sort,
        string where,
        string take)
    {
        string reversed = BuildOrder(SourceAlias, sort, true, "            ");

        return $"""
            SELECT
                {BuildColumns(PageAlias, columns, "    ")},
                {PageAlias}.{SqlIdentifier.Quote(RowNumberColumn)}
            FROM
                (
                    SELECT
                        {BuildColumns(SourceAlias, columns, "            ")},
                        ROW_NUMBER() OVER (ORDER By {BuildOrder(SourceAlias, sort, true, " ")}) As {SqlIdentifier.Quote(RowNumberColumn)}
                    FROM
                        {source}{where}
                    ORDER By
                        {reversed}
                    OFFSET
                        0
                    ROWS FETCH NEXT
                        {take}
                    ROWS ONLY
                ) As {PageAlias}
            ORDER By
                {BuildOrder(PageAlias, sort, false, "    ")};
            """;
    }

    /// <summary>
    /// Builds a column list.
    /// </summary>
    /// <param name="alias">The alias the columns are read from.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="indent">Indentation of every line after the first.</param>
    /// <returns>The quoted columns, one per line.</returns>
    private static string BuildColumns(string alias, IReadOnlyList<CatalogColumn> columns, string indent)
    {
        return string.Join(",\n" + indent, columns.Select(column => alias + "." + SqlIdentifier.Quote(column.Name)));
    }

    /// <summary>
    /// Builds an ordering.
    /// </summary>
    /// <param name="alias">The alias the columns are read from.</param>
    /// <param name="sort">The ordering.</param>
    /// <param name="reverse">Whether every direction is reversed.</param>
    /// <param name="indent">
    /// Indentation of every line after the first; a single space keeps the ordering on one line.
    /// </param>
    /// <returns>The ordering, or a constant ordering when there is no column to order by.</returns>
    private static string BuildOrder(string alias, IReadOnlyList<SortColumn> sort, bool reverse, string indent)
    {
        if (sort.Count == 0)
            return "(SELECT NULL)";

        string separator = indent == " " ? ", " : ",\n" + indent;

        return string.Join(separator, sort.Select(item =>
            alias + "." + SqlIdentifier.Quote(item.Column.Name) + (item.Descending != reverse ? " DESC" : " ASC")));
    }

    /// <summary>
    /// Builds a <c>WHERE</c> clause.
    /// </summary>
    /// <param name="indent">Indentation of the clause.</param>
    /// <param name="conditions">The conditions; a <c>null</c> is left out.</param>
    /// <returns>The clause on lines of its own, or an empty text when no condition is given.</returns>
    private static string BuildWhere(string indent, params string?[] conditions)
    {
        List<string> present = conditions.Where(condition => condition is not null).Select(condition => condition!).ToList();

        return present.Count == 0
            ? string.Empty
            : $"\n{indent}WHERE\n{indent}    " + string.Join($"\n{indent}AND\n{indent}    ", present);
    }

    /// <summary>
    /// Converts the values of a continuation token to the types of the ordering columns.
    /// </summary>
    /// <param name="sort">The ordering.</param>
    /// <param name="values">The values of the token.</param>
    /// <returns>The value of each ordering column.</returns>
    /// <exception cref="ApiException">The token does not fit the ordering.</exception>
    private static List<object?> ReadPosition(IReadOnlyList<SortColumn> sort, IReadOnlyList<string?> values)
    {
        if (values.Count != sort.Count)
            throw ApiException.BadRequest("$skiptoken does not belong to the ordering of this request.");

        List<object?> position = new List<object?>(values.Count);

        for (int index = 0; index < values.Count; index++)
        {
            try
            {
                object? value = SqlValueConverter.FromText(values[index], sort[index].Column.Type);
                SqlValueConverter.EnsureFits(value, sort[index].Column.Type, true);
                position.Add(value);
            }
            catch (FormatException)
            {
                throw ApiException.BadRequest("$skiptoken is not valid.");
            }
        }

        return position;
    }

    /// <summary>
    /// Converts a literal of the address to a value of a declared type.
    /// </summary>
    /// <param name="literal">The literal.</param>
    /// <param name="type">The declared type.</param>
    /// <param name="name">Name of what the literal is given for.</param>
    /// <param name="exact">Whether the type has to hold the value exactly, as a value a column is compared with has to.</param>
    /// <returns>The value.</returns>
    /// <exception cref="ApiException">The literal is not a value of the type, or does not fit it.</exception>
    private static object? ConvertLiteral(string literal, CatalogType type, string name, bool exact)
    {
        try
        {
            object? value = SqlValueConverter.FromLiteral(literal, type);
            SqlValueConverter.EnsureFits(value, type, exact);
            return value;
        }
        catch (FormatException exception)
        {
            throw ApiException.BadRequest($"The value of '{name}' is not valid. {exception.Message}");
        }
    }

    #endregion
}
