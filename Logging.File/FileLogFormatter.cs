using System.Globalization;
using System.Text;
using System.Text.Json;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Formats log entries as the file logger writes them: fixed-width lines or JSON objects.
/// </summary>
internal static class FileLogFormatter
{
    #region Constants

    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    private static readonly (string Name, int Width)[] Columns =
    [
        ("Time", 24),
        ("Host", 16),
        ("User", 16),
        ("Level", 14),
        ("EventId", 32),
        ("Category", 92),
        ("Scope", 64)
    ];

    #endregion

    #region Methods

    /// <summary>
    /// Writes the header line that starts a file in the default format.
    /// </summary>
    /// <returns>The header line, terminated by a line break.</returns>
    public static string FormatHeader()
    {
        StringBuilder builder = new StringBuilder();

        foreach ((string name, int width) in Columns)
        {
            builder.Append(Pad(name, width));
        }

        builder.Append("Text");
        builder.Append(Environment.NewLine);
        return builder.ToString();
    }

    /// <summary>
    /// Formats an entry as one fixed-width line.
    /// </summary>
    /// <param name="entry">The entry to format.</param>
    /// <param name="options">The options that select the timestamp and the custom information.</param>
    /// <param name="hostName">The name of the host the entry was logged on.</param>
    /// <param name="userName">The name of the user the entry was logged as.</param>
    /// <returns>The line, terminated by a line break.</returns>
    public static string FormatDefault(FileLogEntry entry, FileLoggerOptions options, string hostName, string userName)
    {
        DateTimeOffset time = options.TimestampInUtc ? entry.TimestampUtc : entry.TimestampUtc.ToLocalTime();
        StringBuilder builder = new StringBuilder();

        builder.Append(Pad(Flatten(time.ToString(TimestampFormat, CultureInfo.InvariantCulture)), 24));
        builder.Append(Pad(Flatten(hostName), 16));
        builder.Append(Pad(Flatten(userName), 16));
        builder.Append(Pad(Flatten(entry.Level.ToString()), 14));
        builder.Append(Pad(Flatten(entry.EventId.ToString()), 32));
        builder.Append(Pad(Flatten(entry.Category), 92));
        builder.Append(Pad(Flatten(entry.Scope ?? string.Empty), 64));
        builder.Append(Flatten(entry.Message));

        if (!string.IsNullOrEmpty(entry.Exception))
        {
            builder.Append(' ');
            builder.Append(Flatten(entry.Exception));
        }

        builder.Append(Environment.NewLine);
        return builder.ToString();
    }

    /// <summary>
    /// Formats an entry as a JSON object. The built-in properties come first, then the custom information
    /// of the options; a custom key never replaces a built-in one.
    /// </summary>
    /// <param name="entry">The entry to format.</param>
    /// <param name="options">The options that select the serializer and the custom information.</param>
    /// <param name="hostName">The name of the host the entry was logged on.</param>
    /// <param name="userName">The name of the user the entry was logged as.</param>
    /// <returns>The serialized object, without a trailing line break.</returns>
    public static string FormatJson(FileLogEntry entry, FileLoggerOptions options, string hostName, string userName)
    {
        DateTimeOffset local = entry.TimestampUtc.ToLocalTime();
        Dictionary<string, object?> properties = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["TimeStampUtc"] = entry.TimestampUtc.UtcDateTime.ToString(TimestampFormat, CultureInfo.InvariantCulture),
            ["TimeStamp"] = local.DateTime.ToString(TimestampFormat, CultureInfo.InvariantCulture),
            ["HostName"] = hostName,
            ["UserName"] = userName,
            ["Level"] = entry.Level.ToString(),
            ["Category"] = entry.Category,
            ["Scope"] = entry.Scope,
            ["EventId"] = entry.EventId.ToString(),
            ["Text"] = entry.Message
        };

        if (!string.IsNullOrEmpty(entry.Exception))
        {
            properties["Exception"] = entry.Exception;
        }

        foreach (KeyValuePair<string, object> custom in options.CustomInfo)
        {
            properties.TryAdd(custom.Key, custom.Value);
        }

        return JsonSerializer.Serialize(properties, options.FormatterOptions.JsonSerializerOptions);
    }

    /// <summary>
    /// Pads or truncates a value to a column width.
    /// </summary>
    /// <param name="value">The value to fit.</param>
    /// <param name="width">The width of the column.</param>
    /// <returns>The value, exactly <paramref name="width"/> characters long.</returns>
    private static string Pad(string value, int width)
    {
        if (value.Length > width)
        {
            return value.Substring(0, width);
        }

        return value.PadRight(width);
    }

    /// <summary>
    /// Replaces line breaks, so that one entry stays on one line.
    /// </summary>
    /// <param name="value">The value to flatten.</param>
    /// <returns>The value with every line break replaced by a space.</returns>
    private static string Flatten(string value)
    {
        return value.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
    }

    #endregion
}
