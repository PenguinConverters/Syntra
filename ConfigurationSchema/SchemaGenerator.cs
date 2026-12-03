using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Xml.Linq;
using CoreConfiguration = PenguinConverters.Syntra.Core.Settings.Configuration;
using RestConfiguration = PenguinConverters.Syntra.Provider.RESTful.Source.Configuration;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// Builds the JSON schema of a job file from the configuration classes of the connectors and
/// their XML documentation.
/// </summary>
/// <remarks>
/// The shape of every section comes from <see cref="JsonSchemaExporter"/>; the description,
/// example and default of every property come from its XML documentation: the
/// <c>summary</c> and <c>remarks</c>, the <c>example</c> holding the value as a job file writes
/// it, and the value the summary states after <see cref="XmlDocumentation.DefaultsTo"/>. A
/// property declared by a connector that lacks a summary or an example, or states a default its
/// type cannot hold, is reported in <see cref="SchemaDocument.Problems"/>.
/// <para>
/// A connector that derives its configuration from another one documents the properties it
/// inherits with the documentation of the class that declares them. Where it sets a different
/// value for one of them, the schema of that connector carries its own default.
/// </para>
/// </remarks>
internal sealed class SchemaGenerator
{
    #region Constants

    /// <summary>
    /// The prefix every Syntra assembly name and namespace starts with.
    /// </summary>
    public const string Prefix = "PenguinConverters.Syntra.";

    /// <summary>
    /// The JSON Schema dialect of the document.
    /// </summary>
    public const string Dialect = "https://json-schema.org/draft/2020-12/schema";

    #endregion

    #region Fields

    private static readonly string[] RootProperties =
    [
        nameof(CoreConfiguration.ObjectNamespace),
        nameof(CoreConfiguration.Schedule),
        nameof(CoreConfiguration.Delta),
        nameof(CoreConfiguration.Keyra),
    ];

    private readonly XmlDocumentation _documentation;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly JsonSchemaExporterOptions _exporterOptions;
    private readonly List<PropertyInfo> _properties = [];
    private readonly HashSet<PropertyInfo> _seen = [];
    private readonly Dictionary<Type, string> _definitions = [];
    private readonly SortedSet<string> _problems = new(StringComparer.Ordinal);

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaGenerator"/> class.
    /// </summary>
    /// <param name="documentation">The XML documentation of the connectors and the types they use.</param>
    public SchemaGenerator(XmlDocumentation documentation)
    {
        _documentation = documentation;

        DefaultJsonTypeInfoResolver resolver = new();
        resolver.Modifiers.Add(RemoveReadOnlyProperties);

        _serializerOptions = new JsonSerializerOptions
        {
            TypeInfoResolver = resolver,
            Converters = { new JsonStringEnumConverter() },
        };

        _exporterOptions = new JsonSchemaExporterOptions
        {
            TreatNullObliviousAsNonNullable = true,
            TransformSchemaNode = Transform,
        };
    }

    #endregion

    #region Methods

    /// <summary>
    /// Finds every connector among the Syntra assemblies in a directory: an assembly named
    /// <c>PenguinConverters.Syntra.Provider.*</c> with a <c>Source.Configuration</c> class, or
    /// <c>PenguinConverters.Syntra.Consumer.*</c> with a <c>Target.Configuration</c> class.
    /// </summary>
    /// <param name="directory">The directory holding the assemblies.</param>
    /// <returns>The connectors, ordered by name.</returns>
    public static IReadOnlyList<Connector> FindConnectors(string directory)
    {
        return Directory.EnumerateFiles(directory, Prefix + "*.dll")
            .Order(StringComparer.Ordinal)
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .Select(name => (Name: name, Role: GetRole(name)))
            .Where(candidate => candidate.Role is not null)
            .Select(candidate => (candidate.Name, Role: candidate.Role!.Value, Type: Assembly.Load(new AssemblyName(candidate.Name)).GetType($"{candidate.Name}.{candidate.Role}.Configuration")))
            .Where(candidate => candidate.Type is not null)
            .Select(candidate => new Connector(candidate.Name, candidate.Role, candidate.Type!))
            .ToArray();
    }

    /// <summary>
    /// Returns the section a connector assembly is named in, from its name.
    /// </summary>
    /// <param name="name">The assembly name.</param>
    /// <returns><see cref="ConnectorRole.Source"/> for a provider, <see cref="ConnectorRole.Target"/> for a consumer, otherwise <see langword="null"/>.</returns>
    private static ConnectorRole? GetRole(string name)
    {
        if (name.StartsWith(Prefix + "Provider.", StringComparison.Ordinal))
        {
            return ConnectorRole.Source;
        }

        return name.StartsWith(Prefix + "Consumer.", StringComparison.Ordinal) ? ConnectorRole.Target : null;
    }

    /// <summary>
    /// Builds the schema of a job file: its root settings, and a <c>Source</c> and a
    /// <c>Target</c> section whose properties follow the connector their <c>Type</c> names.
    /// </summary>
    /// <param name="connectors">The connectors a job file can name.</param>
    /// <returns>The schema, the properties it documents and the documentation found missing.</returns>
    public SchemaDocument Generate(IReadOnlyList<Connector> connectors)
    {
        JsonObject definitions = [];

        foreach (Connector connector in connectors)
        {
            _definitions[connector.ConfigurationType] = connector.Name;
        }

        foreach (Connector connector in connectors)
        {
            definitions[connector.Name] = ExportConnector(connector);
        }

        JsonObject properties = [];

        foreach (string name in RootProperties)
        {
            PropertyInfo property = typeof(CoreConfiguration).GetProperty(name)!;
            JsonObject node = ToObject(_serializerOptions.GetJsonSchemaAsNode(property.PropertyType, _exporterOptions));
            properties[name] = Document(property, property.PropertyType, node);
        }

        properties[nameof(ConnectorRole.Source)] = ExportSection(ConnectorRole.Source, connectors);
        properties[nameof(ConnectorRole.Target)] = ExportSection(ConnectorRole.Target, connectors);

        JsonObject schema = new()
        {
            ["$schema"] = Dialect,
            ["title"] = "Syntra job configuration",
            ["description"] = DescribeType(typeof(CoreConfiguration)),
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = new JsonArray(nameof(ConnectorRole.Source), nameof(ConnectorRole.Target)),
            ["$defs"] = definitions,
        };

        return new SchemaDocument(schema, _properties.ToArray(), _problems.ToArray());
    }

    /// <summary>
    /// Exports the schema of one connector's configuration class, titled and described by the
    /// class.
    /// </summary>
    /// <param name="connector">The connector.</param>
    /// <returns>The schema, its references rewritten to its place under <c>$defs</c>.</returns>
    private JsonObject ExportConnector(Connector connector)
    {
        JsonObject exported = ToObject(_serializerOptions.GetJsonSchemaAsNode(connector.ConfigurationType, _exporterOptions));
        string location = "#/$defs/" + EscapePointer(connector.Name);
        RewriteReferences(exported, location);
        ReferenceConnectorItems(connector.ConfigurationType, exported, location);
        ApplyConnectorDefaults(connector.ConfigurationType, exported);

        JsonObject definition = new()
        {
            ["title"] = connector.ShortName,
            ["description"] = DescribeType(connector.ConfigurationType),
            ["x-syntra-type"] = connector.Name,
            ["x-syntra-role"] = connector.Role.ToString(),
        };

        foreach (KeyValuePair<string, JsonNode?> entry in Detach(exported))
        {
            definition[entry.Key] = entry.Value;
        }

        return definition;
    }

    /// <summary>
    /// Builds the schema of the <c>Source</c> or <c>Target</c> section: a <c>Type</c> that names
    /// one of the connectors of the section, and the properties of the connector it names.
    /// </summary>
    /// <param name="role">The section.</param>
    /// <param name="connectors">Every connector.</param>
    /// <returns>The schema of the section.</returns>
    private JsonObject ExportSection(ConnectorRole role, IReadOnlyList<Connector> connectors)
    {
        Connector[] members = connectors.Where(connector => connector.Role == role).ToArray();
        Type sectionType = role == ConnectorRole.Source ? typeof(Core.Settings.SourceConfiguration) : typeof(Core.Settings.TargetConfiguration);
        PropertyInfo typeProperty = sectionType.GetProperty(nameof(Core.Settings.SourceConfiguration.Type))!;
        PropertyInfo sectionProperty = typeof(CoreConfiguration).GetProperty(role.ToString())!;

        JsonObject type = new()
        {
            ["description"] = Describe(typeProperty),
            ["enum"] = new JsonArray(members.Select(member => (JsonNode?)member.Name).ToArray()),
        };

        JsonArray selection = [];

        foreach (Connector member in members)
        {
            selection.Add(new JsonObject
            {
                ["if"] = new JsonObject
                {
                    ["properties"] = new JsonObject { ["Type"] = new JsonObject { ["const"] = member.Name } },
                    ["required"] = new JsonArray("Type"),
                },
                ["then"] = new JsonObject { ["$ref"] = "#/$defs/" + EscapePointer(member.Name) },
            });
        }

        return new JsonObject
        {
            ["description"] = Describe(sectionProperty),
            ["type"] = "object",
            ["properties"] = new JsonObject { ["Type"] = type },
            ["required"] = new JsonArray("Type"),
            ["allOf"] = selection,
        };
    }

    /// <summary>
    /// Documents the schema of every property the exporter visits.
    /// </summary>
    /// <param name="context">The node being exported.</param>
    /// <param name="node">The schema of the node.</param>
    /// <returns>The schema, documented when the node is a property.</returns>
    private JsonNode Transform(JsonSchemaExporterContext context, JsonNode node)
    {
        if (context.PropertyInfo?.AttributeProvider is not PropertyInfo property)
        {
            return node;
        }

        return Document(property, context.TypeInfo.Type, ToObject(node));
    }

    /// <summary>
    /// Adds the description, the stated default, the example and the deprecation of a property,
    /// and the description of every member of an enumeration, to the schema of the property.
    /// </summary>
    /// <param name="property">The property.</param>
    /// <param name="type">The type of the property.</param>
    /// <param name="node">The schema of the property.</param>
    /// <returns>The documented schema, with its description first.</returns>
    private JsonObject Document(PropertyInfo property, Type type, JsonObject node)
    {
        string id = XmlDocumentation.GetId(property);
        bool own = IsSyntra(property.DeclaringType);

        if (_seen.Add(property))
        {
            _properties.Add(property);
        }

        XElement? member = _documentation.Find(id);
        JsonObject documented = [];

        string? description = member is null ? null : XmlDocumentation.GetDescription(member);

        if (description is not null)
        {
            documented["description"] = description;
        }
        else if (own)
        {
            _problems.Add($"{id}: no <summary>.");
        }

        foreach (KeyValuePair<string, JsonNode?> entry in Detach(node))
        {
            documented[entry.Key] = entry.Value;
        }

        if (member is null)
        {
            return documented;
        }

        IReadOnlyList<string> defaults = XmlDocumentation.GetDefaults(member);

        if (defaults.Count > 1)
        {
            _problems.Add($"{id}: the summary states {defaults.Count} defaults; state one.");
        }
        else if (defaults.Count == 1)
        {
            try
            {
                documented["default"] = ConvertDefault(defaults[0], type);
            }
            catch (FormatException exception)
            {
                _problems.Add($"{id}: {exception.Message}");
            }
        }

        string? example = XmlDocumentation.GetExample(member);

        if (example is not null)
        {
            try
            {
                documented["examples"] = new JsonArray(YamlValue.Parse(example));
            }
            catch (FormatException exception)
            {
                _problems.Add($"{id}: <example> {exception.Message}");
            }
        }
        else if (own)
        {
            _problems.Add($"{id}: no <example>.");
        }

        if (property.IsDefined(typeof(ObsoleteAttribute)))
        {
            documented["deprecated"] = true;
        }

        Type underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (underlying.IsEnum)
        {
            documented["enumDescriptions"] = new JsonArray(underlying
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Select(field => (JsonNode?)(_documentation.Find(XmlDocumentation.GetId(field)) is XElement value ? XmlDocumentation.GetDescription(value) ?? string.Empty : string.Empty))
                .ToArray());
        }

        return documented;
    }

    /// <summary>
    /// Gives each inherited property of a derived configuration the default the derived class
    /// sets for it, where that differs from the default of the class that declares it.
    /// </summary>
    /// <param name="type">The configuration class of the connector.</param>
    /// <param name="schema">The schema of the class.</param>
    private static void ApplyConnectorDefaults(Type type, JsonObject schema)
    {
        if (!IsSyntra(type.BaseType) || schema["properties"] is not JsonObject properties)
        {
            return;
        }

        object derived = CreateWithDefaults(type);
        Dictionary<Type, object> declaring = [];

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Type declaringType = property.DeclaringType!;

            if (declaringType == type || !IsScalar(property.PropertyType) || properties[property.Name] is not JsonObject node)
            {
                continue;
            }

            if (!declaring.TryGetValue(declaringType, out object? baseline))
            {
                baseline = CreateWithDefaults(declaringType);
                declaring[declaringType] = baseline;
            }

            object? value = property.GetValue(derived);

            if (value is null || Equals(value, property.GetValue(baseline)))
            {
                continue;
            }

            string text = FormatScalar(value);
            node["default"] = ConvertDefault(text, property.PropertyType);
            node["description"] = $"{(string?)node["description"]}\n\nThis connector defaults to `{text}`.".TrimStart();
        }
    }

    /// <summary>
    /// Creates a configuration with every default its class sets, the ones a RESTful
    /// configuration applies after deserialization included.
    /// </summary>
    /// <param name="type">The configuration class.</param>
    /// <returns>The configuration.</returns>
    private static object CreateWithDefaults(Type type)
    {
        object instance = Activator.CreateInstance(type)!;

        if (instance is RestConfiguration configuration)
        {
            configuration.ApplyDefaults();
        }

        return instance;
    }

    /// <summary>
    /// Returns the description of a type from its XML documentation.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The description, empty when the type has none.</returns>
    private string DescribeType(Type type)
    {
        XElement? member = _documentation.Find(XmlDocumentation.GetId(type));

        return member is null ? string.Empty : XmlDocumentation.GetDescription(member) ?? string.Empty;
    }

    /// <summary>
    /// Returns the description of a property from its XML documentation.
    /// </summary>
    /// <param name="property">The property.</param>
    /// <returns>The description, empty when the property has none.</returns>
    private string Describe(PropertyInfo property)
    {
        XElement? member = _documentation.Find(XmlDocumentation.GetId(property));

        return member is null ? string.Empty : XmlDocumentation.GetDescription(member) ?? string.Empty;
    }

    /// <summary>
    /// Converts a default stated in the documentation to the JSON value of the type of its
    /// property.
    /// </summary>
    /// <param name="text">The stated value.</param>
    /// <param name="type">The type of the property.</param>
    /// <returns>The JSON value.</returns>
    /// <exception cref="FormatException">Thrown when the type cannot hold the value or takes no default.</exception>
    public static JsonNode ConvertDefault(string text, Type type)
    {
        Type underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (underlying == typeof(bool))
        {
            return text switch
            {
                "true" => JsonValue.Create(true),
                "false" => JsonValue.Create(false),
                _ => throw new FormatException($"the default `{text}` is not `true` or `false`."),
            };
        }

        if (underlying.IsEnum)
        {
            if (!Enum.GetNames(underlying).Contains(text, StringComparer.Ordinal))
            {
                throw new FormatException($"the default `{text}` is not a member of {underlying.Name}.");
            }

            return JsonValue.Create(text);
        }

        if (underlying == typeof(string))
        {
            return JsonValue.Create(text);
        }

        if (underlying == typeof(char))
        {
            return text.Length == 1 ? JsonValue.Create(text) : throw new FormatException($"the default `{text}` is not one character.");
        }

        if (underlying == typeof(double) || underlying == typeof(float) || underlying == typeof(decimal))
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
                ? JsonValue.Create(number)
                : throw new FormatException($"the default `{text}` is not a number.");
        }

        if (underlying.IsPrimitive)
        {
            return long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long integer)
                ? JsonValue.Create(integer)
                : throw new FormatException($"the default `{text}` is not an integer.");
        }

        throw new FormatException($"states a default, but a {underlying.Name} takes none in the documentation.");
    }

    /// <summary>
    /// Returns a value of a scalar property as its documentation states it.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text: <c>true</c> or <c>false</c>, an invariant number, an enumeration member name or the string itself.</returns>
    public static string FormatScalar(object value)
    {
        return value switch
        {
            bool flag => flag ? "true" : "false",
            IFormattable formattable when value is not Enum => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };
    }

    /// <summary>
    /// Returns whether a property of this type holds a single value a documentation states a
    /// default for: a string, a character, a boolean, a number or an enumeration member.
    /// </summary>
    /// <param name="type">The type of the property.</param>
    /// <returns><see langword="true"/> for a scalar type.</returns>
    public static bool IsScalar(Type type)
    {
        Type underlying = Nullable.GetUnderlyingType(type) ?? type;

        return underlying == typeof(string) || underlying == typeof(decimal) || underlying.IsPrimitive || underlying.IsEnum;
    }

    /// <summary>
    /// Returns whether a type belongs to Syntra.
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when its namespace is under <c>PenguinConverters.Syntra</c>.</returns>
    public static bool IsSyntra(Type? type)
    {
        return type?.Namespace?.StartsWith(Prefix.TrimEnd('.'), StringComparison.Ordinal) == true;
    }

    /// <summary>
    /// Leaves out of the contract every property a configuration file cannot set.
    /// </summary>
    /// <param name="typeInfo">The contract of a type.</param>
    private static void RemoveReadOnlyProperties(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        for (int index = typeInfo.Properties.Count - 1; index >= 0; index--)
        {
            if (typeInfo.Properties[index].Set is null)
            {
                typeInfo.Properties.RemoveAt(index);
            }
        }
    }

    /// <summary>
    /// Points every local reference of an exported schema at the place the schema takes in the
    /// document.
    /// </summary>
    /// <param name="node">The schema or a part of it.</param>
    /// <param name="location">The JSON pointer reference of the schema in the document.</param>
    private static void RewriteReferences(JsonNode? node, string location)
    {
        if (node is JsonObject schema)
        {
            if (schema["$ref"] is JsonValue reference && reference.TryGetValue(out string? target) && target.StartsWith('#'))
            {
                schema["$ref"] = location + target[1..];
            }

            foreach (KeyValuePair<string, JsonNode?> entry in schema)
            {
                RewriteReferences(entry.Value, location);
            }
        }
        else if (node is JsonArray array)
        {
            foreach (JsonNode? item in array)
            {
                RewriteReferences(item, location);
            }
        }
    }

    /// <summary>
    /// Replaces the items of every array property whose elements are the configuration of
    /// another connector by a reference to that connector's schema, and points every reference
    /// into the replaced items at the same place in that schema.
    /// </summary>
    /// <param name="type">The configuration class of the connector.</param>
    /// <param name="schema">The schema of the class, its references already rewritten.</param>
    /// <param name="location">The JSON pointer reference of the schema in the document.</param>
    private void ReferenceConnectorItems(Type type, JsonObject schema, string location)
    {
        if (schema["properties"] is not JsonObject properties)
        {
            return;
        }

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.PropertyType.IsArray
                || property.PropertyType.GetElementType() is not Type element
                || element == type
                || !_definitions.TryGetValue(element, out string? name)
                || properties[property.Name] is not JsonObject node)
            {
                continue;
            }

            string target = "#/$defs/" + EscapePointer(name);
            node["items"] = new JsonObject { ["$ref"] = target };
            RewritePrefix(schema, $"{location}/properties/{EscapePointer(property.Name)}/items", target);
        }
    }

    /// <summary>
    /// Points every reference that starts with a prefix at another place, keeping the rest of
    /// the reference.
    /// </summary>
    /// <param name="node">The schema or a part of it.</param>
    /// <param name="prefix">The JSON pointer reference of the place replaced.</param>
    /// <param name="replacement">The JSON pointer reference of the place that stands in for it.</param>
    private static void RewritePrefix(JsonNode? node, string prefix, string replacement)
    {
        if (node is JsonObject schema)
        {
            if (schema["$ref"] is JsonValue reference
                && reference.TryGetValue(out string? target)
                && (target == prefix || target.StartsWith(prefix + "/", StringComparison.Ordinal)))
            {
                schema["$ref"] = replacement + target[prefix.Length..];
            }

            foreach (KeyValuePair<string, JsonNode?> entry in schema)
            {
                RewritePrefix(entry.Value, prefix, replacement);
            }
        }
        else if (node is JsonArray array)
        {
            foreach (JsonNode? item in array)
            {
                RewritePrefix(item, prefix, replacement);
            }
        }
    }

    /// <summary>
    /// Escapes a name for a JSON pointer.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>The escaped name.</returns>
    private static string EscapePointer(string name)
    {
        return name.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);
    }

    /// <summary>
    /// Returns a schema as an object: the schema <c>true</c>, which accepts any value, as the
    /// empty object.
    /// </summary>
    /// <param name="node">The schema.</param>
    /// <returns>The schema object.</returns>
    private static JsonObject ToObject(JsonNode node)
    {
        return node as JsonObject ?? [];
    }

    /// <summary>
    /// Removes and returns every member of an object, in order.
    /// </summary>
    /// <param name="node">The object.</param>
    /// <returns>The members.</returns>
    private static List<KeyValuePair<string, JsonNode?>> Detach(JsonObject node)
    {
        List<KeyValuePair<string, JsonNode?>> entries = node.ToList();
        node.Clear();

        return entries;
    }

    #endregion
}
