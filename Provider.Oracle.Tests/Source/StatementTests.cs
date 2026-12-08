using PenguinConverters.Syntra.Provider.Oracle.Source;

namespace PenguinConverters.Syntra.Provider.Oracle.Tests.Source;

[TestFixture]
public class StatementTests
{
    #region Methods

    [Test]
    public void Build_ColumnsAsked_QuotesThemAndAddsTheOffsetAndDeletedColumns()
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED", DeletedColumn = "DELETED_AT" };

        //Act
        Statement statement = Statement.Build(configuration, ["ID", "EMAIL", "ID"], hasOffset: false);

        //Assert
        Assert.That(statement.Text, Is.EqualTo("""
            SELECT
                "ID",
                "EMAIL",
                "MODIFIED",
                "DELETED_AT"
            FROM
                HR.EMPLOYEES
            WHERE
                (1=1)
            """.ReplaceLineEndings("\n")));
        Assert.That(statement.BindsMetadata, Is.False);
    }

    [Test]
    public void Build_EveryColumnAsked_SelectsEveryColumn()
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED" };

        //Act
        Statement statement = Statement.Build(configuration, ["ID", "*"], hasOffset: false);

        //Assert
        Assert.That(statement.Text, Does.StartWith("SELECT\n    *\n"));
    }

    [Test]
    public void Build_ScopedNameAsked_IsNotSelected()
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES" };

        //Act
        Statement statement = Statement.Build(configuration, ["Source:TableName", "ID"], hasOffset: false);

        //Assert
        Assert.That(statement.Text, Does.StartWith("SELECT\n    \"ID\"\nFROM"));
    }

    [Test]
    public void Build_OnlyScopedNamesAsked_SelectsEveryColumn()
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES" };

        //Act
        Statement statement = Statement.Build(configuration, ["Source:TableName"], hasOffset: false);

        //Assert
        Assert.That(statement.Text, Does.StartWith($"SELECT\n    *\n"));
    }

    [Test]
    public void Build_DeltaWithOffset_ReadsAboveTheOffset()
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED", Clause = "STATUS = 'A'", Delta = true };

        //Act
        Statement statement = Statement.Build(configuration, ["ID"], hasOffset: true);

        //Assert
        Assert.That(statement.Text, Does.EndWith($"""
            WHERE
                (STATUS = 'A')
                AND "MODIFIED" > :metadata
            """.ReplaceLineEndings("\n")));
        Assert.That(statement.BindsMetadata, Is.True);
    }

    [TestCase(false, true)]
    [TestCase(true, false)]
    public void Build_FullRunOrNoOffset_ReadsEveryRowTheClauseAdmits(bool delta, bool hasOffset)
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED", Delta = delta };

        //Act
        Statement statement = Statement.Build(configuration, ["ID"], hasOffset);

        //Assert
        Assert.That(statement.Text, Does.EndWith($"WHERE\n    (1=1)"));
        Assert.That(statement.BindsMetadata, Is.False);
    }

    [Test]
    public void Build_ClauseWithPlaceholders_NamesTheColumnAndBindsTheOffset()
    {
        //Arrange
        Configuration configuration = new Configuration
        {
            TableName = "HR.EMPLOYEES",
            OffsetColumn = "MODIFIED",
            Clause = "\"<%OffsetColumn%>\" > NVL(<%Metadata%>, 0)\n",
            Delta = true
        };

        //Act
        Statement statement = Statement.Build(configuration, ["ID"], hasOffset: true);

        //Assert
        Assert.That(statement.Text, Does.EndWith($"WHERE\n    (\"MODIFIED\" > NVL(:metadata, 0))"));
        Assert.That(statement.BindsMetadata, Is.True);
    }

    [TestCase("<%Source:TableName%> IS NOT NULL")]
    [TestCase("<%OffsetColumn%> > 0")]
    public void Build_ClauseWithAPlaceholderThatCannotBeFilled_Throws(string clause)
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = "HR.EMPLOYEES", Clause = clause };

        //Act
        Action act = () => Statement.Build(configuration, ["ID"], hasOffset: false);

        //Assert
        Assert.Throws<InvalidOperationException>(() => act());
    }

    [TestCase(null)]
    [TestCase(" ")]
    public void Build_NoTable_Throws(string? tableName)
    {
        //Arrange
        Configuration configuration = new Configuration { TableName = tableName };

        //Act
        Action act = () => Statement.Build(configuration, ["ID"], hasOffset: false);

        //Assert
        Assert.Throws<InvalidOperationException>(() => act());
    }

    [TestCase("A\"B")]
    [TestCase("")]
    public void Quote_NameAQuotedIdentifierCannotHold_Throws(string name)
    {
        //Act
        Action act = () => Statement.Quote(name);

        //Assert
        Assert.Throws<InvalidOperationException>(() => act());
    }

    #endregion
}
