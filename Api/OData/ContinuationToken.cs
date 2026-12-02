using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// The position a page continues from. It holds the position only: the filter, the ordering and
/// the selection travel in the link beside it, so no state is kept between two pages.
/// </summary>
public sealed class ContinuationToken
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ContinuationToken"/> class.
    /// </summary>
    /// <param name="backward">Whether the page lies before the position rather than after it.</param>
    /// <param name="signature">Signature of the ordering the position belongs to.</param>
    /// <param name="values">
    /// Values of the ordering columns of the row the page continues from, or <c>null</c> when
    /// the position is a number of rows.
    /// </param>
    /// <param name="skip">
    /// Number of rows to pass over, or <c>null</c> when the position is a row.
    /// </param>
    public ContinuationToken(bool backward, string signature, IReadOnlyList<string?>? values, long? skip)
    {
        Backward = backward;
        Signature = signature;
        Values = values;
        Skip = skip;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether the page lies before the position rather than after it.
    /// </summary>
    public bool Backward { get; }

    /// <summary>
    /// Gets the signature of the ordering the position belongs to.
    /// </summary>
    public string Signature { get; }

    /// <summary>
    /// Gets the values of the ordering columns of the row the page continues from, or
    /// <c>null</c> when the position is a number of rows.
    /// </summary>
    public IReadOnlyList<string?>? Values { get; }

    /// <summary>
    /// Gets the number of rows to pass over, or <c>null</c> when the position is a row.
    /// </summary>
    public long? Skip { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Computes the signature of an ordering.
    /// </summary>
    /// <param name="sort">The ordering.</param>
    /// <returns>A short text that differs when the columns or their directions differ.</returns>
    public static string Sign(IEnumerable<SortColumn> sort)
    {
        string description = string.Join("|", sort.Select(item => item.Column.Name + (item.Descending ? "-" : "+")));
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(description));

        return Convert.ToHexString(hash, 0, 8);
    }

    /// <summary>
    /// Writes the token as the text carried in a link.
    /// </summary>
    /// <returns>The token.</returns>
    public string Encode()
    {
        using MemoryStream stream = new MemoryStream();

        using (Utf8JsonWriter writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("d", Backward ? "p" : "n");
            writer.WriteString("o", Signature);

            if (Skip is long skip)
                writer.WriteNumber("s", skip);

            if (Values is not null)
            {
                writer.WriteStartArray("k");

                foreach (string? value in Values)
                    writer.WriteStringValue(value);

                writer.WriteEndArray();
            }

            writer.WriteEndObject();
        }

        return Base64Url.EncodeToString(stream.ToArray());
    }

    /// <summary>
    /// Reads a token from the text carried in a link.
    /// </summary>
    /// <param name="text">The token.</param>
    /// <returns>The token.</returns>
    /// <exception cref="ApiException">The text is not a token.</exception>
    public static ContinuationToken Decode(string text)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(Base64Url.DecodeFromChars(text));
            JsonElement root = document.RootElement;

            bool backward = root.GetProperty("d").GetString() == "p";
            string signature = root.GetProperty("o").GetString() ?? string.Empty;
            long? skip = root.TryGetProperty("s", out JsonElement skipElement) ? skipElement.GetInt64() : null;
            List<string?>? values = null;

            if (root.TryGetProperty("k", out JsonElement valuesElement))
            {
                values = new List<string?>();

                foreach (JsonElement value in valuesElement.EnumerateArray())
                    values.Add(value.GetString());
            }

            if ((values is null) == (skip is null) || skip < 0)
                throw new FormatException();

            return new ContinuationToken(backward, signature, values, skip);
        }
        catch (Exception exception) when (exception is FormatException or JsonException or KeyNotFoundException
            or InvalidOperationException or ArgumentException)
        {
            throw ApiException.BadRequest("$skiptoken is not valid.");
        }
    }

    #endregion
}
