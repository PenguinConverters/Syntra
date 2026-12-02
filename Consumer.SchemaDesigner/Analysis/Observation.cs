namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

/// <summary>
/// What <see cref="ValueClassifier"/> found out about one property value.
/// </summary>
public readonly struct Observation
{
    #region Properties

    /// <summary>
    /// Gets what the value holds.
    /// </summary>
    public ValueKind Kind { get; init; }

    /// <summary>
    /// Gets the number of characters the value takes when it is stored as text.
    /// </summary>
    public int TextLength { get; init; }

    /// <summary>
    /// Gets a value indicating whether the text of the value holds a character outside ASCII.
    /// </summary>
    public bool NonAscii { get; init; }

    /// <summary>
    /// Gets the value of an <see cref="ValueKind.Integer"/> or <see cref="ValueKind.Decimal"/>.
    /// </summary>
    public decimal Number { get; init; }

    /// <summary>
    /// Gets the number of digits before the decimal point of a number.
    /// </summary>
    public int IntegerDigits { get; init; }

    /// <summary>
    /// Gets the number of digits after the decimal point of a number.
    /// </summary>
    public int Scale { get; init; }

    /// <summary>
    /// Gets the value of a <see cref="ValueKind.Float"/>.
    /// </summary>
    public double Real { get; init; }

    /// <summary>
    /// Gets the point in time of a <see cref="ValueKind.Date"/> or <see cref="ValueKind.DateTime"/>,
    /// in UTC where the value states an offset.
    /// </summary>
    public DateTime Instant { get; init; }

    /// <summary>
    /// Gets a value indicating whether a date and time states an offset from UTC other than zero.
    /// </summary>
    public bool HasOffset { get; init; }

    /// <summary>
    /// Gets the number of digits of the fraction of a second of a date and time.
    /// </summary>
    public int FractionDigits { get; init; }

    /// <summary>
    /// Gets the number of bytes of a <see cref="ValueKind.Binary"/>.
    /// </summary>
    public int BinaryLength { get; init; }

    /// <summary>
    /// Gets the number of values of an <see cref="ValueKind.Array"/>.
    /// </summary>
    public int Elements { get; init; }

    /// <summary>
    /// Gets a value indicating whether the provider delivered the value as text, whatever the text holds.
    /// </summary>
    public bool FromText { get; init; }

    /// <summary>
    /// Gets a value indicating whether the provider delivered a whole number as a 64-bit integer.
    /// </summary>
    public bool Wide { get; init; }

    /// <summary>
    /// Gets the text two values are compared by to tell whether they are the same, or <c>null</c>
    /// for a value that is no candidate for a key.
    /// </summary>
    public string? Identity { get; init; }

    /// <summary>
    /// Gets the value as short text for a report.
    /// </summary>
    public string? Sample { get; init; }

    #endregion
}
