using System.Threading;
using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Counts the warnings and errors logged through the factory it is added to, so a host can report at the end
/// of a run that it finished with problems, whatever its exit code.
/// </summary>
public sealed class LogProblemCounter : ILoggerProvider
{
    #region Fields

    private long _warnings;
    private long _errors;

    #endregion

    #region Properties

    /// <summary>
    /// Gets the number of warnings logged.
    /// </summary>
    public long Warnings => Interlocked.Read(ref _warnings);

    /// <summary>
    /// Gets the number of errors and critical errors logged.
    /// </summary>
    public long Errors => Interlocked.Read(ref _errors);

    #endregion

    #region Methods

    /// <summary>
    /// Creates a logger that counts the messages of a category.
    /// </summary>
    /// <param name="categoryName">The category the logger writes under.</param>
    /// <returns>A logger that counts warnings and errors.</returns>
    public ILogger CreateLogger(string categoryName)
    {
        return new CountingLogger(this);
    }

    /// <summary>
    /// Releases nothing; the counter holds no resources.
    /// </summary>
    public void Dispose()
    {
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// The logger that counts warnings and errors into its counter.
    /// </summary>
    private sealed class CountingLogger : ILogger
    {
        #region Fields

        private readonly LogProblemCounter _counter;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CountingLogger"/> class.
        /// </summary>
        /// <param name="counter">The counter the problems are added to.</param>
        public CountingLogger(LogProblemCounter counter)
        {
            _counter = counter;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scopes are not tracked by the counter.
        /// </summary>
        /// <typeparam name="TState">The type of the scope state.</typeparam>
        /// <param name="state">The scope state.</param>
        /// <returns><c>null</c>.</returns>
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        /// <summary>
        /// Gets a value indicating whether the level is counted.
        /// </summary>
        /// <param name="logLevel">The level of the message.</param>
        /// <returns><c>true</c> for warnings, errors and critical errors.</returns>
        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= LogLevel.Warning && logLevel != LogLevel.None;
        }

        /// <summary>
        /// Counts a warning, error or critical error.
        /// </summary>
        /// <typeparam name="TState">The type of the message state.</typeparam>
        /// <param name="logLevel">The severity of the message.</param>
        /// <param name="eventId">The event the message belongs to.</param>
        /// <param name="state">The message state.</param>
        /// <param name="exception">The exception the message reports, or <c>null</c>.</param>
        /// <param name="formatter">The function that renders the message.</param>
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
            {
                Interlocked.Increment(ref _counter._warnings);
            }
            else if (logLevel >= LogLevel.Error && logLevel != LogLevel.None)
            {
                Interlocked.Increment(ref _counter._errors);
            }
        }

        #endregion
    }

    #endregion
}
