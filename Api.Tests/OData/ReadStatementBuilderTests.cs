using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.OData;

namespace PenguinConverters.Syntra.Api.Tests.OData;

/// <summary>
/// Verifies the condition a page is continued with, and the token that carries its position.
/// </summary>
[TestFixture]
public class ReadStatementBuilderTests
{
    #region Fields

    /// <summary>
    /// A nullable text column.
    /// </summary>
    private CatalogColumn _category = null!;

    /// <summary>
    /// A key column.
    /// </summary>
    private CatalogColumn _id = null!;

    #endregion

    #region Methods

    /// <summary>
    /// Creates the columns the tests order by.
    /// </summary>
    [SetUp]
    public void CreateColumns()
    {
        Dictionary<string, string> none = new Dictionary<string, string>();
        _category = new CatalogColumn("Category", "Category", new CatalogType("varchar", 20, 0, 0), true, none);
        _id = new CatalogColumn("Id", "Id", new CatalogType("int", 4, 10, 0), false, none);
    }

    /// <summary>
    /// After a row, the rows with a larger value follow, and among equal values those with a
    /// larger key.
    /// </summary>
    [Test]
    public void BuildSeekPredicate_ForwardAscending_ComparesEachColumnBehindItsPrefix()
    {
        //Arrange
        SortColumn[] sort = [new SortColumn(_category, false), new SortColumn(_id, false)];
        SqlParameterList parameters = new SqlParameterList();

        //Act
        string predicate = ReadStatementBuilder.BuildSeekPredicate(sort, ["B", 7], false, "SRC", parameters);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(predicate, Is.EqualTo("((SRC.[Category] > @p0) OR (SRC.[Category] = @p0 AND SRC.[Id] > @p1))"));
            Assert.That(parameters.Parameters.Select(parameter => parameter.Value), Is.EqualTo(new object[] { "B", 7 }));
            Assert.That(parameters.Parameters[0].SqlDbType, Is.EqualTo(System.Data.SqlDbType.VarChar));
            Assert.That(parameters.Parameters[0].Size, Is.EqualTo(20));
        });
    }

    /// <summary>
    /// A NULL is ordered in front of every value: after it come all values, and nothing is
    /// smaller than it.
    /// </summary>
    /// <param name="descending">Whether the nullable column is ordered descending.</param>
    /// <param name="backward">Whether the page lies before the position.</param>
    /// <param name="expected">The expected condition.</param>
    [TestCase(false, false, "((SRC.[Category] Is NOT NULL) OR (SRC.[Category] Is NULL AND SRC.[Id] > @p0))")]
    [TestCase(true, false, "((SRC.[Category] Is NULL AND SRC.[Id] > @p0))")]
    [TestCase(false, true, "((SRC.[Category] Is NULL AND SRC.[Id] < @p0))")]
    [TestCase(true, true, "((SRC.[Category] Is NOT NULL) OR (SRC.[Category] Is NULL AND SRC.[Id] < @p0))")]
    public void BuildSeekPredicate_AtNull_IsWrittenWithoutTestingAParameter(bool descending, bool backward, string expected)
    {
        //Arrange
        SortColumn[] sort = [new SortColumn(_category, descending), new SortColumn(_id, false)];
        SqlParameterList parameters = new SqlParameterList();

        //Act
        string predicate = ReadStatementBuilder.BuildSeekPredicate(sort, [null, 7], backward, "SRC", parameters);

        //Assert
        Assert.That(predicate, Is.EqualTo(expected));
    }

    /// <summary>
    /// Towards smaller values of a nullable column the rows holding NULL follow as well.
    /// </summary>
    [Test]
    public void BuildSeekPredicate_DescendingNullableColumn_IncludesNull()
    {
        //Arrange
        SortColumn[] sort = [new SortColumn(_category, true), new SortColumn(_id, false)];
        SqlParameterList parameters = new SqlParameterList();

        //Act
        string predicate = ReadStatementBuilder.BuildSeekPredicate(sort, ["B", 7], false, "SRC", parameters);

        //Assert
        Assert.That(predicate, Is.EqualTo(
            "(((SRC.[Category] < @p0 OR SRC.[Category] Is NULL)) OR (SRC.[Category] = @p0 AND SRC.[Id] > @p1))"));
    }

    /// <summary>
    /// A token survives being carried in a link.
    /// </summary>
    [Test]
    public void ContinuationToken_EncodeAndDecode_RoundTrips()
    {
        //Arrange
        SortColumn[] sort = [new SortColumn(_category, true), new SortColumn(_id, false)];
        ContinuationToken token = new ContinuationToken(true, ContinuationToken.Sign(sort), ["B/+ ü", null, "7"], null);

        //Act
        string text = token.Encode();
        ContinuationToken decoded = ContinuationToken.Decode(text);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Match("^[A-Za-z0-9_-]+$"));
            Assert.That(decoded.Backward, Is.True);
            Assert.That(decoded.Signature, Is.EqualTo(token.Signature));
            Assert.That(decoded.Values, Is.EqualTo(new[] { "B/+ ü", null, "7" }));
            Assert.That(decoded.Skip, Is.Null);
        });
    }

    /// <summary>
    /// The signature of an ordering changes with a column and with a direction.
    /// </summary>
    [Test]
    public void ContinuationToken_Sign_DiffersByColumnAndDirection()
    {
        //Arrange
        SortColumn[] ascending = [new SortColumn(_category, false), new SortColumn(_id, false)];
        SortColumn[] descending = [new SortColumn(_category, true), new SortColumn(_id, false)];
        SortColumn[] keyOnly = [new SortColumn(_id, false)];

        //Act
        string[] signatures =
        [
            ContinuationToken.Sign(ascending),
            ContinuationToken.Sign(descending),
            ContinuationToken.Sign(keyOnly)
        ];

        //Assert
        Assert.That(signatures, Is.Unique);
    }

    /// <summary>
    /// Text that is not a token is refused.
    /// </summary>
    /// <param name="text">The text.</param>
    [TestCase("garbage")]
    [TestCase("e30")]
    [TestCase("eyJkIjoibiIsIm8iOiJYIn0")]
    public void ContinuationToken_DecodeInvalid_Throws(string text)
    {
        //Arrange
        string token = text;

        //Act
        ApiException? exception = Assert.Throws<ApiException>(() => ContinuationToken.Decode(token));

        //Assert
        Assert.That(exception!.StatusCode, Is.EqualTo(400));
    }

    #endregion
}
