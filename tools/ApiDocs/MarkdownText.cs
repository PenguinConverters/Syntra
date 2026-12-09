using System.Text;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Escapes text for Markdown and builds the small inline constructs the pages use.
/// </summary>
internal static class MarkdownText
{
    #region Methods

    /// <summary>
    /// Escapes text so that Markdown and HTML show it literally, table separators included.
    /// </summary>
    /// <param name="text">The text to escape.</param>
    /// <returns>The escaped text.</returns>
    public static string Escape(string text)
    {
        StringBuilder builder = new StringBuilder(text.Length);
        foreach (char character in text)
        {
            switch (character)
            {
                case '<':
                    builder.Append("&lt;");
                    break;
                case '>':
                    builder.Append("&gt;");
                    break;
                case '&':
                    builder.Append("&amp;");
                    break;
                case '\\':
                case '`':
                case '*':
                case '_':
                case '[':
                case ']':
                case '|':
                    builder.Append('\\').Append(character);
                    break;
                default:
                    builder.Append(character);
                    break;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Wraps text in an inline code span, widening the fence when the text holds a backtick.
    /// </summary>
    /// <param name="text">The text to show as code.</param>
    /// <returns>The code span.</returns>
    public static string Code(string text)
    {
        return text.Contains('`', StringComparison.Ordinal) ? "`` " + text + " ``" : "`" + text + "`";
    }

    /// <summary>
    /// Builds a link, or returns the text alone when there is nowhere to link to.
    /// </summary>
    /// <param name="text">The link text, already escaped.</param>
    /// <param name="url">The target, or <see langword="null"/> for none.</param>
    /// <param name="title">The tooltip, or <see langword="null"/> for none.</param>
    /// <returns>The Markdown for the link.</returns>
    public static string Link(string text, string? url, string? title = null)
    {
        if (url is null)
        {
            return text;
        }

        return title is null ? "[" + text + "](" + url + ")" : "[" + text + "](" + url + " \"" + title.Replace("\"", "'", StringComparison.Ordinal) + "\")";
    }

    /// <summary>
    /// Collapses Markdown into one line so that it fits in a table cell.
    /// </summary>
    /// <param name="markdown">The Markdown to collapse.</param>
    /// <returns>The single-line Markdown.</returns>
    public static string SingleLine(string markdown)
    {
        string[] lines = markdown.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return string.Join(' ', lines.Where(line => !line.StartsWith("```", StringComparison.Ordinal)));
    }

    #endregion
}
