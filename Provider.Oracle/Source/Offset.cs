using System.Globalization;
using Oracle.ManagedDataAccess.Client;
using PenguinConverters.Syntra.Provider.Oracle.Settings;

namespace PenguinConverters.Syntra.Provider.Oracle.Source;

/// <summary>
/// The value of the offset column: compared by its type, stored as text in the
/// <see cref="State"/> of a run and read back with the Oracle type it is bound with.
/// </summary>
internal static class Offset
{
    #region Fields

    /// <summary>
    /// The .NET types an offset can be stored as, by the name they are stored under.
    /// </summary>
    private static readonly Dictionary<string, Type> SupportedTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        [typeof(decimal).FullName!] = typeof(decimal),
        [typeof(double).FullName!] = typeof(double),
        [typeof(float).FullName!] = typeof(float),
        [typeof(long).FullName!] = typeof(long),
        [typeof(int).FullName!] = typeof(int),
        [typeof(short).FullName!] = typeof(short),
        [typeof(DateTime).FullName!] = typeof(DateTime),
        [typeof(DateTimeOffset).FullName!] = typeof(DateTimeOffset),
        [typeof(string).FullName!] = typeof(string)
    };

    #endregion

    #region Methods

    /// <summary>
    /// Determines whether a value can serve as an offset.
    /// </summary>
    /// <param name="value">The value read from the offset column.</param>
    /// <returns><c>true</c> when the value is of a type an offset can be stored as.</returns>
    public static bool IsSupported(object? value)
    {
        return value is not null && SupportedTypes.ContainsKey(value.GetType().FullName!);
    }

    /// <summary>
    /// Determines whether a value lies above the highest offset read so far.
    /// </summary>
    /// <param name="candidate">The value read from the offset column.</param>
    /// <param name="current">The highest value read so far, or <c>null</c> when none has been.</param>
    /// <returns><c>true</c> when <paramref name="candidate"/> is the new highest value.</returns>
    public static bool IsGreater(object candidate, object? current)
    {
        ArgumentNullException.ThrowIfNull(candidate);

        if (current is null)
        {
            return true;
        }

        if (candidate is string text)
        {
            return string.CompareOrdinal(text, current as string) > 0;
        }

        if (candidate.GetType() == current.GetType() && candidate is IComparable comparable)
        {
            return comparable.CompareTo(current) > 0;
        }

        return string.CompareOrdinal(Format(candidate), Format(current)) > 0;
    }

    /// <summary>
    /// Describes the highest offset of a run as the state to store.
    /// </summary>
    /// <param name="column">The offset column.</param>
    /// <param name="value">The highest value read.</param>
    /// <param name="oracleType">The Oracle type of the column, or <c>null</c> when it is not known.</param>
    /// <returns>The state.</returns>
    public static State Describe(string column, object value, string? oracleType)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new State
        {
            OffsetColumn = column,
            Offset = Format(value),
            OffsetType = value.GetType().FullName,
            OracleType = oracleType
        };
    }

    /// <summary>
    /// Reads the offset a stored state holds.
    /// </summary>
    /// <param name="state">The stored state.</param>
    /// <param name="value">When this method returns <c>true</c>, the offset in its .NET type.</param>
    /// <param name="oracleType">
    /// When this method returns <c>true</c>, the Oracle type to bind the offset with, or <c>null</c>
    /// when the provider is left to infer it from the value.
    /// </param>
    /// <returns><c>true</c> when the state holds an offset that can be read.</returns>
    public static bool TryRead(State state, out object? value, out OracleDbType? oracleType)
    {
        ArgumentNullException.ThrowIfNull(state);

        value = null;
        oracleType = Enum.TryParse(state.OracleType, ignoreCase: true, out OracleDbType parsed) ? parsed : null;

        if (state.Offset is null || state.OffsetType is null || !SupportedTypes.TryGetValue(state.OffsetType, out Type? type))
        {
            return false;
        }

        try
        {
            value = type == typeof(string) ? state.Offset
                : type == typeof(DateTime) ? DateTime.Parse(state.Offset, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                : type == typeof(DateTimeOffset) ? DateTimeOffset.Parse(state.Offset, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
                : Convert.ChangeType(state.Offset, type, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            value = null;
            return false;
        }
        catch (OverflowException)
        {
            value = null;
            return false;
        }

        return true;
    }

    /// <summary>
    /// Formats an offset as the text it is stored as: invariant culture, and the round-trip format
    /// for a date and time.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    private static string Format(object value)
    {
        return value switch
        {
            DateTime dateTime => dateTime.ToString("O", CultureInfo.InvariantCulture),
            DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
        };
    }

    #endregion
}
