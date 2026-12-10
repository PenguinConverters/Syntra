using PenguinConverters.Syntra.Core.Settings;

namespace PenguinConverters.Syntra.Core.Tests.Settings;

/// <summary>
/// Verifies when <see cref="DeltaState"/> lets the state of a run be stored.
/// </summary>
[TestFixture]
public class DeltaStateTests
{
    #region Methods

    /// <summary>
    /// The state of a run without errors is stored, whatever the setting says.
    /// </summary>
    /// <param name="saveOnErrors">The setting.</param>
    [TestCase(false)]
    [TestCase(true)]
    public void Refusal_RunWithoutErrors_StoresTheState(bool saveOnErrors)
    {
        //Arrange
        byte[] state = [1, 2, 3];

        //Act
        string? refusal = DeltaState.Refusal(false, saveOnErrors, state);

        //Assert
        Assert.That(refusal, Is.Null);
    }

    /// <summary>
    /// A run with errors keeps the stored state by default, as the legacy engine did.
    /// </summary>
    [Test]
    public void Refusal_RunWithErrorsAndSettingOff_KeepsTheStoredState()
    {
        //Arrange
        byte[] state = [1, 2, 3];

        //Act
        string? refusal = DeltaState.Refusal(true, false, state);

        //Assert
        Assert.That(refusal, Does.Contain("had errors").And.Contain(DeltaState.SaveOnErrorsKey));
    }

    /// <summary>
    /// With the setting on, the state of a run with errors is stored.
    /// </summary>
    [Test]
    public void Refusal_RunWithErrorsAndSettingOn_StoresTheState()
    {
        //Arrange
        byte[] state = [1, 2, 3];

        //Act
        string? refusal = DeltaState.Refusal(true, true, state);

        //Assert
        Assert.That(refusal, Is.Null);
    }

    /// <summary>
    /// A state that is missing or empty is never stored, also with the setting on: a provider
    /// withdraws its state when its own read failed.
    /// </summary>
    /// <param name="hadErrors">Whether the run had errors.</param>
    /// <param name="empty">Whether the state is empty rather than missing.</param>
    /// <param name="expected">A word the reason has to hold.</param>
    [TestCase(true, false, "withdrew")]
    [TestCase(false, false, "no state")]
    [TestCase(true, true, "empty")]
    [TestCase(false, true, "empty")]
    public void Refusal_StateMissingOrEmpty_IsNeverStored(bool hadErrors, bool empty, string expected)
    {
        //Arrange
        byte[]? state = empty ? [] : null;

        //Act
        string? refusal = DeltaState.Refusal(hadErrors, true, state);

        //Assert
        Assert.That(refusal, Does.Contain(expected));
    }

    #endregion
}
