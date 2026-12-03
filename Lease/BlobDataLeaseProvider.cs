using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;

namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// Holds the data of a synchronization in a blob of an Azure Storage container, named by the object namespace
/// of the configuration, which falls back to the name of the configuration file. A
/// blob lease is taken for the length of the run and renewed in the background, so the blob itself is the lock
/// across every machine that reaches the container; writes carry the lease, so a run that lost it cannot write.
/// </summary>
public sealed class BlobDataLeaseProvider : IDataLeaseProvider
{
    #region Fields

    private readonly BlobContainerClient _container;
    private readonly TimeSpan _leaseDuration;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="BlobDataLeaseProvider"/> class.
    /// </summary>
    /// <param name="container">The container the data blobs are kept in.</param>
    /// <param name="leaseDuration">The duration of a blob lease, from 15 to 60 seconds; it is renewed every third of it.</param>
    public BlobDataLeaseProvider(BlobContainerClient container, TimeSpan leaseDuration)
    {
        ArgumentNullException.ThrowIfNull(container);

        if (leaseDuration < TimeSpan.FromSeconds(15) || leaseDuration > TimeSpan.FromSeconds(60))
            throw new ArgumentOutOfRangeException(nameof(leaseDuration), leaseDuration, "A blob lease lasts from 15 to 60 seconds.");

        _container = container;
        _leaseDuration = leaseDuration;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Creates a provider for a container reached with the Azure identity of the host: a managed identity in
    /// Azure, the signed-in account elsewhere. No secret is configured.
    /// </summary>
    /// <param name="containerUri">The URI of the container.</param>
    /// <param name="leaseDuration">The duration of a blob lease, from 15 to 60 seconds.</param>
    /// <returns>The provider.</returns>
    public static BlobDataLeaseProvider FromContainerUri(Uri containerUri, TimeSpan leaseDuration)
    {
        ArgumentNullException.ThrowIfNull(containerUri);

        return new BlobDataLeaseProvider(new BlobContainerClient(containerUri, new DefaultAzureCredential()), leaseDuration);
    }

    /// <summary>
    /// Takes a lease on the data blob, creating the container and an empty blob when they do not exist, and reads
    /// what the blob holds.
    /// </summary>
    /// <param name="key">The names of the data; the blob store uses the object namespace.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The lease, or <c>null</c> when another run holds the blob.</returns>
    public async Task<IDataLease?> TryAcquireAsync(DataKey key, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key.ObjectNamespace);

        await _container.CreateIfNotExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        BlobClient blob = _container.GetBlobClient(key.ObjectNamespace);

        try
        {
            await blob.UploadAsync(
                BinaryData.FromBytes(Array.Empty<byte>()),
                new BlobUploadOptions { Conditions = new BlobRequestConditions { IfNoneMatch = ETag.All } },
                cancellationToken).ConfigureAwait(false);
        }
        catch (RequestFailedException ex) when (ex.Status is 409 or 412)
        {
        }

        BlobLeaseClient leaseClient = blob.GetBlobLeaseClient();

        try
        {
            await leaseClient.AcquireAsync(_leaseDuration, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        catch (RequestFailedException ex) when (ex.Status == 409)
        {
            return null;
        }

        try
        {
            BlobDownloadResult result = (await blob.DownloadContentAsync(
                new BlobDownloadOptions { Conditions = new BlobRequestConditions { LeaseId = leaseClient.LeaseId } },
                cancellationToken).ConfigureAwait(false)).Value;

            byte[]? content = result.Content.ToMemory().Length == 0 ? null : result.Content.ToArray();
            return new BlobDataLease(key.ObjectNamespace, blob, leaseClient, content, _leaseDuration / 3);
        }
        catch
        {
            await leaseClient.ReleaseAsync(cancellationToken: CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>
    /// Gets the URI of the data blob of a synchronization.
    /// </summary>
    /// <param name="key">The names of the data; the blob store uses the object namespace.</param>
    /// <returns>The URI of the data blob.</returns>
    public string Describe(DataKey key)
    {
        return _container.GetBlobClient(key.ObjectNamespace).Uri.ToString();
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// The lease on one data blob, renewed in the background until it is released.
    /// </summary>
    private sealed class BlobDataLease : IDataLease
    {
        #region Fields

        private readonly BlobClient _blob;
        private readonly BlobLeaseClient _leaseClient;
        private readonly CancellationTokenSource _renewal = new CancellationTokenSource();
        private readonly Task _renewer;
        private bool _lost;
        private bool _disposed;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BlobDataLease"/> class and starts renewing the lease.
        /// </summary>
        /// <param name="key">The key the data is stored under.</param>
        /// <param name="blob">The data blob.</param>
        /// <param name="leaseClient">The client holding the lease on the blob.</param>
        /// <param name="content">The data the blob held when the lease was taken.</param>
        /// <param name="renewInterval">How often the lease is renewed.</param>
        public BlobDataLease(string key, BlobClient blob, BlobLeaseClient leaseClient, byte[]? content, TimeSpan renewInterval)
        {
            Key = key;
            Location = blob.Uri.ToString();
            Content = content;
            _blob = blob;
            _leaseClient = leaseClient;
            _renewer = RenewAsync(renewInterval, _renewal.Token);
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
        /// Replaces the content of the blob under the lease.
        /// </summary>
        /// <param name="content">The data to store.</param>
        /// <param name="cancellationToken">A token to signal cancellation.</param>
        /// <returns>A task that completes when the blob is written.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the lease could not be renewed and was lost.</exception>
        public async Task WriteAsync(byte[] content, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(content);
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_lost)
                throw new InvalidOperationException($"The lease on '{Location}' was lost during the run; the data was not written.");

            await _blob.UploadAsync(
                BinaryData.FromBytes(content),
                new BlobUploadOptions { Conditions = new BlobRequestConditions { LeaseId = _leaseClient.LeaseId } },
                cancellationToken).ConfigureAwait(false);

            Content = content;
        }

        /// <summary>
        /// Stops renewing the lease and releases it.
        /// </summary>
        /// <returns>A task that completes when the lease is released.</returns>
        public async ValueTask DisposeAsync()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            await _renewal.CancelAsync().ConfigureAwait(false);
            await _renewer.ConfigureAwait(false);
            _renewal.Dispose();

            try
            {
                await _leaseClient.ReleaseAsync(cancellationToken: CancellationToken.None).ConfigureAwait(false);
            }
            catch (RequestFailedException)
            {
            }
        }

        /// <summary>
        /// Renews the lease at an interval until cancelled; a failed renewal marks the lease as lost.
        /// </summary>
        /// <param name="interval">How often the lease is renewed.</param>
        /// <param name="cancellationToken">The token that stops the renewal.</param>
        /// <returns>A task that completes when the renewal stops.</returns>
        private async Task RenewAsync(TimeSpan interval, CancellationToken cancellationToken)
        {
            using PeriodicTimer timer = new PeriodicTimer(interval);

            try
            {
                while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
                {
                    await _leaseClient.RenewAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (RequestFailedException)
            {
                _lost = true;
            }
        }

        #endregion
    }

    #endregion
}
