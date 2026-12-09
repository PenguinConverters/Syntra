using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Writes the page of one type: its declaration, where it sits in the type hierarchy, and every
/// member of its public surface with an anchor of its own.
/// </summary>
internal sealed class TypePageBuilder
{
    #region Fields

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
    /// Links symbols to their source.
    /// </summary>
    private readonly SourceLinker source;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="TypePageBuilder"/> class.
    /// </summary>
    /// <param name="links">Resolves the targets of links.</param>
    /// <param name="reader">Reads documentation.</param>
    /// <param name="renderer">Turns documentation into Markdown.</param>
    /// <param name="source">Links symbols to their source.</param>
    public TypePageBuilder(LinkResolver links, DocumentationReader reader, MarkdownRenderer renderer, SourceLinker source)
    {
        this.links = links;
        this.reader = reader;
        this.renderer = renderer;
        this.source = source;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Writes the page of a type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The Markdown of the page.</returns>
    public string Build(DocumentedType type)
    {
        INamedTypeSymbol symbol = type.Symbol;
        string page = type.PagePath;
        XElement? documentation = this.reader.Read(symbol);
        MarkdownDocument document = new MarkdownDocument();

        document.Heading(1, MarkdownText.Escape(symbol.ToDisplayString(SymbolFacts.FullNameFormat)) + " " + SymbolFacts.KindKeyword(symbol));
        document.Line("Namespace: " + MarkdownText.Link(MarkdownText.Escape(type.Namespace), "README.md") + "  ");
        string assemblyLine = "Assembly: " + MarkdownText.Link(MarkdownText.Escape(type.Assembly.Name), LinkResolver.Relative(page, type.Assembly.PagePath));
        string? sourceLink = this.source.Link(symbol);
        document.Line(sourceLink is null ? assemblyLine : assemblyLine + "  ");
        if (sourceLink is not null)
        {
            document.Line("Source: " + sourceLink);
        }

        document.Line();
        document.Block(this.renderer.Render(documentation?.Element("summary"), symbol, page));
        document.CodeBlock(Declaration(symbol));
        this.WriteHierarchy(document, type);
        this.WriteTypeParameters(document, symbol, documentation, page);
        this.WriteSection(document, "Remarks", documentation?.Element("remarks"), symbol, page);
        this.WriteSection(document, "Example", documentation?.Element("example"), symbol, page);
        this.WriteSeeAlso(document, documentation, symbol, page);

        if (symbol.TypeKind == TypeKind.Enum)
        {
            this.WriteEnumValues(document, symbol, page);
        }
        else if (symbol.TypeKind == TypeKind.Delegate && symbol.DelegateInvokeMethod is not null)
        {
            this.WriteParameters(document, symbol.DelegateInvokeMethod.Parameters, documentation, symbol, page);
            this.WriteReturns(document, symbol.DelegateInvokeMethod, documentation, symbol, page);
        }
        else
        {
            this.WriteMembers(document, symbol, page);
            this.WriteNestedTypes(document, symbol, page);
        }

        return document.ToString();
    }

    /// <summary>
    /// Writes the C# declaration of a type: accessibility, modifiers, kind, name, base types and
    /// constraints.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The declaration.</returns>
    private static string Declaration(INamedTypeSymbol type)
    {
        string accessibility = SymbolFacts.AccessibilityKeyword(type.DeclaredAccessibility);
        if (type.TypeKind == TypeKind.Delegate && type.DelegateInvokeMethod is not null)
        {
            IMethodSymbol invoke = type.DelegateInvokeMethod;
            string parameters = string.Join(", ", invoke.Parameters.Select(parameter => parameter.ToDisplayString(SymbolFacts.SignatureFormat)));
            return accessibility + " delegate " + invoke.ReturnType.ToDisplayString(SymbolFacts.SignatureFormat) + " " + type.ToDisplayString(SymbolFacts.TypeNameFormat) + "(" + parameters + ");";
        }

        List<string> modifiers = new List<string> { accessibility };
        if (type.TypeKind == TypeKind.Class)
        {
            if (type.IsStatic)
            {
                modifiers.Add("static");
            }
            else if (type.IsAbstract)
            {
                modifiers.Add("abstract");
            }
            else if (type.IsSealed)
            {
                modifiers.Add("sealed");
            }
        }

        if (type.TypeKind == TypeKind.Struct && type.IsReadOnly)
        {
            modifiers.Add("readonly");
        }

        if (type.IsRefLikeType)
        {
            modifiers.Add("ref");
        }

        modifiers.Add(SymbolFacts.KindKeyword(type));
        SymbolDisplayFormat nameFormat = SymbolFacts.SignatureFormat.WithGenericsOptions(SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeVariance).WithMemberOptions(SymbolDisplayMemberOptions.None);
        SymbolDisplayFormat constrainedFormat = nameFormat.AddGenericsOptions(SymbolDisplayGenericsOptions.IncludeTypeConstraints);
        string name = type.ToDisplayString(nameFormat);
        string constraints = type.ToDisplayString(constrainedFormat)[name.Length..];

        List<string> bases = new List<string>();
        if (type.TypeKind == TypeKind.Enum && type.EnumUnderlyingType is not null && type.EnumUnderlyingType.SpecialType != SpecialType.System_Int32)
        {
            bases.Add(type.EnumUnderlyingType.ToDisplayString(SymbolFacts.SignatureFormat));
        }
        else if (type.TypeKind == TypeKind.Class && type.BaseType is not null && type.BaseType.SpecialType == SpecialType.None)
        {
            bases.Add(type.BaseType.ToDisplayString(SymbolFacts.SignatureFormat));
        }

        if (type.TypeKind != TypeKind.Enum)
        {
            bases.AddRange(type.Interfaces.Select(contract => contract.ToDisplayString(SymbolFacts.SignatureFormat)));
        }

        string declaration = string.Join(' ', modifiers) + " " + name;
        if (bases.Count > 0)
        {
            declaration += " : " + string.Join(", ", bases);
        }

        return declaration + constraints;
    }

    /// <summary>
    /// Returns the members of a type that its page lists under one heading, in name order.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <param name="filter">Selects the members of the heading.</param>
    /// <returns>The members.</returns>
    private static List<ISymbol> Members(INamedTypeSymbol type, Func<ISymbol, bool> filter)
    {
        return type.GetMembers()
            .Where(SymbolFacts.IsDocumentedMember)
            .Where(filter)
            .OrderBy(member => member.Name, StringComparer.Ordinal)
            .ThenBy(member => member.GetDocumentationCommentId(), StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// Writes the base types, the interfaces and the documented types deriving from a type.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="type">The type.</param>
    private void WriteHierarchy(MarkdownDocument document, DocumentedType type)
    {
        INamedTypeSymbol symbol = type.Symbol;
        string page = type.PagePath;
        if (symbol.TypeKind == TypeKind.Class)
        {
            List<string> chain = new List<string>();
            for (INamedTypeSymbol? current = symbol.BaseType; current is not null; current = current.BaseType)
            {
                chain.Insert(0, this.links.Render(current, page));
            }

            chain.Add(MarkdownText.Escape(symbol.ToDisplayString(SymbolFacts.TypeNameFormat)));
            document.Line("Inheritance: " + string.Join(" → ", chain) + "  ");
        }

        List<string> contracts = symbol.AllInterfaces
            .OrderBy(contract => contract.ToDisplayString(SymbolFacts.FullNameFormat), StringComparer.Ordinal)
            .Select(contract => this.links.Render(contract, page))
            .ToList();
        if (contracts.Count > 0)
        {
            document.Line("Implements: " + string.Join(", ", contracts) + "  ");
        }

        if (type.Derived.Count > 0)
        {
            string label = symbol.TypeKind == TypeKind.Interface ? "Implemented by: " : "Derived: ";
            IEnumerable<string> derived = type.Derived.Select(item => MarkdownText.Link(MarkdownText.Escape(item.Symbol.ToDisplayString(SymbolFacts.FullNameFormat)), LinkResolver.Relative(page, item.PagePath)));
            document.Line(label + string.Join(", ", derived) + "  ");
        }

        document.Line();
    }

    /// <summary>
    /// Writes a titled section from one documentation element; writes nothing when the element is
    /// missing.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="title">The heading of the section.</param>
    /// <param name="element">The documentation element.</param>
    /// <param name="context">The symbol the documentation belongs to.</param>
    /// <param name="page">The page path.</param>
    /// <param name="level">The heading level.</param>
    private void WriteSection(MarkdownDocument document, string title, XElement? element, ISymbol context, string page, int level = 2)
    {
        string markdown = this.renderer.Render(element, context, page);
        if (markdown.Length == 0)
        {
            return;
        }

        if (level <= 2)
        {
            document.Heading(level, title);
        }
        else
        {
            document.Line("**" + title + "**");
            document.Line();
        }

        document.Block(markdown);
    }

    /// <summary>
    /// Writes the <c>seealso</c> references of a symbol as a list.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="documentation">The documentation of the symbol.</param>
    /// <param name="context">The symbol.</param>
    /// <param name="page">The page path.</param>
    private void WriteSeeAlso(MarkdownDocument document, XElement? documentation, ISymbol context, string page)
    {
        List<XElement> references = documentation?.Elements("seealso").ToList() ?? new List<XElement>();
        if (references.Count == 0)
        {
            return;
        }

        document.Heading(2, "See also");
        foreach (XElement reference in references)
        {
            XElement wrapper = new XElement("item", new XElement(reference));
            document.Line("- " + this.renderer.RenderLine(wrapper, context, page));
        }

        document.Line();
    }

    /// <summary>
    /// Writes the type parameters of a generic type or method as a table.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="symbol">The generic type or method.</param>
    /// <param name="documentation">Its documentation.</param>
    /// <param name="page">The page path.</param>
    private void WriteTypeParameters(MarkdownDocument document, ISymbol symbol, XElement? documentation, string page)
    {
        IReadOnlyList<ITypeParameterSymbol> parameters = symbol switch
        {
            INamedTypeSymbol type => type.TypeParameters,
            IMethodSymbol method => method.TypeParameters,
            _ => [],
        };

        List<IReadOnlyList<string>> rows = parameters
            .Select(parameter => (IReadOnlyList<string>)[MarkdownText.Code(parameter.Name), this.renderer.RenderLine(ElementNamed(documentation, "typeparam", parameter.Name), symbol, page)])
            .ToList();
        if (rows.Count == 0)
        {
            return;
        }

        document.Line("**Type parameters**");
        document.Line();
        document.Table(["Name", "Description"], rows);
    }

    /// <summary>
    /// Writes the parameters of a method, constructor, indexer or delegate as a table.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="parameters">The parameters.</param>
    /// <param name="documentation">The documentation of the member.</param>
    /// <param name="context">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteParameters(MarkdownDocument document, IReadOnlyList<IParameterSymbol> parameters, XElement? documentation, ISymbol context, string page)
    {
        if (parameters.Count == 0)
        {
            return;
        }

        List<IReadOnlyList<string>> rows = parameters
            .Select(parameter => (IReadOnlyList<string>)[MarkdownText.Code(parameter.Name), this.links.Render(parameter.Type, page), this.renderer.RenderLine(ElementNamed(documentation, "param", parameter.Name), context, page)])
            .ToList();
        document.Line("**Parameters**");
        document.Line();
        document.Table(["Name", "Type", "Description"], rows);
    }

    /// <summary>
    /// Writes the return type and its description; writes nothing for a method returning
    /// <c>void</c>.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="method">The method.</param>
    /// <param name="documentation">The documentation of the member.</param>
    /// <param name="context">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteReturns(MarkdownDocument document, IMethodSymbol method, XElement? documentation, ISymbol context, string page)
    {
        if (method.ReturnsVoid || method.MethodKind == MethodKind.Constructor)
        {
            return;
        }

        string description = this.renderer.RenderLine(documentation?.Element("returns"), context, page);
        document.Line("**Returns:** " + this.links.Render(method.ReturnType, page) + (description.Length == 0 ? string.Empty : " - " + description));
        document.Line();
    }

    /// <summary>
    /// Writes the exceptions a member documents as a table.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="documentation">The documentation of the member.</param>
    /// <param name="context">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteExceptions(MarkdownDocument document, XElement? documentation, ISymbol context, string page)
    {
        List<IReadOnlyList<string>> rows = new List<IReadOnlyList<string>>();
        foreach (XElement exception in documentation?.Elements("exception") ?? [])
        {
            string reference = (string?)exception.Attribute("cref") ?? string.Empty;
            ISymbol? target = this.reader.ResolveReference(reference, context);
            string type = target is INamedTypeSymbol named ? this.links.Render(named, page) : MarkdownText.Code(MarkdownRenderer.ReferenceText(target, reference));
            rows.Add([type, this.renderer.RenderLine(exception, context, page)]);
        }

        if (rows.Count == 0)
        {
            return;
        }

        document.Line("**Exceptions**");
        document.Line();
        document.Table(["Exception", "Condition"], rows);
    }

    /// <summary>
    /// Writes the values of an enum as a table.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="type">The enum.</param>
    /// <param name="page">The page path.</param>
    private void WriteEnumValues(MarkdownDocument document, INamedTypeSymbol type, string page)
    {
        List<IReadOnlyList<string>> rows = type.GetMembers()
            .OfType<IFieldSymbol>()
            .Where(field => field.HasConstantValue && SymbolFacts.IsDocumentedMember(field))
            .Select(field => (IReadOnlyList<string>)[
                "<a id=\"" + SymbolFacts.Anchor(field) + "\"></a>" + MarkdownText.Code(field.Name),
                MarkdownText.Code(Convert.ToString(field.ConstantValue, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                this.renderer.RenderLine(this.reader.Read(field)?.Element("summary"), field, page)])
            .ToList();
        document.Heading(2, "Values");
        document.Table(["Name", "Value", "Description"], rows);
    }

    /// <summary>
    /// Writes the members of a type, one section per kind of member, each with a summary table
    /// followed by an entry per member.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="type">The type.</param>
    /// <param name="page">The page path.</param>
    private void WriteMembers(MarkdownDocument document, INamedTypeSymbol type, string page)
    {
        (string Title, Func<ISymbol, bool> Filter)[] groups =
        [
            ("Constructors", member => member is IMethodSymbol { MethodKind: MethodKind.Constructor }),
            ("Fields", member => member is IFieldSymbol),
            ("Properties", member => member is IPropertySymbol { IsIndexer: false }),
            ("Indexers", member => member is IPropertySymbol { IsIndexer: true }),
            ("Events", member => member is IEventSymbol),
            ("Methods", member => member is IMethodSymbol { MethodKind: MethodKind.Ordinary }),
            ("Operators", member => member is IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator or MethodKind.Conversion }),
        ];

        foreach ((string title, Func<ISymbol, bool> filter) in groups)
        {
            List<ISymbol> members = Members(type, filter);
            if (members.Count == 0)
            {
                continue;
            }

            document.Heading(2, title);
            List<IReadOnlyList<string>> rows = members
                .Select(member => (IReadOnlyList<string>)[
                    MarkdownText.Link(MarkdownText.Escape(Heading(member)), "#" + SymbolFacts.Anchor(member)),
                    this.renderer.RenderLine(this.reader.Read(member)?.Element("summary"), member, page)])
                .ToList();
            document.Table(["Name", "Description"], rows);

            foreach (ISymbol member in members)
            {
                this.WriteMember(document, member, page);
            }
        }
    }

    /// <summary>
    /// Writes the entry of one member: anchor, heading, summary, signature, parameters, return
    /// value, exceptions, remarks, example and source.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="member">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteMember(MarkdownDocument document, ISymbol member, string page)
    {
        XElement? documentation = this.reader.Read(member);
        document.Line("<a id=\"" + SymbolFacts.Anchor(member) + "\"></a>");
        document.Line();
        document.Heading(3, MarkdownText.Escape(Heading(member)));
        document.Block(this.renderer.Render(documentation?.Element("summary"), member, page));
        document.CodeBlock(member.ToDisplayString(SymbolFacts.SignatureFormat));

        switch (member)
        {
            case IMethodSymbol method:
                this.WriteTypeParameters(document, method, documentation, page);
                this.WriteParameters(document, method.Parameters, documentation, member, page);
                this.WriteReturns(document, method, documentation, member, page);
                break;
            case IPropertySymbol property:
                this.WriteParameters(document, property.Parameters, documentation, member, page);
                this.WriteValue(document, property.Type, documentation, member, page);
                break;
            case IFieldSymbol field:
                this.WriteValue(document, field.Type, documentation, member, page);
                break;
            case IEventSymbol @event:
                this.WriteValue(document, @event.Type, documentation, member, page);
                break;
        }

        this.WriteExceptions(document, documentation, member, page);
        this.WriteRelations(document, member, page);
        this.WriteSection(document, "Remarks", documentation?.Element("remarks"), member, page, 3);
        this.WriteSection(document, "Example", documentation?.Element("example"), member, page, 3);
        string? sourceLink = this.source.Link(member);
        if (sourceLink is not null)
        {
            document.Line("Source: " + sourceLink);
            document.Line();
        }
    }

    /// <summary>
    /// Writes the type of a property, field or event and the description of its value.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="type">The type of the member.</param>
    /// <param name="documentation">The documentation of the member.</param>
    /// <param name="context">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteValue(MarkdownDocument document, ITypeSymbol type, XElement? documentation, ISymbol context, string page)
    {
        string description = this.renderer.RenderLine(documentation?.Element("value"), context, page);
        document.Line("**Type:** " + this.links.Render(type, page) + (description.Length == 0 ? string.Empty : " - " + description));
        document.Line();
    }

    /// <summary>
    /// Writes the member a member overrides and the interface members it implements.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="member">The member.</param>
    /// <param name="page">The page path.</param>
    private void WriteRelations(MarkdownDocument document, ISymbol member, string page)
    {
        ISymbol? overridden = member switch
        {
            IMethodSymbol method => method.OverriddenMethod,
            IPropertySymbol property => property.OverriddenProperty,
            IEventSymbol @event => @event.OverriddenEvent,
            _ => null,
        };

        if (overridden is not null)
        {
            document.Line("Overrides: " + this.MemberReference(overridden, page));
            document.Line();
        }

        INamedTypeSymbol? containing = member.ContainingType;
        if (containing is null || member.IsStatic)
        {
            return;
        }

        List<string> implemented = new List<string>();
        foreach (INamedTypeSymbol contract in containing.AllInterfaces)
        {
            foreach (ISymbol candidate in contract.GetMembers(member.Name))
            {
                ISymbol? implementation = containing.FindImplementationForInterfaceMember(candidate);
                if (implementation is not null && SymbolEqualityComparer.Default.Equals(implementation, member))
                {
                    implemented.Add(this.MemberReference(candidate, page));
                }
            }
        }

        if (implemented.Count > 0)
        {
            document.Line("Implements: " + string.Join(", ", implemented.Distinct(StringComparer.Ordinal)));
            document.Line();
        }
    }

    /// <summary>
    /// Writes a reference to a member of another type: the type and member name, linked where
    /// the member is documented.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="page">The page path.</param>
    /// <returns>The Markdown.</returns>
    private string MemberReference(ISymbol member, string page)
    {
        string text = member.ContainingType.ToDisplayString(SymbolFacts.TypeNameFormat) + "." + member.Name;
        return MarkdownText.Link(MarkdownText.Code(text), this.links.MemberUrl(member, page));
    }

    /// <summary>
    /// Writes the nested types of a type as a table linking their pages.
    /// </summary>
    /// <param name="document">The page.</param>
    /// <param name="type">The type.</param>
    /// <param name="page">The page path.</param>
    private void WriteNestedTypes(MarkdownDocument document, INamedTypeSymbol type, string page)
    {
        List<IReadOnlyList<string>> rows = type.GetTypeMembers()
            .Where(SymbolFacts.IsVisible)
            .OrderBy(nested => nested.Name, StringComparer.Ordinal)
            .Select(nested => (IReadOnlyList<string>)[
                this.links.Render(nested, page),
                SymbolFacts.KindKeyword(nested),
                this.renderer.RenderLine(this.reader.Read(nested)?.Element("summary"), nested, page)])
            .ToList();
        if (rows.Count == 0)
        {
            return;
        }

        document.Heading(2, "Nested types");
        document.Table(["Type", "Kind", "Description"], rows);
    }

    /// <summary>
    /// Returns the heading of a member: its name and the types of its parameters.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>The heading text, not yet escaped.</returns>
    private static string Heading(ISymbol member)
    {
        return member.ToDisplayString(SymbolFacts.HeadingFormat);
    }

    /// <summary>
    /// Returns the first child element of a documentation element with a given name and
    /// <c>name</c> attribute.
    /// </summary>
    /// <param name="documentation">The documentation.</param>
    /// <param name="elementName">The element name, such as <c>param</c>.</param>
    /// <param name="name">The value of the <c>name</c> attribute.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    private static XElement? ElementNamed(XElement? documentation, string elementName, string name)
    {
        return documentation?.Elements(elementName).FirstOrDefault(element => string.Equals((string?)element.Attribute("name"), name, StringComparison.Ordinal));
    }

    #endregion
}
