using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Every documented assembly and type, indexed by the documentation identifier so that a type
/// is found whichever compilation a reference to it came from.
/// </summary>
internal sealed class ReferenceCatalog
{
    #region Fields

    /// <summary>
    /// The documented types by documentation identifier.
    /// </summary>
    private readonly Dictionary<string, DocumentedType> types = new Dictionary<string, DocumentedType>(StringComparer.Ordinal);

    /// <summary>
    /// The documented assemblies by simple name.
    /// </summary>
    private readonly Dictionary<string, DocumentedAssembly> assemblies = new Dictionary<string, DocumentedAssembly>(StringComparer.Ordinal);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ReferenceCatalog"/> class, collecting the
    /// public types of each assembly and which documented types derive from which.
    /// </summary>
    /// <param name="assemblies">The documented assemblies, in the order the reference lists them.</param>
    public ReferenceCatalog(IReadOnlyList<DocumentedAssembly> assemblies)
    {
        this.Assemblies = assemblies;
        foreach (DocumentedAssembly assembly in assemblies)
        {
            this.assemblies[assembly.Name] = assembly;
            this.Collect(assembly, assembly.Symbol.GlobalNamespace);
        }

        foreach (DocumentedType type in this.types.Values)
        {
            INamedTypeSymbol? baseType = type.Symbol.BaseType;
            if (baseType is not null && this.TryGetType(baseType, out DocumentedType? parent))
            {
                parent.Derived.Add(type);
            }

            foreach (INamedTypeSymbol contract in type.Symbol.Interfaces)
            {
                if (this.TryGetType(contract, out DocumentedType? implemented))
                {
                    implemented.Derived.Add(type);
                }
            }
        }

        foreach (DocumentedType type in this.types.Values)
        {
            type.Derived.Sort((left, right) => string.CompareOrdinal(left.Id, right.Id));
        }

        this.Namespaces = this.types.Values
            .GroupBy(type => type.Namespace, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<DocumentedType>)group.OrderBy(type => type.Id, StringComparer.Ordinal).ToList(), StringComparer.Ordinal);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the documented assemblies, in the order the reference lists them.
    /// </summary>
    public IReadOnlyList<DocumentedAssembly> Assemblies { get; }

    /// <summary>
    /// Gets the documented types of each namespace, both sorted by name.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<DocumentedType>> Namespaces { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Finds the documented type a symbol refers to.
    /// </summary>
    /// <param name="symbol">The type, constructed or not, from any compilation.</param>
    /// <param name="type">The documented type, when there is one.</param>
    /// <returns><see langword="true"/> when the type has a page.</returns>
    public bool TryGetType(INamedTypeSymbol symbol, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out DocumentedType? type)
    {
        type = null;
        if (!this.assemblies.ContainsKey(symbol.ContainingAssembly?.Name ?? string.Empty))
        {
            return false;
        }

        string? identifier = symbol.OriginalDefinition.GetDocumentationCommentId();
        return identifier is not null && this.types.TryGetValue(identifier, out type);
    }

    /// <summary>
    /// Finds the documented assembly with the name of an assembly symbol.
    /// </summary>
    /// <param name="symbol">The assembly, from any compilation.</param>
    /// <returns>The documented assembly, or <see langword="null"/> when it is not documented.</returns>
    public DocumentedAssembly? FindAssembly(IAssemblySymbol? symbol)
    {
        return symbol is not null && this.assemblies.TryGetValue(symbol.Name, out DocumentedAssembly? assembly) ? assembly : null;
    }

    /// <summary>
    /// Adds the visible types of a namespace and of its nested namespaces, nested types
    /// included.
    /// </summary>
    /// <param name="assembly">The assembly being collected.</param>
    /// <param name="space">The namespace to walk.</param>
    private void Collect(DocumentedAssembly assembly, INamespaceSymbol space)
    {
        foreach (INamespaceSymbol nested in space.GetNamespaceMembers())
        {
            this.Collect(assembly, nested);
        }

        foreach (INamedTypeSymbol type in space.GetTypeMembers())
        {
            this.Collect(assembly, type);
        }
    }

    /// <summary>
    /// Adds a type and its nested types when they are visible.
    /// </summary>
    /// <param name="assembly">The assembly being collected.</param>
    /// <param name="type">The type to add.</param>
    private void Collect(DocumentedAssembly assembly, INamedTypeSymbol type)
    {
        if (!SymbolFacts.IsVisible(type))
        {
            return;
        }

        DocumentedType documented = new DocumentedType(type, assembly);
        if (this.types.TryAdd(documented.Id, documented))
        {
            assembly.Types.Add(documented);
        }

        foreach (INamedTypeSymbol nested in type.GetTypeMembers())
        {
            this.Collect(assembly, nested);
        }
    }

    #endregion
}
