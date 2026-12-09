using System.Globalization;
using Microsoft.OData.UriParser;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// Translates a parsed filter into a condition of a statement. Every value becomes a parameter
/// of the type of the column it is compared with, and every name is one the catalog returned.
/// </summary>
public sealed class SqlFilterTranslator
{
    #region Constants

    /// <summary>
    /// Longest pattern, in characters, sent as a bounded Unicode parameter.
    /// </summary>
    private const int MaxUnicodeLength = 4000;

    /// <summary>
    /// Longest pattern, in characters, sent as a bounded non-Unicode parameter.
    /// </summary>
    private const int MaxAnsiLength = 8000;

    #endregion

    #region Fields

    /// <summary>
    /// The object the filter applies to.
    /// </summary>
    private readonly CatalogObject _catalogObject;

    /// <summary>
    /// The parameters of the statement.
    /// </summary>
    private readonly SqlParameterList _parameters;

    /// <summary>
    /// The alias the object carries in the statement.
    /// </summary>
    private readonly string _alias;

    /// <summary>
    /// The row version columns the translated filter refers to.
    /// </summary>
    private readonly HashSet<CatalogColumn> _rowVersionColumns = new HashSet<CatalogColumn>();

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlFilterTranslator"/> class.
    /// </summary>
    /// <param name="catalogObject">The object the filter applies to.</param>
    /// <param name="parameters">The parameters of the statement.</param>
    /// <param name="alias">The alias the object carries in the statement.</param>
    public SqlFilterTranslator(CatalogObject catalogObject, SqlParameterList parameters, string alias)
    {
        _catalogObject = catalogObject;
        _parameters = parameters;
        _alias = alias;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the row version columns the translated filter refers to. A read that selects rows
    /// by their row version is a read of changes, and is bounded so that it cannot pass a
    /// change that is not committed yet.
    /// </summary>
    public IReadOnlyCollection<CatalogColumn> RowVersionColumns => _rowVersionColumns;

    #endregion

    #region Methods

    /// <summary>
    /// Translates a filter.
    /// </summary>
    /// <param name="filter">The parsed filter.</param>
    /// <returns>The condition.</returns>
    /// <exception cref="ApiException">The filter uses something that is not supported.</exception>
    public string Translate(FilterClause filter)
    {
        return TranslateCondition(filter.Expression);
    }

    /// <summary>
    /// Translates a node that stands where a condition is expected.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The condition.</returns>
    /// <exception cref="ApiException">The node is not supported.</exception>
    private string TranslateCondition(QueryNode node)
    {
        QueryNode unwrapped = Unwrap(node);

        switch (unwrapped)
        {
            case BinaryOperatorNode { OperatorKind: BinaryOperatorKind.And } binary:
                return $"({TranslateCondition(binary.Left)} AND {TranslateCondition(binary.Right)})";

            case BinaryOperatorNode { OperatorKind: BinaryOperatorKind.Or } binary:
                return $"({TranslateCondition(binary.Left)} OR {TranslateCondition(binary.Right)})";

            case BinaryOperatorNode binary:
                return TranslateComparison(binary);

            case UnaryOperatorNode { OperatorKind: UnaryOperatorKind.Not } unary:
                return $"NOT ({TranslateCondition(unary.Operand)})";

            case SingleValueFunctionCallNode function:
                return TranslateFunction(function);

            case InNode membership:
                return TranslateMembership(membership);

            case SingleValuePropertyAccessNode property:
                return $"{Reference(ResolveColumn(property))} = 1";

            case ConstantNode { Value: bool value }:
                return value ? "1 = 1" : "1 = 0";

            default:
                throw ApiException.BadRequest("The filter uses an expression that is not supported.");
        }
    }

    /// <summary>
    /// Translates a comparison of a column with a value or with another column.
    /// </summary>
    /// <param name="binary">The comparison.</param>
    /// <returns>The condition.</returns>
    /// <exception cref="ApiException">The comparison is not supported.</exception>
    private string TranslateComparison(BinaryOperatorNode binary)
    {
        QueryNode left = Unwrap(binary.Left);
        QueryNode right = Unwrap(binary.Right);
        BinaryOperatorKind kind = binary.OperatorKind;

        if (left is ConstantNode && right is SingleValuePropertyAccessNode)
        {
            (left, right) = (right, left);
            kind = Mirror(kind);
        }

        if (left is not SingleValuePropertyAccessNode leftProperty)
            throw ApiException.BadRequest("A comparison in the filter needs a column on one side.");

        CatalogColumn column = ResolveColumn(leftProperty);
        string reference = Reference(column);

        if (right is SingleValuePropertyAccessNode rightProperty)
            return $"{reference} {Operator(kind)} {Reference(ResolveColumn(rightProperty))}";

        if (right is not ConstantNode constant)
            throw ApiException.BadRequest("A comparison in the filter needs a column or a value on each side.");

        if (constant.Value is null)
        {
            return kind switch
            {
                BinaryOperatorKind.Equal => $"{reference} Is NULL",
                BinaryOperatorKind.NotEqual => $"{reference} Is NOT NULL",
                _ => throw ApiException.BadRequest("null can only be compared with eq and ne.")
            };
        }

        return $"{reference} {Operator(kind)} {_parameters.Add(column.Type, Convert(constant.Value, column))}";
    }

    /// <summary>
    /// Translates a text function into a pattern match.
    /// </summary>
    /// <param name="function">The function call.</param>
    /// <returns>The condition.</returns>
    /// <exception cref="ApiException">The function or its arguments are not supported.</exception>
    private string TranslateFunction(SingleValueFunctionCallNode function)
    {
        List<QueryNode> arguments = function.Parameters.Select(Unwrap).ToList();

        if (arguments.Count != 2
            || arguments[0] is not SingleValuePropertyAccessNode property
            || arguments[1] is not ConstantNode { Value: string text })
        {
            throw ApiException.BadRequest($"'{function.Name}' needs a column and a text value.");
        }

        CatalogColumn column = ResolveColumn(property);

        if (!column.Type.IsText)
            throw ApiException.BadRequest($"'{function.Name}' needs a text column.");

        string escaped = text
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);

        string pattern = function.Name.ToLowerInvariant() switch
        {
            "contains" => "%" + escaped + "%",
            "startswith" => escaped + "%",
            "endswith" => "%" + escaped,
            _ => throw ApiException.BadRequest($"The function '{function.Name}' is not supported in a filter.")
        };

        return $"{Reference(column)} LIKE {_parameters.Add(PatternType(column, pattern.Length), pattern)} ESCAPE '\\'";
    }

    /// <summary>
    /// Translates a test for membership in a list of values.
    /// </summary>
    /// <param name="membership">The test.</param>
    /// <returns>The condition.</returns>
    /// <exception cref="ApiException">The test is not on a column and a list of values.</exception>
    private string TranslateMembership(InNode membership)
    {
        if (Unwrap(membership.Left) is not SingleValuePropertyAccessNode property
            || membership.Right is not CollectionConstantNode collection)
        {
            throw ApiException.BadRequest("'in' needs a column and a list of values.");
        }

        CatalogColumn column = ResolveColumn(property);
        List<string> names = new List<string>();

        foreach (ConstantNode constant in collection.Collection)
        {
            if (constant.Value is null)
                throw ApiException.BadRequest("null cannot be a member of an 'in' list.");

            names.Add(_parameters.Add(column.Type, Convert(constant.Value, column)));
        }

        return names.Count == 0 ? "1 = 0" : $"{Reference(column)} In ({string.Join(", ", names)})";
    }

    /// <summary>
    /// Removes the type conversions the parser wraps around a node.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The innermost node.</returns>
    private static QueryNode Unwrap(QueryNode node)
    {
        QueryNode current = node;

        while (current is ConvertNode convert)
            current = convert.Source;

        return current;
    }

    /// <summary>
    /// Finds the column a property of the filter stands for.
    /// </summary>
    /// <param name="property">The property.</param>
    /// <returns>The column.</returns>
    /// <exception cref="ApiException">The object has no such column.</exception>
    private CatalogColumn ResolveColumn(SingleValuePropertyAccessNode property)
    {
        return _catalogObject.FindColumn(property.Property.Name)
            ?? throw ApiException.BadRequest($"'{property.Property.Name}' is not a column of '{_catalogObject.ExposedName}'.");
    }

    /// <summary>
    /// Writes the reference to a column.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>The quoted name of the column behind the alias of the object.</returns>
    private string Reference(CatalogColumn column)
    {
        if (column.Type.DbType == System.Data.SqlDbType.Timestamp)
            _rowVersionColumns.Add(column);

        return _alias + "." + SqlIdentifier.Quote(column.Name);
    }

    /// <summary>
    /// Converts a value of the filter to the type of the column it is compared with.
    /// </summary>
    /// <param name="value">The value as the parser read it.</param>
    /// <param name="column">The column.</param>
    /// <returns>The value in the type of the column.</returns>
    /// <exception cref="ApiException">The value is not a value of that type.</exception>
    private static object? Convert(object value, CatalogColumn column)
    {
        string? text = value switch
        {
            string direct => direct,
            bool boolean => boolean ? "true" : "false",
            DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
            byte[] bytes => System.Convert.ToBase64String(bytes),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()
        };

        try
        {
            object? converted = SqlValueConverter.FromText(text, column.Type);
            SqlValueConverter.EnsureFits(converted, column.Type, true);
            return converted;
        }
        catch (FormatException exception)
        {
            throw ApiException.BadRequest($"The value compared with '{column.EdmName}' is not valid. {exception.Message}");
        }
    }

    /// <summary>
    /// Gets the type a pattern is sent as: the kind of text of the column, wide enough for the
    /// pattern.
    /// </summary>
    /// <param name="column">The column the pattern is matched against.</param>
    /// <param name="patternLength">Length of the pattern in characters.</param>
    /// <returns>The type of the parameter.</returns>
    private static CatalogType PatternType(CatalogColumn column, int patternLength)
    {
        bool unicode = column.Type.IsUnicode;
        int limit = unicode ? MaxUnicodeLength : MaxAnsiLength;
        int length = Math.Max(patternLength, Math.Max(column.Type.MaxLength, 1));
        int bytes = length > limit ? -1 : unicode ? length * 2 : length;

        return new CatalogType(unicode ? "nvarchar" : "varchar", bytes, 0, 0);
    }

    /// <summary>
    /// Gets the operator a comparison is written with.
    /// </summary>
    /// <param name="kind">The kind of comparison.</param>
    /// <returns>The operator.</returns>
    /// <exception cref="ApiException">The kind is not a comparison.</exception>
    private static string Operator(BinaryOperatorKind kind)
    {
        return kind switch
        {
            BinaryOperatorKind.Equal => "=",
            BinaryOperatorKind.NotEqual => "<>",
            BinaryOperatorKind.GreaterThan => ">",
            BinaryOperatorKind.GreaterThanOrEqual => ">=",
            BinaryOperatorKind.LessThan => "<",
            BinaryOperatorKind.LessThanOrEqual => "<=",
            _ => throw ApiException.BadRequest($"The operator '{kind}' is not supported in a filter.")
        };
    }

    /// <summary>
    /// Gets the comparison that holds when the two sides of a comparison are exchanged.
    /// </summary>
    /// <param name="kind">The kind of comparison.</param>
    /// <returns>The mirrored kind.</returns>
    private static BinaryOperatorKind Mirror(BinaryOperatorKind kind)
    {
        return kind switch
        {
            BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
            BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
            BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
            BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
            _ => kind
        };
    }

    #endregion
}
