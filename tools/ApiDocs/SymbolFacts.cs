using System.Text;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Answers the questions the reference asks of a symbol: whether it is part of the public
/// surface, what its page and anchor are called, and how it is written in a heading.
/// </summary>
internal static class SymbolFacts
{
    #region Fields

    /// <summary>
    /// Writes a type by its name, its containing types and its type parameters, using keywords
    /// for the built-in types.
    /// </summary>
    public static readonly SymbolDisplayFormat TypeNameFormat = new SymbolDisplayFormat(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    /// <summary>
    /// Writes a type with its namespace, its containing types and its type parameters.
    /// </summary>
    public static readonly SymbolDisplayFormat FullNameFormat = new SymbolDisplayFormat(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters);

    /// <summary>
    /// Writes the declaration of a member: accessibility, modifiers, type, name, type parameters
    /// with their constraints, and parameters with their names and default values.
    /// </summary>
    public static readonly SymbolDisplayFormat SignatureFormat = new SymbolDisplayFormat(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeTypeConstraints | SymbolDisplayGenericsOptions.IncludeVariance,
        memberOptions: SymbolDisplayMemberOptions.IncludeAccessibility | SymbolDisplayMemberOptions.IncludeModifiers | SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeRef | SymbolDisplayMemberOptions.IncludeConstantValue,
        delegateStyle: SymbolDisplayDelegateStyle.NameAndSignature,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeName | SymbolDisplayParameterOptions.IncludeDefaultValue | SymbolDisplayParameterOptions.IncludeModifiers | SymbolDisplayParameterOptions.IncludeExtensionThis,
        propertyStyle: SymbolDisplayPropertyStyle.ShowReadWriteDescriptor,
        kindOptions: SymbolDisplayKindOptions.IncludeMemberKeyword,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    /// <summary>
    /// Writes a member the way a heading names it: its name, its type parameters and the types
    /// of its parameters.
    /// </summary>
    public static readonly SymbolDisplayFormat HeadingFormat = new SymbolDisplayFormat(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: SymbolDisplayMemberOptions.IncludeParameters,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeModifiers,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    #endregion

    #region Methods

    /// <summary>
    /// Returns whether an accessibility makes a symbol part of the public surface: reachable
    /// from another assembly, directly or by deriving.
    /// </summary>
    /// <param name="accessibility">The declared accessibility.</param>
    /// <returns><see langword="true"/> for public, protected and protected internal.</returns>
    public static bool IsPublicSurface(Accessibility accessibility)
    {
        return accessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal;
    }

    /// <summary>
    /// Returns whether a type is reachable from another assembly, together with every type that
    /// contains it.
    /// </summary>
    /// <param name="type">The type to test.</param>
    /// <returns><see langword="true"/> when the type and all its containing types are public surface.</returns>
    public static bool IsVisible(INamedTypeSymbol type)
    {
        for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
        {
            if (!IsPublicSurface(current.DeclaredAccessibility) || current.IsImplicitlyDeclared)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Returns whether a member of a documented type gets an entry on the type's page.
    /// Accessors, compiler-generated members and nested types are excluded; nested types have
    /// pages of their own.
    /// </summary>
    /// <param name="member">The member to test.</param>
    /// <returns><see langword="true"/> when the member is documented.</returns>
    public static bool IsDocumentedMember(ISymbol member)
    {
        if (member.IsImplicitlyDeclared || !IsPublicSurface(member.DeclaredAccessibility))
        {
            return false;
        }

        return member switch
        {
            IMethodSymbol method => method.MethodKind is MethodKind.Constructor or MethodKind.Ordinary or MethodKind.UserDefinedOperator or MethodKind.Conversion,
            IPropertySymbol => true,
            IFieldSymbol => true,
            IEventSymbol => true,
            _ => false,
        };
    }

    /// <summary>
    /// Returns the namespace a type is filed under: its fully qualified namespace, or
    /// <c>global</c> for a type outside any namespace.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The namespace folder name.</returns>
    public static string NamespaceName(INamedTypeSymbol type)
    {
        INamespaceSymbol? containing = type.ContainingNamespace;
        return containing is null || containing.IsGlobalNamespace ? "global" : containing.ToDisplayString();
    }

    /// <summary>
    /// Returns the file name of a type's page without its extension: the type with its
    /// containing types, joined by dots, each generic one followed by a dash and its number of
    /// type parameters, so <c>Result</c> and <c>Result&lt;T&gt;</c> get different pages.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The file name.</returns>
    public static string FileName(INamedTypeSymbol type)
    {
        List<string> parts = new List<string>();
        for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
        {
            parts.Insert(0, current.Arity > 0 ? current.Name + "-" + current.Arity.ToString(System.Globalization.CultureInfo.InvariantCulture) : current.Name);
        }

        return string.Join('.', parts);
    }

    /// <summary>
    /// Returns the path of a type's page, relative to the root of the reference.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The page path, with forward slashes.</returns>
    public static string PagePath(INamedTypeSymbol type)
    {
        return NamespaceName(type) + "/" + FileName(type) + ".md";
    }

    /// <summary>
    /// Returns the anchor of a member on its type's page, derived from the member's
    /// documentation identifier so that overloads get different anchors.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The anchor, lower case, without the leading hash.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Anchors are lower case, as GitHub writes them.")]
    public static string Anchor(ISymbol member)
    {
        string identifier = member.OriginalDefinition.GetDocumentationCommentId() ?? member.Name;
        string typeIdentifier = member.ContainingType?.OriginalDefinition.GetDocumentationCommentId() ?? string.Empty;
        string local = identifier.Length > 2 ? identifier[2..] : identifier;
        if (typeIdentifier.Length > 2 && local.StartsWith(typeIdentifier[2..] + ".", StringComparison.Ordinal))
        {
            local = local[(typeIdentifier.Length - 1)..];
        }

        StringBuilder builder = new StringBuilder(local.Length);
        bool dash = false;
        foreach (char character in local.ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(character);
                dash = false;
            }
            else if (!dash && builder.Length > 0)
            {
                builder.Append('-');
                dash = true;
            }
        }

        return builder.ToString().TrimEnd('-');
    }

    /// <summary>
    /// Returns the keyword C# declares a type with.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><c>class</c>, <c>record</c>, <c>struct</c>, <c>record struct</c>, <c>interface</c>, <c>enum</c> or <c>delegate</c>.</returns>
    public static string KindKeyword(INamedTypeSymbol type)
    {
        return type.TypeKind switch
        {
            TypeKind.Class when type.IsRecord => "record",
            TypeKind.Struct when type.IsRecord => "record struct",
            TypeKind.Struct => "struct",
            TypeKind.Interface => "interface",
            TypeKind.Enum => "enum",
            TypeKind.Delegate => "delegate",
            _ => "class",
        };
    }

    /// <summary>
    /// Returns the C# keywords for an accessibility.
    /// </summary>
    /// <param name="accessibility">The accessibility.</param>
    /// <returns>The keywords, such as <c>protected internal</c>.</returns>
    public static string AccessibilityKeyword(Accessibility accessibility)
    {
        return accessibility switch
        {
            Accessibility.Public => "public",
            Accessibility.Protected => "protected",
            Accessibility.ProtectedOrInternal => "protected internal",
            Accessibility.ProtectedAndInternal => "private protected",
            Accessibility.Internal => "internal",
            _ => "private",
        };
    }

    #endregion
}
