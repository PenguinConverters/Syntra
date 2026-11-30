using System.Globalization;

namespace PenguinConverters.Syntra.ActiveDirectory;

/// <summary>
/// Reads the timestamps carried by replication metadata. A domain controller writes them as
/// ISO 8601 text such as <c>2026-06-05T23:47:28Z</c>, with <c>1601-01-01T00:00:00Z</c> standing
/// for no time at all; a 64-bit file time is accepted as well.
/// </summary>
public static class ReplicationTime
{
    #region Methods

    /// <summary>
    /// Attempts to read a replication metadata timestamp.
    /// </summary>
    /// <param name="value">The timestamp text.</param>
    /// <param name="timestamp">When this method returns <c>true</c>, the point in time in UTC.</param>
    /// <returns>
    /// <c>true</c> when the text denotes a point in time; <c>false</c> when it is empty,
    /// unreadable, or the value that stands for no time.
    /// </returns>
    public static bool TryParse(string? value, out DateTime timestamp)
    {
        timestamp = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string text = value.Trim();

        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long fileTime))
        {
            if (fileTime <= 0)
            {
                return false;
            }

            try
            {
                timestamp = DateTime.FromFileTimeUtc(fileTime);
                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        if (!DateTime.TryParse(
            text,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out DateTime parsed))
        {
            return false;
        }

        if (parsed.Year <= 1601)
        {
            return false;
        }

        timestamp = parsed;
        return true;
    }

    #endregion
}
