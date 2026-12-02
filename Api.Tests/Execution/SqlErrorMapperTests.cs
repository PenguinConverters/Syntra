using PenguinConverters.Syntra.Api.Execution;

namespace PenguinConverters.Syntra.Api.Tests.Execution;

/// <summary>
/// Verifies how a database error is reported to the caller.
/// </summary>
[TestFixture]
public class SqlErrorMapperTests
{
    #region Methods

    /// <summary>
    /// The number of the error decides the status.
    /// </summary>
    /// <param name="number">Number of the error.</param>
    /// <param name="severity">Severity of the error.</param>
    /// <param name="expected">The expected status.</param>
    [TestCase(50404, 16, 404)]
    [TestCase(50409, 16, 409)]
    [TestCase(50422, 16, 422)]
    [TestCase(50000, 16, 400)]
    [TestCase(51000, 16, 400)]
    [TestCase(229, 14, 404)]
    [TestCase(208, 16, 404)]
    [TestCase(2812, 16, 404)]
    [TestCase(201, 16, 400)]
    [TestCase(8114, 16, 400)]
    [TestCase(2627, 14, 409)]
    [TestCase(547, 16, 409)]
    [TestCase(1205, 13, 503)]
    [TestCase(-2, 11, 504)]
    [TestCase(8134, 16, 500)]
    [TestCase(50000, 20, 500)]
    public void Map_ReturnsTheStatusOfTheError(int number, int severity, int expected)
    {
        //Arrange
        const string message = "The message of the database.";

        //Act
        ApiException failure = SqlErrorMapper.Map(number, (byte)severity, message, "S1Sample");

        //Assert
        Assert.That(failure.StatusCode, Is.EqualTo(expected));
    }

    /// <summary>
    /// Only the message of an error a procedure raised itself reaches the caller.
    /// </summary>
    /// <param name="number">Number of the error.</param>
    /// <param name="reachesCaller">Whether the message is expected in the answer.</param>
    [TestCase(50409, true)]
    [TestCase(50000, true)]
    [TestCase(229, false)]
    [TestCase(8134, false)]
    [TestCase(201, false)]
    public void Map_KeepsDatabaseMessagesOutOfTheAnswer(int number, bool reachesCaller)
    {
        //Arrange
        const string message = "Divide by zero in [dbo].[Secret].";

        //Act
        ApiException failure = SqlErrorMapper.Map(number, 16, message, "S1Sample");

        //Assert
        Assert.That(failure.Message.Contains("Secret", StringComparison.Ordinal), Is.EqualTo(reachesCaller));
    }

    /// <summary>
    /// A deadlock tells the caller when to try again.
    /// </summary>
    [Test]
    public void Map_Deadlock_SetsRetryAfter()
    {
        //Arrange
        const int deadlock = 1205;

        //Act
        ApiException failure = SqlErrorMapper.Map(deadlock, 13, "deadlock", "S1Sample");

        //Assert
        Assert.That(failure.RetryAfterSeconds, Is.EqualTo(1));
    }

    #endregion
}
