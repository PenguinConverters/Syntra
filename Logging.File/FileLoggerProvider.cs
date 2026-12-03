using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Provides loggers that write their entries to log files. Registered as <c>File</c>, so its levels are
/// configured under <c>Logging:File:LogLevel</c>.
/// </summary>
[ProviderAlias("File")]
public sealed class FileLoggerProvider : ILoggerProvider
{
    #region Fields

    private readonly FileLogWriter _writer;
    private readonly AsyncLocal<ScopeNode?> _scopes = new AsyncLocal<ScopeNode?>();
    private bool _disposed;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FileLoggerProvider"/> class and opens the first log file.
    /// </summary>
    /// <param name="options">The options of the logger.</param>
    public FileLoggerProvider(FileLoggerOptions options)
    {
        _writer = new FileLogWriter(options);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the absolute path of the log file entries are currently written to.
    /// </summary>
    public string? CurrentFilePath => _writer.CurrentFilePath;

    /// <summary>
    /// Gets the absolute folder log files are written to.
    /// </summary>
    public string Folder => _writer.Folder;

    /// <summary>
    /// Gets the number of entries that could not be written to a file.
    /// </summary>
    public long WriteFailures => _writer.WriteFailures;

    #endregion

    #region Methods

    /// <summary>
    /// Creates a logger for a category.
    /// </summary>
    /// <param name="categoryName">The category the logger writes under.</param>
    /// <returns>A logger that queues its entries for the log files.</returns>
    public ILogger CreateLogger(string categoryName)
    {
        return new FileLogger(this, categoryName);
    }

    /// <summary>
    /// Queues an entry for the log files.
    /// </summary>
    /// <param name="entry">The entry to write.</param>
    internal void Enqueue(FileLogEntry entry)
    {
        _writer.Enqueue(entry);
    }

    /// <summary>
    /// Pushes a scope onto the scopes of the current asynchronous flow.
    /// </summary>
    /// <param name="state">The state of the scope.</param>
    /// <returns>A disposable that pops the scope again.</returns>
    internal IDisposable PushScope(object state)
    {
        ScopeNode? previous = _scopes.Value;
        _scopes.Value = new ScopeNode(previous, state);
        return new ScopePop(this, previous);
    }

    /// <summary>
    /// Finds the innermost string scope of the current asynchronous flow.
    /// </summary>
    /// <returns>The text of the innermost string scope, or <c>null</c> when there is none.</returns>
    internal string? CurrentScope()
    {
        for (ScopeNode? node = _scopes.Value; node is not null; node = node.Parent)
        {
            if (node.State is string text)
            {
                return text;
            }
        }

        return null;
    }

    /// <summary>
    /// Stops the writer after the entries queued so far have been written.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _writer.Dispose();
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// One scope in the chain of scopes of an asynchronous flow.
    /// </summary>
    private sealed class ScopeNode
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ScopeNode"/> class.
        /// </summary>
        /// <param name="parent">The scope this one is nested in.</param>
        /// <param name="state">The state of the scope.</param>
        public ScopeNode(ScopeNode? parent, object state)
        {
            Parent = parent;
            State = state;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the scope this one is nested in.
        /// </summary>
        public ScopeNode? Parent { get; }

        /// <summary>
        /// Gets the state of the scope.
        /// </summary>
        public object State { get; }

        #endregion
    }

    /// <summary>
    /// Pops a scope when disposed, restoring the scopes it was pushed on.
    /// </summary>
    private sealed class ScopePop : IDisposable
    {
        #region Fields

        private readonly FileLoggerProvider _provider;
        private readonly ScopeNode? _previous;
        private bool _popped;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ScopePop"/> class.
        /// </summary>
        /// <param name="provider">The provider the scope was pushed on.</param>
        /// <param name="previous">The scopes that were current before the push.</param>
        public ScopePop(FileLoggerProvider provider, ScopeNode? previous)
        {
            _provider = provider;
            _previous = previous;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Restores the scopes that were current before the push.
        /// </summary>
        public void Dispose()
        {
            if (_popped)
            {
                return;
            }

            _popped = true;
            _provider._scopes.Value = _previous;
        }

        #endregion
    }

    #endregion
}
