using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace PenguinConverters.Syntra.Api.Endpoints;

/// <summary>
/// A format the OpenAPI description is written in, with its file extension and its media type,
/// and the choice of a format from the <c>Accept</c> header of a request.
/// </summary>
public sealed class OpenApiFormat
{
    #region Fields

    /// <summary>
    /// The JSON format, file extension <c>json</c>, media type <c>application/json</c>.
    /// </summary>
    public static readonly OpenApiFormat Json = new OpenApiFormat("json", "application/json; charset=utf-8");

    /// <summary>
    /// The YAML format, file extension <c>yaml</c>, media type <c>application/yaml</c>.
    /// </summary>
    public static readonly OpenApiFormat Yaml = new OpenApiFormat("yaml", "application/yaml; charset=utf-8");

    /// <summary>
    /// The media types a client may ask for, each with the format it selects. The first entry
    /// of a format is the media type it is answered with.
    /// </summary>
    private static readonly (MediaTypeHeaderValue MediaType, OpenApiFormat Format)[] MediaTypes =
    [
        (new MediaTypeHeaderValue("application/json"), Json),
        (new MediaTypeHeaderValue("application/yaml"), Yaml),
        (new MediaTypeHeaderValue("application/x-yaml"), Yaml),
        (new MediaTypeHeaderValue("text/yaml"), Yaml),
        (new MediaTypeHeaderValue("text/x-yaml"), Yaml)
    ];

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenApiFormat"/> class.
    /// </summary>
    /// <param name="extension">The file extension of the format, without the dot.</param>
    /// <param name="contentType">The content type the description is answered with.</param>
    private OpenApiFormat(string extension, string contentType)
    {
        Extension = extension;
        ContentType = contentType;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the file extension of the format, without the dot.
    /// </summary>
    public string Extension { get; }

    /// <summary>
    /// Gets the content type the description is answered with.
    /// </summary>
    public string ContentType { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Chooses the format a request asks for in its <c>Accept</c> header.
    /// </summary>
    /// <param name="accept">The values of the <c>Accept</c> header.</param>
    /// <returns>
    /// The format of the served media type with the highest quality; among equal qualities the
    /// one whose media range is listed first in the header. JSON when the header is absent or
    /// empty.
    /// </returns>
    /// <exception cref="ApiException">
    /// The header is malformed, answered with status 400; or it gives every served media type a
    /// quality of zero, answered with status 406.
    /// </exception>
    /// <remarks>
    /// JSON is served as <c>application/json</c>; YAML as <c>application/yaml</c>,
    /// <c>application/x-yaml</c>, <c>text/yaml</c> or <c>text/x-yaml</c>. A served media type
    /// takes the quality of the most specific media range that covers it, so
    /// <c>application/json;q=0, */*</c> selects YAML. Parameters of a media range other than
    /// its quality are ignored. <c>*/*</c> and <c>application/*</c> select JSON, <c>text/*</c>
    /// selects YAML.
    /// </remarks>
    public static OpenApiFormat Negotiate(StringValues accept)
    {
        if (StringValues.IsNullOrEmpty(accept) || string.IsNullOrWhiteSpace(accept.ToString()))
            return Json;

        if (!MediaTypeHeaderValue.TryParseList(accept, out IList<MediaTypeHeaderValue>? ranges))
            throw ApiException.BadRequest("The Accept header is malformed.");

        OpenApiFormat? chosen = null;
        double chosenQuality = 0d;
        int chosenPosition = int.MaxValue;

        foreach ((MediaTypeHeaderValue mediaType, OpenApiFormat format) in MediaTypes)
        {
            int position = -1;
            int specificity = -1;

            for (int index = 0; index < ranges.Count; index++)
            {
                MediaTypeHeaderValue range = ranges[index];
                int rangeSpecificity = range.MatchesAllTypes ? 0 : range.MatchesAllSubTypes ? 1 : 2;

                if (rangeSpecificity > specificity && mediaType.IsSubsetOf(new MediaTypeHeaderValue(range.MediaType)))
                {
                    position = index;
                    specificity = rangeSpecificity;
                }
            }

            if (position < 0)
                continue;

            double quality = ranges[position].Quality ?? 1d;

            if (quality > chosenQuality || (quality == chosenQuality && quality > 0d && position < chosenPosition))
            {
                chosen = format;
                chosenQuality = quality;
                chosenPosition = position;
            }
        }

        return chosen ?? throw ApiException.NotAcceptable("The OpenAPI description is served as application/json or application/yaml.");
    }

    /// <summary>
    /// Finds the format with a file extension.
    /// </summary>
    /// <param name="extension">The file extension, without the dot; case is ignored.</param>
    /// <returns>The format, or <c>null</c> when no format has the extension.</returns>
    public static OpenApiFormat? FromExtension(string extension)
    {
        return new[] { Json, Yaml }.FirstOrDefault(format => string.Equals(format.Extension, extension, StringComparison.OrdinalIgnoreCase));
    }

    #endregion
}
