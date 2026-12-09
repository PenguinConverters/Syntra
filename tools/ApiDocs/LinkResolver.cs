using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Decides where a reference to a type or member points: to its page in this reference, to
/// Microsoft's API browser, or nowhere. Writes types as Markdown with every part that can be
/// linked linked.
/// </summary>
internal sealed class LinkResolver
{
    #region Constants

    /// <summary>
    /// The root of Microsoft's .NET API browser.
    /// </summary>
    private const string MicrosoftApiRoot = "https://learn.microsoft.com/dotnet/api/";

    #endregion

    #region Fields

    /// <summary>
    /// The prefixes of the assembly names Microsoft documents in its .NET API browser: the
    /// runtime, the extensions, and the Azure and data client libraries.
    /// </summary>
    private static readonly string[] MicrosoftPrefixes =
    [
        "System.",
        "Microsoft.Extensions",
        "Microsoft.AspNetCore",
        "Microsoft.Win32.",
        "Microsoft.Data.SqlClient",
        "Microsoft.Identity.Client",
        "Microsoft.Identity.Web",
        "Microsoft.OData",
        "Azure.",
    ];

    /// <summary>
    /// The assembly names Microsoft documents that no prefix covers.
    /// </summary>
    private static readonly HashSet<string> MicrosoftNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "System",
        "mscorlib",
        "netstandard",
        "Microsoft.CSharp",
        "Microsoft.VisualBasic",
    };

    /// <summary>
    /// The documented assemblies and types.
    /// </summary>
    private readonly ReferenceCatalog catalog;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="LinkResolver"/> class.
    /// </summary>
    /// <param name="catalog">The documented assemblies and types.</param>
    public LinkResolver(ReferenceCatalog catalog)
    {
        this.catalog = catalog;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns whether Microsoft's .NET API browser documents the types of an assembly.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <returns><see langword="true"/> for the runtime and the Microsoft libraries it covers.</returns>
    public static bool IsMicrosoftDocumented(IAssemblySymbol? assembly)
    {
        if (assembly is null)
        {
            return false;
        }

        string name = assembly.Name;
        return MicrosoftNames.Contains(name) || MicrosoftPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal));
    }

    /// <summary>
    /// Returns the path from one page of the reference to another.
    /// </summary>
    /// <param name="fromPage">The page the link is on, relative to the root of the reference.</param>
    /// <param name="toPage">The page the link points at, relative to the root of the reference.</param>
    /// <returns>The relative path.</returns>
    public static string Relative(string fromPage, string toPage)
    {
        int slash = fromPage.LastIndexOf('/');
        if (slash < 0)
        {
            return toPage;
        }

        string folder = fromPage[..(slash + 1)];
        return toPage.StartsWith(folder, StringComparison.Ordinal) ? toPage[folder.Length..] : "../" + toPage;
    }

    /// <summary>
    /// Returns where a type points: its page, its Microsoft API page, or <see langword="null"/>
    /// when it is documented nowhere this reference links to.
    /// </summary>
    /// <param name="type">The type, constructed or not.</param>
    /// <param name="fromPage">The page the link is on.</param>
    /// <returns>The link target, or <see langword="null"/>.</returns>
    public string? TypeUrl(INamedTypeSymbol type, string fromPage)
    {
        INamedTypeSymbol definition = type.OriginalDefinition;
        if (this.catalog.TryGetType(definition, out DocumentedType? documented))
        {
            return Relative(fromPage, documented.PagePath);
        }

        return IsMicrosoftDocumented(definition.ContainingAssembly) ? MicrosoftApiRoot + MicrosoftName(definition) : null;
    }

    /// <summary>
    /// Returns where a member points: its anchor on its type's page, its Microsoft API page, or
    /// <see langword="null"/> when it is documented nowhere this reference links to.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="fromPage">The page the link is on.</param>
    /// <returns>The link target, or <see langword="null"/>.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Microsoft API page names are lower case.")]
    public string? MemberUrl(ISymbol member, string fromPage)
    {
        INamedTypeSymbol? containing = member.ContainingType?.OriginalDefinition;
        if (containing is null)
        {
            return null;
        }

        if (this.catalog.TryGetType(containing, out DocumentedType? documented))
        {
            if (!SymbolFacts.IsDocumentedMember(member.OriginalDefinition))
            {
                return Relative(fromPage, documented.PagePath);
            }

            string anchor = "#" + SymbolFacts.Anchor(member);
            return documented.PagePath == fromPage ? anchor : Relative(fromPage, documented.PagePath) + anchor;
        }

        if (!IsMicrosoftDocumented(containing.ContainingAssembly))
        {
            return null;
        }

        string memberName = member is IMethodSymbol { MethodKind: MethodKind.Constructor } ? "-ctor" : member.Name.ToLowerInvariant();
        return MicrosoftApiRoot + MicrosoftName(containing) + "." + memberName;
    }

    /// <summary>
    /// Writes a type as Markdown, linking the type and each of its type arguments where they
    /// are documented, with the fully qualified name as the tooltip.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="fromPage">The page the type is written on.</param>
    /// <returns>The Markdown.</returns>
    public string Render(ITypeSymbol type, string fromPage)
    {
        switch (type)
        {
            case IArrayTypeSymbol array:
                return this.Render(array.ElementType, fromPage) + "[" + new string(',', array.Rank - 1) + "]" + NullableSuffix(array);
            case IPointerTypeSymbol pointer:
                return this.Render(pointer.PointedAtType, fromPage) + "\\*";
            case ITypeParameterSymbol parameter:
                return MarkdownText.Escape(parameter.Name) + NullableSuffix(parameter);
            case INamedTypeSymbol named:
                return this.RenderNamed(named, fromPage);
            default:
                return MarkdownText.Escape(type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat));
        }
    }

    /// <summary>
    /// Returns the name Microsoft's API browser files a type under: its full metadata name in
    /// lower case, with a dash and the number of type parameters for a generic type.
    /// </summary>
    /// <param name="type">The type definition.</param>
    /// <returns>The page name.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Microsoft API page names are lower case.")]
    private static string MicrosoftName(INamedTypeSymbol type)
    {
        string space = SymbolFacts.NamespaceName(type);
        return ((space == "global" ? string.Empty : space + ".") + SymbolFacts.FileName(type)).ToLowerInvariant();
    }

    /// <summary>
    /// Returns the question mark of a reference type annotated as nullable.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><c>?</c> or an empty string.</returns>
    private static string NullableSuffix(ITypeSymbol type)
    {
        return type.NullableAnnotation == NullableAnnotation.Annotated && !type.IsValueType ? "?" : string.Empty;
    }

    /// <summary>
    /// Writes a named type: a tuple, a nullable value type, or a type with its type arguments.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="fromPage">The page the type is written on.</param>
    /// <returns>The Markdown.</returns>
    private string RenderNamed(INamedTypeSymbol type, string fromPage)
    {
        if (type.IsTupleType)
        {
            IEnumerable<string> elements = type.TupleElements.Select(element => this.Render(element.Type, fromPage) + (!SymbolEqualityComparer.Default.Equals(element, element.CorrespondingTupleField) ? " " + MarkdownText.Escape(element.Name) : string.Empty));
            return "(" + string.Join(", ", elements) + ")" + NullableSuffix(type);
        }

        if (type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
        {
            return this.Render(type.TypeArguments[0], fromPage) + "?";
        }

        INamedTypeSymbol definition = type.OriginalDefinition;
        string name = type.Arity == 0 ? definition.ToDisplayString(SymbolFacts.TypeNameFormat) : ContainingNames(definition) + definition.Name;
        string link = MarkdownText.Link(MarkdownText.Escape(name), this.TypeUrl(definition, fromPage), definition.ToDisplayString(SymbolFacts.FullNameFormat));
        if (type.Arity > 0)
        {
            link += "&lt;" + string.Join(", ", type.TypeArguments.Select(argument => this.Render(argument, fromPage))) + "&gt;";
        }

        return link + NullableSuffix(type);
    }

    /// <summary>
    /// Returns the names of the types containing a nested type, each followed by a dot.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The prefix, empty for a type that is not nested.</returns>
    private static string ContainingNames(INamedTypeSymbol type)
    {
        string prefix = string.Empty;
        for (INamedTypeSymbol? current = type.ContainingType; current is not null; current = current.ContainingType)
        {
            prefix = current.Name + "." + prefix;
        }

        return prefix;
    }

    #endregion
}
