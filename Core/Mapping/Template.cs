using System.Globalization;
using System.Text;
using System.Text.Json;

namespace PenguinConverters.Syntra.Core.Mapping;

/// <summary>
/// The placeholder language every connector shares: a text written once in a configuration and
/// filled from the properties of one object.
/// </summary>
/// <remarks>
/// A placeholder is a name between <see cref="Prefix"/> and <see cref="Suffix"/>:
/// <c>&lt;%id%&gt;</c>. A name with dots reaches into a nested object -
/// <c>&lt;%properties.tenantId%&gt;</c> - unless a property carries that whole name itself. A name
/// with a scope in front of a colon is not data of the object but a fact about the run:
/// <c>&lt;%Source:TenantId%&gt;</c> is a setting of the source connector and
/// <c>&lt;%Job:ObjectNamespace%&gt;</c> the name of the synchronization.
/// </remarks>
public static class Template
{
    #region Constants

    /// <summary>
    /// Opening delimiter of a placeholder.
    /// </summary>
    public const string Prefix = "<%";

    /// <summary>
    /// Closing delimiter of a placeholder.
    /// </summary>
    public const string Suffix = "%>";

    /// <summary>
    /// Separator between a scope and the name within it.
    /// </summary>
    public const char ScopeSeparator = ':';

    /// <summary>
    /// Scope of the settings and run-time facts of the source connector.
    /// </summary>
    public const string SourceScope = "Source";

    /// <summary>
    /// Scope of the settings of the synchronization itself.
    /// </summary>
    public const string JobScope = "Job";

    /// <summary>
    /// Separator between the segments of a path into a nested object.
    /// </summary>
    public const char PathSeparator = '.';

    #endregion

    #region Methods

    /// <summary>
    /// Determines whether a text carries a placeholder.
    /// </summary>
    /// <param name="text">The text, or <c>null</c>.</param>
    /// <returns><c>true</c> when the text carries at least one placeholder.</returns>
    public static bool HasPlaceholder(string? text)
    {
        if (text is null)
        {
            return false;
        }

        int start = text.IndexOf(Prefix, StringComparison.Ordinal);

        return start >= 0 && text.IndexOf(Suffix, start + Prefix.Length, StringComparison.Ordinal) >= 0;
    }

    /// <summary>
    /// Returns the name a text carries when the text is one placeholder and nothing else.
    /// </summary>
    /// <param name="text">The text, or <c>null</c>.</param>
    /// <returns>The name, or <c>null</c> when the text is not a single placeholder.</returns>
    public static string? ReadPlaceholder(string? text)
    {
        if (text is null
            || !text.StartsWith(Prefix, StringComparison.Ordinal)
            || !text.EndsWith(Suffix, StringComparison.Ordinal)
            || text.Length < Prefix.Length + Suffix.Length)
        {
            return null;
        }

        string name = text[Prefix.Length..^Suffix.Length];

        return name.Contains(Prefix, StringComparison.Ordinal) ? null : name.Trim();
    }

    /// <summary>
    /// Returns the names of every placeholder a text carries, in the order they appear.
    /// </summary>
    /// <param name="text">The text, or <c>null</c>.</param>
    /// <returns>The names.</returns>
    public static IEnumerable<string> GetPlaceholders(string? text)
    {
        if (text is null)
        {
            yield break;
        }

        int start = text.IndexOf(Prefix, StringComparison.Ordinal);

        while (start >= 0)
        {
            int nameStart = start + Prefix.Length;
            int end = text.IndexOf(Suffix, nameStart, StringComparison.Ordinal);

            if (end < 0)
            {
                yield break;
            }

            yield return text[nameStart..end].Trim();

            start = text.IndexOf(Prefix, end + Suffix.Length, StringComparison.Ordinal);
        }
    }

    /// <summary>
    /// Replaces every placeholder of a text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="resolve">Returns the value a placeholder name stands for.</param>
    /// <param name="encode">
    /// Encodes a value for the place the text is used in, or <c>null</c> to insert it as it is.
    /// </param>
    /// <returns>The text with its placeholders replaced.</returns>
    public static string Render(string text, Func<string, object?> resolve, Func<string, string>? encode = null)
    {
        ArgumentNullException.ThrowIfNull(resolve);

        return Render(
            text,
            (string name, out object? value) =>
            {
                value = resolve(name);
                return true;
            },
            encode);
    }

    /// <summary>
    /// Replaces the placeholders of a text that can be resolved and leaves the others as written.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="resolve">Resolves the value a placeholder name stands for.</param>
    /// <param name="encode">
    /// Encodes a value for the place the text is used in, or <c>null</c> to insert it as it is.
    /// </param>
    /// <returns>The text with its resolvable placeholders replaced.</returns>
    public static string Render(string text, PlaceholderResolver resolve, Func<string, string>? encode = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(resolve);

        int start = text.IndexOf(Prefix, StringComparison.Ordinal);

        if (start < 0)
        {
            return text;
        }

        StringBuilder builder = new StringBuilder(text.Length);
        int position = 0;

        while (start >= 0)
        {
            int nameStart = start + Prefix.Length;
            int end = text.IndexOf(Suffix, nameStart, StringComparison.Ordinal);

            if (end < 0)
            {
                break;
            }

            builder.Append(text, position, start - position);

            if (resolve(text[nameStart..end].Trim(), out object? resolved))
            {
                string value = Convert.ToString(resolved, CultureInfo.InvariantCulture) ?? string.Empty;

                builder.Append(encode is null ? value : encode(value));
            }
            else
            {
                builder.Append(text, start, end + Suffix.Length - start);
            }

            position = end + Suffix.Length;
            start = text.IndexOf(Prefix, position, StringComparison.Ordinal);
        }

        return builder.Append(text, position, text.Length - position).ToString();
    }

    /// <summary>
    /// Reads the property a placeholder names from an object.
    /// </summary>
    /// <param name="properties">The properties of the object.</param>
    /// <param name="name">The property name, with dots to reach into a nested object.</param>
    /// <param name="value">When this method returns <c>true</c>, the value of the property.</param>
    /// <returns><c>true</c> when the object carries the property.</returns>
    public static bool TryResolve(IDictionary<string, object?> properties, string name, out object? value)
    {
        ArgumentNullException.ThrowIfNull(properties);

        if (properties.TryGetValue(name, out value))
        {
            return true;
        }

        for (int separator = name.LastIndexOf(PathSeparator);
            separator > 0;
            separator = name.LastIndexOf(PathSeparator, separator - 1))
        {
            if (properties.TryGetValue(name[..separator], out object? nested)
                && nested is string json
                && TryResolveNested(json, name[(separator + 1)..], out value))
            {
                return true;
            }
        }

        value = null;

        return false;
    }

    /// <summary>
    /// Evaluates what a level declares for one object: a single placeholder takes the value it
    /// names as it is, a text with placeholders is composed from them, and anything else is a
    /// constant. A placeholder that names nothing declares no value.
    /// </summary>
    /// <param name="declarations">The declarations of the level, or <c>null</c> when it has none.</param>
    /// <param name="resolve">Resolves a placeholder name against what is in scope.</param>
    /// <param name="declared">
    /// Receives the declared values. A later declaration may refer to an earlier one when
    /// <paramref name="resolve"/> consults this dictionary.
    /// </param>
    public static void Declare(
        IEnumerable<KeyValuePair<string, object>>? declarations,
        PlaceholderResolver resolve,
        IDictionary<string, object?> declared)
    {
        ArgumentNullException.ThrowIfNull(resolve);
        ArgumentNullException.ThrowIfNull(declared);

        if (declarations is null)
        {
            return;
        }

        foreach (KeyValuePair<string, object> declaration in declarations)
        {
            string? text = declaration.Value as string;
            string? source = ReadPlaceholder(text);

            if (source is not null)
            {
                declared[declaration.Key] = resolve(source, out object? value) ? value : null;
            }
            else if (HasPlaceholder(text))
            {
                declared[declaration.Key] = Render(text!, name => resolve(name, out object? value) ? value : null);
            }
            else
            {
                declared[declaration.Key] = declaration.Value;
            }
        }
    }

    /// <summary>
    /// Returns the names of the data properties a set of declarations is made from, leaving out
    /// names that lie in a scope or call a function. A path into a nested object is reduced to
    /// the property holding that object.
    /// </summary>
    /// <param name="declarations">The declarations, or <c>null</c>.</param>
    /// <returns>The property names.</returns>
    public static IEnumerable<string> GetReferencedProperties(IEnumerable<KeyValuePair<string, object>>? declarations)
    {
        if (declarations is null)
        {
            yield break;
        }

        foreach (string name in declarations
            .SelectMany(declaration => GetPlaceholders(declaration.Value as string))
            .Where(name => !IsScoped(name) && !IsFunction(name)))
        {
            yield return GetRootProperty(name);
        }
    }

    /// <summary>
    /// Returns the property a placeholder name has to be loaded as: the name itself, or for a
    /// path into a nested object the property holding that object. An annotation such as
    /// <c>@odata.type</c>, whose own name carries a dot, is kept whole.
    /// </summary>
    /// <param name="name">The placeholder name.</param>
    /// <returns>The property name.</returns>
    public static string GetRootProperty(string name)
    {
        int separator = name.StartsWith('@') || IsScoped(name) ? -1 : name.IndexOf(PathSeparator);

        return separator > 0 ? name[..separator] : name;
    }

    /// <summary>
    /// Determines whether a placeholder name calls a function of the connector, such as
    /// <c>ReportId(Weekly Scan)</c>, which the connector resolves itself.
    /// </summary>
    /// <param name="name">The placeholder name.</param>
    /// <returns><c>true</c> when the name is a function call.</returns>
    public static bool IsFunction(string name)
    {
        return name.Contains('(', StringComparison.Ordinal);
    }

    /// <summary>
    /// Determines whether a placeholder name lies in a scope rather than naming data of an object.
    /// </summary>
    /// <param name="name">The placeholder name.</param>
    /// <returns><c>true</c> when the name lies in the source or the job scope.</returns>
    public static bool IsScoped(string name)
    {
        return TryReadScope(name, SourceScope, out _) || TryReadScope(name, JobScope, out _);
    }

    /// <summary>
    /// Splits a placeholder name into its scope and the name within it.
    /// </summary>
    /// <param name="name">The placeholder name.</param>
    /// <param name="scope">The scope to look for, such as <see cref="SourceScope"/>.</param>
    /// <param name="scoped">When this method returns <c>true</c>, the name within the scope.</param>
    /// <returns><c>true</c> when the name lies in the scope.</returns>
    public static bool TryReadScope(string name, string scope, out string scoped)
    {
        scoped = string.Empty;

        if (name.Length <= scope.Length + 1
            || name[scope.Length] != ScopeSeparator
            || !name.StartsWith(scope, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        scoped = name[(scope.Length + 1)..].Trim();

        return scoped.Length > 0;
    }

    /// <summary>
    /// Composes the placeholder name of a name within a scope.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <param name="name">The name within it.</param>
    /// <returns>The scoped name.</returns>
    public static string Scope(string scope, string name)
    {
        return $"{scope}{ScopeSeparator}{name}";
    }

    /// <summary>
    /// Encodes a value for the path of a URL: each segment is escaped and the slashes between
    /// them are kept, so that an identifier which is itself a path stays one.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The encoded value.</returns>
    public static string EncodePath(string value)
    {
        return string.Join('/', value.Split('/').Select(Uri.EscapeDataString));
    }

    /// <summary>
    /// Encodes a value for the inside of a JSON string.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The encoded value, without enclosing quotes.</returns>
    public static string EncodeJson(string value)
    {
        return JsonEncodedText.Encode(value).ToString();
    }

    /// <summary>
    /// Reads a path from a nested object held as JSON text.
    /// </summary>
    /// <param name="json">The JSON text of the nested object.</param>
    /// <param name="path">The path within it.</param>
    /// <param name="value">When this method returns <c>true</c>, the value the path names.</param>
    /// <returns><c>true</c> when the text is JSON and the path resolves within it.</returns>
    private static bool TryResolveNested(string json, string path, out object? value)
    {
        value = null;

        if (json.Length == 0 || (json[0] != '{' && json[0] != '['))
        {
            return false;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement current = document.RootElement;

            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(path, out JsonElement whole))
            {
                foreach (string segment in path.Split(PathSeparator, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (current.ValueKind == JsonValueKind.Object && current.TryGetProperty(segment, out JsonElement member))
                    {
                        current = member;
                    }
                    else if (current.ValueKind == JsonValueKind.Array
                        && int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out int index)
                        && index < current.GetArrayLength())
                    {
                        current = current[index];
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            else
            {
                current = whole;
            }

            value = current.ValueKind switch
            {
                JsonValueKind.String => current.GetString(),
                JsonValueKind.Null or JsonValueKind.Undefined => null,
                _ => current.GetRawText()
            };

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    #endregion
}
