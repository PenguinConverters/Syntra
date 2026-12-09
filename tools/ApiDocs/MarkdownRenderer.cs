using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Turns the content of an XML documentation element into Markdown, resolving every
/// <c>cref</c> into a link where the target is documented.
/// </summary>
internal sealed partial class MarkdownRenderer
{
    #region Fields

    /// <summary>
    /// Resolves the targets of links.
    /// </summary>
    private readonly LinkResolver links;

    /// <summary>
    /// Resolves the symbols a <c>cref</c> names.
    /// </summary>
    private readonly DocumentationReader reader;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MarkdownRenderer"/> class.
    /// </summary>
    /// <param name="links">Resolves the targets of links.</param>
    /// <param name="reader">Resolves the symbols a <c>cref</c> names.</param>
    public MarkdownRenderer(LinkResolver links, DocumentationReader reader)
    {
        this.links = links;
        this.reader = reader;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Writes the content of a documentation element as Markdown blocks.
    /// </summary>
    /// <param name="element">The element, such as <c>summary</c>, or <see langword="null"/>.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    /// <returns>The Markdown, empty when there is no element.</returns>
    public string Render(XElement? element, ISymbol context, string fromPage)
    {
        if (element is null)
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder();
        foreach (XNode node in element.Nodes())
        {
            this.Append(builder, node, context, fromPage);
        }

        return Tidy(builder.ToString());
    }

    /// <summary>
    /// Writes the content of a documentation element on one line, for a table cell.
    /// </summary>
    /// <param name="element">The element, or <see langword="null"/>.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    /// <returns>The single-line Markdown.</returns>
    public string RenderLine(XElement? element, ISymbol context, string fromPage)
    {
        return MarkdownText.SingleLine(this.Render(element, context, fromPage));
    }

    /// <summary>
    /// Returns the text a reference shows when its element has none of its own.
    /// </summary>
    /// <param name="target">The symbol referred to, or <see langword="null"/> when it was not found.</param>
    /// <param name="reference">The documentation identifier of the reference.</param>
    /// <returns>The text.</returns>
    public static string ReferenceText(ISymbol? target, string reference)
    {
        switch (target)
        {
            case INamedTypeSymbol type:
                return type.ToDisplayString(SymbolFacts.TypeNameFormat);
            case IMethodSymbol { MethodKind: MethodKind.Constructor } constructor:
                return constructor.ContainingType.ToDisplayString(SymbolFacts.TypeNameFormat);
            case not null when target.ContainingType is not null:
                return target.ContainingType.ToDisplayString(SymbolFacts.TypeNameFormat) + "." + target.Name;
            case not null:
                return target.Name;
        }

        string name = reference.Length > 2 && reference[1] == ':' ? reference[2..] : reference;
        int parenthesis = name.IndexOf('(', StringComparison.Ordinal);
        if (parenthesis >= 0)
        {
            name = name[..parenthesis];
        }

        int dot = name.LastIndexOf('.');
        return dot >= 0 ? name[(dot + 1)..] : name;
    }

    /// <summary>
    /// Removes the indentation every non-empty line of a code sample shares, and the empty lines
    /// around it.
    /// </summary>
    /// <param name="code">The code as written in the documentation.</param>
    /// <returns>The code without its common indentation.</returns>
    private static string Dedent(string code)
    {
        List<string> lines = code.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n').ToList();
        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[0]))
        {
            lines.RemoveAt(0);
        }

        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[^1]))
        {
            lines.RemoveAt(lines.Count - 1);
        }

        int indent = lines.Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Length - line.TrimStart().Length).DefaultIfEmpty(0).Min();
        return string.Join('\n', lines.Select(line => line.Length >= indent ? line[indent..].TrimEnd() : line.Trim()));
    }

    /// <summary>
    /// Trims the lines outside code fences and collapses runs of empty lines into one.
    /// </summary>
    /// <param name="markdown">The Markdown as assembled.</param>
    /// <returns>The tidied Markdown.</returns>
    private static string Tidy(string markdown)
    {
        List<string> output = new List<string>();
        bool fenced = false;
        foreach (string raw in markdown.Split('\n'))
        {
            string line = fenced ? raw.TrimEnd() : raw.Trim();
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                fenced = !fenced;
            }

            if (!fenced && line.Length == 0 && (output.Count == 0 || output[^1].Length == 0))
            {
                continue;
            }

            output.Add(line);
        }

        return string.Join('\n', output).Trim('\n');
    }

    /// <summary>
    /// Matches a run of white space in documentation prose.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"\s+")]
    private static partial Regex WhiteSpace();

    /// <summary>
    /// Appends one node of documentation as Markdown.
    /// </summary>
    /// <param name="builder">The Markdown written so far.</param>
    /// <param name="node">The node.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    private void Append(StringBuilder builder, XNode node, ISymbol context, string fromPage)
    {
        if (node is XText text)
        {
            builder.Append(MarkdownText.Escape(WhiteSpace().Replace(text.Value, " ")));
            return;
        }

        if (node is not XElement element)
        {
            return;
        }

        switch (element.Name.LocalName)
        {
            case "see":
            case "seealso":
                builder.Append(this.Reference(element, context, fromPage));
                break;
            case "paramref":
            case "typeparamref":
                builder.Append(MarkdownText.Code((string?)element.Attribute("name") ?? string.Empty));
                break;
            case "c":
                builder.Append(MarkdownText.Code(WhiteSpace().Replace(element.Value, " ").Trim()));
                break;
            case "code":
                builder.Append("\n\n```").Append((string?)element.Attribute("language") ?? (string?)element.Attribute("lang") ?? "csharp").Append('\n');
                builder.Append(Dedent(element.Value)).Append("\n```\n\n");
                break;
            case "para":
                builder.Append("\n\n");
                this.AppendChildren(builder, element, context, fromPage);
                builder.Append("\n\n");
                break;
            case "br":
                builder.Append("<br/>");
                break;
            case "b":
            case "strong":
                builder.Append("**");
                this.AppendChildren(builder, element, context, fromPage);
                builder.Append("**");
                break;
            case "i":
            case "em":
                builder.Append('*');
                this.AppendChildren(builder, element, context, fromPage);
                builder.Append('*');
                break;
            case "a":
                builder.Append(MarkdownText.Link(MarkdownText.Escape(element.Value.Trim()), (string?)element.Attribute("href")));
                break;
            case "list":
                this.AppendList(builder, element, context, fromPage);
                break;
            default:
                this.AppendChildren(builder, element, context, fromPage);
                break;
        }
    }

    /// <summary>
    /// Appends the child nodes of an element as Markdown.
    /// </summary>
    /// <param name="builder">The Markdown written so far.</param>
    /// <param name="element">The element.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    private void AppendChildren(StringBuilder builder, XElement element, ISymbol context, string fromPage)
    {
        foreach (XNode child in element.Nodes())
        {
            this.Append(builder, child, context, fromPage);
        }
    }

    /// <summary>
    /// Writes a reference: a link for a <c>cref</c> or <c>href</c>, code for a <c>langword</c>.
    /// </summary>
    /// <param name="element">The <c>see</c> or <c>seealso</c> element.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    /// <returns>The Markdown.</returns>
    private string Reference(XElement element, ISymbol context, string fromPage)
    {
        string? langword = (string?)element.Attribute("langword");
        if (langword is not null)
        {
            return MarkdownText.Code(langword);
        }

        string? href = (string?)element.Attribute("href");
        if (href is not null)
        {
            string label = element.Value.Trim();
            return MarkdownText.Link(MarkdownText.Escape(label.Length == 0 ? href : label), href);
        }

        string? reference = (string?)element.Attribute("cref");
        if (reference is null)
        {
            return MarkdownText.Escape(element.Value);
        }

        ISymbol? target = this.reader.ResolveReference(reference, context);
        string text = element.Value.Trim();
        string code = MarkdownText.Code(text.Length == 0 ? ReferenceText(target, reference) : text);
        string? url = target switch
        {
            INamedTypeSymbol type => this.links.TypeUrl(type, fromPage),
            null => null,
            _ => this.links.MemberUrl(target, fromPage),
        };

        return MarkdownText.Link(code, url);
    }

    /// <summary>
    /// Appends a documentation list as a Markdown bullet list, numbered list or table.
    /// </summary>
    /// <param name="builder">The Markdown written so far.</param>
    /// <param name="list">The <c>list</c> element.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="fromPage">The page the Markdown is written on.</param>
    private void AppendList(StringBuilder builder, XElement list, ISymbol context, string fromPage)
    {
        string kind = (string?)list.Attribute("type") ?? "bullet";
        builder.Append("\n\n");
        if (kind == "table")
        {
            XElement? header = list.Element("listheader");
            string term = header is null ? "Term" : this.RenderLine(header.Element("term"), context, fromPage);
            string description = header is null ? "Description" : this.RenderLine(header.Element("description"), context, fromPage);
            builder.Append("| ").Append(term).Append(" | ").Append(description).Append(" |\n|---|---|\n");
            foreach (XElement item in list.Elements("item"))
            {
                builder.Append("| ").Append(this.RenderLine(item.Element("term"), context, fromPage)).Append(" | ").Append(this.RenderLine(item.Element("description") ?? item, context, fromPage)).Append(" |\n");
            }

            builder.Append('\n');
            return;
        }

        int number = 1;
        foreach (XElement item in list.Elements("item"))
        {
            XElement? term = item.Element("term");
            XElement? description = item.Element("description");
            string content = term is not null && description is not null
                ? "**" + this.RenderLine(term, context, fromPage) + "**: " + this.RenderLine(description, context, fromPage)
                : this.RenderLine(description ?? term ?? item, context, fromPage);
            builder.Append(kind == "number" ? number.ToString(System.Globalization.CultureInfo.InvariantCulture) + ". " : "- ").Append(content).Append('\n');
            number++;
        }

        builder.Append('\n');
    }

    #endregion
}
