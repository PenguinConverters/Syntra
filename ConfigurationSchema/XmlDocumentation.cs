using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// The XML documentation files of a set of assemblies, looked up by the documentation identifier
/// of a type, property or field and rendered as plain text with inline code in backticks.
/// </summary>
public sealed partial class XmlDocumentation
{
    #region Constants

    /// <summary>
    /// The text that introduces the default value of a property in its summary, followed by the
    /// value in a <c>&lt;c&gt;</c> element.
    /// </summary>
    public const string DefaultsTo = "Defaults to";

    #endregion

    #region Fields

    private readonly Dictionary<string, XElement> _members;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="XmlDocumentation"/> class over the given
    /// <c>member</c> elements.
    /// </summary>
    /// <param name="members">The <c>member</c> elements, keyed by their <c>name</c> attribute.</param>
    private XmlDocumentation(Dictionary<string, XElement> members)
    {
        _members = members;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Loads every XML documentation file in a directory. A file that is not a documentation file
    /// is skipped.
    /// </summary>
    /// <param name="directory">The directory holding the assemblies and their documentation files.</param>
    /// <returns>The documentation of every member found.</returns>
    public static XmlDocumentation Load(string directory)
    {
        Dictionary<string, XElement> members = new(StringComparer.Ordinal);

        foreach (string file in Directory.EnumerateFiles(directory, "*.xml").Order(StringComparer.Ordinal))
        {
            XDocument document;

            try
            {
                document = XDocument.Load(file, LoadOptions.PreserveWhitespace);
            }
            catch (System.Xml.XmlException)
            {
                continue;
            }

            if (document.Root?.Name != "doc")
            {
                continue;
            }

            foreach (XElement member in document.Root.Elements("members").Elements("member"))
            {
                string? name = (string?)member.Attribute("name");

                if (name is not null)
                {
                    members.TryAdd(name, member);
                }
            }
        }

        return new XmlDocumentation(members);
    }

    /// <summary>
    /// Returns the documentation identifier of a type: <c>T:</c> and its full name, with nested
    /// types separated by a dot.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The identifier.</returns>
    public static string GetId(Type type)
    {
        return "T:" + GetTypeName(type);
    }

    /// <summary>
    /// Returns the documentation identifier of a property or a field: <c>P:</c> or <c>F:</c>, the
    /// full name of the type that declares it and its name.
    /// </summary>
    /// <param name="member">The property or field.</param>
    /// <returns>The identifier.</returns>
    public static string GetId(MemberInfo member)
    {
        string prefix = member.MemberType == MemberTypes.Field ? "F:" : "P:";

        return prefix + GetTypeName(member.DeclaringType!) + "." + member.Name;
    }

    /// <summary>
    /// Returns the <c>member</c> element of an identifier.
    /// </summary>
    /// <param name="id">The documentation identifier.</param>
    /// <returns>The element, or <see langword="null"/> when the member is not documented.</returns>
    public XElement? Find(string id)
    {
        return _members.GetValueOrDefault(id);
    }

    /// <summary>
    /// Returns the summary of a member followed by its remarks, as plain text with inline code in
    /// backticks and paragraphs separated by a blank line.
    /// </summary>
    /// <param name="member">The <c>member</c> element.</param>
    /// <returns>The description, or <see langword="null"/> when the member has no summary.</returns>
    public static string? GetDescription(XElement member)
    {
        string? summary = Render(member.Element("summary"));
        string? remarks = Render(member.Element("remarks"));

        if (summary is null)
        {
            return remarks;
        }

        return remarks is null ? summary : summary + "\n\n" + remarks;
    }

    /// <summary>
    /// Returns the text of the <c>example</c> element of a member: the value as it is written in a
    /// job file after its key.
    /// </summary>
    /// <param name="member">The <c>member</c> element.</param>
    /// <returns>The example, or <see langword="null"/> when the member has none or it is empty.</returns>
    public static string? GetExample(XElement member)
    {
        string? example = member.Element("example")?.Value.Trim();

        return string.IsNullOrEmpty(example) ? null : example;
    }

    /// <summary>
    /// Returns every default value the summary of a member states: the content of each
    /// <c>&lt;c&gt;</c> element that follows the words <see cref="DefaultsTo"/>.
    /// </summary>
    /// <param name="member">The <c>member</c> element.</param>
    /// <returns>The stated values, in document order; empty when the summary states none.</returns>
    public static IReadOnlyList<string> GetDefaults(XElement member)
    {
        List<string> defaults = [];
        XElement? summary = member.Element("summary");

        if (summary is null)
        {
            return defaults;
        }

        foreach (XElement code in summary.Descendants("c"))
        {
            if (code.PreviousNode is XText text && WhitespaceRegex().Replace(text.Value, " ").TrimEnd().EndsWith(DefaultsTo, StringComparison.Ordinal))
            {
                defaults.Add(code.Value);
            }
        }

        return defaults;
    }

    /// <summary>
    /// Renders an element of a documentation comment as plain text.
    /// </summary>
    /// <param name="element">The element, or <see langword="null"/>.</param>
    /// <returns>The text, or <see langword="null"/> when there is no element or it renders empty.</returns>
    private static string? Render(XElement? element)
    {
        if (element is null)
        {
            return null;
        }

        StringBuilder builder = new();
        RenderNodes(element.Nodes(), builder);

        string[] paragraphs = builder.ToString()
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(paragraph => string.Join('\n', paragraph.Split('\n').Select(line => SpaceRegex().Replace(line, " ").Trim())).Trim())
            .Where(paragraph => paragraph.Length > 0)
            .ToArray();

        return paragraphs.Length == 0 ? null : string.Join("\n\n", paragraphs);
    }

    /// <summary>
    /// Appends the text of a sequence of documentation nodes.
    /// </summary>
    /// <param name="nodes">The nodes.</param>
    /// <param name="builder">The text built so far.</param>
    private static void RenderNodes(IEnumerable<XNode> nodes, StringBuilder builder)
    {
        foreach (XNode node in nodes)
        {
            if (node is XText text)
            {
                builder.Append(WhitespaceRegex().Replace(text.Value, " "));
            }
            else if (node is XElement element)
            {
                RenderElement(element, builder);
            }
        }
    }

    /// <summary>
    /// Appends the text of one documentation element.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <param name="builder">The text built so far.</param>
    private static void RenderElement(XElement element, StringBuilder builder)
    {
        switch (element.Name.LocalName)
        {
            case "c":
            case "code":
                builder.Append('`').Append(WhitespaceRegex().Replace(element.Value, " ").Trim()).Append('`');
                break;

            case "para":
                builder.Append("\n\n");
                RenderNodes(element.Nodes(), builder);
                builder.Append("\n\n");
                break;

            case "br":
                builder.Append('\n');
                break;

            case "list":
                builder.Append("\n\n");

                foreach (XElement item in element.Elements("item"))
                {
                    builder.Append("\n- ");
                    XElement? term = item.Element("term");
                    XElement? description = item.Element("description");

                    if (term is not null)
                    {
                        RenderNodes(term.Nodes(), builder);
                        builder.Append(description is null ? string.Empty : ": ");
                    }

                    RenderNodes((description ?? item).Nodes().Where(child => child != term), builder);
                }

                builder.Append("\n\n");
                break;

            case "see":
            case "seealso":
                RenderReference(element, builder);
                break;

            case "paramref":
            case "typeparamref":
                builder.Append('`').Append((string?)element.Attribute("name")).Append('`');
                break;

            default:
                RenderNodes(element.Nodes(), builder);
                break;
        }
    }

    /// <summary>
    /// Appends the text of a <c>see</c> or <c>seealso</c> element: its own text when it has one,
    /// otherwise the keyword, the link or the simple name of the member it refers to.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <param name="builder">The text built so far.</param>
    private static void RenderReference(XElement element, StringBuilder builder)
    {
        string? langword = (string?)element.Attribute("langword");
        string? href = (string?)element.Attribute("href");
        string? cref = (string?)element.Attribute("cref");

        if (!element.IsEmpty && element.Value.Trim().Length > 0)
        {
            RenderNodes(element.Nodes(), builder);

            if (href is not null)
            {
                builder.Append(" (").Append(href).Append(')');
            }

            return;
        }

        if (langword is not null)
        {
            builder.Append('`').Append(langword).Append('`');
        }
        else if (href is not null)
        {
            builder.Append(href);
        }
        else if (cref is not null)
        {
            builder.Append('`').Append(GetSimpleName(cref)).Append('`');
        }
    }

    /// <summary>
    /// Returns the simple name of the member a <c>cref</c> refers to, without its prefix, its
    /// namespace, its parameter list or its generic arity.
    /// </summary>
    /// <param name="cref">The reference.</param>
    /// <returns>The simple name.</returns>
    private static string GetSimpleName(string cref)
    {
        string name = cref;
        int parameters = name.IndexOf('(', StringComparison.Ordinal);

        if (parameters >= 0)
        {
            name = name[..parameters];
        }

        int prefix = name.IndexOf(':', StringComparison.Ordinal);

        if (prefix >= 0)
        {
            name = name[(prefix + 1)..];
        }

        name = name[(name.LastIndexOf('.') + 1)..];
        int arity = name.IndexOf('`', StringComparison.Ordinal);

        return arity >= 0 ? name[..arity] : name;
    }

    /// <summary>
    /// Returns the full name of a type as documentation identifiers write it.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The full name, with nested types separated by a dot.</returns>
    private static string GetTypeName(Type type)
    {
        return (type.FullName ?? type.Name).Replace('+', '.');
    }

    /// <summary>
    /// Matches a run of whitespace, line breaks included.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    /// <summary>
    /// Matches a run of spaces within a line.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@" {2,}")]
    private static partial Regex SpaceRegex();

    #endregion
}
