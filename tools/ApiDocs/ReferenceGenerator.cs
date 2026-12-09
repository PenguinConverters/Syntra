using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Loads the solution from source, collects the documented assemblies and writes the complete
/// reference into the output folder.
/// </summary>
internal sealed class ReferenceGenerator
{
    #region Fields

    /// <summary>
    /// The package assemblies documented beside the solution's own. Any other referenced
    /// assembly stays undocumented until it is named here.
    /// </summary>
    private static readonly string[] PackageAssemblies = ["PenguinConverters.Keyra"];

    /// <summary>
    /// The encoding every page is written in: UTF-8 without a byte order mark.
    /// </summary>
    private static readonly UTF8Encoding PageEncoding = new UTF8Encoding(false);

    /// <summary>
    /// The settings of the run.
    /// </summary>
    private readonly GeneratorSettings settings;

    /// <summary>
    /// Receives progress messages.
    /// </summary>
    private readonly TextWriter output;

    /// <summary>
    /// Receives warnings and errors.
    /// </summary>
    private readonly TextWriter error;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ReferenceGenerator"/> class.
    /// </summary>
    /// <param name="settings">The settings of the run.</param>
    /// <param name="output">Receives progress messages.</param>
    /// <param name="error">Receives warnings and errors.</param>
    public ReferenceGenerator(GeneratorSettings settings, TextWriter output, TextWriter error)
    {
        this.settings = settings;
        this.output = output;
        this.error = error;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Generates the reference.
    /// </summary>
    /// <param name="cancellationToken">Stops the run.</param>
    /// <returns>0 when the reference was written, 1 when it was not.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(this.settings.SolutionPath))
        {
            await this.error.WriteLineAsync("The solution " + this.settings.SolutionPath + " does not exist.").ConfigureAwait(false);
            return 1;
        }

        if (!this.PrepareOutput())
        {
            return 1;
        }

        Dictionary<string, string> properties = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Configuration"] = "Release",
            ["Version"] = this.settings.Version,
        };

        using MSBuildWorkspace workspace = MSBuildWorkspace.Create(properties);
        using IDisposable subscription = workspace.RegisterWorkspaceFailedHandler(failure => this.error.WriteLine("warning: " + failure.Diagnostic.Message));
        await this.output.WriteLineAsync("Loading " + this.settings.SolutionPath).ConfigureAwait(false);
        Solution solution = await workspace.OpenSolutionAsync(this.settings.SolutionPath, cancellationToken: cancellationToken).ConfigureAwait(false);

        List<DocumentedAssembly>? assemblies = await this.LoadAssembliesAsync(solution, cancellationToken).ConfigureAwait(false);
        if (assemblies is null)
        {
            return 1;
        }

        ReferenceCatalog catalog = new ReferenceCatalog(assemblies);
        LinkResolver links = new LinkResolver(catalog);
        DocumentationReader reader = new DocumentationReader(catalog);
        MarkdownRenderer renderer = new MarkdownRenderer(links, reader);
        SourceLinker source = new SourceLinker(this.settings);
        IndexPageBuilder index = new IndexPageBuilder(catalog, links, reader, renderer, source, this.settings);
        TypePageBuilder types = new TypePageBuilder(links, reader, renderer, source);

        int pages = 0;
        this.Write(IndexPageBuilder.EntryPage, index.BuildEntry(this.ProjectsWithoutAssembly()));
        pages++;
        foreach (DocumentedAssembly assembly in catalog.Assemblies)
        {
            this.Write(assembly.PagePath, index.BuildAssembly(assembly));
            pages++;
        }

        foreach (KeyValuePair<string, IReadOnlyList<DocumentedType>> space in catalog.Namespaces)
        {
            cancellationToken.ThrowIfCancellationRequested();
            this.Write(space.Key + "/README.md", index.BuildNamespace(space.Key, space.Value));
            pages++;
            foreach (DocumentedType type in space.Value)
            {
                this.Write(type.PagePath, types.Build(type));
                pages++;
            }
        }

        await this.output.WriteLineAsync(string.Create(CultureInfo.InvariantCulture, $"Wrote {pages} pages for {catalog.Assemblies.Count} assemblies and {catalog.Namespaces.Count} namespaces to {this.settings.OutputPath}")).ConfigureAwait(false);
        return 0;
    }

    /// <summary>
    /// Returns the version a package assembly ships in: its informational version without build
    /// metadata, or its assembly version when it carries none.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns>The version.</returns>
    private static string PackageVersion(IAssemblySymbol assembly)
    {
        AttributeData? informational = assembly.GetAttributes().FirstOrDefault(attribute => attribute.AttributeClass?.ToDisplayString() == typeof(AssemblyInformationalVersionAttribute).FullName);
        string? version = informational?.ConstructorArguments.FirstOrDefault().Value as string;
        if (string.IsNullOrWhiteSpace(version))
        {
            return assembly.Identity.Version.ToString();
        }

        int metadata = version.IndexOf('+', StringComparison.Ordinal);
        return metadata < 0 ? version : version[..metadata];
    }

    /// <summary>
    /// Returns whether a project of the solution filter is documented: a C# project that is
    /// neither a test project nor a tool.
    /// </summary>
    /// <param name="path">The project path, relative to the repository root.</param>
    /// <returns><see langword="true"/> when the project's assembly is documented.</returns>
    private static bool IsDocumentedProject(string path)
    {
        return path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
            && !Path.GetFileNameWithoutExtension(path).EndsWith(".Tests", StringComparison.Ordinal)
            && !path.StartsWith("tools/", StringComparison.Ordinal);
    }

    /// <summary>
    /// Compiles every documented project in solution order and adds the documented package
    /// assemblies after them.
    /// </summary>
    /// <param name="solution">The loaded solution.</param>
    /// <param name="cancellationToken">Stops the run.</param>
    /// <returns>The documented assemblies, or <see langword="null"/> when a project did not compile.</returns>
    private async Task<List<DocumentedAssembly>?> LoadAssembliesAsync(Solution solution, CancellationToken cancellationToken)
    {
        string root = Path.GetFullPath(this.settings.RepositoryRoot);
        Dictionary<string, Project> projects = new Dictionary<string, Project>(StringComparer.OrdinalIgnoreCase);
        foreach (Project project in solution.Projects.Where(project => project.FilePath is not null))
        {
            projects.TryAdd(SolutionReader.Normalize(Path.GetRelativePath(root, project.FilePath!)), project);
        }

        List<DocumentedAssembly> assemblies = new List<DocumentedAssembly>();
        bool failed = false;
        foreach (string path in SolutionReader.ReadProjectPaths(this.settings.SolutionPath).Where(IsDocumentedProject))
        {
            if (!projects.TryGetValue(path, out Project? project))
            {
                await this.error.WriteLineAsync("error: the project " + path + " did not load.").ConfigureAwait(false);
                failed = true;
                continue;
            }

            Compilation? compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            if (compilation is null)
            {
                await this.error.WriteLineAsync("error: the project " + path + " has no compilation.").ConfigureAwait(false);
                failed = true;
                continue;
            }

            List<Diagnostic> errors = compilation.GetDiagnostics(cancellationToken).Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();
            if (errors.Count > 0)
            {
                await this.error.WriteLineAsync(string.Create(CultureInfo.InvariantCulture, $"error: the project {path} has {errors.Count} compile errors. Restore the solution first.")).ConfigureAwait(false);
                foreach (Diagnostic diagnostic in errors.Take(5))
                {
                    await this.error.WriteLineAsync("  " + diagnostic.ToString()).ConfigureAwait(false);
                }

                failed = true;
                continue;
            }

            string folder = Path.GetDirectoryName(path)?.Replace('\\', '/') ?? path;
            assemblies.Add(new DocumentedAssembly(compilation.Assembly, compilation, folder, this.settings.Version));
        }

        if (failed)
        {
            return null;
        }

        foreach (string name in PackageAssemblies)
        {
            DocumentedAssembly? package = FindPackage(assemblies, name);
            if (package is null)
            {
                await this.error.WriteLineAsync("warning: no project references " + name + "; it is not documented.").ConfigureAwait(false);
                continue;
            }

            assemblies.Add(package);
        }

        return assemblies;
    }

    /// <summary>
    /// Finds a package assembly among the references of the documented projects.
    /// </summary>
    /// <param name="assemblies">The documented project assemblies.</param>
    /// <param name="name">The simple name of the package assembly.</param>
    /// <returns>The package assembly, or <see langword="null"/> when no project references it.</returns>
    private static DocumentedAssembly? FindPackage(List<DocumentedAssembly> assemblies, string name)
    {
        foreach (DocumentedAssembly project in assemblies)
        {
            foreach (MetadataReference reference in project.Compilation.References)
            {
                if (project.Compilation.GetAssemblyOrModuleSymbol(reference) is IAssemblySymbol symbol && symbol.Name == name)
                {
                    return new DocumentedAssembly(symbol, project.Compilation, null, PackageVersion(symbol));
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Returns the folders of the solution's projects that build no assembly, such as database
    /// and script projects, in solution order.
    /// </summary>
    /// <returns>The project folders.</returns>
    private List<string> ProjectsWithoutAssembly()
    {
        string solutionFile = SolutionReader.ReadSolutionFile(this.settings.SolutionPath);
        return SolutionReader.ReadProjectPaths(solutionFile)
            .Where(path => !path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
            .Select(path => Path.GetDirectoryName(path)?.Replace('\\', '/') ?? path)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// Empties the output folder. A folder that holds anything but an earlier reference is left
    /// alone and the run stops, so a mistyped path cannot delete unrelated files.
    /// </summary>
    /// <returns><see langword="true"/> when the folder is ready to write into.</returns>
    private bool PrepareOutput()
    {
        string path = this.settings.OutputPath;
        if (Directory.Exists(path) && Directory.EnumerateFileSystemEntries(path).Any())
        {
            string entry = Path.Combine(path, IndexPageBuilder.EntryPage);
            bool generated = File.Exists(entry) && File.ReadLines(entry).Take(5).Any(line => line.StartsWith(IndexPageBuilder.GeneratedMarker, StringComparison.Ordinal));
            if (!generated)
            {
                this.error.WriteLine("error: " + path + " is not empty and holds no earlier reference. Give an empty or new folder.");
                return false;
            }

            Directory.Delete(path, true);
        }

        Directory.CreateDirectory(path);
        return true;
    }

    /// <summary>
    /// Writes one page, creating its folder.
    /// </summary>
    /// <param name="page">The page path, relative to the root of the reference.</param>
    /// <param name="markdown">The content of the page.</param>
    private void Write(string page, string markdown)
    {
        string path = Path.Combine(this.settings.OutputPath, page.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, markdown, PageEncoding);
    }

    #endregion
}
