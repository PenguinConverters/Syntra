using System.Globalization;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Links a symbol declared in the repository to the line that declares it, at the tag the
/// reference was generated from.
/// </summary>
internal sealed class SourceLinker
{
    #region Fields

    /// <summary>
    /// The settings of the run, which name the repository, its root and the tag.
    /// </summary>
    private readonly GeneratorSettings settings;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SourceLinker"/> class.
    /// </summary>
    /// <param name="settings">The settings of the run.</param>
    public SourceLinker(GeneratorSettings settings)
    {
        this.settings = settings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns the web address of a folder of the repository at the tag.
    /// </summary>
    /// <param name="folder">The folder, relative to the repository root.</param>
    /// <returns>The address.</returns>
    public string Folder(string folder)
    {
        return this.settings.RepositoryUrl + "/tree/" + this.settings.Version + "/" + folder;
    }

    /// <summary>
    /// Returns a Markdown link to the line declaring a symbol, or <see langword="null"/> when the
    /// symbol is not declared in a file of the repository, such as one from a package or a
    /// generated file.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>The link, or <see langword="null"/>.</returns>
    public string? Link(ISymbol symbol)
    {
        string root = Path.GetFullPath(this.settings.RepositoryRoot);
        IEnumerable<(string Path, int Line)> candidates = symbol.Locations
            .Where(location => location.IsInSource && location.SourceTree is not null)
            .Select(location => (Path: Path.GetFullPath(location.SourceTree!.FilePath), Line: location.GetLineSpan().StartLinePosition.Line + 1))
            .Select(candidate => (Path: SolutionReader.Normalize(Path.GetRelativePath(root, candidate.Path)), candidate.Line))
            .Where(candidate => !candidate.Path.StartsWith("../", StringComparison.Ordinal) && !candidate.Path.Contains("/obj/", StringComparison.Ordinal) && !Path.IsPathRooted(candidate.Path))
            .OrderBy(candidate => candidate.Path, StringComparer.Ordinal)
            .ThenBy(candidate => candidate.Line);

        foreach ((string path, int line) in candidates)
        {
            string lineText = line.ToString(CultureInfo.InvariantCulture);
            string url = this.settings.RepositoryUrl + "/blob/" + this.settings.Version + "/" + path + "#L" + lineText;
            return MarkdownText.Link(MarkdownText.Escape(path) + " line " + lineText, url);
        }

        return null;
    }

    #endregion
}
