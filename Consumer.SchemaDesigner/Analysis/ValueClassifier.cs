using System.Collections;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

/// <summary>
/// Tells what a property value holds. A string is read for what it carries - a number, a date,
/// an identifier - because most sources deliver every value as text.
/// </summary>
/// <remarks>
/// A string counts as a typed value only in the one spelling that every consumer converts without
/// guessing: ISO 8601 for dates, a plain decimal point for numbers, the hyphenated form for a
/// GUID. Anything else stays text, so a recommendation never rests on a value that might be read
/// differently by the target.
/// </remarks>
public static partial class ValueClassifier
{
    #region Constants

    /// <summary>
    /// The longest text that still serves to tell two values apart for a key.
    /// </summary>
    private const int IdentityLimit = 450;

    /// <summary>
    /// The number of characters of a value shown in a report.
    /// </summary>
    private const int SampleLength = 60;

    /// <summary>
    /// The longest text that is parsed to see whether it is a JSON document.
    /// </summary>
    private const int JsonParseLimit = 1048576;

    #endregion

    #region Methods

    /// <summary>
    /// Classifies one property value.
    /// </summary>
    /// <param name="value">The value as the provider delivered it.</param>
    /// <returns>What the value holds.</returns>
    public static Observation Classify(object? value)
    {
        switch (value)
        {
            case null:
            case DBNull:
                return new Observation { Kind = ValueKind.Null };

            case JsonElement element:
                return ClassifyElement(element);

            case string text:
                return ClassifyText(text) with { FromText = true };

            case bool flag:
                return Boolean(flag, flag ? 4 : 5);

            case byte or sbyte or short or ushort or int or uint:
                return Whole(Convert.ToInt64(value, CultureInfo.InvariantCulture));

            case long wide:
                return Whole(wide) with { Wide = true };

            case ulong large:
                return large <= long.MaxValue ? Whole((long)large) with { Wide = true } : Exact(large);

            case decimal exact:
                return Exact(exact);

            case float single:
                return Real(double.Parse(single.ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));

            case double real:
                return Real(real);

            case DateTime moment:
                return Moment(moment, false, moment.ToString("O", CultureInfo.InvariantCulture).Length);

            case DateTimeOffset moment:
                return Moment(moment.UtcDateTime, moment.Offset != TimeSpan.Zero, moment.ToString("O", CultureInfo.InvariantCulture).Length);

            case DateOnly date:
                return Day(date.ToDateTime(TimeOnly.MinValue), 10);

            case TimeOnly time:
                return Clock(time.ToString("O", CultureInfo.InvariantCulture));

            case TimeSpan span:
                return Clock(span.ToString("c", CultureInfo.InvariantCulture));

            case Guid identifier:
                return Identifier(identifier, 36);

            case byte[] bytes:
                return new Observation
                {
                    Kind = ValueKind.Binary,
                    BinaryLength = bytes.Length,
                    TextLength = (bytes.Length + 2) / 3 * 4,
                    Identity = bytes.Length <= 64 ? Convert.ToHexString(bytes) : null,
                    Sample = Shorten(Convert.ToHexString(bytes, 0, Math.Min(bytes.Length, SampleLength / 2)))
                };

            case IDictionary:
                return Structure(value, ValueKind.Json, 0);

            case IEnumerable sequence:
                return Structure(value, ValueKind.Array, Count(sequence));

            default:
                return ClassifyText(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
        }
    }

    /// <summary>
    /// Classifies a string by what it carries.
    /// </summary>
    /// <param name="text">The string.</param>
    /// <returns>What the string holds.</returns>
    private static Observation ClassifyText(string text)
    {
        if (text.Length == 0)
            return new Observation { Kind = ValueKind.Empty };

        string trimmed = text.Trim();

        if (trimmed.Length == 36 && Guid.TryParseExact(trimmed, "D", out Guid identifier))
            return Identifier(identifier, text.Length);

        if (trimmed.Equals("true", StringComparison.OrdinalIgnoreCase))
            return Boolean(true, text.Length);

        if (trimmed.Equals("false", StringComparison.OrdinalIgnoreCase))
            return Boolean(false, text.Length);

        if (WholeNumber().IsMatch(trimmed))
        {
            if (long.TryParse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long whole))
                return Whole(whole) with { TextLength = text.Length };

            if (decimal.TryParse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out decimal large))
                return Exact(large) with { TextLength = text.Length };
        }

        if (DecimalNumber().IsMatch(trimmed) &&
            decimal.TryParse(trimmed, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal exact))
        {
            return Exact(exact) with { TextLength = text.Length };
        }

        if (IsoDate().IsMatch(trimmed) &&
            DateTime.TryParseExact(trimmed, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day))
        {
            return Day(day, text.Length);
        }

        Match moment = IsoDateTime().Match(trimmed);

        if (moment.Success &&
            DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset parsed))
        {
            return Moment(parsed.UtcDateTime, parsed.Offset != TimeSpan.Zero, text.Length) with
            {
                FractionDigits = moment.Groups["fraction"].Length
            };
        }

        bool nonAscii = HasNonAscii(text);

        if (IsJson(trimmed))
        {
            return new Observation
            {
                Kind = ValueKind.Json,
                TextLength = text.Length,
                NonAscii = nonAscii,
                Sample = Shorten(text)
            };
        }

        return new Observation
        {
            Kind = ValueKind.Text,
            TextLength = text.Length,
            NonAscii = nonAscii,
            Identity = text.Length <= IdentityLimit ? text.TrimEnd() : null,
            Sample = Shorten(text)
        };
    }

    /// <summary>
    /// Classifies a JSON value a provider passed on unparsed.
    /// </summary>
    /// <param name="element">The JSON value.</param>
    /// <returns>What the value holds.</returns>
    private static Observation ClassifyElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
                return new Observation { Kind = ValueKind.Null };

            case JsonValueKind.String:
                return ClassifyText(element.GetString() ?? string.Empty);

            case JsonValueKind.True:
                return Boolean(true, 4);

            case JsonValueKind.False:
                return Boolean(false, 5);

            case JsonValueKind.Number:
                if (element.TryGetInt64(out long whole))
                    return Whole(whole);

                return element.TryGetDecimal(out decimal exact) ? Exact(exact) : Real(element.GetDouble());

            default:
                string raw = element.GetRawText();

                return new Observation
                {
                    Kind = ValueKind.Json,
                    TextLength = raw.Length,
                    NonAscii = HasNonAscii(raw),
                    Elements = element.ValueKind == JsonValueKind.Array ? element.GetArrayLength() : 0,
                    Sample = Shorten(raw)
                };
        }
    }

    /// <summary>
    /// Describes a boolean.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="textLength">The number of characters the value arrived in or is written with.</param>
    /// <returns>The observation.</returns>
    private static Observation Boolean(bool value, int textLength)
    {
        return new Observation
        {
            Kind = ValueKind.Boolean,
            TextLength = textLength,
            Identity = value ? "1" : "0",
            Sample = value ? "true" : "false"
        };
    }

    /// <summary>
    /// Describes a whole number within 64 bits.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>The observation.</returns>
    private static Observation Whole(long value)
    {
        string text = value.ToString(CultureInfo.InvariantCulture);

        return new Observation
        {
            Kind = ValueKind.Integer,
            TextLength = text.Length,
            Number = value,
            IntegerDigits = value < 0 ? text.Length - 1 : text.Length,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a number with an exact count of decimal places.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>The observation.</returns>
    private static Observation Exact(decimal value)
    {
        string text = value.ToString(CultureInfo.InvariantCulture);
        decimal whole = decimal.Truncate(Math.Abs(value));

        return new Observation
        {
            Kind = ValueKind.Decimal,
            TextLength = text.Length,
            Number = value,
            IntegerDigits = whole == 0 ? 0 : whole.ToString(CultureInfo.InvariantCulture).Length,
            Scale = (decimal.GetBits(value)[3] >> 16) & 0xFF,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a binary floating-point number.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>The observation.</returns>
    private static Observation Real(double value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);

        return new Observation
        {
            Kind = ValueKind.Float,
            TextLength = text.Length,
            Real = value,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a date with a time of day.
    /// </summary>
    /// <param name="instant">The point in time.</param>
    /// <param name="hasOffset">Whether the value states an offset from UTC other than zero.</param>
    /// <param name="textLength">The number of characters the value arrived in or is written with.</param>
    /// <returns>The observation.</returns>
    private static Observation Moment(DateTime instant, bool hasOffset, int textLength)
    {
        long fraction = instant.Ticks % TimeSpan.TicksPerSecond;
        int digits = 0;

        if (fraction != 0)
        {
            digits = 7;

            while (fraction % 10 == 0)
            {
                fraction /= 10;
                digits--;
            }
        }

        return new Observation
        {
            Kind = ValueKind.DateTime,
            TextLength = textLength,
            Instant = instant,
            HasOffset = hasOffset,
            FractionDigits = digits,
            Identity = instant.Ticks.ToString(CultureInfo.InvariantCulture),
            Sample = instant.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        };
    }

    /// <summary>
    /// Describes a calendar date.
    /// </summary>
    /// <param name="day">The date.</param>
    /// <param name="textLength">The number of characters the value arrived in or is written with.</param>
    /// <returns>The observation.</returns>
    private static Observation Day(DateTime day, int textLength)
    {
        string text = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        return new Observation
        {
            Kind = ValueKind.Date,
            TextLength = textLength,
            Instant = day,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a time of day or a duration.
    /// </summary>
    /// <param name="text">The value as text.</param>
    /// <returns>The observation.</returns>
    private static Observation Clock(string text)
    {
        return new Observation
        {
            Kind = ValueKind.Time,
            TextLength = text.Length,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a globally unique identifier.
    /// </summary>
    /// <param name="value">The identifier.</param>
    /// <param name="textLength">The number of characters the value arrived in or is written with.</param>
    /// <returns>The observation.</returns>
    private static Observation Identifier(Guid value, int textLength)
    {
        string text = value.ToString("D");

        return new Observation
        {
            Kind = ValueKind.Guid,
            TextLength = textLength,
            Identity = text,
            Sample = text
        };
    }

    /// <summary>
    /// Describes a nested structure by the JSON text it is written as.
    /// </summary>
    /// <param name="value">The structure.</param>
    /// <param name="kind">Whether it is an object or several values.</param>
    /// <param name="elements">The number of values of an array.</param>
    /// <returns>The observation.</returns>
    private static Observation Structure(object value, ValueKind kind, int elements)
    {
        string text;

        try
        {
            text = JsonSerializer.Serialize(value);
        }
        catch (NotSupportedException)
        {
            text = value.ToString() ?? string.Empty;
        }

        return new Observation
        {
            Kind = kind,
            TextLength = text.Length,
            NonAscii = HasNonAscii(text),
            Elements = elements,
            Sample = Shorten(text)
        };
    }

    /// <summary>
    /// Counts the values of a sequence.
    /// </summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The number of values.</returns>
    private static int Count(IEnumerable sequence)
    {
        if (sequence is ICollection collection)
            return collection.Count;

        int count = 0;

        foreach (object? _ in sequence)
        {
            count++;
        }

        return count;
    }

    /// <summary>
    /// Tells whether text holds a character outside ASCII.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns><c>true</c> if a character above 127 occurs.</returns>
    private static bool HasNonAscii(string text)
    {
        foreach (char character in text)
        {
            if (character > 127)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Tells whether text is a JSON object or array.
    /// </summary>
    /// <param name="text">The text, without surrounding white space.</param>
    /// <returns><c>true</c> if the text parses as a JSON object or array.</returns>
    private static bool IsJson(string text)
    {
        bool bracketed = (text[0] == '{' && text[^1] == '}') || (text[0] == '[' && text[^1] == ']');

        if (!bracketed || text.Length > JsonParseLimit)
            return false;

        try
        {
            using JsonDocument document = JsonDocument.Parse(text);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>
    /// Cuts text to the length a report shows, on one line.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The text, shortened where it is longer.</returns>
    private static string Shorten(string text)
    {
        string line = text.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');

        return line.Length <= SampleLength ? line : line[..(SampleLength - 3)] + "...";
    }

    /// <summary>
    /// Matches a whole number written without leading zeros, which would mark an identifier.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("^-?(0|[1-9][0-9]{0,27})$")]
    private static partial Regex WholeNumber();

    /// <summary>
    /// Matches a number with a decimal point and no exponent.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"^-?(0|[1-9][0-9]*)\.[0-9]+$")]
    private static partial Regex DecimalNumber();

    /// <summary>
    /// Matches an ISO 8601 calendar date.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex("^[0-9]{4}-[0-9]{2}-[0-9]{2}$")]
    private static partial Regex IsoDate();

    /// <summary>
    /// Matches an ISO 8601 date and time, with or without seconds, fraction and zone.
    /// </summary>
    /// <returns>The expression.</returns>
    [GeneratedRegex(@"^[0-9]{4}-[0-9]{2}-[0-9]{2}[T ][0-9]{2}:[0-9]{2}(:[0-9]{2}(\.(?<fraction>[0-9]{1,7}))?)?(Z|[+-][0-9]{2}(:?[0-9]{2})?)?$")]
    private static partial Regex IsoDateTime();

    #endregion
}
