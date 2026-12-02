namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

/// <summary>
/// What a single property value holds, judged by its content rather than by the type it arrives in:
/// a string that holds a date counts as a date.
/// </summary>
public enum ValueKind
{
    /// <summary>
    /// No value.
    /// </summary>
    Null,

    /// <summary>
    /// A string without any character.
    /// </summary>
    Empty,

    /// <summary>
    /// True or false.
    /// </summary>
    Boolean,

    /// <summary>
    /// A whole number within the range of a 64-bit signed integer.
    /// </summary>
    Integer,

    /// <summary>
    /// A number with an exact count of decimal places, or a whole number beyond 64 bits.
    /// </summary>
    Decimal,

    /// <summary>
    /// A binary floating-point number.
    /// </summary>
    Float,

    /// <summary>
    /// A calendar date without a time of day.
    /// </summary>
    Date,

    /// <summary>
    /// A date with a time of day.
    /// </summary>
    DateTime,

    /// <summary>
    /// A time of day or a duration.
    /// </summary>
    Time,

    /// <summary>
    /// A globally unique identifier.
    /// </summary>
    Guid,

    /// <summary>
    /// A sequence of bytes.
    /// </summary>
    Binary,

    /// <summary>
    /// Text that is none of the other kinds.
    /// </summary>
    Text,

    /// <summary>
    /// A JSON object or array, delivered as text or as a nested structure.
    /// </summary>
    Json,

    /// <summary>
    /// Several values delivered as one property.
    /// </summary>
    Array
}
