using System.Text.Json;
using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.Logging.File;

namespace PenguinConverters.Syntra.Logging.File.Tests;

[TestFixture]
public class FileLoggerProviderTests
{
    #region Fields

    private string _folder = string.Empty;

    #endregion

    #region Methods

    [SetUp]
    public void SetUp()
    {
        _folder = Path.Combine(Path.GetTempPath(), "Logging.File.Tests", Guid.NewGuid().ToString("N"));
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Test]
    public void DefaultFormatter_WritesHeaderThenOneLinePerEntry()
    {
        //Arrange
        FileLoggerProvider provider = new FileLoggerProvider(Options());
        ILogger logger = provider.CreateLogger("Tests.Category");

        //Act
        logger.Log(LogLevel.Warning, new EventId(7, "Seven"), "first", null, (state, exception) => state);
        logger.Log(LogLevel.Information, new EventId(0), "second", null, (state, exception) => state);
        provider.Dispose();

        //Assert
        string[] lines = System.IO.File.ReadAllLines(LogFiles().Single());
        Assert.That(lines, Has.Length.EqualTo(3));
        Assert.That(lines[0], Does.StartWith("Time"));
        Assert.That(lines[1], Does.Contain("Warning").And.Contain("Tests.Category").And.Contain("first"));
        Assert.That(lines[2], Does.Contain("second"));
    }

    [Test]
    public void JsonFormatter_WritesOneObjectPerLine()
    {
        //Arrange
        FileLoggerProvider provider = new FileLoggerProvider(Options(FileLoggerOptions.JsonFormatterName));
        ILogger logger = provider.CreateLogger("Tests.Json");

        //Act
        logger.Log(LogLevel.Error, new EventId(0), "boom", null, (state, exception) => state);
        logger.Log(LogLevel.Information, new EventId(0), "fine", null, (state, exception) => state);
        provider.Dispose();

        //Assert
        string[] lines = System.IO.File.ReadAllLines(LogFiles().Single());
        Assert.That(lines, Has.Length.EqualTo(2));

        using JsonDocument first = JsonDocument.Parse(lines[0]);
        Assert.That(first.RootElement.GetProperty("Level").GetString(), Is.EqualTo("Error"));
        Assert.That(first.RootElement.GetProperty("Text").GetString(), Is.EqualTo("boom"));

        using JsonDocument second = JsonDocument.Parse(lines[1]);
        Assert.That(second.RootElement.GetProperty("Text").GetString(), Is.EqualTo("fine"));
    }

    [Test]
    public void JsonFormatter_CustomInfoIsAddedAndNeverReplacesABuiltInProperty()
    {
        //Arrange
        FileLoggerOptions options = Options(FileLoggerOptions.JsonFormatterName);
        options.CustomInfo = new Dictionary<string, object> { ["DGIAM"] = "2", ["Level"] = "overridden" };
        FileLoggerProvider provider = new FileLoggerProvider(options);
        ILogger logger = provider.CreateLogger("Tests.Custom");

        //Act
        logger.Log(LogLevel.Information, new EventId(0), "text", null, (state, exception) => state);
        provider.Dispose();

        //Assert
        using JsonDocument document = JsonDocument.Parse(System.IO.File.ReadAllLines(LogFiles().Single()).Single());
        Assert.That(document.RootElement.GetProperty("DGIAM").GetString(), Is.EqualTo("2"));
        Assert.That(document.RootElement.GetProperty("Level").GetString(), Is.EqualTo("Information"));
    }

    [Test]
    public void Log_WritesScopeAndExceptionWithTheEntry()
    {
        //Arrange
        FileLoggerProvider provider = new FileLoggerProvider(Options(FileLoggerOptions.JsonFormatterName));
        ILogger logger = provider.CreateLogger("Tests.Scope");

        //Act
        using (logger.BeginScope("Job-42"))
        {
            logger.Log(LogLevel.Error, new EventId(1), "failed", new InvalidOperationException("inner cause"), (state, exception) => state);
        }

        provider.Dispose();

        //Assert
        using JsonDocument document = JsonDocument.Parse(System.IO.File.ReadAllLines(LogFiles().Single()).Single());
        Assert.That(document.RootElement.GetProperty("Scope").GetString(), Is.EqualTo("Job-42"));
        Assert.That(document.RootElement.GetProperty("Exception").GetString(), Does.Contain("inner cause"));
    }

    [Test]
    public void Rotation_StartsANewFileWhenTheSizeLimitIsReached()
    {
        //Arrange
        FileLoggerProvider provider = new FileLoggerProvider(Options());
        ILogger logger = provider.CreateLogger("Tests.Rotation");
        string message = new string('x', 1000);

        //Act
        for (int index = 0; index < 3000; index++)
        {
            logger.Log(LogLevel.Information, new EventId(0), message, null, (state, exception) => state);
        }

        provider.Dispose();

        //Assert
        string[] files = LogFiles();
        Assert.That(files, Has.Length.GreaterThanOrEqualTo(3));
        Assert.That(files.Select(file => new FileInfo(file).Length), Has.All.LessThanOrEqualTo(1024 * 1024 + 2048));
    }

    [Test]
    public void Retention_KeepsOnlyTheRetainedNumberOfFiles()
    {
        //Arrange
        FileLoggerOptions options = Options();
        options.RetainPolicyFileCount = 2;
        FileLoggerProvider provider = new FileLoggerProvider(options);
        ILogger logger = provider.CreateLogger("Tests.Retention");
        string message = new string('x', 1000);

        //Act
        for (int index = 0; index < 4000; index++)
        {
            logger.Log(LogLevel.Information, new EventId(0), message, null, (state, exception) => state);
        }

        provider.Dispose();

        //Assert
        Assert.That(LogFiles(), Has.Length.EqualTo(2));
    }

    [Test]
    public void FileNameCollision_StartsAnotherFileAndNeverTruncatesTheExistingOne()
    {
        //Arrange
        FileLoggerProvider first = new FileLoggerProvider(Options());
        first.CreateLogger("Tests.Collision").Log(LogLevel.Information, new EventId(0), "one", null, (state, exception) => state);
        first.Dispose();
        string firstFile = LogFiles().Single();

        //Act
        FileLoggerProvider second = new FileLoggerProvider(Options());
        second.CreateLogger("Tests.Collision").Log(LogLevel.Information, new EventId(0), "two", null, (state, exception) => state);
        second.Dispose();

        //Assert
        Assert.That(LogFiles(), Has.Length.EqualTo(2));
        Assert.That(System.IO.File.ReadAllText(firstFile), Does.Contain("one"));
    }

    [Test]
    public void Dispose_WritesEveryQueuedEntryEvenWhenTheQueueIsSmall()
    {
        //Arrange
        FileLoggerOptions options = Options();
        options.QueueCapacity = 10;
        FileLoggerProvider provider = new FileLoggerProvider(options);
        ILogger logger = provider.CreateLogger("Tests.Queue");

        //Act
        for (int index = 0; index < 5000; index++)
        {
            logger.Log(LogLevel.Information, new EventId(0), $"entry {index}", null, (state, exception) => state);
        }

        provider.Dispose();

        //Assert
        string[] files = LogFiles();
        string[] lines = files.SelectMany(file => System.IO.File.ReadAllLines(file)).ToArray();
        Assert.That(lines.Count(line => line.StartsWith("Time", StringComparison.Ordinal)), Is.EqualTo(files.Length));
        Assert.That(lines.Count(line => line.Contains("entry ", StringComparison.Ordinal)), Is.EqualTo(5000));
        Assert.That(lines[^1], Does.Contain("entry 4999"));
        Assert.That(provider.WriteFailures, Is.Zero);
    }

    [Test]
    public void Constructor_RejectsAnUnknownFormatter()
    {
        //Arrange
        FileLoggerOptions options = Options("xml");

        //Act

        //Assert
        Assert.That(() => new FileLoggerProvider(options), Throws.InvalidOperationException.With.Message.Contain("xml"));
    }

    private FileLoggerOptions Options(string formatterName = FileLoggerOptions.DefaultFormatterName)
    {
        return new FileLoggerOptions { Folder = _folder, FormatterName = formatterName };
    }

    private string[] LogFiles()
    {
        return Directory.GetFiles(_folder, "*.log").Select(file => new FileInfo(file)).OrderBy(file => file.CreationTimeUtc).ThenBy(file => file.Name, StringComparer.Ordinal).Select(file => file.FullName).ToArray();
    }

    #endregion
}
