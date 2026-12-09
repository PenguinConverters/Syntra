using System.Globalization;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Writes the pages that lead to the type pages: the entry page of the reference, one page per
/// assembly and one per namespace.
/// </summary>
internal sealed class IndexPageBuilder
{
    #region Constants

    /// <summary>
    /// The path of the entry page, relative to the root of the reference.
    /// </summary>
    public const string EntryPage = "README.md";

    /// <summary>
    /// The words the entry page opens its version line with, which mark a folder as a generated
    /// reference that a later run may replace.
    /// </summary>
    public const string GeneratedMarker = "Generated from ";

    #endregion

    #region Fields

    /// <summary>
    /// The documents in <c>docs/</c> that describe the projects building no assembly, by project
    /// folder.
    /// </summary>
    private static readonly Dictionary<string, (string Title, string Path)> ProjectDocuments = new Dictionary<string, (string Title, string Path)>(StringComparer.Ordinal)
    {
        ["Consumer.AzureSQL.Database"] = ("Database objects", "../api-database-objects.md"),
        ["tools/ConfigurationGenerator"] = ("Configuration generator", "../configuration-generator.md"),
    };

    /// <summary>
    /// The documented assemblies and types.
    /// </summary>
    private readonly ReferenceCatalog catalog;

    /// <summary>
    /// Resolves the targets of links.
    /// </summary>
    private readonly LinkResolver links;

    /// <summary>
    /// Reads documentation.
    /// </summary>
    private readonly DocumentationReader reader;

    /// <summary>
    /// Turns documentation into Markdown.
    /// </summary>
    private readonly MarkdownRenderer renderer;

    /// <summary>
    /// Links folders to the repository.
    /// </summary>
    private readonly SourceLinker source;

    /// <summary>
    /// The settings of the run.
    /// </summary>
    private readonly GeneratorSettings settings;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexPageBuilder"/> class.
    /// </summary>
    /// <param name="catalog">The documented assemblies and types.</param>
    /// <param name="links">Resolves the targets of links.</param>
    /// <param name="reader">Reads documentation.</param>
    /// <param name="renderer">Turns documentation into Markdown.</param>
    /// <param name="source">Links folders to the repository.</param>
    /// <param name="settings">The settings of the run.</param>
    public IndexPageBuilder(ReferenceCatalog catalog, LinkResolver links, DocumentationReader reader, MarkdownRenderer renderer, SourceLinker source, GeneratorSettings settings)
    {
        this.catalog = catalog;
        this.links = links;
        this.reader = reader;
        this.renderer = renderer;
        this.source = source;
        this.settings = settings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Writes the entry page: the version, the assemblies in solution order, the projects that
    /// build no assembly, and every namespace.
    /// </summary>
    /// <param name="projectsWithoutAssembly">The folders of the projects that build no assembly, in solution order.</param>
    /// <returns>The Markdown of the page.</returns>
    public string BuildEntry(IReadOnlyList<string> projectsWithoutAssembly)
    {
        MarkdownDocument document = new MarkdownDocument();
        document.Heading(1, "Syntra API reference");
        document.Line(GeneratedMarker + this.settings.Version + ", commit " + MarkdownText.Code(this.settings.Commit) + ". Do not edit: every file in this folder is replaced on each release.");
        document.Line();
        document.Line("The public types and members of every Syntra assembly and of the Keyra SDK, from their XML documentation. Types are filed by fully qualified namespace; each assembly has a page of its own under `assemblies/`, with its identity and what it references.");
        document.Line();

        document.Heading(2, "Assemblies");
        List<IReadOnlyList<string>> assemblies = new List<IReadOnlyList<string>>();
        foreach (DocumentedAssembly assembly in this.catalog.Assemblies)
        {
            string project = assembly.ProjectFolder is null ? "NuGet package" : MarkdownText.Link(MarkdownText.Escape(assembly.ProjectFolder), this.source.Folder(assembly.ProjectFolder));
            int namespaces = assembly.Types.Select(type => type.Namespace).Distinct(StringComparer.Ordinal).Count();
            assemblies.Add([
                MarkdownText.Link(MarkdownText.Escape(assembly.Name), assembly.PagePath),
                project,
                MarkdownText.Escape(assembly.Version),
                namespaces.ToString(CultureInfo.InvariantCulture),
                assembly.Types.Count.ToString(CultureInfo.InvariantCulture)]);
        }

        document.Table(["Assembly", "Project", "Version", "Namespaces", "Types"], assemblies);

        if (projectsWithoutAssembly.Count > 0)
        {
            document.Heading(2, "Projects without an assembly");
            List<IReadOnlyList<string>> projects = projectsWithoutAssembly
                .Select(folder => (IReadOnlyList<string>)[MarkdownText.Escape(folder), this.ProjectDocument(folder)])
                .ToList();
            document.Table(["Project", "Documentation"], projects);
        }

        document.Heading(2, "Namespaces");
        List<IReadOnlyList<string>> rows = this.catalog.Namespaces
            .Select(entry => (IReadOnlyList<string>)[
                MarkdownText.Link(MarkdownText.Escape(entry.Key), entry.Key + "/README.md"),
                entry.Value.Count.ToString(CultureInfo.InvariantCulture),
                string.Join(", ", entry.Value.Select(type => type.Assembly).Distinct().Select(assembly => MarkdownText.Link(MarkdownText.Escape(assembly.Name), assembly.PagePath)))])
            .ToList();
        document.Table(["Namespace", "Types", "Assemblies"], rows);
        return document.ToString();
    }

    /// <summary>
    /// Writes the page of an assembly: its identity, version, project, references and
    /// namespaces.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns>The Markdown of the page.</returns>
    public string BuildAssembly(DocumentedAssembly assembly)
    {
        string page = assembly.PagePath;
        MarkdownDocument document = new MarkdownDocument();
        document.Heading(1, MarkdownText.Escape(assembly.Name) + " assembly");
        document.Line(MarkdownText.Link("Syntra API reference", LinkResolver.Relative(page, EntryPage)));
        document.Line();

        List<IReadOnlyList<string>> facts =
        [
            ["Identity", MarkdownText.Code(assembly.Symbol.Identity.GetDisplayName())],
            ["Version", MarkdownText.Escape(assembly.Version)],
            ["Kind", assembly.IsExecutable ? "Executable" : "Library"],
            ["Source", assembly.ProjectFolder is null ? "NuGet package, no public source" : MarkdownText.Link(MarkdownText.Escape(assembly.ProjectFolder), this.source.Folder(assembly.ProjectFolder))],
        ];
        document.Table(["Property", "Value"], facts);


        List<IAssemblySymbol> references = References(assembly);
        List<DocumentedAssembly> documented = references
            .Select(reference => this.catalog.FindAssembly(reference))
            .OfType<DocumentedAssembly>()
            .Where(reference => reference.Name != assembly.Name)
            .Distinct()
            .OrderBy(reference => reference.Name, StringComparer.Ordinal)
            .ToList();
        List<IAssemblySymbol> others = references
            .Where(reference => this.catalog.FindAssembly(reference) is null && !IsRuntime(reference))
            .GroupBy(reference => reference.Name, StringComparer.Ordinal)
            .Select(group => group.First())
            .OrderBy(reference => reference.Name, StringComparer.Ordinal)
            .ToList();

        document.Heading(2, "References");
        if (documented.Count == 0 && others.Count == 0)
        {
            document.Line("Only the .NET runtime.");
            document.Line();
        }

        foreach (DocumentedAssembly reference in documented)
        {
            document.Line("- " + MarkdownText.Link(MarkdownText.Escape(reference.Name), LinkResolver.Relative(page, reference.PagePath)) + " " + MarkdownText.Escape(reference.Version));
        }

        if (documented.Count > 0)
        {
            document.Line();
        }

        if (others.Count > 0)
        {
            document.Line("<details><summary>Other assemblies (" + others.Count.ToString(CultureInfo.InvariantCulture) + ")</summary>");
            document.Line();
            foreach (IAssemblySymbol reference in others)
            {
                document.Line("- " + MarkdownText.Escape(reference.Name) + " " + reference.Identity.Version.ToString());
            }

            document.Line();
            document.Line("</details>");
            document.Line();
        }

        document.Heading(2, "Namespaces");
        List<IReadOnlyList<string>> rows = assembly.Types
            .GroupBy(type => type.Namespace, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => (IReadOnlyList<string>)[
                MarkdownText.Link(MarkdownText.Escape(group.Key), LinkResolver.Relative(page, group.Key + "/README.md")),
                group.Count().ToString(CultureInfo.InvariantCulture)])
            .ToList();
        if (rows.Count == 0)
        {
            document.Line("The assembly has no public types.");
            document.Line();
        }

        document.Table(["Namespace", "Types"], rows);
        return document.ToString();
    }

    /// <summary>
    /// Writes the page of a namespace: its types, each with its kind, assembly and summary.
    /// </summary>
    /// <param name="name">The fully qualified namespace.</param>
    /// <param name="types">The documented types of the namespace.</param>
    /// <returns>The Markdown of the page.</returns>
    public string BuildNamespace(string name, IReadOnlyList<DocumentedType> types)
    {
        string page = name + "/README.md";
        MarkdownDocument document = new MarkdownDocument();
        document.Heading(1, MarkdownText.Escape(name) + " namespace");
        document.Line(MarkdownText.Link("Syntra API reference", LinkResolver.Relative(page, EntryPage)));
        document.Line();

        List<IReadOnlyList<string>> rows = types
            .Select(type => (IReadOnlyList<string>)[
                this.links.Render(type.Symbol, page),
                SymbolFacts.KindKeyword(type.Symbol),
                MarkdownText.Link(MarkdownText.Escape(type.Assembly.Name), LinkResolver.Relative(page, type.Assembly.PagePath)),
                this.renderer.RenderLine(this.reader.Read(type.Symbol)?.Element("summary"), type.Symbol, page)])
            .ToList();
        document.Table(["Type", "Kind", "Assembly", "Description"], rows);
        return document.ToString();
    }

    /// <summary>
    /// Returns whether an assembly belongs to the .NET runtime, which every assembly references
    /// and no page lists.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns><see langword="true"/> for a runtime assembly.</returns>
    private static bool IsRuntime(IAssemblySymbol assembly)
    {
        string name = assembly.Name;
        return name is "System" or "mscorlib" or "netstandard" or "Microsoft.CSharp" or "Microsoft.VisualBasic" or "Microsoft.VisualBasic.Core"
            || name.StartsWith("System.", StringComparison.Ordinal)
            || name.StartsWith("Microsoft.Win32.", StringComparison.Ordinal);
    }

    /// <summary>
    /// Returns the assemblies an assembly references: those its compilation was given for a
    /// project, those its metadata names for a package.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns>The referenced assemblies.</returns>
    private static List<IAssemblySymbol> References(DocumentedAssembly assembly)
    {
        if (assembly.ProjectFolder is not null)
        {
            return assembly.Compilation.References
                .Select(reference => assembly.Compilation.GetAssemblyOrModuleSymbol(reference))
                .OfType<IAssemblySymbol>()
                .ToList();
        }

        return assembly.Symbol.Modules.SelectMany(module => module.ReferencedAssemblySymbols).ToList();
    }

    /// <summary>
    /// Returns the link to the document describing a project that builds no assembly, or to its
    /// folder when there is none.
    /// </summary>
    /// <param name="folder">The project folder.</param>
    /// <returns>The Markdown link.</returns>
    private string ProjectDocument(string folder)
    {
        return ProjectDocuments.TryGetValue(folder, out (string Title, string Path) known)
            ? MarkdownText.Link(MarkdownText.Escape(known.Title), known.Path)
            : MarkdownText.Link(MarkdownText.Escape(folder), this.source.Folder(folder));
    }

    #endregion
}
