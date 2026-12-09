using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Keeps every entry the hosted API logs, so a test can verify what reached the log.
/// </summary>
internal sealed class CapturingLoggerProvider : ILoggerProvider
{
    #region Properties

    /// <summary>
    /// Gets the entries, each as its level followed by its message.
    /// </summary>
    public ConcurrentQueue<string> Entries { get; } = new ConcurrentQueue<string>();

    #endregion

    #region Methods

    /// <inheritdoc />
    public ILogger CreateLogger(string categoryName)
    {
        return new CapturingLogger(Entries);
    }

    /// <inheritdoc />
    public void Dispose()
    {
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// Writes entries to the queue of the provider.
    /// </summary>
    private sealed class CapturingLogger : ILogger
    {
        #region Fields

        /// <summary>
        /// The entries.
        /// </summary>
        private readonly ConcurrentQueue<string> _entries;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CapturingLogger"/> class.
        /// </summary>
        /// <param name="entries">The entries.</param>
        public CapturingLogger(ConcurrentQueue<string> entries)
        {
            _entries = entries;
        }

        #endregion

        #region Methods

        /// <inheritdoc />
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        /// <inheritdoc />
        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        /// <inheritdoc />
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            _entries.Enqueue($"{logLevel}: {formatter(state, exception)}");
        }

        #endregion
    }

    #endregion
}
