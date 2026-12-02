using System.Text;

namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// Writes database identifiers into statements and into the names the API exposes.
/// </summary>
public static class SqlIdentifier
{
    #region Methods

    /// <summary>
    /// Quotes an identifier for use in a statement.
    /// </summary>
    /// <param name="identifier">The identifier as the catalog holds it.</param>
    /// <returns>The identifier in brackets, with every closing bracket in it doubled.</returns>
    public static string Quote(string identifier)
    {
        return "[" + identifier.Replace("]", "]]", StringComparison.Ordinal) + "]";
    }

    /// <summary>
    /// Quotes a schema-qualified object name for use in a statement.
    /// </summary>
    /// <param name="schema">Name of the schema.</param>
    /// <param name="name">Name of the object.</param>
    /// <returns>Both names quoted and joined by a dot.</returns>
    public static string Quote(string schema, string name)
    {
        return Quote(schema) + "." + Quote(name);
    }

    /// <summary>
    /// Determines whether a name can be exposed unchanged.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>
    /// <c>true</c> when the name starts with a letter or an underscore and holds only letters,
    /// digits and underscores.
    /// </returns>
    public static bool IsIdentifier(string name)
    {
        if (name.Length == 0 || !(char.IsAsciiLetter(name[0]) || name[0] == '_'))
            return false;

        foreach (char character in name)
        {
            if (!(char.IsAsciiLetterOrDigit(character) || character == '_'))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Turns a database name into the name it is exposed under.
    /// </summary>
    /// <param name="name">The name as the catalog holds it.</param>
    /// <returns>
    /// The name itself where it is a valid identifier; otherwise the name with every character
    /// that is not a letter, a digit or an underscore replaced by an underscore, and an
    /// underscore put in front where it would start with a digit.
    /// </returns>
    public static string ToExposedName(string name)
    {
        if (IsIdentifier(name))
            return name;

        StringBuilder builder = new StringBuilder(name.Length + 1);

        foreach (char character in name)
            builder.Append(char.IsAsciiLetterOrDigit(character) || character == '_' ? character : '_');

        if (builder.Length == 0 || char.IsAsciiDigit(builder[0]))
            builder.Insert(0, '_');

        return builder.ToString();
    }

    /// <summary>
    /// Makes a list of exposed names unique.
    /// </summary>
    /// <param name="names">The database names, in order.</param>
    /// <returns>
    /// One exposed name per database name; a name another database name already produced is
    /// given a numeric suffix.
    /// </returns>
    public static IReadOnlyList<string> ToExposedNames(IEnumerable<string> names)
    {
        HashSet<string> taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        List<string> result = new List<string>();

        foreach (string name in names)
        {
            string exposed = ToExposedName(name);
            string candidate = exposed;
            int suffix = 2;

            while (!taken.Add(candidate))
                candidate = exposed + "_" + suffix++.ToString(System.Globalization.CultureInfo.InvariantCulture);

            result.Add(candidate);
        }

        return result;
    }

    #endregion
}
