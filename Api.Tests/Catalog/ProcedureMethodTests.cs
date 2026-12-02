using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.Tests.Catalog;

/// <summary>
/// Verifies which HTTP method a stored procedure answers to.
/// </summary>
[TestFixture]
public class ProcedureMethodTests
{
    #region Methods

    /// <summary>
    /// The suffix of the name decides the method, and a declared method takes precedence.
    /// </summary>
    /// <param name="name">Name of the procedure.</param>
    /// <param name="declared">The declared method, or <c>null</c>.</param>
    /// <param name="expected">The expected method.</param>
    [TestCase("SP_S1Identity_CREATE", null, "POST")]
    [TestCase("SP_S1Identity_UPDATE", null, "PATCH")]
    [TestCase("SP_S1Identity_update", null, "PATCH")]
    [TestCase("SP_S1Node_From_ADUser_MERGE", null, "PUT")]
    [TestCase("SP_S1Identity_DELETE", null, "DELETE")]
    [TestCase("SP_S1Identity_READ", null, "POST")]
    [TestCase("Refresh", null, "POST")]
    [TestCase("SP_S1Identity_UPDATE", "put", "PUT")]
    [TestCase("SP_S1Identity_UPDATE", " ", "PATCH")]
    [TestCase("SP_S1Identity_UPDATE", "GET", "PATCH")]
    [TestCase("SP_S1Identity_UPDATE", "TRACE", "PATCH")]
    public void Resolve_ReturnsTheMethodOfTheProcedure(string name, string? declared, string expected)
    {
        //Arrange
        string procedureName = name;

        //Act
        string method = ProcedureMethod.Resolve(procedureName, declared);

        //Assert
        Assert.That(method, Is.EqualTo(expected));
    }

    #endregion
}
