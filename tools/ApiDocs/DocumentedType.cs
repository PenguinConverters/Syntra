using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// A type that has a page in the reference.
/// </summary>
internal sealed class DocumentedType
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentedType"/> class.
    /// </summary>
    /// <param name="symbol">The type.</param>
    /// <param name="assembly">The documented assembly that declares the type.</param>
    public DocumentedType(INamedTypeSymbol symbol, DocumentedAssembly assembly)
    {
        this.Symbol = symbol;
        this.Assembly = assembly;
        this.Id = symbol.GetDocumentationCommentId() ?? SymbolFacts.PagePath(symbol);
        this.Namespace = SymbolFacts.NamespaceName(symbol);
        this.PagePath = SymbolFacts.PagePath(symbol);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the type.
    /// </summary>
    public INamedTypeSymbol Symbol { get; }

    /// <summary>
    /// Gets the documented assembly that declares the type.
    /// </summary>
    public DocumentedAssembly Assembly { get; }

    /// <summary>
    /// Gets the documentation identifier of the type, such as <c>T:Namespace.Type`1</c>, which
    /// identifies it across compilations.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the namespace the type is filed under.
    /// </summary>
    public string Namespace { get; }

    /// <summary>
    /// Gets the path of the type's page, relative to the root of the reference.
    /// </summary>
    public string PagePath { get; }

    /// <summary>
    /// Gets the documented types that derive from this one or, for an interface, implement it
    /// directly.
    /// </summary>
    public List<DocumentedType> Derived { get; } = new List<DocumentedType>();

    #endregion
}
