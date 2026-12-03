using Microsoft.Extensions.Configuration;

namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// Where the data of synchronizations is kept, bound from the <c>Data</c> section of the host configuration.
/// </summary>
public sealed class DataStoreOptions
{
    #region Constants

    /// <summary>
    /// The store that keeps data files in a local folder, locked by opening them exclusively.
    /// </summary>
    public const string FileStore = "File";

    /// <summary>
    /// The store that keeps data blobs in an Azure Storage container, locked by blob leases.
    /// </summary>
    public const string AzureBlobStore = "AzureBlob";

    /// <summary>
    /// The default folder, relative to the executable, of the file store.
    /// </summary>
    public const string DefaultFolder = "Data";

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the store: <c>File</c>, the default, or <c>AzureBlob</c>.
    /// </summary>
    public string Store { get; set; } = FileStore;

    /// <summary>
    /// Gets or sets the folder of the file store. A relative path is resolved against the folder of the executable.
    /// </summary>
    public string Folder { get; set; } = DefaultFolder;

    /// <summary>
    /// Gets or sets the URI of the container of the Azure blob store, reached with the Azure identity of the host.
    /// </summary>
    public string? ContainerUri { get; set; }

    /// <summary>
    /// Gets or sets the duration, in seconds from 15 to 60, of a blob lease of the Azure blob store.
    /// </summary>
    public int LeaseSeconds { get; set; } = 60;

    #endregion

    #region Methods

    /// <summary>
    /// Binds the options from a configuration section, normally <c>Data</c>.
    /// </summary>
    /// <param name="section">The section the options are bound from.</param>
    /// <returns>The bound options.</returns>
    public static DataStoreOptions FromConfiguration(IConfiguration section)
    {
        ArgumentNullException.ThrowIfNull(section);

        DataStoreOptions options = new DataStoreOptions();
        section.Bind(options);
        return options;
    }

    /// <summary>
    /// Creates the provider of the configured store.
    /// </summary>
    /// <returns>The provider that hands out leases on the data.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the store is unknown or not fully configured.</exception>
    public IDataLeaseProvider CreateProvider()
    {
        if (string.Equals(Store, FileStore, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(Folder))
                throw new InvalidOperationException("Data:Folder must not be empty.");

            return new FileDataLeaseProvider(Path.GetFullPath(Folder, AppContext.BaseDirectory));
        }

        if (string.Equals(Store, AzureBlobStore, StringComparison.OrdinalIgnoreCase))
        {
            if (!Uri.TryCreate(ContainerUri, UriKind.Absolute, out Uri? containerUri))
                throw new InvalidOperationException("Data:ContainerUri must be the absolute URI of a blob container when Data:Store is AzureBlob.");

            if (LeaseSeconds < 15 || LeaseSeconds > 60)
                throw new InvalidOperationException("Data:LeaseSeconds must be from 15 to 60.");

            return BlobDataLeaseProvider.FromContainerUri(containerUri, TimeSpan.FromSeconds(LeaseSeconds));
        }

        throw new InvalidOperationException($"Data:Store '{Store}' is not known. Use '{FileStore}' or '{AzureBlobStore}'.");
    }

    #endregion
}
