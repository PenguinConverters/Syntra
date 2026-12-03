namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// Hands out exclusive holds on the data of synchronizations.
/// </summary>
public interface IDataLeaseProvider
{
    #region Methods

    /// <summary>
    /// Takes the hold on the data stored under a key, reading what is stored.
    /// </summary>
    /// <param name="key">The key the data is stored under.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>The lease, or <c>null</c> when another run holds the data.</returns>
    Task<IDataLease?> TryAcquireAsync(string key, CancellationToken cancellationToken);

    /// <summary>
    /// Describes where the data of a key is stored, for messages.
    /// </summary>
    /// <param name="key">The key the data is stored under.</param>
    /// <returns>The location of the data.</returns>
    string Describe(string key);

    #endregion
}
