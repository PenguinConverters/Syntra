using PenguinConverters.Syntra.Core.Mapping;

namespace PenguinConverters.Syntra.Core.Tests.Mapping;

[TestFixture]
public class TemplateTests
{
    #region Methods

    private static Dictionary<string, object?> CreateParent()
    {
        return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
        {
            ["id"] = "/subscriptions/1111/resourceGroups/rg one",
            ["name"] = "rg one",
            ["count"] = 3L,
            ["empty"] = null,
            ["@odata.type"] = "group",
            ["properties"] = """{"tenantId":"t-1","sku":{"name":"standard"},"tags":["a","b"]}"""
        };
    }

    [Test]
    public void Render_SeveralPlaceholders_ReplacesEachAndKeepsTheRest()
    {
        //Arrange
        Dictionary<string, object?> parent = CreateParent();

        //Act
        string rendered = Template.Render(
            "name eq '<%name%>' and count gt <% count %> <%empty%>!",
            name => Template.TryResolve(parent, name, out object? value) ? value : "?");

        //Assert
        Assert.That(rendered, Is.EqualTo("name eq 'rg one' and count gt 3 !"));
    }

    [Test]
    [TestCase("no placeholder at all")]
    [TestCase("an opening <% that never closes")]
    public void Render_NothingToReplace_ReturnsTheText(string text)
    {
        //Act
        string rendered = Template.Render(text, _ => "x");

        //Assert
        Assert.That(rendered, Is.EqualTo(text));
    }

    [Test]
    [TestCase("properties.tenantId", "t-1")]
    [TestCase("properties.sku.name", "standard")]
    [TestCase("properties.tags.1", "b")]
    [TestCase("@odata.type", "group")]
    [TestCase("NAME", "rg one")]
    public void TryResolve_NameOrPathIntoNestedObject_ReadsTheValue(string name, string expected)
    {
        //Act
        bool found = Template.TryResolve(CreateParent(), name, out object? value);

        //Assert
        Assert.That(found, Is.True);
        Assert.That(value, Is.EqualTo(expected));
    }

    [Test]
    [TestCase("missing")]
    [TestCase("properties.missing")]
    [TestCase("name.length")]
    public void TryResolve_UnknownName_IsNotFound(string name)
    {
        //Act
        bool found = Template.TryResolve(CreateParent(), name, out object? value);

        //Assert
        Assert.That(found, Is.False);
        Assert.That(value, Is.Null);
    }

    [Test]
    public void EncodePath_IdentifierThatIsAPath_KeepsItsSlashesAndEscapesItsSegments()
    {
        //Act
        string encoded = Template.EncodePath("/subscriptions/1111/resourceGroups/rg one?");

        //Assert
        Assert.That(encoded, Is.EqualTo("/subscriptions/1111/resourceGroups/rg%20one%3F"));
    }

    [Test]
    [TestCase("<%id%>", "id")]
    [TestCase("<%properties.tenantId%>", "properties.tenantId")]
    [TestCase("x<%id%>", null)]
    [TestCase("<%a%>-<%b%>", null)]
    [TestCase("constant", null)]
    public void ReadPlaceholder_OnlyAWholePlaceholder_NamesAProperty(string text, string? expected)
    {
        //Act
        string? name = Template.ReadPlaceholder(text);

        //Assert
        Assert.That(name, Is.EqualTo(expected));
    }

    #endregion
}
