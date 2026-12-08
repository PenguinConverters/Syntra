namespace PenguinConverters.Syntra.Provider.Oracle.Settings;

/// <summary>
/// The synchronization state the Oracle provider stores after a run: the highest value of the
/// offset column it read, and what it needs to bind that value with the type of the column.
/// </summary>
public class State
{
    #region Properties

    /// <summary>
    /// Gets or sets the offset column the value was read from. A state for another column is not
    /// used.
    /// </summary>
    public string? OffsetColumn { get; set; }

    /// <summary>
    /// Gets or sets the highest value read, in invariant culture; a date and time in round-trip
    /// format.
    /// </summary>
    public string? Offset { get; set; }

    /// <summary>
    /// Gets or sets the .NET type the value was read as, such as <c>System.Decimal</c> or
    /// <c>System.DateTime</c>.
    /// </summary>
    public string? OffsetType { get; set; }

    /// <summary>
    /// Gets or sets the Oracle type of the offset column, such as <c>Date</c>, <c>TimeStamp</c> or
    /// <c>Decimal</c>, so the value is bound with the type of the column it is compared with.
    /// </summary>
    public string? OracleType { get; set; }

    #endregion
}
