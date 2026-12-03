using System.Reflection;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace PenguinConverters.Syntra.ConfigurationSchema.Tests;

/// <summary>
/// Tests for <see cref="SchemaGenerator"/> over the connectors of the repository.
/// </summary>
[TestFixture]
public class SchemaGeneratorTests
{
    #region Fields

    private XmlDocumentation _documentation = null!;
    private SchemaDocument _document = null!;

    #endregion

    #region Methods

    /// <summary>
    /// Builds the schema once from the assemblies and documentation files beside the tests.
    /// </summary>
    [OneTimeSetUp]
    public void SetUp()
    {
        string directory = TestContext.CurrentContext.TestDirectory;
        _documentation = XmlDocumentation.Load(directory);
        _document = new SchemaGenerator(_documentation).Generate(SchemaGenerator.FindConnectors(directory));
    }

    /// <summary>
    /// Every property a connector declares has a summary, an example that is a YAML value and at
    /// most one default its type can hold.
    /// </summary>
    [Test]
    public void Generate_EveryConnector_IsDocumented()
    {
        //Arrange
        IReadOnlyList<string> problems = _document.Problems;

        //Act
        string report = string.Join(Environment.NewLine, problems);

        //Assert
        Assert.That(problems, Is.Empty, report);
    }

    /// <summary>
    /// The connectors are found by assembly name, providers under Source and consumers under
    /// Target.
    /// </summary>
    [Test]
    public void FindConnectors_RepositoryConnectors_AreFoundInTheirSection()
    {
        //Arrange
        string directory = TestContext.CurrentContext.TestDirectory;

        //Act
        IReadOnlyList<Connector> connectors = SchemaGenerator.FindConnectors(directory);

        //Assert
        Assert.That(connectors.Single(connector => connector.Name == "PenguinConverters.Syntra.Provider.ActiveDirectory").Role, Is.EqualTo(ConnectorRole.Source));
        Assert.That(connectors.Single(connector => connector.Name == "PenguinConverters.Syntra.Consumer.AzureSQL").Role, Is.EqualTo(ConnectorRole.Target));
        Assert.That(connectors.Select(connector => connector.ShortName), Does.Contain("Provider.RESTful"));
    }

    /// <summary>
    /// The default a summary states is the value the property holds on a new instance of the
    /// class that declares it.
    /// </summary>
    [Test]
    public void Generate_StatedDefaults_MatchInitialValues()
    {
        //Arrange
        List<string> mismatches = [];
        Dictionary<Type, object> instances = [];

        //Act
        foreach (PropertyInfo property in _document.Properties)
        {
            Type declaringType = property.DeclaringType!;

            if (!SchemaGenerator.IsSyntra(declaringType) || !SchemaGenerator.IsScalar(property.PropertyType) || declaringType.GetConstructor(Type.EmptyTypes) is null)
            {
                continue;
            }

            if (!instances.TryGetValue(declaringType, out object? instance))
            {
                instance = Activator.CreateInstance(declaringType)!;
                instances[declaringType] = instance;
            }

            object? value = property.GetValue(instance);
            XElement? member = _documentation.Find(XmlDocumentation.GetId(property));
            IReadOnlyList<string> stated = member is null ? [] : XmlDocumentation.GetDefaults(member);

            if (value is null)
            {
                continue;
            }

            string expected = SchemaGenerator.FormatScalar(value);

            if (stated.Count != 1 || stated[0] != expected)
            {
                mismatches.Add($"{XmlDocumentation.GetId(property)}: holds `{expected}`, the summary states {(stated.Count == 0 ? "no default" : "`" + string.Join("`, `", stated) + "`")}.");
            }
        }

        //Assert
        Assert.That(mismatches, Is.Empty, string.Join(Environment.NewLine, mismatches));
    }

    /// <summary>
    /// Every reference in the schema points at a place the document holds.
    /// </summary>
    [Test]
    public void Generate_References_Resolve()
    {
        //Arrange
        List<string> references = [];
        Collect(_document.Schema, references);

        //Act
        string[] unresolved = references.Where(reference => Resolve(_document.Schema, reference) is null).Distinct().ToArray();

        //Assert
        Assert.That(references, Is.Not.Empty);
        Assert.That(unresolved, Is.Empty, string.Join(Environment.NewLine, unresolved));
    }

    /// <summary>
    /// The Source and Target sections offer exactly the connectors of their role, each with its
    /// definition.
    /// </summary>
    [Test]
    public void Generate_Sections_NameEveryConnectorOfTheirRole()
    {
        //Arrange
        JsonObject definitions = _document.Schema["$defs"]!.AsObject();

        //Act
        string[] sources = _document.Schema["properties"]!["Source"]!["properties"]!["Type"]!["enum"]!.AsArray().Select(node => (string)node!).ToArray();
        string[] targets = _document.Schema["properties"]!["Target"]!["properties"]!["Type"]!["enum"]!.AsArray().Select(node => (string)node!).ToArray();

        //Assert
        Assert.That(sources, Has.All.StartsWith("PenguinConverters.Syntra.Provider."));
        Assert.That(targets, Has.All.StartsWith("PenguinConverters.Syntra.Consumer."));
        Assert.That(sources.Concat(targets), Is.EquivalentTo(definitions.Select(entry => entry.Key)));
    }

    /// <summary>
    /// A connector that derives its configuration carries its own default for an inherited
    /// property it sets differently.
    /// </summary>
    [Test]
    public void Generate_DerivedConnector_CarriesItsOwnDefault()
    {
        //Arrange
        JsonNode definition = _document.Schema["$defs"]!["PenguinConverters.Syntra.Provider.CMDB"]!;

        //Act
        JsonNode? resultPath = definition["properties"]!["ResultPath"]!["default"];

        //Assert
        Assert.That((string?)resultPath, Is.EqualTo("entries"));
    }

    /// <summary>
    /// The schema file in the repository is the one the documentation produces now.
    /// </summary>
    [Test]
    public void Generate_CommittedSchema_IsCurrent()
    {
        //Arrange
        string path = Path.Combine(FindRepositoryRoot(), "schemas", "syntra.schema.json");

        //Act
        string committed = File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n") : string.Empty;

        //Assert
        Assert.That(committed, Is.EqualTo(_document.ToJson()),
            "schemas/syntra.schema.json is out of date. Run: dotnet run --project ConfigurationSchema -- schemas/syntra.schema.json");
    }

    /// <summary>
    /// Collects every <c>$ref</c> of a schema.
    /// </summary>
    /// <param name="node">The schema or a part of it.</param>
    /// <param name="references">The references found so far.</param>
    private static void Collect(JsonNode? node, List<string> references)
    {
        if (node is JsonObject schema)
        {
            foreach (KeyValuePair<string, JsonNode?> entry in schema)
            {
                if (entry.Key == "$ref" && entry.Value is JsonValue value)
                {
                    references.Add((string)value!);
                }
                else
                {
                    Collect(entry.Value, references);
                }
            }
        }
        else if (node is JsonArray array)
        {
            foreach (JsonNode? item in array)
            {
                Collect(item, references);
            }
        }
    }

    /// <summary>
    /// Resolves a local JSON pointer reference.
    /// </summary>
    /// <param name="root">The document.</param>
    /// <param name="reference">The reference, starting with <c>#</c>.</param>
    /// <returns>The node referred to, or <see langword="null"/> when there is none.</returns>
    private static JsonNode? Resolve(JsonNode root, string reference)
    {
        JsonNode? node = root;

        foreach (string token in reference.TrimStart('#').Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            string name = token.Replace("~1", "/", StringComparison.Ordinal).Replace("~0", "~", StringComparison.Ordinal);
            node = node switch
            {
                JsonObject schema => schema[name],
                JsonArray array when int.TryParse(name, out int index) && index < array.Count => array[index],
                _ => null,
            };

            if (node is null)
            {
                return null;
            }
        }

        return node;
    }

    /// <summary>
    /// Finds the repository root: the first folder above the tests holding <c>Syntra.slnx</c>.
    /// </summary>
    /// <returns>The path of the repository root.</returns>
    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(TestContext.CurrentContext.TestDirectory);

        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Syntra.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new DirectoryNotFoundException("Syntra.slnx was not found above the test directory.");
    }

    #endregion
}
