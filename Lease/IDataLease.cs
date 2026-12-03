namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// Exclusive hold on the data of one synchronization for the length of a run. While it is held no other run
/// can read or write the data; disposing it releases the hold.
/// </summary>
public interface IDataLease : IAsyncDisposable
{
    #region Properties

    /// <summary>
    /// Gets the name the data is stored under in its store.
    /// </summary>
    string Key { get; }

    /// <summary>
    /// Gets where the data is stored, for messages.
    /// </summary>
    string Location { get; }

    /// <summary>
    /// Gets the data the previous run stored, or <c>null</c> when nothing has been stored yet.
    /// </summary>
    byte[]? Content { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Replaces the stored data, under the hold of this lease.
    /// </summary>
    /// <param name="content">The data to store.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the data is stored.</returns>
    Task WriteAsync(byte[] content, CancellationToken cancellationToken);

    #endregion
}
