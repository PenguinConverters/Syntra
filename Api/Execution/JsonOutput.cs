using System.Text.Encodings.Web;
using System.Text.Json;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// How the API writes JSON.
/// </summary>
public static class JsonOutput
{
    #region Fields

    /// <summary>
    /// Options of every JSON writer of the API. A response is JSON and is never embedded in a
    /// page, so only the characters JSON itself requires are escaped; links and text stay
    /// readable.
    /// </summary>
    public static readonly JsonWriterOptions WriterOptions = new JsonWriterOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    #endregion
}
