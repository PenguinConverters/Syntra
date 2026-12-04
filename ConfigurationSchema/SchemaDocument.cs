using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// The JSON schema of a job file, with the properties it documents and the documentation the
/// connectors are missing.
/// </summary>
internal sealed class SchemaDocument
{
    #region Fields

    private static readonly JsonSerializerOptions WriterOptions = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaDocument"/> class.
    /// </summary>
    /// <param name="schema">The schema.</param>
    /// <param name="properties">The properties the schema documents.</param>
    /// <param name="problems">The documentation the connectors are missing or state wrongly.</param>
    public SchemaDocument(JsonObject schema, IReadOnlyList<PropertyInfo> properties, IReadOnlyList<string> problems)
    {
        Schema = schema;
        Properties = properties;
        Problems = problems;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the schema, a JSON Schema 2020-12 document.
    /// </summary>
    public JsonObject Schema { get; }

    /// <summary>
    /// Gets every property the schema documents, the inherited ones under the type that declares
    /// them.
    /// </summary>
    public IReadOnlyList<PropertyInfo> Properties { get; }

    /// <summary>
    /// Gets the documentation the connectors are missing or state wrongly, one line each; empty
    /// when every property is documented.
    /// </summary>
    public IReadOnlyList<string> Problems { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Returns the schema as indented JSON with line feeds and a final line feed.
    /// </summary>
    /// <returns>The JSON text.</returns>
    public string ToJson()
    {
        return Schema.ToJsonString(WriterOptions) + "\n";
    }

    #endregion
}
