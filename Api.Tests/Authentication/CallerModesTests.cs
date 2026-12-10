using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Authentication;

/// <summary>
/// Tests for <see cref="CallerModes"/>: which ways are enabled and what a caller is told.
/// </summary>
[TestFixture]
public class CallerModesTests
{
    #region Methods

    /// <summary>
    /// Authentication:Modes wins over Authentication:Mode, and Database:Mode is not read with it.
    /// </summary>
    [Test]
    public void Resolve_Modes_WinsOverModeAndIgnoresDatabaseMode()
    {
        //Arrange
        AuthenticationSettings authentication = new AuthenticationSettings
        {
            Mode = AuthenticationMode.Entra,
            Modes = [AuthenticationMode.Basic, AuthenticationMode.Negotiate]
        };
        DatabaseSettings database = new DatabaseSettings { Mode = DatabaseAuthenticationMode.EntraOnBehalfOf };

        //Act
        CallerModes modes = CallerModes.Resolve(authentication, database);

        //Assert
        Assert.That(modes.Modes, Is.EqualTo(new[] { AuthenticationMode.Negotiate, AuthenticationMode.Basic }));
    }

    /// <summary>
    /// A single Authentication:Mode still has to belong with Database:Mode.
    /// </summary>
    /// <param name="mode">The way callers authenticate.</param>
    /// <param name="database">The way they are carried into the database.</param>
    /// <param name="valid">Whether the two belong together.</param>
    [TestCase(AuthenticationMode.Negotiate, DatabaseAuthenticationMode.KerberosDelegation, true)]
    [TestCase(AuthenticationMode.Basic, DatabaseAuthenticationMode.SqlPassword, true)]
    [TestCase(AuthenticationMode.Entra, DatabaseAuthenticationMode.EntraOnBehalfOf, true)]
    [TestCase(AuthenticationMode.Basic, DatabaseAuthenticationMode.KerberosDelegation, false)]
    public void Resolve_SingleMode_HasToBelongWithDatabaseMode(AuthenticationMode mode, DatabaseAuthenticationMode database, bool valid)
    {
        //Arrange
        AuthenticationSettings authentication = new AuthenticationSettings { Mode = mode };
        DatabaseSettings settings = new DatabaseSettings { Mode = database };

        //Act
        TestDelegateResult result = Run(() => CallerModes.Resolve(authentication, settings));

        //Assert
        Assert.That(result.Failure is null, Is.EqualTo(valid), result.Failure?.Message);
    }

    /// <summary>
    /// A list that names a way twice is refused at start.
    /// </summary>
    [Test]
    public void Constructor_WayTwice_IsRefused()
    {
        //Arrange
        AuthenticationMode[] modes = [AuthenticationMode.Basic, AuthenticationMode.Basic];

        //Act
        TestDelegateResult result = Run(() => new CallerModes(modes));

        //Assert
        Assert.That(result.Failure, Is.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// The Swagger UI needs a way a browser completes on its own; Entra alone offers none.
    /// </summary>
    /// <param name="modes">The enabled ways.</param>
    /// <param name="expected">Whether the page can be served.</param>
    [TestCase(new[] { AuthenticationMode.Entra }, false)]
    [TestCase(new[] { AuthenticationMode.Entra, AuthenticationMode.Basic }, true)]
    [TestCase(new[] { AuthenticationMode.Basic }, true)]
    [TestCase(new[] { AuthenticationMode.Negotiate }, true)]
    public void CanServeSwaggerUI_Modes_NeedsAWayABrowserCompletes(AuthenticationMode[] modes, bool expected)
    {
        //Arrange
        CallerModes callerModes = new CallerModes(modes);

        //Act
        bool result = callerModes.CanServeSwaggerUI;

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    /// <summary>
    /// The instruction names every enabled way, Basic with the header to send, and no other.
    /// </summary>
    [Test]
    public void Instruction_WindowsAndBasic_NamesBothAndTheHeader()
    {
        //Arrange
        CallerModes modes = new CallerModes([AuthenticationMode.Basic, AuthenticationMode.Negotiate]);

        //Act
        string instruction = modes.Instruction;

        //Assert
        Assert.That(instruction, Is.EqualTo(
            "The request carries no valid credentials. Sign in with Windows (Negotiate), or send "
            + "'Authorization: Basic <base64 of login:password>' with a SQL Server login, over HTTPS."));
    }

    /// <summary>
    /// With one way the instruction names that way only.
    /// </summary>
    [Test]
    public void Instruction_EntraOnly_NamesTheBearerToken()
    {
        //Arrange
        CallerModes modes = new CallerModes([AuthenticationMode.Entra]);

        //Act
        string instruction = modes.Instruction;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(instruction, Does.Contain("Authorization: Bearer"));
            Assert.That(instruction, Does.Not.Contain("Basic").And.Not.Contain("Windows"));
        });
    }

    /// <summary>
    /// Runs an action and keeps what it threw.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <returns>The outcome.</returns>
    private static TestDelegateResult Run(Action action)
    {
        try
        {
            action();
            return new TestDelegateResult(null);
        }
        catch (InvalidOperationException exception)
        {
            return new TestDelegateResult(exception);
        }
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// What an action threw.
    /// </summary>
    /// <param name="Failure">The exception, or <c>null</c> when it completed.</param>
    private sealed record TestDelegateResult(Exception? Failure);

    #endregion
}
