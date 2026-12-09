using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// An assembly the reference documents: one built from a project of the solution, or one read
/// from a referenced package.
/// </summary>
internal sealed class DocumentedAssembly
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentedAssembly"/> class.
    /// </summary>
    /// <param name="symbol">The assembly.</param>
    /// <param name="compilation">The compilation that built the assembly, or that references it.</param>
    /// <param name="projectFolder">The project folder relative to the repository root, or <see langword="null"/> for a package.</param>
    /// <param name="version">The release or package version the assembly ships in.</param>
    public DocumentedAssembly(IAssemblySymbol symbol, Compilation compilation, string? projectFolder, string version)
    {
        this.Symbol = symbol;
        this.Compilation = compilation;
        this.ProjectFolder = projectFolder;
        this.Version = version;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the assembly.
    /// </summary>
    public IAssemblySymbol Symbol { get; }

    /// <summary>
    /// Gets the compilation that built the assembly, or for a package one that references it.
    /// Documentation references are resolved against it.
    /// </summary>
    public Compilation Compilation { get; }

    /// <summary>
    /// Gets the project folder relative to the repository root, or <see langword="null"/> when
    /// the assembly comes from a package and has no public source.
    /// </summary>
    public string? ProjectFolder { get; }

    /// <summary>
    /// Gets the release or package version the assembly ships in.
    /// </summary>
    public string Version { get; }

    /// <summary>
    /// Gets the simple name of the assembly.
    /// </summary>
    public string Name => this.Symbol.Name;

    /// <summary>
    /// Gets the path of the assembly's page, relative to the root of the reference.
    /// </summary>
    public string PagePath => "assemblies/" + this.Name + ".md";

    /// <summary>
    /// Gets whether the assembly is a program rather than a library.
    /// </summary>
    public bool IsExecutable => this.Compilation.Assembly.Equals(this.Symbol, SymbolEqualityComparer.Default) && this.Compilation.Options.OutputKind is OutputKind.ConsoleApplication or OutputKind.WindowsApplication;

    /// <summary>
    /// Gets the documented types of the assembly, nested types included.
    /// </summary>
    public List<DocumentedType> Types { get; } = new List<DocumentedType>();

    #endregion
}
