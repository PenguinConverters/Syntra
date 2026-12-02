namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// The part of a request address that follows the root of the API: the object, and either the
/// arguments of a function or the key of one row.
/// </summary>
public sealed class ResourcePath
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ResourcePath"/> class.
    /// </summary>
    /// <param name="schema">Name of the schema, or <c>null</c> for the default schema.</param>
    /// <param name="name">Name of the object.</param>
    /// <param name="namedArguments">Literals given by name inside the parentheses.</param>
    /// <param name="positionalArguments">Literals given without a name.</param>
    private ResourcePath(
        string? schema,
        string name,
        IReadOnlyDictionary<string, string> namedArguments,
        IReadOnlyList<string> positionalArguments)
    {
        Schema = schema;
        Name = name;
        NamedArguments = namedArguments;
        PositionalArguments = positionalArguments;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the schema, or <c>null</c> for the default schema.
    /// </summary>
    public string? Schema { get; }

    /// <summary>
    /// Gets the name of the object.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the literals given by name inside the parentheses.
    /// </summary>
    public IReadOnlyDictionary<string, string> NamedArguments { get; }

    /// <summary>
    /// Gets the literals given without a name: inside the parentheses, or as a segment after
    /// the object.
    /// </summary>
    public IReadOnlyList<string> PositionalArguments { get; }

    /// <summary>
    /// Gets a value indicating whether the address carries any argument.
    /// </summary>
    public bool HasArguments => NamedArguments.Count > 0 || PositionalArguments.Count > 0;

    #endregion

    #region Methods

    /// <summary>
    /// Parses the part of a request address that follows the root of the API.
    /// </summary>
    /// <param name="path">
    /// The path, already decoded: <c>Name</c>, <c>schema.Name</c>, <c>Name(key)</c>,
    /// <c>Name(a=1,b='x')</c> or <c>Name/key</c>.
    /// </param>
    /// <returns>The parsed path.</returns>
    /// <exception cref="ApiException">The path is malformed.</exception>
    public static ResourcePath Parse(string path)
    {
        string trimmed = path.Trim().TrimEnd('/');
        int parenthesis = trimmed.IndexOf('(', StringComparison.Ordinal);
        int slash = trimmed.IndexOf('/', StringComparison.Ordinal);

        Dictionary<string, string> named = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        List<string> positional = new List<string>();
        string qualifiedName;

        if (parenthesis >= 0 && (slash < 0 || parenthesis < slash))
        {
            if (trimmed[^1] != ')')
                throw ApiException.BadRequest("The parentheses of the address are not closed.");

            qualifiedName = trimmed[..parenthesis];

            foreach (string argument in SplitArguments(trimmed[(parenthesis + 1)..^1]))
            {
                int equals = FindAssignment(argument);

                if (equals < 0)
                    positional.Add(argument.Trim());
                else if (!named.TryAdd(argument[..equals].Trim().TrimStart('@'), argument[(equals + 1)..].Trim()))
                    throw ApiException.BadRequest($"The argument '{argument[..equals].Trim()}' is given more than once.");
            }
        }
        else if (slash >= 0)
        {
            qualifiedName = trimmed[..slash];
            positional.Add("'" + trimmed[(slash + 1)..].Replace("'", "''", StringComparison.Ordinal) + "'");
        }
        else
        {
            qualifiedName = trimmed;
        }

        if (named.Count > 0 && positional.Count > 0)
            throw ApiException.BadRequest("Arguments are given either all by name or all by position.");

        int dot = qualifiedName.IndexOf('.', StringComparison.Ordinal);
        string? schema = dot < 0 ? null : qualifiedName[..dot];
        string name = dot < 0 ? qualifiedName : qualifiedName[(dot + 1)..];

        if (name.Length == 0 || schema is { Length: 0 })
            throw ApiException.BadRequest("The address names no object.");

        return new ResourcePath(schema, name, named, positional);
    }

    /// <summary>
    /// Splits the content of the parentheses at the commas that are not inside quoted text.
    /// </summary>
    /// <param name="content">The content of the parentheses.</param>
    /// <returns>The arguments, in order; none for empty content.</returns>
    /// <exception cref="ApiException">Quoted text is not closed.</exception>
    private static List<string> SplitArguments(string content)
    {
        List<string> arguments = new List<string>();

        if (string.IsNullOrWhiteSpace(content))
            return arguments;

        bool quoted = false;
        int start = 0;

        for (int index = 0; index < content.Length; index++)
        {
            char character = content[index];

            if (character == '\'')
            {
                quoted = !quoted;
            }
            else if (character == ',' && !quoted)
            {
                arguments.Add(content[start..index]);
                start = index + 1;
            }
        }

        if (quoted)
            throw ApiException.BadRequest("Quoted text in the address is not closed.");

        arguments.Add(content[start..]);
        return arguments;
    }

    /// <summary>
    /// Finds the equals sign that separates the name of an argument from its literal.
    /// </summary>
    /// <param name="argument">The argument.</param>
    /// <returns>
    /// The position of the sign, or <c>-1</c> when the argument is a literal without a name.
    /// </returns>
    private static int FindAssignment(string argument)
    {
        int equals = argument.IndexOf('=', StringComparison.Ordinal);
        int quote = argument.IndexOf('\'', StringComparison.Ordinal);

        return equals >= 0 && (quote < 0 || equals < quote) ? equals : -1;
    }

    #endregion
}
