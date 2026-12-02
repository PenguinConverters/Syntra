using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.Tests.Catalog;

/// <summary>
/// Verifies how database names are quoted and exposed.
/// </summary>
[TestFixture]
public class SqlIdentifierTests
{
    #region Methods

    /// <summary>
    /// A closing bracket inside a name cannot end the quoting.
    /// </summary>
    [Test]
    public void Quote_WithClosingBracket_DoublesIt()
    {
        //Arrange
        const string name = "a]; DROP TABLE x; --";

        //Act
        string quoted = SqlIdentifier.Quote(name);

        //Assert
        Assert.That(quoted, Is.EqualTo("[a]]; DROP TABLE x; --]"));
    }

    /// <summary>
    /// A name that is not a valid identifier is exposed with its other characters replaced.
    /// </summary>
    /// <param name="name">The database name.</param>
    /// <param name="expected">The exposed name.</param>
    [TestCase("displayName", "displayName")]
    [TestCase("msDS-PrincipalName", "msDS_PrincipalName")]
    [TestCase("Approval Stage", "Approval_Stage")]
    [TestCase("1st", "_1st")]
    [TestCase("@odata.type", "_odata_type")]
    public void ToExposedName_ReplacesWhatIsNotAnIdentifier(string name, string expected)
    {
        //Arrange
        string databaseName = name;

        //Act
        string exposed = SqlIdentifier.ToExposedName(databaseName);

        //Assert
        Assert.That(exposed, Is.EqualTo(expected));
    }

    /// <summary>
    /// Two database names that would be exposed alike are told apart.
    /// </summary>
    [Test]
    public void ToExposedNames_WithCollision_AddsASuffix()
    {
        //Arrange
        string[] names = ["a-b", "a_b", "A b"];

        //Act
        IReadOnlyList<string> exposed = SqlIdentifier.ToExposedNames(names);

        //Assert
        Assert.That(exposed, Is.EqualTo(new[] { "a_b", "a_b_2", "A_b_3" }));
    }

    #endregion
}
