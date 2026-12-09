using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Reads the XML documentation of a symbol, from source or from the documentation file beside
/// a referenced assembly, and resolves <c>&lt;inheritdoc/&gt;</c> against the base member, the
/// implemented interface member or the member a <c>cref</c> names.
/// </summary>
internal sealed class DocumentationReader
{
    #region Constants

    /// <summary>
    /// The deepest chain of inherited documentation that is followed.
    /// </summary>
    private const int MaximumDepth = 8;

    #endregion

    #region Fields

    /// <summary>
    /// The documented assemblies, whose compilations resolve documentation identifiers.
    /// </summary>
    private readonly ReferenceCatalog catalog;

    /// <summary>
    /// The documentation already read, by documentation identifier.
    /// </summary>
    private readonly Dictionary<string, XElement?> cache = new Dictionary<string, XElement?>(StringComparer.Ordinal);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentationReader"/> class.
    /// </summary>
    /// <param name="catalog">The documented assemblies.</param>
    public DocumentationReader(ReferenceCatalog catalog)
    {
        this.catalog = catalog;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns the documentation of a symbol with inherited documentation filled in.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>The <c>member</c> element, or <see langword="null"/> when the symbol has no documentation.</returns>
    public XElement? Read(ISymbol symbol)
    {
        ISymbol definition = symbol.OriginalDefinition;
        string? identifier = definition.GetDocumentationCommentId();
        if (identifier is null)
        {
            return this.Resolve(definition, 0);
        }

        if (!this.cache.TryGetValue(identifier, out XElement? documentation))
        {
            documentation = this.Resolve(definition, 0);
            this.cache[identifier] = documentation;
        }

        return documentation;
    }

    /// <summary>
    /// Finds the symbol a <c>cref</c> names, looking first in the compilation of the symbol
    /// whose documentation holds it and then in every other documented compilation.
    /// </summary>
    /// <param name="reference">The documentation identifier, such as <c>T:Namespace.Type</c>.</param>
    /// <param name="context">The symbol whose documentation holds the reference.</param>
    /// <returns>The symbol, or <see langword="null"/> when it cannot be found.</returns>
    public ISymbol? ResolveReference(string reference, ISymbol context)
    {
        if (reference.Length < 3 || reference[1] != ':' || reference[0] == '!')
        {
            return null;
        }

        DocumentedAssembly? home = this.catalog.FindAssembly(context.ContainingAssembly);
        IEnumerable<Compilation> compilations = this.catalog.Assemblies.Select(assembly => assembly.Compilation);
        if (home is not null)
        {
            compilations = compilations.Prepend(home.Compilation);
        }

        foreach (Compilation compilation in compilations.Distinct())
        {
            ISymbol? found = DocumentationCommentId.GetFirstSymbolForDeclarationId(reference, compilation);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>
    /// Parses the documentation of a symbol as it is written, without inheriting anything.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>The <c>member</c> element, or <see langword="null"/> when there is none or it is not well formed.</returns>
    private static XElement? Parse(ISymbol symbol)
    {
        string? xml = symbol.GetDocumentationCommentXml(expandIncludes: true);
        if (string.IsNullOrWhiteSpace(xml))
        {
            return null;
        }

        try
        {
            XElement element = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
            return element.HasElements ? element : null;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    /// <summary>
    /// Returns the member a symbol inherits documentation from when no <c>cref</c> says: the
    /// overridden member, the implemented interface member, or for a type its base type or first
    /// interface.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <returns>The source of the documentation, or <see langword="null"/> when there is none.</returns>
    private static ISymbol? FindInheritedSource(ISymbol symbol)
    {
        switch (symbol)
        {
            case IMethodSymbol { OverriddenMethod: not null } method:
                return method.OverriddenMethod;
            case IPropertySymbol { OverriddenProperty: not null } property:
                return property.OverriddenProperty;
            case IEventSymbol { OverriddenEvent: not null } @event:
                return @event.OverriddenEvent;
            case INamedTypeSymbol type:
                if (type.BaseType is not null && type.BaseType.SpecialType is SpecialType.None)
                {
                    return type.BaseType;
                }

                return type.Interfaces.FirstOrDefault();
        }

        INamedTypeSymbol? containing = symbol.ContainingType;
        if (containing is null)
        {
            return null;
        }

        foreach (INamedTypeSymbol contract in containing.AllInterfaces)
        {
            foreach (ISymbol candidate in contract.GetMembers(symbol.Name))
            {
                ISymbol? implementation = containing.FindImplementationForInterfaceMember(candidate);
                if (implementation is not null && SymbolEqualityComparer.Default.Equals(implementation.OriginalDefinition, symbol))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Returns whether two documentation elements describe the same thing, so that the one
    /// written on the symbol itself wins over the inherited one.
    /// </summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns><see langword="true"/> when they have the same name and the same target.</returns>
    private static bool SameTarget(XElement left, XElement right)
    {
        return left.Name == right.Name
            && string.Equals((string?)left.Attribute("name"), (string?)right.Attribute("name"), StringComparison.Ordinal)
            && string.Equals((string?)left.Attribute("cref"), (string?)right.Attribute("cref"), StringComparison.Ordinal);
    }

    /// <summary>
    /// Reads the documentation of a symbol and fills in what it inherits.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="depth">How many inheritance steps led here.</param>
    /// <returns>The <c>member</c> element, or <see langword="null"/>.</returns>
    private XElement? Resolve(ISymbol symbol, int depth)
    {
        XElement? own = Parse(symbol);
        XElement? inherit = own?.Element("inheritdoc");
        if ((own is not null && inherit is null) || depth >= MaximumDepth)
        {
            return own;
        }

        string? reference = (string?)inherit?.Attribute("cref");
        ISymbol? source = reference is null ? FindInheritedSource(symbol) : this.ResolveReference(reference, symbol);
        XElement? inherited = source is null ? null : this.Resolve(source.OriginalDefinition, depth + 1);
        if (inherited is null)
        {
            inherit?.Remove();
            return own;
        }

        XElement merged = new XElement("member");
        if (own is not null)
        {
            merged.Add(own.Elements().Where(element => element.Name != "inheritdoc").Select(element => new XElement(element)));
        }

        foreach (XElement element in inherited.Elements())
        {
            if (!merged.Elements().Any(existing => SameTarget(existing, element)))
            {
                merged.Add(new XElement(element));
            }
        }

        return merged;
    }

    #endregion
}
