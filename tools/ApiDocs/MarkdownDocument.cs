using System.Text;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Accumulates the lines of one Markdown page, always separated by a line feed so that the
/// output is the same on every operating system.
/// </summary>
internal sealed class MarkdownDocument
{
    #region Fields

    /// <summary>
    /// The page written so far.
    /// </summary>
    private readonly StringBuilder builder = new StringBuilder();

    #endregion

    #region Methods

    /// <summary>
    /// Appends one line.
    /// </summary>
    /// <param name="text">The line, without a line break.</param>
    public void Line(string text = "")
    {
        this.builder.Append(text).Append('\n');
    }

    /// <summary>
    /// Appends a heading followed by an empty line.
    /// </summary>
    /// <param name="level">The heading level, from 1 to 6.</param>
    /// <param name="text">The heading text, already escaped.</param>
    public void Heading(int level, string text)
    {
        this.Line(new string('#', level) + " " + text);
        this.Line();
    }

    /// <summary>
    /// Appends a block of Markdown followed by an empty line; appends nothing when the block is
    /// empty.
    /// </summary>
    /// <param name="markdown">The block, which may span several lines.</param>
    public void Block(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return;
        }

        foreach (string line in markdown.Split('\n'))
        {
            this.Line(line);
        }

        this.Line();
    }

    /// <summary>
    /// Appends a fenced code block followed by an empty line.
    /// </summary>
    /// <param name="code">The code, which may span several lines.</param>
    /// <param name="language">The language the fence names.</param>
    public void CodeBlock(string code, string language = "csharp")
    {
        this.Line("```" + language);
        foreach (string line in code.Split('\n'))
        {
            this.Line(line);
        }

        this.Line("```");
        this.Line();
    }

    /// <summary>
    /// Appends a table followed by an empty line; appends nothing when there are no rows.
    /// </summary>
    /// <param name="headers">The column headings.</param>
    /// <param name="rows">The rows, each with one cell per heading, already escaped.</param>
    public void Table(IReadOnlyList<string> headers, IReadOnlyCollection<IReadOnlyList<string>> rows)
    {
        if (rows.Count == 0)
        {
            return;
        }

        this.Line("| " + string.Join(" | ", headers) + " |");
        this.Line("|" + string.Concat(Enumerable.Repeat("---|", headers.Count)));
        foreach (IReadOnlyList<string> row in rows)
        {
            this.Line("| " + string.Join(" | ", row.Select(cell => cell.Length == 0 ? " " : cell)) + " |");
        }

        this.Line();
    }

    /// <summary>
    /// Returns the page, ending with exactly one line feed.
    /// </summary>
    /// <returns>The Markdown of the page.</returns>
    public override string ToString()
    {
        return this.builder.ToString().TrimEnd('\n') + "\n";
    }

    #endregion
}
