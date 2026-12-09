using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Execution;

/// <summary>
/// Tests for <see cref="SqlConnectionStrings"/>: what is taken from the configured connection
/// string and what is refused.
/// </summary>
[TestFixture]
public class SqlConnectionStringsTests
{
    #region Methods

    /// <summary>
    /// Pooling is on unless the configured connection string turns it off, and a configured
    /// value is kept in both derived connection strings.
    /// </summary>
    /// <param name="keyword">The pooling keyword of the configured connection string.</param>
    /// <param name="expected">Whether the sessions are pooled.</param>
    [TestCase("", true)]
    [TestCase("Pooling=true;", true)]
    [TestCase("Pooling=false;", false)]
    public void Constructor_PoolingKeyword_IsKeptAsConfigured(string keyword, bool expected)
    {
        //Arrange
        DatabaseSettings settings = new DatabaseSettings { ConnectionString = "Server=sql.example.com;Database=Syntra;" + keyword };

        //Act
        SqlConnectionStrings result = new SqlConnectionStrings(settings);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(result.IsPooled, Is.EqualTo(expected));
            Assert.That(new SqlConnectionStringBuilder(result.ReadWrite).Pooling, Is.EqualTo(expected));
            Assert.That(new SqlConnectionStringBuilder(result.ReadOnly).Pooling, Is.EqualTo(expected));
        });
    }

    /// <summary>
    /// A connection string that carries an identity of its own is refused.
    /// </summary>
    /// <param name="keyword">The keyword that carries the identity.</param>
    [TestCase("User ID=someone;")]
    [TestCase("Password=secret;")]
    [TestCase("Authentication=Active Directory Default;")]
    public void Constructor_ConnectionStringWithAnIdentity_IsRefused(string keyword)
    {
        //Arrange
        DatabaseSettings settings = new DatabaseSettings { ConnectionString = "Server=sql.example.com;Database=Syntra;" + keyword };

        //Act
        Action act = () => _ = new SqlConnectionStrings(settings);

        //Assert
        Assert.That(act, Throws.InvalidOperationException);
    }

    #endregion
}
