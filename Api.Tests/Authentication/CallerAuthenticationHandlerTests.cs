using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Authentication;

/// <summary>
/// Tests for <see cref="CallerAuthenticationHandler"/>: which way a request is handed to.
/// </summary>
[TestFixture]
public class CallerAuthenticationHandlerTests
{
    #region Fields

    /// <summary>
    /// Every way enabled.
    /// </summary>
    private static readonly AuthenticationMode[] All =
        [AuthenticationMode.Negotiate, AuthenticationMode.Entra, AuthenticationMode.Basic];

    #endregion

    #region Methods

    /// <summary>
    /// The scheme of the header decides the way, without regard to case; no header is Windows.
    /// </summary>
    /// <param name="authorization">The Authorization header.</param>
    /// <param name="expected">The way the request is handed to.</param>
    [TestCase(null, AuthenticationMode.Negotiate)]
    [TestCase("", AuthenticationMode.Negotiate)]
    [TestCase("Negotiate YIIF", AuthenticationMode.Negotiate)]
    [TestCase("NTLM TlRMTVNT", AuthenticationMode.Negotiate)]
    [TestCase("Bearer eyJ0eXAi", AuthenticationMode.Entra)]
    [TestCase("bearer eyJ0eXAi", AuthenticationMode.Entra)]
    [TestCase("Basic c3ZjOnB3", AuthenticationMode.Basic)]
    [TestCase("BASIC c3ZjOnB3", AuthenticationMode.Basic)]
    public void Select_EveryWayEnabled_FollowsTheHeader(string? authorization, AuthenticationMode expected)
    {
        //Arrange

        //Act
        AuthenticationMode? mode = CallerAuthenticationHandler.Select(authorization, All, out string? presented);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(mode, Is.EqualTo(expected));
            Assert.That(presented, Is.Null);
        });
    }

    /// <summary>
    /// A header for a way that is not enabled, or for no way at all, is handed to nobody: it is
    /// never retried as another way.
    /// </summary>
    /// <param name="authorization">The Authorization header.</param>
    /// <param name="expectedPresented">The scheme reported as not accepted.</param>
    [TestCase("Bearer eyJ0eXAi", "Bearer")]
    [TestCase("Digest username=x", "Digest")]
    [TestCase("Negotiate YIIF", "Negotiate")]
    public void Select_WayNotEnabled_HandsToNobody(string authorization, string expectedPresented)
    {
        //Arrange
        AuthenticationMode[] enabled = [AuthenticationMode.Basic];

        //Act
        AuthenticationMode? mode = CallerAuthenticationHandler.Select(authorization, enabled, out string? presented);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(mode, Is.Null);
            Assert.That(presented, Is.EqualTo(expectedPresented));
        });
    }

    /// <summary>
    /// Without Windows, a request without a header is handed to nobody and reported as nothing
    /// presented, so it is challenged rather than refused.
    /// </summary>
    [Test]
    public void Select_NoHeaderWithoutWindows_HandsToNobody()
    {
        //Arrange
        AuthenticationMode[] enabled = [AuthenticationMode.Entra, AuthenticationMode.Basic];

        //Act
        AuthenticationMode? mode = CallerAuthenticationHandler.Select(null, enabled, out string? presented);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(mode, Is.Null);
            Assert.That(presented, Is.Null);
        });
    }

    #endregion
}
