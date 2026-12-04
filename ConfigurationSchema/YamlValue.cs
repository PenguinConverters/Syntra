using System.Globalization;
using System.Text.Json.Nodes;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// Converts a YAML value, as it is written after a key in a job file, to the JSON value it
/// stands for. A plain scalar is read as YAML reads it: <c>true</c> and <c>false</c> as booleans,
/// a number as a number, an empty value, <c>~</c> or <c>null</c> as null and anything else as a
/// string. A quoted scalar is always a string.
/// </summary>
internal static class YamlValue
{
    #region Methods

    /// <summary>
    /// Parses a YAML value.
    /// </summary>
    /// <param name="yaml">The value, a scalar, a sequence or a mapping, in flow or block style.</param>
    /// <returns>The JSON value; <see langword="null"/> for a null scalar.</returns>
    /// <exception cref="FormatException">Thrown when the text is not a single YAML value.</exception>
    public static JsonNode? Parse(string yaml)
    {
        YamlStream stream = new();
        using StringReader reader = new("value: " + yaml);

        try
        {
            stream.Load(reader);
        }
        catch (YamlException exception)
        {
            throw new FormatException($"Not a YAML value: {yaml}. {exception.Message}", exception);
        }

        if (stream.Documents.Count != 1 || stream.Documents[0].RootNode is not YamlMappingNode root || root.Children.Count != 1)
        {
            throw new FormatException($"Not a single YAML value: {yaml}");
        }

        return Convert(root.Children.Values.Single());
    }

    /// <summary>
    /// Converts a node of a YAML representation to JSON.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The JSON value.</returns>
    private static JsonNode? Convert(YamlNode node)
    {
        switch (node)
        {
            case YamlMappingNode mapping:
                JsonObject result = [];

                foreach (KeyValuePair<YamlNode, YamlNode> entry in mapping.Children)
                {
                    result[((YamlScalarNode)entry.Key).Value ?? string.Empty] = Convert(entry.Value);
                }

                return result;

            case YamlSequenceNode sequence:
                return new JsonArray(sequence.Children.Select(Convert).ToArray());

            case YamlScalarNode scalar:
                return ConvertScalar(scalar);

            default:
                throw new FormatException($"Unsupported YAML node at {node.Start}.");
        }
    }

    /// <summary>
    /// Converts a scalar, reading a plain one by the YAML core schema.
    /// </summary>
    /// <param name="scalar">The scalar.</param>
    /// <returns>The JSON value.</returns>
    private static JsonValue? ConvertScalar(YamlScalarNode scalar)
    {
        string value = scalar.Value ?? string.Empty;

        if (scalar.Style != ScalarStyle.Plain)
        {
            return JsonValue.Create(value);
        }

        if (value.Length == 0 || value == "~" || value == "null")
        {
            return null;
        }

        if (value == "true" || value == "false")
        {
            return JsonValue.Create(value == "true");
        }

        if (long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long integer))
        {
            return JsonValue.Create(integer);
        }

        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
        {
            return JsonValue.Create(number);
        }

        return JsonValue.Create(value);
    }

    #endregion
}
