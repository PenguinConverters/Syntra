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

    /// <summary>
    /// A common error of the database is reported with the status and the code of its kind,
    /// and a failure the caller can only wait out says when to try again.
    /// </summary>
    /// <param name="number">Number of the error.</param>
    /// <param name="expectedStatus">The expected status.</param>
    /// <param name="expectedCode">The expected code.</param>
    /// <param name="retries">Whether the caller is told when to try again.</param>
    [TestCase(2601, 409, "Duplicate", false)]
    [TestCase(2627, 409, "Duplicate", false)]
    [TestCase(547, 409, "ConstraintViolation", false)]
    [TestCase(3960, 409, "ConcurrentChange", false)]
    [TestCase(515, 400, "ValueRequired", false)]
    [TestCase(2628, 400, "ValueTooLong", false)]
    [TestCase(8152, 400, "ValueTooLong", false)]
    [TestCase(245, 400, "InvalidValue", false)]
    [TestCase(8114, 400, "InvalidValue", false)]
    [TestCase(8115, 400, "ValueOutOfRange", false)]
    [TestCase(242, 400, "ValueOutOfRange", false)]
    [TestCase(306, 400, "NotComparable", false)]
    [TestCase(8003, 400, "TooManyValues", false)]
    [TestCase(201, 400, "BadRequest", false)]
    [TestCase(229, 404, "NotFound", false)]
    [TestCase(15151, 404, "NotFound", false)]
    [TestCase(18456, 403, "DatabaseAccessDenied", false)]
    [TestCase(4060, 403, "DatabaseAccessDenied", false)]
    [TestCase(916, 403, "DatabaseAccessDenied", false)]
    [TestCase(1205, 503, "Deadlock", true)]
    [TestCase(1222, 503, "LockTimeout", true)]
    [TestCase(53, 503, "DatabaseUnavailable", true)]
    [TestCase(10054, 503, "DatabaseUnavailable", true)]
    [TestCase(40613, 503, "DatabaseUnavailable", true)]
    [TestCase(40501, 503, "DatabaseUnavailable", true)]
    [TestCase(3906, 503, "DatabaseReadOnly", true)]
    [TestCase(-2, 504, "Timeout", false)]
    [TestCase(1105, 507, "InsufficientStorage", false)]
    [TestCase(9002, 507, "InsufficientStorage", false)]
    [TestCase(8134, 500, "ServerError", false)]
    [TestCase(999999999, 400, "DatabaseError", false)]
    [TestCase(7, 500, "ServerError", false)]
    public void Map_CommonError_ReturnsItsStatusCodeAndRetry(int number, int expectedStatus, string expectedCode, bool retries)
    {
        //Arrange
        const string message = "Violation in [dbo].[Secret].";

        //Act
        ApiException failure = SqlErrorMapper.Map(number, 16, message, "S1Sample");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(failure.StatusCode, Is.EqualTo(expectedStatus));
            Assert.That(failure.Code, Is.EqualTo(expectedCode));
            Assert.That(failure.RetryAfterSeconds.HasValue, Is.EqualTo(retries));
            Assert.That(failure.Message, Is.Not.Empty);

            if (number < SqlErrorMapper.FirstUserError)
                Assert.That(failure.Message, Does.Not.Contain("Secret"));
        });
    }

    /// <summary>
    /// A status a procedure states is only taken from the documented range; a number beyond it
    /// is a bad request, whatever its last digits are.
    /// </summary>
    /// <param name="number">Number of the error.</param>
    /// <param name="expected">The expected status.</param>
    [TestCase(50399, 400)]
    [TestCase(50400, 400)]
    [TestCase(50599, 599)]
    [TestCase(50600, 400)]
    public void Map_UserErrorAtTheEdgesOfTheStatusRange_UsesTheRangeOnly(int number, int expected)
    {
        //Arrange
        const string message = "Raised on purpose.";

        //Act
        ApiException failure = SqlErrorMapper.Map(number, 16, message, "S1Sample");

        //Assert
        Assert.That(failure.StatusCode, Is.EqualTo(expected));
    }

    #endregion
}
