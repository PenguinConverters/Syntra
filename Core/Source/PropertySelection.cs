namespace PenguinConverters.Syntra.Core.Source;

/// <summary>
/// Names with a meaning of their own in the property selection passed to
/// <see cref="IProvider.RetrieveAsync"/>.
/// </summary>
public static class PropertySelection
{
    #region Constants

    /// <summary>
    /// Asks a provider for every property the source returns, rather than for the ones a target
    /// names. A provider that projects its query leaves the projection out when it finds this
    /// name in the selection.
    /// </summary>
    public const string All = "*";

    #endregion
}
