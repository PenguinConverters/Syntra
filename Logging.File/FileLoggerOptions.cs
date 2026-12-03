using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Options of the file logger, bound from the <c>Logging:File</c> section of the configuration.
/// </summary>
public sealed class FileLoggerOptions
{
    #region Constants

    /// <summary>
    /// The formatter that writes one fixed-width line per entry, with a header line per file.
    /// </summary>
    public const string DefaultFormatterName = "default";

    /// <summary>
    /// The formatter that writes each entry as a JSON object.
    /// </summary>
    public const string JsonFormatterName = "json";

    /// <summary>
    /// The default folder, relative to the executable, that log files are written to.
    /// </summary>
    public const string DefaultFolder = "Logs";

    /// <summary>
    /// The default timestamp format used in log file names.
    /// </summary>
    public const string DefaultTimestampFormatter = "yyyyMMdd-HHmm";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the folder log files are written to. A relative path is resolved against the folder
    /// of the executable. Defaults to <c>Logs</c>.
    /// </summary>
    public string? Folder { get; set; }

    /// <summary>
    /// Gets or sets the size, in megabytes, a log file may reach before the next one is started. Must be at least 1.
    /// </summary>
    public int MaxFileSizeInMB { get; set; } = 1;

    /// <summary>
    /// Gets or sets the number of log files kept in the folder; the oldest are deleted beyond it. Must be at least 1.
    /// </summary>
    public int RetainPolicyFileCount { get; set; } = 5;

    /// <summary>
    /// Gets or sets the formatter: <c>default</c> for fixed-width lines or <c>json</c> for JSON objects.
    /// </summary>
    public string FormatterName { get; set; } = DefaultFormatterName;

    /// <summary>
    /// Gets or sets the options of the JSON formatter.
    /// </summary>
    public FileLoggerFormatterOptions FormatterOptions { get; set; } = new FileLoggerFormatterOptions();

    /// <summary>
    /// Gets or sets additional key-value pairs written with every entry.
    /// </summary>
    public Dictionary<string, object> CustomInfo { get; set; } = new Dictionary<string, object>();

    /// <summary>
    /// Gets or sets whether timestamps in log file names and in the entries are UTC; otherwise local time.
    /// </summary>
    public bool TimestampInUtc { get; set; } = true;

    /// <summary>
    /// Gets or sets the format of the timestamp in log file names.
    /// </summary>
    public string TimestampFormatter { get; set; } = DefaultTimestampFormatter;

    /// <summary>
    /// Gets or sets the number of entries that may wait for the writer. When the queue is full, the caller
    /// waits until the writer has taken an entry, so a slow disk slows the application and does not grow memory.
    /// </summary>
    public int QueueCapacity { get; set; } = 10000;

    #endregion

    #region Methods

    /// <summary>
    /// Gets the absolute folder log files are written to.
    /// </summary>
    /// <returns>The absolute folder path.</returns>
    public string ResolveFolder()
    {
        return Path.GetFullPath(Folder ?? DefaultFolder, AppContext.BaseDirectory);
    }

    /// <summary>
    /// Checks that the options describe a working logger.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when an option is out of range or unknown.</exception>
    public void Validate()
    {
        if (MaxFileSizeInMB < 1)
            throw new InvalidOperationException("Logging:File:MaxFileSizeInMB must be at least 1.");

        if (RetainPolicyFileCount < 1)
            throw new InvalidOperationException("Logging:File:RetainPolicyFileCount must be at least 1.");

        if (QueueCapacity < 1)
            throw new InvalidOperationException("Logging:File:QueueCapacity must be at least 1.");

        if (!string.Equals(FormatterName, DefaultFormatterName, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(FormatterName, JsonFormatterName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Logging:File:FormatterName '{FormatterName}' is not known. Use '{DefaultFormatterName}' or '{JsonFormatterName}'.");
        }

        if (string.IsNullOrWhiteSpace(TimestampFormatter))
            throw new InvalidOperationException("Logging:File:TimestampFormatter must not be empty.");
    }

    /// <summary>
    /// Binds the options from a configuration section, normally <c>Logging:File</c>.
    /// </summary>
    /// <param name="section">The section the options are bound from.</param>
    /// <returns>The bound options.</returns>
    public static FileLoggerOptions FromConfiguration(IConfiguration section)
    {
        ArgumentNullException.ThrowIfNull(section);

        FileLoggerOptions options = new FileLoggerOptions();
        section.Bind(options);
        return options;
    }

    /// <summary>
    /// Gets a value indicating whether the JSON formatter is selected.
    /// </summary>
    /// <returns><c>true</c> when the formatter is <c>json</c>.</returns>
    public bool IsJson()
    {
        return string.Equals(FormatterName, JsonFormatterName, StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}

/// <summary>
/// Options of the JSON formatter.
/// </summary>
public sealed class FileLoggerFormatterOptions
{
    #region Properties

    /// <summary>
    /// Gets or sets the options the entries are serialized with. <c>WriteIndented</c> places each entry over several lines.
    /// </summary>
    public JsonSerializerOptions JsonSerializerOptions { get; set; } = new JsonSerializerOptions();

    #endregion
}
