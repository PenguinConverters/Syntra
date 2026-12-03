using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.Logging.File;

namespace PenguinConverters.Syntra.Logging.File.Tests;

[TestFixture]
public class FileLoggerOptionsTests
{
    #region Methods

    [Test]
    public void Validate_DefaultOptionsAreValid()
    {
        //Arrange
        FileLoggerOptions options = new FileLoggerOptions();

        //Act

        //Assert
        Assert.DoesNotThrow(() => options.Validate());
    }

    [TestCase("MaxFileSizeInMB", 0)]
    [TestCase("RetainPolicyFileCount", 0)]
    [TestCase("QueueCapacity", 0)]
    public void Validate_RejectsAnOptionOutOfRange(string name, int value)
    {
        //Arrange
        FileLoggerOptions options = new FileLoggerOptions();

        //Act
        if (name == "MaxFileSizeInMB") options.MaxFileSizeInMB = value;
        if (name == "RetainPolicyFileCount") options.RetainPolicyFileCount = value;
        if (name == "QueueCapacity") options.QueueCapacity = value;

        //Assert
        Assert.That(() => options.Validate(), Throws.InvalidOperationException.With.Message.Contain(name));
    }

    [Test]
    public void ResolveFolder_RelativeFolderIsResolvedAgainstTheExecutable()
    {
        //Arrange
        FileLoggerOptions options = new FileLoggerOptions();

        //Act
        string folder = options.ResolveFolder();

        //Assert
        Assert.That(folder, Is.EqualTo(Path.GetFullPath(FileLoggerOptions.DefaultFolder, AppContext.BaseDirectory)));
    }

    [Test]
    public void FromConfiguration_BindsTheLoggingFileSection()
    {
        //Arrange
        string folder = Path.Combine(Path.GetTempPath(), "Logging.File.Tests", Guid.NewGuid().ToString("N"));
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Logging:File:Folder"] = folder,
                ["Logging:File:FormatterName"] = "json",
                ["Logging:File:RetainPolicyFileCount"] = "3",
                ["Logging:File:CustomInfo:DGIAM"] = "2",
                ["Logging:File:FormatterOptions:JsonSerializerOptions:WriteIndented"] = "false"
            })
            .Build();

        //Act
        FileLoggerProvider provider = new FileLoggerProvider(FileLoggerOptions.FromConfiguration(configuration.GetSection("Logging:File")));
        provider.CreateLogger("Tests.Binding").LogInformation("bound");
        provider.Dispose();

        //Assert
        string file = Directory.GetFiles(folder, "*.log").Single();
        Assert.That(System.IO.File.ReadAllText(file), Does.Contain("\"DGIAM\":\"2\""));
        Directory.Delete(folder, recursive: true);
    }

    #endregion
}
