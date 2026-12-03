using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Logs messages of one category to the log files of a <see cref="FileLoggerProvider"/>.
/// </summary>
internal sealed class FileLogger : ILogger
{
    #region Fields

    private readonly FileLoggerProvider _provider;
    private readonly string _category;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FileLogger"/> class.
    /// </summary>
    /// <param name="provider">The provider the entries are queued on.</param>
    /// <param name="category">The category the logger writes under.</param>
    public FileLogger(FileLoggerProvider provider, string category)
    {
        _provider = provider;
        _category = category;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Pushes a scope for the messages logged within it.
    /// </summary>
    /// <typeparam name="TState">The type of the scope state.</typeparam>
    /// <param name="state">The scope state.</param>
    /// <returns>A disposable that ends the scope.</returns>
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return _provider.PushScope(state);
    }

    /// <summary>
    /// Gets a value indicating whether the level is written. The level filters are applied by the logger
    /// factory from the configuration, so only <see cref="LogLevel.None"/> is refused here.
    /// </summary>
    /// <param name="logLevel">The level of the message.</param>
    /// <returns><c>true</c> unless the level is <see cref="LogLevel.None"/>.</returns>
    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel != LogLevel.None;
    }

    /// <summary>
    /// Queues a message for the log files.
    /// </summary>
    /// <typeparam name="TState">The type of the message state.</typeparam>
    /// <param name="logLevel">The severity of the message.</param>
    /// <param name="eventId">The event the message belongs to.</param>
    /// <param name="state">The message state.</param>
    /// <param name="exception">The exception the message reports, or <c>null</c>.</param>
    /// <param name="formatter">The function that renders the message.</param>
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        string message = formatter(state, exception);

        if (string.IsNullOrEmpty(message) && exception is null)
        {
            return;
        }

        _provider.Enqueue(new FileLogEntry(
            DateTimeOffset.UtcNow,
            logLevel,
            _category,
            eventId,
            message,
            exception?.ToString(),
            _provider.CurrentScope()));
    }

    #endregion
}
