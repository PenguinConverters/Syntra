using System.Data.SqlTypes;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.OData;
using PenguinConverters.Syntra.Api.Endpoints;

namespace PenguinConverters.Syntra.Api.Tests.Endpoints;

/// <summary>
/// Tests for <see cref="ApiErrors"/>: what every kind of failure is reported as.
/// </summary>
[TestFixture]
public class ApiErrorsTests
{
    #region Methods

    /// <summary>
    /// An exception that is not a database error is reported by its kind, and an unknown one
    /// as a failure of the server whose own message never reaches the caller.
    /// </summary>
    /// <param name="kind">Which exception is raised.</param>
    /// <param name="expectedStatus">The expected status.</param>
    /// <param name="expectedCode">The expected code.</param>
    [TestCase("odata", 400, "BadRequest")]
    [TestCase("json", 400, "BadRequest")]
    [TestCase("sqltype", 400, "InvalidValue")]
    [TestCase("format", 400, "InvalidValue")]
    [TestCase("overflow", 400, "InvalidValue")]
    [TestCase("toolarge", 413, "RequestTooLarge")]
    [TestCase("timeout", 504, "Timeout")]
    [TestCase("cancelled", 504, "Timeout")]
    [TestCase("unknown", 500, "ServerError")]
    public void From_Exception_ReturnsTheFailureOfItsKind(string kind, int expectedStatus, string expectedCode)
    {
        //Arrange
        Exception exception = kind switch
        {
            "odata" => new ODataException("Syntax error at position 3."),
            "json" => new JsonException("Unexpected end of data."),
            "sqltype" => new SqlTypeException("SqlDateTime overflow."),
            "format" => new FormatException("Secret detail."),
            "overflow" => new OverflowException("Secret detail."),
            "toolarge" => new BadHttpRequestException("Secret detail.", StatusCodes.Status413PayloadTooLarge),
            "timeout" => new TimeoutException("Secret detail."),
            "cancelled" => new OperationCanceledException("Secret detail."),
            _ => new InvalidOperationException("Secret detail of the server.")
        };

        //Act
        ApiException failure = ApiErrors.From(exception, "S1Sample");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(failure.StatusCode, Is.EqualTo(expectedStatus));
            Assert.That(failure.Code, Is.EqualTo(expectedCode));
            Assert.That(failure.Message, Is.Not.Empty.And.Not.Contain("Secret"));
        });
    }

    /// <summary>
    /// A failure the API raised itself is reported unchanged.
    /// </summary>
    [Test]
    public void From_ApiException_ReturnsTheSameFailure()
    {
        //Arrange
        ApiException raised = ApiException.MethodNotAllowed("S1Sample", "GET");

        //Act
        ApiException failure = ApiErrors.From(raised, "S1Sample");

        //Assert
        Assert.That(failure, Is.SameAs(raised));
    }

    /// <summary>
    /// A status that was set without a body is given a code and a message of its own.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="expectedCode">The expected code.</param>
    [TestCase(401, "Unauthorized")]
    [TestCase(403, "Forbidden")]
    [TestCase(404, "NotFound")]
    [TestCase(405, "MethodNotAllowed")]
    [TestCase(415, "UnsupportedMediaType")]
    [TestCase(429, "TooManyRequests")]
    [TestCase(418, "RequestRefused")]
    [TestCase(502, "ServerError")]
    public void FromStatus_Status_HasACodeAndAMessage(int status, string expectedCode)
    {
        //Arrange

        //Act
        ApiException failure = ApiErrors.FromStatus(status);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(failure.StatusCode, Is.EqualTo(status));
            Assert.That(failure.Code, Is.EqualTo(expectedCode));
            Assert.That(failure.Message, Is.Not.Empty);
        });
    }

    /// <summary>
    /// The answer of a failure is one error object with the code, the message and the trace
    /// identifier, and carries the headers of the failure.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task WriteAsync_Failure_WritesTheErrorObjectAndItsHeaders()
    {
        //Arrange
        DefaultHttpContext context = new DefaultHttpContext { TraceIdentifier = "trace-1" };
        using MemoryStream body = new MemoryStream();
        context.Response.Body = body;
        ApiException failure = new ApiException(StatusCodes.Status503ServiceUnavailable, "Deadlock", "Try again.") { RetryAfterSeconds = 1 };

        //Act
        await ApiErrors.WriteAsync(context, failure);
        JsonElement error = JsonDocument.Parse(body.ToArray()).RootElement.GetProperty("error");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(context.Response.StatusCode, Is.EqualTo(503));
            Assert.That(context.Response.Headers.RetryAfter.ToString(), Is.EqualTo("1"));
            Assert.That(context.Response.Headers.CacheControl.ToString(), Is.EqualTo("no-store"));
            Assert.That(error.GetProperty("code").GetString(), Is.EqualTo("Deadlock"));
            Assert.That(error.GetProperty("message").GetString(), Is.EqualTo("Try again."));
            Assert.That(error.GetProperty("innererror").GetProperty("traceId").GetString(), Is.EqualTo("trace-1"));
        });
    }

    #endregion
}
