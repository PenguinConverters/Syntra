namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// Holds the data of a synchronization in a file of a local folder, <c>&lt;configuration-file-name&gt;.data</c>. The file is
/// opened exclusively for the length of the run, so the file itself is the lock: no other run, and no other
/// process, can read or change it until the lease is released.
/// </summary>
public sealed class FileDataLeaseProvider : IDataLeaseProvider
{
    #region Constants

    /// <summary>
    /// The extension of a data file.
    /// </summary>
    public const string DataExtension = ".data";

    #endregion

    #region Fields

    private readonly string _folder;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FileDataLeaseProvider"/> class.
    /// </summary>
    /// <param name="folder">The absolute folder the data files are kept in.</param>
    public FileDataLeaseProvider(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        _folder = folder;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Opens the data file of the configuration, <c>&lt;configuration-file-name&gt;.data</c>, exclusively,
    /// creating it when it does not exist, and reads what it holds.
    /// </summary>
    /// <param name="key">The names of the data; the file store uses the name of the configuration file.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The lease, or <c>null</c> when another run has the file open.</returns>
    public async Task<IDataLease?> TryAcquireAsync(DataKey key, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key.ConfigurationName);

        Directory.CreateDirectory(_folder);
        string path = Describe(key);
        FileStream stream;

        try
        {
            stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 4096, FileOptions.Asynchronous);
        }
        catch (IOException ex) when (ex is not FileNotFoundException and not DirectoryNotFoundException and not PathTooLongException)
        {
            return null;
        }

        try
        {
            byte[]? content = null;

            if (stream.Length > 0)
            {
                content = new byte[stream.Length];
                await stream.ReadExactlyAsync(content, cancellationToken).ConfigureAwait(false);
            }

            return new FileDataLease(key.ConfigurationName, path, stream, content);
        }
        catch
        {
            await stream.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>
    /// Gets the path of the data file of a configuration.
    /// </summary>
    /// <param name="key">The names of the data; the file store uses the name of the configuration file.</param>
    /// <returns>The absolute path of the data file.</returns>
    public string Describe(DataKey key)
    {
        return Path.Combine(_folder, key.ConfigurationName + DataExtension);
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// The exclusive hold on one data file.
    /// </summary>
    private sealed class FileDataLease : IDataLease
    {
        #region Fields

        private readonly FileStream _stream;
        private bool _disposed;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FileDataLease"/> class.
        /// </summary>
        /// <param name="key">The key the data is stored under.</param>
        /// <param name="location">The path of the data file.</param>
        /// <param name="stream">The exclusively opened data file.</param>
        /// <param name="content">The data the file held when it was opened.</param>
        public FileDataLease(string key, string location, FileStream stream, byte[]? content)
        {
            Key = key;
            Location = location;
            Content = content;
            _stream = stream;
        }

        #endregion

        #region Properties

        /// <inheritdoc />
        public string Key { get; }

        /// <inheritdoc />
        public string Location { get; }

        /// <inheritdoc />
        public byte[]? Content { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Replaces the content of the data file and flushes it to disk.
        /// </summary>
        /// <param name="content">The data to store.</param>
        /// <param name="cancellationToken">A token to signal cancellation.</param>
        /// <returns>A task that completes when the data is on disk.</returns>
        public async Task WriteAsync(byte[] content, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(content);
            ObjectDisposedException.ThrowIf(_disposed, this);

            _stream.SetLength(0);
            _stream.Position = 0;
            await _stream.WriteAsync(content, cancellationToken).ConfigureAwait(false);
            await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            _stream.Flush(flushToDisk: true);
            Content = content;
        }

        /// <summary>
        /// Closes the data file, which releases the hold.
        /// </summary>
        /// <returns>A task that completes when the file is closed.</returns>
        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            await _stream.DisposeAsync().ConfigureAwait(false);
        }

        #endregion
    }

    #endregion
}
