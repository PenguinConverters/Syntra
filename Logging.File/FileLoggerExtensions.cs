using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Adds the file logger to a logging builder.
/// </summary>
public static class FileLoggerExtensions
{
    #region Methods

    /// <summary>
    /// Adds the file logger with default options.
    /// </summary>
    /// <param name="builder">The logging builder.</param>
    /// <returns>The logging builder, for chaining.</returns>
    public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder)
    {
        return AddFileLogger(builder, new FileLoggerOptions());
    }

    /// <summary>
    /// Adds the file logger with options set in code.
    /// </summary>
    /// <param name="builder">The logging builder.</param>
    /// <param name="configure">The action that sets the options.</param>
    /// <returns>The logging builder, for chaining.</returns>
    public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder, Action<FileLoggerOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        FileLoggerOptions options = new FileLoggerOptions();
        configure(options);
        return AddFileLogger(builder, options);
    }

    /// <summary>
    /// Adds the file logger with options bound from a configuration section, normally <c>Logging:File</c>.
    /// </summary>
    /// <param name="builder">The logging builder.</param>
    /// <param name="section">The section the options are bound from.</param>
    /// <returns>The logging builder, for chaining.</returns>
    public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder, IConfiguration section)
    {
        return AddFileLogger(builder, FileLoggerOptions.FromConfiguration(section));
    }

    /// <summary>
    /// Adds a provider writing to the log files with the given options.
    /// </summary>
    /// <param name="builder">The logging builder.</param>
    /// <param name="options">The options of the logger.</param>
    /// <returns>The logging builder, for chaining.</returns>
    private static ILoggingBuilder AddFileLogger(ILoggingBuilder builder, FileLoggerOptions options)
    {
        builder.AddProvider(new FileLoggerProvider(options));
        return builder;
    }

    #endregion
}
