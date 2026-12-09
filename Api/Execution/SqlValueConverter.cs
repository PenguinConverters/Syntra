using System.Data;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Converts values between the request, the database and the response. A value sent to the
/// database always takes the declared type of the column or parameter it is meant for, so no
/// comparison or assignment in a statement converts implicitly.
/// </summary>
public static class SqlValueConverter
{
    #region Constants

    /// <summary>
    /// Number of bytes of a row version.
    /// </summary>
    private const int RowVersionLength = 8;

    /// <summary>
    /// Number of decimal places the money types hold.
    /// </summary>
    private const int MoneyScale = 4;

    /// <summary>
    /// Number of decimal places of a second a tick stands for.
    /// </summary>
    private const int TickDigits = 7;

    /// <summary>
    /// Number of digits a <see cref="decimal"/> can hold in full.
    /// </summary>
    private const int MaxDecimalDigits = 29;

    #endregion

    #region Methods

    /// <summary>
    /// Creates a parameter of a declared type.
    /// </summary>
    /// <param name="name">Name of the parameter, with its leading <c>@</c>.</param>
    /// <param name="type">The declared type.</param>
    /// <param name="value">The value, already of the type <paramref name="type"/> stands for.</param>
    /// <returns>A parameter carrying the type, length, precision and scale of the declaration.</returns>
    public static SqlParameter CreateParameter(string name, CatalogType type, object? value)
    {
        SqlDbType dbType = type.DbType switch
        {
            SqlDbType.Text => SqlDbType.VarChar,
            SqlDbType.NText or SqlDbType.Xml => SqlDbType.NVarChar,
            SqlDbType.Image => SqlDbType.VarBinary,
            SqlDbType.Timestamp => SqlDbType.Binary,
            _ => type.DbType
        };

        SqlParameter parameter = new SqlParameter(name, dbType)
        {
            Value = value ?? DBNull.Value
        };

        if (dbType is SqlDbType.Char or SqlDbType.VarChar or SqlDbType.NChar or SqlDbType.NVarChar
            or SqlDbType.Binary or SqlDbType.VarBinary)
        {
            parameter.Size = type.DbType == SqlDbType.Timestamp ? 8 : type.MaxLength;
        }
        else if (dbType == SqlDbType.Decimal)
        {
            parameter.Precision = type.Precision;
            parameter.Scale = type.Scale;
        }
        else if (dbType is SqlDbType.DateTime2 or SqlDbType.DateTimeOffset or SqlDbType.Time)
        {
            parameter.Scale = type.Scale;
        }

        return parameter;
    }

    /// <summary>
    /// Converts text to a value of a declared type.
    /// </summary>
    /// <param name="text">The text, or <c>null</c>.</param>
    /// <param name="type">The declared type.</param>
    /// <returns>The value, or <c>null</c> for no value.</returns>
    /// <exception cref="FormatException">The text is not a value of the declared type.</exception>
    public static object? FromText(string? text, CatalogType type)
    {
        if (text is null)
            return null;

        CultureInfo invariant = CultureInfo.InvariantCulture;

        try
        {
            return type.DbType switch
            {
                SqlDbType.BigInt => long.Parse(text, NumberStyles.Integer, invariant),
                SqlDbType.Int => int.Parse(text, NumberStyles.Integer, invariant),
                SqlDbType.SmallInt => short.Parse(text, NumberStyles.Integer, invariant),
                SqlDbType.TinyInt => byte.Parse(text, NumberStyles.Integer, invariant),
                SqlDbType.Bit => ParseBoolean(text),
                SqlDbType.Decimal or SqlDbType.Money or SqlDbType.SmallMoney => decimal.Parse(text, NumberStyles.Number, invariant),
                SqlDbType.Float => double.Parse(text, NumberStyles.Float, invariant),
                SqlDbType.Real => float.Parse(text, NumberStyles.Float, invariant),
                SqlDbType.UniqueIdentifier => Guid.Parse(text),
                SqlDbType.Date => DateTime.Parse(text, invariant, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal).Date,
                SqlDbType.DateTime or SqlDbType.DateTime2 or SqlDbType.SmallDateTime =>
                    DateTimeOffset.Parse(text, invariant, DateTimeStyles.AssumeUniversal).UtcDateTime,
                SqlDbType.DateTimeOffset => DateTimeOffset.Parse(text, invariant, DateTimeStyles.AssumeUniversal),
                SqlDbType.Time => TimeSpan.Parse(text, invariant),
                SqlDbType.Binary or SqlDbType.VarBinary or SqlDbType.Image or SqlDbType.Timestamp => Convert.FromBase64String(text),
                _ => text
            };
        }
        catch (Exception exception) when (exception is FormatException or OverflowException or ArgumentException)
        {
            throw new FormatException($"'{text}' is not a value of type {type.TypeName}.", exception);
        }
    }

    /// <summary>
    /// Verifies that a value fits the declared type it is sent as. A parameter takes the
    /// length, precision and scale of its declaration, and a value beyond them would be cut or
    /// rounded on the way without a word: a comparison would then select rows the caller did
    /// not ask for, and an assignment would store something else than was sent.
    /// </summary>
    /// <param name="value">The value, already of the type <paramref name="type"/> stands for.</param>
    /// <param name="type">The declared type.</param>
    /// <param name="exact">
    /// <c>true</c> for a value a column is compared with, which has to be held by the type
    /// exactly, to the last decimal place and fraction of a second. <c>false</c> for a value
    /// that is assigned, such as the argument of a procedure: text and binary data must not be
    /// longer than the type and a number must be within its range, while decimal places and
    /// fractions of a second beyond its scale are rounded as the database itself rounds them.
    /// </param>
    /// <exception cref="FormatException">The value does not fit; the message says why.</exception>
    public static void EnsureFits(object? value, CatalogType type, bool exact)
    {
        ArgumentNullException.ThrowIfNull(type);

        switch (value)
        {
            case string text when type.MaxLength > 0 && text.Length > type.MaxLength
                && type.DbType is SqlDbType.Char or SqlDbType.VarChar or SqlDbType.NChar or SqlDbType.NVarChar:
                throw new FormatException(
                    $"The value has {text.Length} characters; the type {Describe(type)} holds at most {type.MaxLength}.");

            case byte[] bytes when type.DbType == SqlDbType.Timestamp && bytes.Length != RowVersionLength:
                throw new FormatException($"A row version has {RowVersionLength} bytes; the value has {bytes.Length}.");

            case byte[] bytes when type.MaxLength > 0 && bytes.Length > type.MaxLength
                && type.DbType is SqlDbType.Binary or SqlDbType.VarBinary:
                throw new FormatException(
                    $"The value has {bytes.Length} bytes; the type {Describe(type)} holds at most {type.MaxLength}.");

            case decimal number when type.DbType == SqlDbType.Decimal:
                EnsureDecimalFits(number, type, exact);
                break;

            case decimal number when exact && type.DbType is SqlDbType.Money or SqlDbType.SmallMoney
                && decimal.Round(number, MoneyScale) != number:
                throw new FormatException($"The value has more than {MoneyScale} decimal places, which the type {type.TypeName} cannot hold.");

            case DateTime dateTime when exact:
                EnsureTicksFit(dateTime.Ticks, type);
                break;

            case DateTimeOffset dateTimeOffset when exact:
                EnsureTicksFit(dateTimeOffset.Ticks, type);
                break;

            case TimeSpan timeSpan when exact:
                EnsureTicksFit(timeSpan.Ticks, type);
                break;
        }
    }

    /// <summary>
    /// Converts a literal of a request address to a value of a declared type.
    /// </summary>
    /// <param name="literal">
    /// The literal: <c>null</c>, text in single quotes with an embedded quote doubled, or a bare
    /// value.
    /// </param>
    /// <param name="type">The declared type.</param>
    /// <returns>The value, or <c>null</c> for the literal <c>null</c>.</returns>
    /// <exception cref="FormatException">The literal is not a value of the declared type.</exception>
    public static object? FromLiteral(string literal, CatalogType type)
    {
        string trimmed = literal.Trim();

        if (string.Equals(trimmed, "null", StringComparison.Ordinal))
            return null;

        if (trimmed.Length >= 2 && trimmed[0] == '\'' && trimmed[^1] == '\'')
            trimmed = trimmed[1..^1].Replace("''", "'", StringComparison.Ordinal);

        return FromText(trimmed, type);
    }

    /// <summary>
    /// Converts a JSON value of a request body to a value of a declared type.
    /// </summary>
    /// <param name="element">The JSON value.</param>
    /// <param name="type">The declared type.</param>
    /// <returns>The value, or <c>null</c> for JSON <c>null</c>.</returns>
    /// <exception cref="FormatException">The JSON value is not a value of the declared type.</exception>
    public static object? FromJson(JsonElement element, CatalogType type)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Null or JsonValueKind.Undefined:
                return null;

            case JsonValueKind.String:
                return FromText(element.GetString(), type);

            case JsonValueKind.True or JsonValueKind.False:
                return type.DbType == SqlDbType.Bit || type.IsText
                    ? FromText(element.GetBoolean() ? "true" : "false", type)
                    : throw new FormatException($"A boolean is not a value of type {type.TypeName}.");

            case JsonValueKind.Number:
                return FromText(element.GetRawText(), type);

            default:
                return type.IsText
                    ? element.GetRawText()
                    : throw new FormatException($"A JSON object or array is not a value of type {type.TypeName}.");
        }
    }

    /// <summary>
    /// Converts a value read from the database to text a page can be continued from.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>Text <see cref="FromText"/> converts back to the same value, or <c>null</c>.</returns>
    public static string? ToText(object? value)
    {
        return value switch
        {
            null or DBNull => null,
            string text => text,
            bool boolean => boolean ? "true" : "false",
            byte[] bytes => Convert.ToBase64String(bytes),
            DateTime dateTime => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture),
            DateTimeOffset dateTimeOffset => dateTimeOffset.ToString("O", CultureInfo.InvariantCulture),
            TimeSpan timeSpan => timeSpan.ToString("c", CultureInfo.InvariantCulture),
            double number => number.ToString("R", CultureInfo.InvariantCulture),
            float number => number.ToString("R", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()
        };
    }

    /// <summary>
    /// Writes a value read from the database to a response.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="value">The value.</param>
    /// <remarks>
    /// A date and time without an offset is written as coordinated universal time. Binary data
    /// is written in Base64.
    /// </remarks>
    public static void WriteJson(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null or DBNull:
                writer.WriteNullValue();
                break;
            case string text:
                writer.WriteStringValue(text);
                break;
            case int number:
                writer.WriteNumberValue(number);
                break;
            case long number:
                writer.WriteNumberValue(number);
                break;
            case short number:
                writer.WriteNumberValue(number);
                break;
            case byte number:
                writer.WriteNumberValue(number);
                break;
            case bool boolean:
                writer.WriteBooleanValue(boolean);
                break;
            case decimal number:
                writer.WriteNumberValue(number);
                break;
            case double number when double.IsFinite(number):
                writer.WriteNumberValue(number);
                break;
            case float number when float.IsFinite(number):
                writer.WriteNumberValue(number);
                break;
            case Guid guid:
                writer.WriteStringValue(guid);
                break;
            case DateTime dateTime:
                writer.WriteStringValue(DateTime.SpecifyKind(dateTime, DateTimeKind.Utc));
                break;
            case DateTimeOffset dateTimeOffset:
                writer.WriteStringValue(dateTimeOffset);
                break;
            case TimeSpan timeSpan:
                writer.WriteStringValue(timeSpan.ToString("c", CultureInfo.InvariantCulture));
                break;
            case byte[] bytes:
                writer.WriteBase64StringValue(bytes);
                break;
            default:
                writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                break;
        }
    }

    /// <summary>
    /// Verifies that a number fits a decimal type.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="type">The declared type.</param>
    /// <param name="exact">Whether the type has to hold every decimal place of the number.</param>
    /// <exception cref="FormatException">The number does not fit.</exception>
    private static void EnsureDecimalFits(decimal number, CatalogType type, bool exact)
    {
        int integerDigits = type.Precision - type.Scale;

        if (integerDigits < MaxDecimalDigits
            && Math.Abs(decimal.Truncate(number)) >= PowerOfTen(integerDigits))
        {
            throw new FormatException(
                $"The value has more than {integerDigits} digits in front of the decimal point, which the type {Describe(type)} cannot hold.");
        }

        if (exact && decimal.Round(number, Math.Min(type.Scale, (byte)(MaxDecimalDigits - 1))) != number)
        {
            throw new FormatException(
                $"The value has more than {type.Scale} decimal places, which the type {Describe(type)} cannot hold.");
        }
    }

    /// <summary>
    /// Verifies that a point in time, or a time of day, is held exactly by a temporal type.
    /// </summary>
    /// <param name="ticks">The value in units of 100 nanoseconds.</param>
    /// <param name="type">The declared type.</param>
    /// <exception cref="FormatException">The type cannot hold the value to its last digit.</exception>
    private static void EnsureTicksFit(long ticks, CatalogType type)
    {
        long unit = type.DbType switch
        {
            SqlDbType.DateTime2 or SqlDbType.DateTimeOffset or SqlDbType.Time => (long)PowerOfTen(TickDigits - Math.Min(type.Scale, (byte)TickDigits)),
            SqlDbType.DateTime => TimeSpan.TicksPerMillisecond,
            SqlDbType.SmallDateTime => TimeSpan.TicksPerMinute,
            _ => 1
        };

        if (ticks % unit == 0)
            return;

        throw new FormatException(type.DbType switch
        {
            SqlDbType.SmallDateTime => $"The value has seconds, which the type {type.TypeName} cannot hold.",
            SqlDbType.DateTime => $"The value has fractions of a millisecond, which the type {type.TypeName} cannot hold.",
            _ => $"The value has more than {type.Scale} decimal places of a second, which the type {Describe(type)} cannot hold."
        });
    }

    /// <summary>
    /// Computes a power of ten.
    /// </summary>
    /// <param name="exponent">The exponent, from 0 to 28.</param>
    /// <returns>Ten to the power of <paramref name="exponent"/>.</returns>
    private static decimal PowerOfTen(int exponent)
    {
        decimal result = 1;

        for (int index = 0; index < exponent; index++)
            result *= 10;

        return result;
    }

    /// <summary>
    /// Describes a type with its length, or its precision and scale, as a declaration states it.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The description, such as <c>varchar(20)</c> or <c>decimal(9,2)</c>.</returns>
    private static string Describe(CatalogType type)
    {
        return type.DbType switch
        {
            SqlDbType.Decimal => $"{type.TypeName}({type.Precision},{type.Scale})",
            SqlDbType.DateTime2 or SqlDbType.DateTimeOffset or SqlDbType.Time => $"{type.TypeName}({type.Scale})",
            _ when type.MaxLength > 0 => $"{type.TypeName}({type.MaxLength})",
            _ => type.TypeName
        };
    }

    /// <summary>
    /// Parses a boolean written as a word or as a digit.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The boolean.</returns>
    /// <exception cref="FormatException">The text is neither.</exception>
    private static bool ParseBoolean(string text)
    {
        return text switch
        {
            "1" => true,
            "0" => false,
            _ => bool.Parse(text)
        };
    }

    #endregion
}
