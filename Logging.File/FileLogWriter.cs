using System.Globalization;
using System.Text;
using System.Threading.Channels;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// Writes queued log entries to files in a folder: one background task owns the files, keeps a buffered
/// stream open for the current file, flushes once per burst of entries, starts a new file when the current
/// one reaches its size, and deletes the oldest files beyond the retained count.
/// </summary>
internal sealed class FileLogWriter : IDisposable
{
    #region Constants

    private const int StreamBufferSize = 64 * 1024;

    #endregion

    #region Fields

    private readonly FileLoggerOptions _options;
    private readonly string _folder;
    private readonly string _hostName;
    private readonly string _userName;
    private readonly long _maxBytes;
    private readonly bool _json;
    private readonly Encoding _encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    private readonly Channel<FileLogEntry> _channel;
    private readonly Task _consumer;
    private StreamWriter? _writer;
    private string? _currentPath;
    private long _currentBytes;
    private long _dropped;
    private long _writeFailures;
    private bool _disposed;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="FileLogWriter"/> class and opens the first file.
    /// </summary>
    /// <param name="options">The validated options of the logger.</param>
    public FileLogWriter(FileLoggerOptions options)
    {
        options.Validate();

        _options = options;
        _folder = options.ResolveFolder();
        _hostName = Environment.MachineName;
        _userName = Environment.UserName;
        _maxBytes = (long)options.MaxFileSizeInMB * 1024 * 1024;
        _json = options.IsJson();

        Directory.CreateDirectory(_folder);

        _channel = Channel.CreateBounded<FileLogEntry>(new BoundedChannelOptions(options.QueueCapacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });

        OpenNewFile();

        _consumer = Task.Run(ConsumeAsync);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the absolute path of the file entries are currently written to.
    /// </summary>
    public string? CurrentFilePath => _currentPath;

    /// <summary>
    /// Gets the absolute folder log files are written to.
    /// </summary>
    public string Folder => _folder;

    /// <summary>
    /// Gets the number of entries that could not be queued because the writer had already stopped.
    /// </summary>
    public long Dropped => Interlocked.Read(ref _dropped);

    /// <summary>
    /// Gets the number of entries that could not be written to a file.
    /// </summary>
    public long WriteFailures => Interlocked.Read(ref _writeFailures);

    #endregion

    #region Methods

    /// <summary>
    /// Queues an entry for the writer. When the queue is full the caller waits for room, so a slow disk
    /// slows the application instead of growing memory.
    /// </summary>
    /// <param name="entry">The entry to write.</param>
    public void Enqueue(FileLogEntry entry)
    {
        if (_channel.Writer.TryWrite(entry))
        {
            return;
        }

        try
        {
            _channel.Writer.WriteAsync(entry).AsTask().GetAwaiter().GetResult();
        }
        catch (ChannelClosedException)
        {
            Interlocked.Increment(ref _dropped);
        }
    }

    /// <summary>
    /// Stops accepting entries, writes the ones queued, and closes the file.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _channel.Writer.TryComplete();
        _consumer.GetAwaiter().GetResult();
    }

    /// <summary>
    /// Takes entries from the queue until it is completed, flushing after each burst.
    /// </summary>
    /// <returns>A task that completes when the queue is empty and the file is closed.</returns>
    private async Task ConsumeAsync()
    {
        ChannelReader<FileLogEntry> reader = _channel.Reader;

        try
        {
            while (await reader.WaitToReadAsync().ConfigureAwait(false))
            {
                while (reader.TryRead(out FileLogEntry entry))
                {
                    WriteEntry(entry);
                }

                FlushWriter();
            }
        }
        finally
        {
            CloseWriter();
        }
    }

    /// <summary>
    /// Formats one entry and appends it to the current file, starting a new file first when it would
    /// exceed the size limit.
    /// </summary>
    /// <param name="entry">The entry to write.</param>
    private void WriteEntry(FileLogEntry entry)
    {
        try
        {
            string text = _json
                ? FileLogFormatter.FormatJson(entry, _options, _hostName, _userName) + Environment.NewLine
                : FileLogFormatter.FormatDefault(entry, _options, _hostName, _userName);

            int bytes = _encoding.GetByteCount(text);

            if (_currentBytes > 0 && _currentBytes + bytes > _maxBytes)
            {
                OpenNewFile();
            }

            _writer!.Write(text);
            _currentBytes += bytes;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Interlocked.Increment(ref _writeFailures);
            System.Console.Error.WriteLine($"File logger could not write to '{_currentPath}': {ex.Message}");
        }
    }

    /// <summary>
    /// Closes the current file, opens a new one whose name no existing file has, writes the header of the
    /// default format, and applies the retention policy.
    /// </summary>
    private void OpenNewFile()
    {
        CloseWriter();

        DateTimeOffset now = _options.TimestampInUtc ? DateTimeOffset.UtcNow : DateTimeOffset.Now;
        string stamp = now.ToString(_options.TimestampFormatter, CultureInfo.InvariantCulture);
        FileStream stream = CreateUniqueFile($"{_hostName}-{stamp}");

        _writer = new StreamWriter(stream, _encoding, StreamBufferSize) { AutoFlush = false };
        _currentBytes = 0;

        if (!_json)
        {
            string header = FileLogFormatter.FormatHeader();
            _writer.Write(header);
            _currentBytes = _encoding.GetByteCount(header);
        }

        ApplyRetainPolicy();
    }

    /// <summary>
    /// Creates a file that does not exist yet. A file of the same name gets a numeric suffix, so a file that
    /// is already there is never truncated.
    /// </summary>
    /// <param name="baseName">The file name without its extension.</param>
    /// <returns>The stream of the new file.</returns>
    private FileStream CreateUniqueFile(string baseName)
    {
        for (int attempt = 0; ; attempt++)
        {
            string name = attempt == 0 ? $"{baseName}.log" : $"{baseName}-{attempt}.log";
            string path = Path.Combine(_folder, name);

            try
            {
                FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
                _currentPath = path;
                return stream;
            }
            catch (IOException) when (System.IO.File.Exists(path))
            {
            }
        }
    }

    /// <summary>
    /// Deletes the oldest log files beyond the retained count. The file being written is never deleted.
    /// </summary>
    private void ApplyRetainPolicy()
    {
        try
        {
            List<FileInfo> files = new DirectoryInfo(_folder)
                .GetFiles("*.log", SearchOption.TopDirectoryOnly)
                .Where(file => !string.Equals(file.FullName, _currentPath, StringComparison.OrdinalIgnoreCase))
                .OrderBy(file => file.CreationTimeUtc)
                .ToList();

            int excess = files.Count - (_options.RetainPolicyFileCount - 1);

            for (int index = 0; index < excess; index++)
            {
                files[index].Delete();
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Console.Error.WriteLine($"File logger could not apply the retain policy in '{_folder}': {ex.Message}");
        }
    }

    /// <summary>
    /// Flushes the buffered text of the current file to disk.
    /// </summary>
    private void FlushWriter()
    {
        try
        {
            _writer?.Flush();
        }
        catch (IOException ex)
        {
            Interlocked.Increment(ref _writeFailures);
            System.Console.Error.WriteLine($"File logger could not flush '{_currentPath}': {ex.Message}");
        }
    }

    /// <summary>
    /// Flushes and closes the current file.
    /// </summary>
    private void CloseWriter()
    {
        try
        {
            _writer?.Dispose();
        }
        catch (IOException ex)
        {
            Interlocked.Increment(ref _writeFailures);
            System.Console.Error.WriteLine($"File logger could not close '{_currentPath}': {ex.Message}");
        }
        finally
        {
            _writer = null;
        }
    }

    #endregion
}
