namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// A data type recommended for a property, named without reference to any target system.
/// </summary>
public enum LogicalType
{
    /// <summary>
    /// True or false.
    /// </summary>
    Boolean,

    /// <summary>
    /// A whole number of 32 bits.
    /// </summary>
    Integer32,

    /// <summary>
    /// A whole number of 64 bits.
    /// </summary>
    Integer64,

    /// <summary>
    /// A number with a fixed count of digits and decimal places.
    /// </summary>
    Decimal,

    /// <summary>
    /// A binary floating-point number of double precision.
    /// </summary>
    Float,

    /// <summary>
    /// A calendar date.
    /// </summary>
    Date,

    /// <summary>
    /// A date and time without an offset from UTC.
    /// </summary>
    Timestamp,

    /// <summary>
    /// A date and time that keeps its offset from UTC.
    /// </summary>
    TimestampWithOffset,

    /// <summary>
    /// A time of day.
    /// </summary>
    Time,

    /// <summary>
    /// A globally unique identifier.
    /// </summary>
    Uuid,

    /// <summary>
    /// A sequence of bytes.
    /// </summary>
    Binary,

    /// <summary>
    /// Text.
    /// </summary>
    Text
}
