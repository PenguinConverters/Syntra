using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.Logging.File;

namespace PenguinConverters.Syntra.Logging.File.Tests;

[TestFixture]
public class LogProblemCounterTests
{
    #region Methods

    [Test]
    public void Log_CountsWarningsAndErrorsButNotInformation()
    {
        //Arrange
        LogProblemCounter counter = new LogProblemCounter();
        using ILoggerFactory factory = LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(LogLevel.Trace);
            builder.AddProvider(counter);
        });
        ILogger logger = factory.CreateLogger("Tests.Counter");

        //Act
        logger.LogDebug("debug");
        logger.LogInformation("information");
        logger.LogWarning("warning");
        logger.LogError("error");
        logger.LogCritical("critical");

        //Assert
        Assert.That(counter.Warnings, Is.EqualTo(1));
        Assert.That(counter.Errors, Is.EqualTo(2));
    }

    #endregion
}
