using System.Security;
using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Authentication;

namespace PenguinConverters.Syntra.Api.Tests.Authentication;

/// <summary>
/// Tests for <see cref="SqlLoginAccount"/>: a session is matched to an account by its security
/// identifier, byte for byte.
/// </summary>
[TestFixture]
public class SqlLoginAccountTests
{
    #region Methods

    /// <summary>
    /// Only the exact security identifier the account was accepted with matches.
    /// </summary>
    /// <param name="sessionHex">The security identifier of the session, as hexadecimal bytes.</param>
    /// <param name="expected">Whether it matches.</param>
    [TestCase("0A0B0C0D", true)]
    [TestCase("0A0B0C0E", false)]
    [TestCase("0A0B0C", false)]
    [TestCase("0A0B0C0D00", false)]
    [TestCase("", false)]
    public void IsSid_SessionIdentifier_MatchesOnlyTheExactBytes(string sessionHex, bool expected)
    {
        //Arrange
        SqlLoginAccount account = new SqlLoginAccount(Credential(), Convert.FromHexString("0A0B0C0D"));

        //Act
        bool result = account.IsSid(Convert.FromHexString(sessionHex));

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    /// <summary>
    /// An account accepted without a security identifier matches no session at all.
    /// </summary>
    [Test]
    public void IsSid_AccountWithoutIdentifier_MatchesNothing()
    {
        //Arrange
        SqlLoginAccount account = new SqlLoginAccount(Credential(), ReadOnlySpan<byte>.Empty);

        //Act
        bool result = account.IsSid(ReadOnlySpan<byte>.Empty);

        //Assert
        Assert.That(result, Is.False);
    }

    /// <summary>
    /// Creates a credential for the tests.
    /// </summary>
    /// <returns>The credential.</returns>
    private static SqlCredential Credential()
    {
        SecureString password = new SecureString();
        password.AppendChar('p');
        password.MakeReadOnly();
        return new SqlCredential("login", password);
    }

    #endregion
}
