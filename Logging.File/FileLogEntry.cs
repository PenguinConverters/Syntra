using Microsoft.Extensions.Logging;

namespace PenguinConverters.Syntra.Logging.File;

/// <summary>
/// One log message as the file logger queues it for the writer.
/// </summary>
/// <param name="TimestampUtc">When the message was logged, in UTC.</param>
/// <param name="Level">The severity of the message.</param>
/// <param name="Category">The category the message was logged under.</param>
/// <param name="EventId">The event the message belongs to.</param>
/// <param name="Message">The formatted message text.</param>
/// <param name="Exception">The exception with its stack trace, or <c>null</c>.</param>
/// <param name="Scope">The innermost string scope the message was logged in, or <c>null</c>.</param>
internal readonly record struct FileLogEntry(
    DateTimeOffset TimestampUtc,
    LogLevel Level,
    string Category,
    EventId EventId,
    string Message,
    string? Exception,
    string? Scope);
