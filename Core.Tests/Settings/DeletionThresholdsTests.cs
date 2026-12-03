// -----------------------------------------------------------------------
// <copyright file="DeletionThresholdsTests.cs" company="Penguin Converters AG">
//     Copyright (c) Penguin Converters AG. All rights reserved.
// </copyright>
// <author>Syntra Team</author>
// -----------------------------------------------------------------------

using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Core.Tests.Settings;

[TestFixture]
public class DeletionThresholdsTests
{
    #region Methods

    [Test]
    public void Refusal_NoThresholds_UsesDefaultDeletePercent()
    {
        //Arrange
        long removals = 11;
        long inScope = 100;

        //Act
        string? refusal = DeletionThresholds.Refusal(removals, inScope, null, "row(s)");

        //Assert
        Assert.That(refusal, Is.Not.Null);
        Assert.That(refusal, Does.Contain("above DeletePercent 10%"));
    }

    [TestCase(10, 100, true)]
    [TestCase(11, 100, false)]
    [TestCase(1, 10, true)]
    [TestCase(2, 10, false)]
    public void Refusal_AtTheDefaultPercent_RefusesOnlyAboveIt(long removals, long inScope, bool permitted)
    {
        //Arrange

        //Act
        string? refusal = DeletionThresholds.Refusal(removals, inScope, null, "row(s)");

        //Assert
        Assert.That(refusal is null, Is.EqualTo(permitted));
    }

    [Test]
    public void Refusal_DeleteCountStricterThanDeletePercent_RefusesTheCount()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["DeletePercent"] = 100, ["DeleteCount"] = 5 };

        //Act
        string? refusal = DeletionThresholds.Refusal(6, 1000, thresholds, "object(s)");

        //Assert
        Assert.That(refusal, Is.EqualTo("would remove 6 object(s), above DeleteCount 5"));
    }

    [Test]
    public void Refusal_DeletePercentStricterThanDeleteCount_RefusesThePercent()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["DeletePercent"] = 10, ["DeleteCount"] = 500 };

        //Act
        string? refusal = DeletionThresholds.Refusal(20, 100, thresholds, "row(s)");

        //Assert
        Assert.That(refusal, Is.EqualTo("would remove 20 of 100 row(s) (20.00%), above DeletePercent 10%"));
    }

    [Test]
    public void Refusal_WithinBothLimits_IsPermitted()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["DeletePercent"] = 50, ["DeleteCount"] = 3 };

        //Act
        string? refusal = DeletionThresholds.Refusal(3, 10, thresholds, "row(s)");

        //Assert
        Assert.That(refusal, Is.Null);
    }

    [Test]
    public void Refusal_NothingToRemove_IsPermittedEvenWithNothingInScope()
    {
        //Arrange

        //Act
        string? refusal = DeletionThresholds.Refusal(0, 0, new Dictionary<string, int> { ["DeletePercent"] = 0 }, "row(s)");

        //Assert
        Assert.That(refusal, Is.Null);
    }

    [Test]
    public void Refusal_RemovalWithNothingInScope_IsRefusedUnlessPercentIs100()
    {
        //Arrange

        //Act
        string? refused = DeletionThresholds.Refusal(1, 0, null, "row(s)");
        string? permitted = DeletionThresholds.Refusal(1, 0, new Dictionary<string, int> { ["DeletePercent"] = 100 }, "row(s)");

        //Assert
        Assert.That(refused, Is.Not.Null);
        Assert.That(permitted, Is.Null);
    }

    [Test]
    public void Refusal_KeysMatchWithoutRegardToCase()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["deletecount"] = 2 };

        //Act
        string? refusal = DeletionThresholds.Refusal(3, 1000, thresholds, "row(s)");

        //Assert
        Assert.That(refusal, Is.EqualTo("would remove 3 row(s), above DeleteCount 2"));
    }

    [Test]
    public void Problem_NullOrValidThresholds_ReportsNothing()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["DeletePercent"] = 0, ["DeleteCount"] = 0 };

        //Act
        string? nothing = DeletionThresholds.Problem(null);
        string? valid = DeletionThresholds.Problem(thresholds);

        //Assert
        Assert.That(nothing, Is.Null);
        Assert.That(valid, Is.Null);
    }

    [TestCase("DeletePercent", 101)]
    [TestCase("DeletePercent", -1)]
    [TestCase("DeleteCount", -1)]
    public void Problem_ValueOutOfRange_ReportsIt(string key, int value)
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { [key] = value };

        //Act
        string? problem = DeletionThresholds.Problem(thresholds);

        //Assert
        Assert.That(problem, Does.Contain(key));
    }

    [Test]
    public void Problem_UnknownKey_NamesTheKeysThatAreKnown()
    {
        //Arrange
        Dictionary<string, int> thresholds = new Dictionary<string, int> { ["DeleteRows"] = 10 };

        //Act
        string? problem = DeletionThresholds.Problem(thresholds);

        //Assert
        Assert.That(problem, Is.EqualTo("Thresholds.DeleteRows is not a known threshold. Use DeletePercent or DeleteCount."));
    }

    #endregion
}
