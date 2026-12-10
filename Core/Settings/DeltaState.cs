namespace PenguinConverters.Syntra.Core.Settings;

/// <summary>
/// Decides whether the state a provider reports at the end of a run is stored, so that the next
/// delta run continues from it. The state is configured as <c>saveDeltaStateOnErrors</c> on a
/// target, beside <c>thresholds</c>.
/// </summary>
/// <remarks>
/// A run that ends with an exception never reaches this decision: its source stream was cut
/// off, and the state would describe a read that did not happen. That is never stored, whatever
/// the setting says.
/// </remarks>
public static class DeltaState
{
    #region Constants

    /// <summary>
    /// Name of the target setting that lets the state be stored after a run with errors.
    /// </summary>
    public const string SaveOnErrorsKey = "saveDeltaStateOnErrors";

    #endregion

    #region Methods

    /// <summary>
    /// Gives the reason the state of a run is not stored.
    /// </summary>
    /// <param name="hadErrors">Whether the provider or the consumer reported an error.</param>
    /// <param name="saveOnErrors">
    /// Whether the target allows the state to be stored after a run with errors.
    /// </param>
    /// <param name="state">The state the provider reported, or <c>null</c> when it reported none.</param>
    /// <returns>
    /// <c>null</c> when the state is stored; otherwise why it is not, for the log. A run with
    /// errors keeps the stored state unless <paramref name="saveOnErrors"/> is set. A state that
    /// is missing or empty is never stored: a provider withdraws its state when its own read
    /// failed, and an empty one would make the next delta run start from nothing.
    /// </returns>
    public static string? Refusal(bool hadErrors, bool saveOnErrors, byte[]? state)
    {
        if (hadErrors && !saveOnErrors)
            return $"the run had errors and {SaveOnErrorsKey} is off";

        if (state is null)
            return hadErrors
                ? "the run had errors and the provider withdrew its state"
                : "the provider reported no state";

        if (state.Length == 0)
            return "the provider reported an empty state";

        return null;
    }

    #endregion
}
