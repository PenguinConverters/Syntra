namespace PenguinConverters.Syntra.ConfigurationSchema.Tests;

/// <summary>
/// Tests for <see cref="Program"/>.
/// </summary>
[TestFixture]
public class ProgramTests
{
    #region Fields

    /// <summary>
    /// A directory created for each test and removed after it.
    /// </summary>
    private string root = string.Empty;

    #endregion

    #region Methods

    /// <summary>
    /// Creates an empty directory for the test.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        root = Path.Join(Path.GetTempPath(), "syntra-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
    }

    /// <summary>
    /// Removes the directory of the test.
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Directory.Delete(root, true);
    }

    /// <summary>
    /// The schema file is found in the nearest directory above that holds the solution.
    /// </summary>
    [Test]
    public void FindRepositorySchemaFile_BelowSolution_ReturnsSchemaOfRoot()
    {
        //Arrange
        File.WriteAllText(Path.Join(root, Program.SolutionFile), "<Solution />");
        string start = Directory.CreateDirectory(Path.Join(root, "ConfigurationSchema", "bin", "Debug", "net10.0")).FullName;

        //Act
        string? path = Program.FindRepositorySchemaFile(start);

        //Assert
        Assert.That(path, Is.EqualTo(Path.GetFullPath(Path.Join(root, "schemas", "syntra.schema.json"))));
    }

    /// <summary>
    /// Without the solution in any directory above, there is no schema file to write.
    /// </summary>
    [Test]
    public void FindRepositorySchemaFile_NoSolution_ReturnsNull()
    {
        //Arrange
        string start = Directory.CreateDirectory(Path.Join(root, "bin")).FullName;

        //Act
        string? path = Program.FindRepositorySchemaFile(start);

        //Assert
        Assert.That(path, Is.Null);
    }

    /// <summary>
    /// The repository this test was built in holds the committed schema where the exporter writes it.
    /// </summary>
    [Test]
    public void FindRepositorySchemaFile_FromTestOutput_ReturnsCommittedSchema()
    {
        //Arrange
        string start = AppContext.BaseDirectory;

        //Act
        string? path = Program.FindRepositorySchemaFile(start);

        //Assert
        Assert.That(path, Is.Not.Null);
        Assert.That(File.Exists(path), Is.True);
    }

    #endregion
}
