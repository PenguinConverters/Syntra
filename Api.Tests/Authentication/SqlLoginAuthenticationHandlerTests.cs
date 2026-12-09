using System.Text;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Authentication;

/// <summary>
/// Tests for <see cref="SqlLoginAuthenticationHandler"/>: how Basic credentials are read.
/// </summary>
[TestFixture]
public class SqlLoginAuthenticationHandlerTests
{
    #region Methods

    /// <summary>
    /// The user name ends at the first colon; the password keeps every later colon and is read
    /// as UTF-8.
    /// </summary>
    [Test]
    public void TrySplit_PasswordWithColonsAndUmlaut_SplitsAtTheFirstColon()
    {
        //Arrange
        byte[] decoded = Encoding.UTF8.GetBytes("syntra_reader:pa:ss:wörd");

        //Act
        bool result = SqlLoginAuthenticationHandler.TrySplit(decoded, out string? userName, out char[]? password);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.True);
            Assert.That(userName, Is.EqualTo("syntra_reader"));
            Assert.That(new string(password!), Is.EqualTo("pa:ss:wörd"));
        });
    }

    /// <summary>
    /// Credentials without a user name, without a password, beyond the limits of SQL Server or
    /// not in UTF-8 are refused.
    /// </summary>
    /// <param name="hex">The decoded credentials, as hexadecimal bytes.</param>
    [TestCase("3a70617373")]
    [TestCase("75736572")]
    [TestCase("757365723a")]
    [TestCase("75ff65723a70617373")]
    [TestCase("750a65723a70617373")]
    public void TrySplit_InvalidCredentials_IsRefused(string hex)
    {
        //Arrange
        byte[] decoded = Convert.FromHexString(hex);

        //Act
        bool result = SqlLoginAuthenticationHandler.TrySplit(decoded, out string? userName, out char[]? password);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(result, Is.False);
            Assert.That(userName, Is.Null);
            Assert.That(password, Is.Null);
        });
    }

    /// <summary>
    /// A user name or a password longer than SQL Server accepts is refused.
    /// </summary>
    /// <param name="userLength">Length of the user name.</param>
    /// <param name="passwordLength">Length of the password.</param>
    /// <param name="expected">Whether the credentials are accepted.</param>
    [TestCase(128, 128, true)]
    [TestCase(129, 8, false)]
    [TestCase(8, 129, false)]
    public void TrySplit_Lengths_AreLimitedTo128Characters(int userLength, int passwordLength, bool expected)
    {
        //Arrange
        byte[] decoded = Encoding.UTF8.GetBytes(new string('u', userLength) + ":" + new string('p', passwordLength));

        //Act
        bool result = SqlLoginAuthenticationHandler.TrySplit(decoded, out _, out _);

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    /// <summary>
    /// The longest credentials SQL Server accepts, in four-byte characters, still decode; text
    /// that is not Base64 or is longer than that does not.
    /// </summary>
    [Test]
    public void Decode_Limits_AcceptTheLongestValidCredentialsOnly()
    {
        //Arrange
        string emoji = string.Concat(Enumerable.Repeat("😀", 64));
        string longest = emoji + ":" + emoji;
        string parameter = Convert.ToBase64String(Encoding.UTF8.GetBytes(longest));
        string tooLong = Convert.ToBase64String(new byte[2048]);

        //Act
        byte[]? decoded = SqlLoginAuthenticationHandler.Decode(parameter);
        byte[]? malformed = SqlLoginAuthenticationHandler.Decode("%%%");
        byte[]? oversized = SqlLoginAuthenticationHandler.Decode(tooLong);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(decoded, Is.EqualTo(Encoding.UTF8.GetBytes(longest)));
            Assert.That(malformed, Is.Null);
            Assert.That(oversized, Is.Null);
        });
    }

    /// <summary>
    /// The challenge names the realm, quoted, and the character set of the credentials.
    /// </summary>
    [Test]
    public void GetChallenge_RealmWithQuote_IsEscaped()
    {
        //Arrange
        const string realm = "Syntra \"Prod\"";

        //Act
        string challenge = SqlLoginAuthenticationHandler.GetChallenge(realm);

        //Assert
        Assert.That(challenge, Is.EqualTo("Basic realm=\"Syntra \\\"Prod\\\"\", charset=\"UTF-8\""));
    }

    /// <summary>
    /// Each way a caller authenticates belongs with exactly one way into the database.
    /// </summary>
    /// <param name="mode">How a caller authenticates.</param>
    /// <param name="expected">How the caller is carried into the database.</param>
    [TestCase(AuthenticationMode.Entra, DatabaseAuthenticationMode.EntraOnBehalfOf)]
    [TestCase(AuthenticationMode.Negotiate, DatabaseAuthenticationMode.KerberosDelegation)]
    [TestCase(AuthenticationMode.Basic, DatabaseAuthenticationMode.SqlPassword)]
    public void GetDatabaseMode_EachMode_PairsWithItsDatabaseMode(AuthenticationMode mode, DatabaseAuthenticationMode expected)
    {
        //Arrange

        //Act
        DatabaseAuthenticationMode result = Program.GetDatabaseMode(mode);

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    #endregion
}
