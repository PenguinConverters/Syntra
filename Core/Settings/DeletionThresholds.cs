using System.Globalization;

namespace PenguinConverters.Syntra.Core.Settings;

/// <summary>
/// The limits a deletion reconciliation is held to, configured as <c>Thresholds</c> on a target.
/// </summary>
/// <remarks>
/// <c>DeletePercent</c> is the largest share, from 0 to 100 percent, of the rows or values in scope that
/// one run may remove. It always applies and defaults to 10. <c>DeleteCount</c> is an optional largest
/// number of rows or values that one run may remove. When both apply, the stricter one decides.
/// </remarks>
public static class DeletionThresholds
{
    #region Constants

    /// <summary>
    /// The key of the largest share, in percent, that one run may remove.
    /// </summary>
    public const string DeletePercentKey = "DeletePercent";

    /// <summary>
    /// The key of the largest number that one run may remove.
    /// </summary>
    public const string DeleteCountKey = "DeleteCount";

    /// <summary>
    /// The share, in percent, that applies when <c>DeletePercent</c> is not configured.
    /// </summary>
    public const int DefaultDeletePercent = 10;

    #endregion

    #region Methods

    /// <summary>
    /// Checks that the thresholds name only known keys and carry values within their range.
    /// </summary>
    /// <param name="thresholds">The configured thresholds, or <c>null</c> for none.</param>
    /// <returns>The problem to report, or <c>null</c> when the thresholds are valid.</returns>
    public static string? Problem(IReadOnlyDictionary<string, int>? thresholds)
    {
        if (thresholds is null)
            return null;

        foreach (KeyValuePair<string, int> entry in thresholds)
        {
            if (IsKey(entry.Key, DeletePercentKey))
            {
                if (entry.Value < 0 || entry.Value > 100)
                    return $"Thresholds.{DeletePercentKey} must be between 0 and 100, not {entry.Value.ToString(CultureInfo.InvariantCulture)}.";
            }
            else if (IsKey(entry.Key, DeleteCountKey))
            {
                if (entry.Value < 0)
                    return $"Thresholds.{DeleteCountKey} must be 0 or more, not {entry.Value.ToString(CultureInfo.InvariantCulture)}.";
            }
            else
            {
                return $"Thresholds.{entry.Key} is not a known threshold. Use {DeletePercentKey} or {DeleteCountKey}.";
            }
        }

        return null;
    }

    /// <summary>
    /// Checks a removal against the thresholds.
    /// </summary>
    /// <param name="removals">The number of rows or values the run would remove.</param>
    /// <param name="inScope">The number of rows or values in scope.</param>
    /// <param name="thresholds">The configured thresholds, or <c>null</c> for none.</param>
    /// <param name="unit">What is counted, such as <c>row(s)</c>, named in the reason.</param>
    /// <returns>
    /// The reason the removal is refused, such as <c>would remove 7 of 40 row(s) (17.50%), above
    /// DeletePercent 10%</c>; or <c>null</c> when the removal is within the thresholds.
    /// </returns>
    public static string? Refusal(long removals, long inScope, IReadOnlyDictionary<string, int>? thresholds, string unit)
    {
        if (removals <= 0)
            return null;

        int percent = ValueOf(thresholds, DeletePercentKey) ?? DefaultDeletePercent;
        int? count = ValueOf(thresholds, DeleteCountKey);

        bool overPercent = inScope == 0
            ? percent < 100
            : removals * 100 > percent * inScope;

        if (overPercent)
        {
            double share = inScope == 0 ? 100.0 : removals * 100.0 / inScope;

            return FormattableString.Invariant(
                $"would remove {removals} of {inScope} {unit} ({share:F2}%), above {DeletePercentKey} {percent}%");
        }

        if (count is int limit && removals > limit)
        {
            return FormattableString.Invariant(
                $"would remove {removals} {unit}, above {DeleteCountKey} {limit}");
        }

        return null;
    }

    /// <summary>
    /// Finds the value of a threshold, matching its key without regard to case.
    /// </summary>
    /// <param name="thresholds">The configured thresholds, or <c>null</c> for none.</param>
    /// <param name="key">The key to find.</param>
    /// <returns>The configured value, or <c>null</c> when the key is not configured.</returns>
    private static int? ValueOf(IReadOnlyDictionary<string, int>? thresholds, string key)
    {
        if (thresholds is null)
            return null;

        foreach (KeyValuePair<string, int> entry in thresholds)
        {
            if (IsKey(entry.Key, key))
                return entry.Value;
        }

        return null;
    }

    /// <summary>
    /// Compares a configured key with a known key, without regard to case.
    /// </summary>
    /// <param name="configured">The key as configured.</param>
    /// <param name="known">The known key.</param>
    /// <returns><c>true</c> when the keys are the same.</returns>
    private static bool IsKey(string configured, string known)
    {
        return string.Equals(configured, known, StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}
