using PenguinConverters.Syntra.Consumer.AzureSQL.Target;

namespace PenguinConverters.Syntra.Consumer.AzureSQL.Tests.Target;

/// <summary>
/// Verifies the T-SQL text produced by <see cref="SqlStatementBuilder"/>.
/// </summary>
[TestFixture]
public class SqlStatementBuilderTests
{
    #region Methods

    /// <summary>
    /// Collapses every run of whitespace in a statement into a single space.
    /// </summary>
    /// <param name="sql">The statement text.</param>
    /// <returns>The statement on one line.</returns>
    private static string Flat(string sql)
    {
        return System.Text.RegularExpressions.Regex.Replace(sql, @"\s+", " ").Trim();
    }

    /// <summary>
    /// Creates a column description the way the catalog would report it.
    /// </summary>
    /// <param name="name">The column name.</param>
    /// <param name="baseType">The upper-case system type name.</param>
    /// <param name="declaration">The full type declaration; the base type when omitted.</param>
    /// <param name="collation">The column collation, if any.</param>
    /// <returns>The column description.</returns>
    private static TargetColumn Column(string name, string baseType, string? declaration = null, string? collation = null)
    {
        return new TargetColumn(name, baseType, declaration ?? baseType, collation);
    }

    /// <summary>
    /// An identifier is wrapped in brackets.
    /// </summary>
    [Test]
    public void QuoteIdentifier_WrapsInBrackets()
    {
        //Arrange

        //Act
        string quoted = SqlStatementBuilder.QuoteIdentifier("Users");

        //Assert
        Assert.That(quoted, Is.EqualTo("[Users]"));
    }

    /// <summary>
    /// A closing bracket inside an identifier is doubled so the identifier cannot end early.
    /// </summary>
    [Test]
    public void QuoteIdentifier_EscapesEmbeddedClosingBracket()
    {
        //Arrange
        string hostile = "Users]; DROP TABLE Users; --";

        //Act
        string quoted = SqlStatementBuilder.QuoteIdentifier(hostile);

        //Assert
        Assert.That(quoted, Is.EqualTo("[Users]]; DROP TABLE Users; --]"));
    }

    /// <summary>
    /// A missing identifier is rejected.
    /// </summary>
    /// <param name="identifier">The identifier under test.</param>
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void QuoteIdentifier_RejectsEmptyIdentifier(string? identifier)
    {
        //Arrange

        //Act
        Action action = () => SqlStatementBuilder.QuoteIdentifier(identifier);

        //Assert
        Assert.Throws<ArgumentException>(action);
    }

    /// <summary>
    /// Schema and object are quoted separately and joined with a dot.
    /// </summary>
    [Test]
    public void QuoteObjectName_QuotesBothParts()
    {
        //Arrange

        //Act
        string quoted = SqlStatementBuilder.QuoteObjectName("stage", "AD]User");

        //Assert
        Assert.That(quoted, Is.EqualTo("[stage].[AD]]User]"));
    }

    /// <summary>
    /// The staging table is named after the synchronization, with punctuation replaced.
    /// </summary>
    [Test]
    public void BuildTempTableName_SanitisesObjectNamespace()
    {
        //Arrange

        //Act
        string name = SqlStatementBuilder.BuildTempTableName("ActiveDirectory.Users-DELTA");

        //Assert
        Assert.That(name, Is.EqualTo("#S1_ActiveDirectory_Users_DELTA"));
    }

    /// <summary>
    /// An empty synchronization name still yields a valid staging table name.
    /// </summary>
    /// <param name="objectNamespace">The synchronization name under test.</param>
    [TestCase(null)]
    [TestCase("")]
    [TestCase("  ")]
    public void BuildTempTableName_EmptyInput_FallsBackToDefault(string? objectNamespace)
    {
        //Arrange

        //Act
        string name = SqlStatementBuilder.BuildTempTableName(objectNamespace);

        //Assert
        Assert.That(name, Is.EqualTo("#S1_Sync"));
    }

    /// <summary>
    /// A long synchronization name is cut to the maximum staging table name length.
    /// </summary>
    [Test]
    public void BuildTempTableName_LongInput_IsTruncated()
    {
        //Arrange
        string longName = new string('a', 300);

        //Act
        string name = SqlStatementBuilder.BuildTempTableName(longName);

        //Assert
        Assert.That(name, Has.Length.EqualTo(SqlStatementBuilder.MaxTempTableNameLength));
    }

    /// <summary>
    /// Every staged column is nullable and carries the target's type and collation, and the
    /// deletion flag follows.
    /// </summary>
    [Test]
    public void BuildCreateTempTable_MirrorsTypesAndCollations()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            Column("Id", "UNIQUEIDENTIFIER"),
            Column("Na]me", "NVARCHAR", "NVARCHAR(50)", "Latin1_General_100_CS_AS")
        };

        //Act
        string sql = SqlStatementBuilder.BuildCreateTempTable("#S1_Users", columns);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.StartWith("CREATE TABLE [#S1_Users] ( [Id] UNIQUEIDENTIFIER NULL,"));
            Assert.That(Flat(sql), Does.Contain("[Id] UNIQUEIDENTIFIER NULL,"));
            Assert.That(Flat(sql), Does.Contain("[Na]]me] NVARCHAR(50) COLLATE Latin1_General_100_CS_AS NULL,"));
            Assert.That(Flat(sql), Does.EndWith("[__S1Deleted] BIT NOT NULL );"));
            Assert.That(Flat(sql), Does.Not.Contain("__S1Sequence"));
        });
    }

    /// <summary>
    /// A staging table without columns is rejected.
    /// </summary>
    [Test]
    public void BuildCreateTempTable_NoColumns_Throws()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>();

        //Act
        Action action = () => SqlStatementBuilder.BuildCreateTempTable("#S1_Users", columns);

        //Assert
        Assert.Throws<ArgumentException>(action);
    }

    /// <summary>
    /// The match condition compares the bare key columns of target and source, with no function
    /// or conversion applied to either side.
    /// </summary>
    [Test]
    public void BuildMerge_MatchConditionUsesBareKeyColumns()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            Column("TenantId", "INT"),
            Column("Name", "NVARCHAR", "NVARCHAR(50)"),
            Column("Mail", "NVARCHAR", "NVARCHAR(320)")
        };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "TenantId", "Name" }, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.StartWith("MERGE INTO [dbo].[Users] DST USING [#S1_Users] SRC ON"));
            Assert.That(Flat(sql), Does.Contain("ON (DST.[TenantId] = SRC.[TenantId] AND DST.[Name] = SRC.[Name])"));
            Assert.That(Flat(sql), Does.Not.Contain("WITH ("));
        });
    }

    /// <summary>
    /// The source is the staging table as it is, and the plan compiled for the first batch is
    /// kept for the following ones only when asked to.
    /// </summary>
    /// <param name="keepPlan">Whether the plan is kept for the run.</param>
    [TestCase(true)]
    [TestCase(false)]
    public void BuildMerge_ReadsStagingTableAndKeepsItsPlanOnRequest(bool keepPlan)
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT"), Column("Name", "NVARCHAR") };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, null, keepPlan);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.Contain("USING [#S1_Users] SRC ON"));
            Assert.That(Flat(sql), Does.Not.Contain("ROW_NUMBER"));
            Assert.That(Flat(sql).EndsWith("VALUES (SRC.[Id], SRC.[Name]) OPTION (KEEPFIXED PLAN);"), Is.EqualTo(keepPlan));
            Assert.That(Flat(sql).EndsWith("VALUES (SRC.[Id], SRC.[Name]);"), Is.EqualTo(!keepPlan));
        });
    }

    /// <summary>
    /// Without a soft-delete column a staged deletion deletes, and an update needs a difference.
    /// </summary>
    [Test]
    public void BuildMerge_HardDelete_DeletesAndUpdatesOnlyChangedRows()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            Column("Id", "INT"),
            Column("Name", "NVARCHAR"),
            Column("Age", "INT")
        };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.Contain("WHEN MATCHED AND (SRC.[__S1Deleted] = 1) THEN DELETE WHEN MATCHED AND (EXISTS ("));
            Assert.That(Flat(sql), Does.Contain(
                "(EXISTS (SELECT CAST(SRC.[Name] AS VARBINARY(MAX)), SRC.[Age] " +
                "EXCEPT SELECT CAST(DST.[Name] AS VARBINARY(MAX)), DST.[Age])) THEN UPDATE SET DST.[Name] = SRC.[Name], DST.[Age] = SRC.[Age] WHEN NOT"));
            Assert.That(Flat(sql), Does.EndWith("VALUES (SRC.[Id], SRC.[Name], SRC.[Age]);"));
            Assert.That(Flat(sql), Does.Not.Contain("DST.[Id] = SRC.[Id],"));
            Assert.That(Flat(sql), Does.Contain("WHEN NOT MATCHED BY TARGET AND (SRC.[__S1Deleted] = 0) THEN INSERT ([Id], [Name], [Age]) VALUES"));
            Assert.That(Flat(sql), Does.Contain("INSERT ([Id], [Name], [Age])"));
        });
    }

    /// <summary>
    /// With a soft-delete column a staged deletion stamps the column and keeps the other columns.
    /// </summary>
    [Test]
    public void BuildMerge_SoftDelete_StampsColumnAndNeverDeletes()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT"), Column("Name", "NVARCHAR") };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, "UsersDeleted");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.Not.Contain("DELETE"));
            Assert.That(Flat(sql), Does.Contain("(SRC.[__S1Deleted] = 1 AND DST.[UsersDeleted] IS NULL)"));
            Assert.That(Flat(sql), Does.Contain("OR (SRC.[__S1Deleted] = 0 AND (DST.[UsersDeleted] IS NOT NULL OR EXISTS ("));
            Assert.That(Flat(sql), Does.Contain(
                "DST.[Name] = CASE WHEN SRC.[__S1Deleted] = 1 THEN DST.[Name] ELSE SRC.[Name] END"));
            Assert.That(Flat(sql), Does.Contain(
                "DST.[UsersDeleted] = CASE WHEN SRC.[__S1Deleted] = 1 THEN SYSUTCDATETIME() ELSE NULL END"));
            Assert.That(Flat(sql), Does.Contain("INSERT ([Id], [Name])"));
        });
    }

    /// <summary>
    /// The statement never acts on target rows that are absent from the staged batch.
    /// </summary>
    /// <param name="softDeleteColumn">The soft-delete column, or <c>null</c> for physical deletion.</param>
    [TestCase(null)]
    [TestCase("Deleted")]
    public void BuildMerge_NeverEmitsNotMatchedBySource(string? softDeleteColumn)
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT"), Column("Name", "NVARCHAR") };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, softDeleteColumn);

        //Assert
        Assert.That(Flat(sql), Does.Not.Contain("NOT MATCHED BY SOURCE"));
    }

    /// <summary>
    /// A table consisting of key columns only has nothing to update.
    /// </summary>
    [Test]
    public void BuildMerge_KeyOnlyTable_OmitsUpdateClause()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("GroupId", "INT"), Column("MemberId", "INT") };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Members]", "#S1_Members", columns, new List<string> { "GroupId", "MemberId" }, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.Not.Contain("UPDATE SET"));
            Assert.That(Flat(sql), Does.Not.Contain("EXCEPT"));
            Assert.That(Flat(sql), Does.Contain("INSERT ([GroupId], [MemberId])"));
        });
    }

    /// <summary>
    /// Types that cannot be compared directly are compared through a binary conversion.
    /// </summary>
    /// <param name="baseType">The system type of the compared column.</param>
    /// <param name="expected">The expression expected for the source side.</param>
    [TestCase("XML", "CAST(CAST(SRC.[Data] AS NVARCHAR(MAX)) AS VARBINARY(MAX))")]
    [TestCase("NTEXT", "CAST(CAST(SRC.[Data] AS NVARCHAR(MAX)) AS VARBINARY(MAX))")]
    [TestCase("TEXT", "CAST(CAST(SRC.[Data] AS VARCHAR(MAX)) AS VARBINARY(MAX))")]
    [TestCase("IMAGE", "CAST(SRC.[Data] AS VARBINARY(MAX))")]
    [TestCase("VARCHAR", "CAST(SRC.[Data] AS VARBINARY(MAX))")]
    [TestCase("DATETIME2", "SELECT SRC.[Data] EXCEPT")]
    public void BuildMerge_ChangeDetection_ConvertsByType(string baseType, string expected)
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT"), Column("Data", baseType) };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, null);

        //Assert
        Assert.That(Flat(sql), Does.Contain(expected));
    }

    /// <summary>
    /// A character column of a fixed length is compared as a binary value of its byte length.
    /// </summary>
    /// <param name="baseType">The system type of the compared column.</param>
    /// <param name="maxLength">The byte length the catalog reports; -1 for MAX.</param>
    /// <param name="expected">The expression expected for the source side.</param>
    [TestCase("VARCHAR", (short)256, "CAST(SRC.[Data] AS VARBINARY(256))")]
    [TestCase("NVARCHAR", (short)640, "CAST(SRC.[Data] AS VARBINARY(640))")]
    [TestCase("CHAR", (short)10, "CAST(SRC.[Data] AS VARBINARY(10))")]
    [TestCase("NVARCHAR", (short)-1, "CAST(SRC.[Data] AS VARBINARY(MAX))")]
    public void BuildMerge_ChangeDetection_SizesBinaryByColumnLength(string baseType, short maxLength, string expected)
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            Column("Id", "INT"),
            new TargetColumn("Data", baseType, baseType, null, maxLength)
        };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, null);

        //Assert
        Assert.That(Flat(sql), Does.Contain(expected));
    }

    /// <summary>
    /// A hostile column name is quoted wherever it appears.
    /// </summary>
    [Test]
    public void BuildMerge_HostileColumnName_IsEscapedEverywhere()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT"), Column("x]; DROP TABLE t; --", "INT") };

        //Act
        string sql = SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string> { "Id" }, null);

        //Assert
        Assert.That(sql.Replace("[x]]; DROP TABLE t; --]", string.Empty), Does.Not.Contain("DROP TABLE"));
    }

    /// <summary>
    /// A merge without primary keys or without columns is rejected.
    /// </summary>
    [Test]
    public void BuildMerge_MissingKeysOrColumns_Throws()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn> { Column("Id", "INT") };

        //Act
        Action noKeys = () => SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", columns, new List<string>(), null);
        Action noColumns = () => SqlStatementBuilder.BuildMerge(
            "[dbo].[Users]", "#S1_Users", new List<TargetColumn>(), new List<string> { "Id" }, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentException>(noKeys);
            Assert.Throws<ArgumentException>(noColumns);
        });
    }

    /// <summary>
    /// The catalog queries take the table as a parameter and leave out columns that cannot be written.
    /// </summary>
    [Test]
    public void CatalogQueries_AreParameterisedAndFilterUnwritableColumns()
    {
        //Arrange

        //Act
        string schema = SqlStatementBuilder.BuildTargetSchemaQuery();
        string indexes = SqlStatementBuilder.BuildUniqueIndexQuery();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(schema), Does.Contain("OBJECT_ID(@TableName)"));
            Assert.That(Flat(schema), Does.Contain("TYPE_NAME(COL.[system_type_id])"));
            Assert.That(Flat(schema), Does.Contain("COL.[collation_name]"));
            Assert.That(Flat(schema), Does.Contain("COL.[is_computed] = 0"));
            Assert.That(Flat(schema), Does.Contain("COL.[is_identity] = 0"));
            Assert.That(Flat(schema), Does.Contain("COL.[generated_always_type] = 0"));
            Assert.That(Flat(schema), Does.Contain("<> 'timestamp'"));
            Assert.That(Flat(indexes), Does.Contain("OBJECT_ID(@TableName)"));
            Assert.That(Flat(indexes), Does.Contain("IDX.[is_unique] = 1"));
        });
    }

    /// <summary>
    /// Type declarations are rendered from catalog metadata.
    /// </summary>
    /// <param name="typeName">The system type name.</param>
    /// <param name="maxLength">The length in bytes.</param>
    /// <param name="precision">The numeric precision.</param>
    /// <param name="scale">The numeric or temporal scale.</param>
    /// <param name="expected">The expected declaration.</param>
    [TestCase("int", (short)4, (byte)10, (byte)0, "INT")]
    [TestCase("uniqueidentifier", (short)16, (byte)0, (byte)0, "UNIQUEIDENTIFIER")]
    [TestCase("nvarchar", (short)510, (byte)0, (byte)0, "NVARCHAR(255)")]
    [TestCase("nvarchar", (short)-1, (byte)0, (byte)0, "NVARCHAR(MAX)")]
    [TestCase("varchar", (short)40, (byte)0, (byte)0, "VARCHAR(40)")]
    [TestCase("varbinary", (short)-1, (byte)0, (byte)0, "VARBINARY(MAX)")]
    [TestCase("decimal", (short)9, (byte)18, (byte)4, "DECIMAL(18,4)")]
    [TestCase("datetime2", (short)8, (byte)27, (byte)7, "DATETIME2(7)")]
    [TestCase("float", (short)8, (byte)53, (byte)0, "FLOAT(53)")]
    public void RenderSqlType_RendersDeclaration(string typeName, short maxLength, byte precision, byte scale, string expected)
    {
        //Arrange

        //Act
        string declaration = SqlStatementBuilder.RenderSqlType(typeName, maxLength, precision, scale);

        //Assert
        Assert.That(declaration, Is.EqualTo(expected));
    }

    /// <summary>
    /// A missing type name is rejected.
    /// </summary>
    /// <param name="typeName">The type name under test.</param>
    [TestCase(null)]
    [TestCase("")]
    public void RenderSqlType_MissingTypeName_Throws(string? typeName)
    {
        //Arrange

        //Act
        Action action = () => SqlStatementBuilder.RenderSqlType(typeName!, 0, 0, 0);

        //Assert
        Assert.Throws<ArgumentException>(action);
    }

    /// <summary>
    /// A suffix survives the truncation of a long synchronization name.
    /// </summary>
    [Test]
    public void BuildTempTableName_LongInputWithSuffix_KeepsSuffix()
    {
        //Arrange
        string longName = new string('a', 300);

        //Act
        string name = SqlStatementBuilder.BuildTempTableName(longName, SqlStatementBuilder.KeyTableSuffix);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(name, Has.Length.EqualTo(SqlStatementBuilder.MaxTempTableNameLength));
            Assert.That(name, Does.EndWith("_K"));
        });
    }

    /// <summary>
    /// The key table is clustered on its keys when they can be indexed and is a heap otherwise.
    /// </summary>
    /// <param name="maxLength">The byte length of the character key column.</param>
    /// <param name="indexed">Whether a clustered primary key is expected.</param>
    [TestCase((short)200, true)]
    [TestCase((short)2000, false)]
    [TestCase((short)-1, false)]
    public void BuildCreateKeyTable_IndexesKeysWhenPossible(short maxLength, bool indexed)
    {
        //Arrange
        List<TargetColumn> keys = new List<TargetColumn>
        {
            new TargetColumn("Tenant", "INT", "INT", null, 4),
            new TargetColumn("Login", "NVARCHAR", "NVARCHAR(100)", "Latin1_General_100_CS_AS", maxLength)
        };

        //Act
        string sql = Flat(SqlStatementBuilder.BuildCreateKeyTable("#S1_Users_K", keys));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(sql, Does.Contain("[Tenant] INT NOT NULL, [Login] NVARCHAR(100) COLLATE Latin1_General_100_CS_AS NOT NULL"));
            Assert.That(
                sql.Contains("PRIMARY KEY CLUSTERED ([Tenant], [Login]) WITH (IGNORE_DUP_KEY = ON)"),
                Is.EqualTo(indexed));
        });
    }

    /// <summary>
    /// Only keys whose staged row is not a deletion are recorded as seen.
    /// </summary>
    [Test]
    public void BuildInsertKeys_RecordsNonDeletedKeys()
    {
        //Arrange

        //Act
        string sql = Flat(SqlStatementBuilder.BuildInsertKeys("#S1_Users_K", "#S1_Users", new List<string> { "Id" }));

        //Assert
        Assert.That(sql, Is.EqualTo("INSERT INTO [#S1_Users_K] ([Id]) SELECT [Id] FROM [#S1_Users] WHERE [__S1Deleted] = 0;"));
    }

    /// <summary>
    /// A constraint compares the bare target column with the value converted to the column's type.
    /// </summary>
    [Test]
    public void BuildConstraint_ConvertsTheValueNotTheColumn()
    {
        //Arrange
        TargetColumn column = new TargetColumn("Tenant", "INT", "INT", null, 4);

        //Act
        string withValue = SqlStatementBuilder.BuildConstraint(column, "@C0");
        string withNull = SqlStatementBuilder.BuildConstraint(column, null);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(withValue, Is.EqualTo("DST.[Tenant] = CAST(@C0 AS INT)"));
            Assert.That(withNull, Is.EqualTo("DST.[Tenant] IS NULL"));
        });
    }

    /// <summary>
    /// The reconciliation statements act within the given scope and match on the bare key columns.
    /// </summary>
    /// <param name="softDeleteColumn">The soft-delete column, or <c>null</c> for physical deletion.</param>
    [TestCase(null)]
    [TestCase("Gone")]
    public void ReconciliationStatements_StayInScopeAndMatchOnKeys(string? softDeleteColumn)
    {
        //Arrange
        List<string> keys = new List<string> { "Tenant", "Id" };
        List<string> scope = new List<string> { "DST.[Tenant] = CAST(@C0 AS INT)" };

        //Act
        string count = Flat(SqlStatementBuilder.BuildReconciliationCount("[dbo].[T]", "#K", keys, scope));
        string unscoped = Flat(SqlStatementBuilder.BuildReconciliationCount("[dbo].[T]", "#K", keys, new List<string>()));
        string collect = Flat(SqlStatementBuilder.BuildCollectCandidates("[dbo].[T]", "#K", "#X", keys, scope));
        string apply = Flat(SqlStatementBuilder.BuildApplyCandidates("[dbo].[T]", "#X", keys, softDeleteColumn));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(count, Does.Contain("ON (DST.[Tenant] = SRC.[Tenant] AND DST.[Id] = SRC.[Id]) WHERE DST.[Tenant] = CAST(@C0 AS INT);"));
            Assert.That(unscoped, Does.EndWith("WHERE 1 = 1;"));
            Assert.That(collect, Does.StartWith("INSERT INTO [#X] ([Tenant], [Id]) SELECT DST.[Tenant], DST.[Id] FROM [dbo].[T] DST WHERE DST.[Tenant] = CAST(@C0 AS INT) AND NOT EXISTS ("));
            Assert.That(apply, Does.Contain("JOIN [#X] SRC ON (DST.[Tenant] = SRC.[Tenant] AND DST.[Id] = SRC.[Id]) WHERE SRC.[__S1Sequence] BETWEEN @From AND @To"));
            Assert.That(apply, softDeleteColumn is null
                ? Does.StartWith("DELETE DST FROM [dbo].[T] DST")
                : Does.StartWith("UPDATE DST SET DST.[Gone] = SYSUTCDATETIME() FROM [dbo].[T] DST").And.EndWith("AND DST.[Gone] IS NULL;"));
        });
    }

    /// <summary>
    /// The truncate and drop statements quote the staging table name.
    /// </summary>
    [Test]
    public void BuildTruncateAndDrop_QuoteTableName()
    {
        //Arrange

        //Act
        string truncate = SqlStatementBuilder.BuildTruncate("#S1_Users");
        string drop = SqlStatementBuilder.BuildDropTempTableIfExists("#S1_Us'ers");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(truncate), Is.EqualTo("TRUNCATE TABLE [#S1_Users];"));
            Assert.That(Flat(drop), Is.EqualTo(
                "IF OBJECT_ID(N'tempdb..#S1_Us''ers') IS NOT NULL DROP TABLE [#S1_Us'ers];"));
        });
    }

    /// <summary>
    /// Only character and binary columns of a declared length can hold too little.
    /// </summary>
    /// <param name="baseType">The system type.</param>
    /// <param name="maxLength">The length in bytes; -1 for MAX.</param>
    /// <param name="expected">Whether a value can be longer than the column.</param>
    /// <param name="unbounded">The declaration the column is staged with when its values are cut.</param>
    [TestCase("VARCHAR", 5, true, "VARCHAR(MAX)")]
    [TestCase("CHAR", 5, true, "VARCHAR(MAX)")]
    [TestCase("NVARCHAR", 10, true, "NVARCHAR(MAX)")]
    [TestCase("NCHAR", 10, true, "NVARCHAR(MAX)")]
    [TestCase("VARBINARY", 2, true, "VARBINARY(MAX)")]
    [TestCase("BINARY", 2, true, "VARBINARY(MAX)")]
    [TestCase("NVARCHAR", -1, false, "NVARCHAR(MAX)")]
    [TestCase("INT", 4, false, "INT")]
    [TestCase("DECIMAL", 9, false, "DECIMAL")]
    [TestCase("TEXT", 16, false, "TEXT")]
    public void TargetColumn_LengthBound_OnlyForCharacterAndBinaryOfADeclaredLength(
        string baseType, int maxLength, bool expected, string unbounded)
    {
        //Arrange
        string declaration = maxLength < 0 ? baseType + "(MAX)" : baseType;
        TargetColumn column = new TargetColumn("Value", baseType, declaration, null, (short)maxLength);

        //Act
        bool bound = column.IsLengthBound;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(bound, Is.EqualTo(expected));
            Assert.That(column.UnboundedDeclaration, Is.EqualTo(unbounded));
        });
    }

    /// <summary>
    /// A column whose values are cut is staged without a length limit, keeping its collation;
    /// every other column keeps its declaration.
    /// </summary>
    [Test]
    public void BuildCreateTempTable_Unbounded_StagesThoseColumnsAsMax()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            new TargetColumn("Code", "VARCHAR", "VARCHAR(3)", null, 3),
            new TargetColumn("Name", "NVARCHAR", "NVARCHAR(5)", "Latin1_General_100_CI_AS", 10)
        };
        HashSet<string> unbounded = new HashSet<string> { "Name" };

        //Act
        string sql = SqlStatementBuilder.BuildCreateTempTable("#S1_Users", columns, unbounded);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Flat(sql), Does.Contain("[Code] VARCHAR(3) NULL,"));
            Assert.That(Flat(sql), Does.Contain("[Name] NVARCHAR(MAX) COLLATE Latin1_General_100_CI_AS NULL,"));
        });
    }

    /// <summary>
    /// A column whose values are cut is read as its target declaration wherever the merge uses
    /// it: the insert, the update and the change detection.
    /// </summary>
    /// <param name="softDeleteColumn">The soft-delete column, or null for physical deletes.</param>
    [TestCase(null)]
    [TestCase("Deleted")]
    public void BuildMerge_Truncated_CastsTheStagedValueEverywhere(string? softDeleteColumn)
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            new TargetColumn("Id", "INT", "INT", null, 4),
            new TargetColumn("Name", "VARCHAR", "VARCHAR(5)", null, 5)
        };
        HashSet<string> truncated = new HashSet<string> { "Name" };

        //Act
        string sql = Flat(SqlStatementBuilder.BuildMerge("[dbo].[Users]", "#S1_Users", columns, ["Id"], softDeleteColumn, false, truncated));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(sql, Does.Contain("VALUES (SRC.[Id], CAST(SRC.[Name] AS VARCHAR(5)))"));
            Assert.That(sql, Does.Contain("CAST(CAST(SRC.[Name] AS VARCHAR(5)) AS VARBINARY(5))"));
            Assert.That(sql, softDeleteColumn is null
                ? Does.Contain("DST.[Name] = CAST(SRC.[Name] AS VARCHAR(5))")
                : Does.Contain("ELSE CAST(SRC.[Name] AS VARCHAR(5)) END"));
            Assert.That(sql, Does.Not.Contain("SRC.[Id] AS"));
        });
    }

    /// <summary>
    /// A primary key is never cut: two keys cut to the same value would become one row.
    /// </summary>
    [Test]
    public void BuildMerge_TruncatedKey_Throws()
    {
        //Arrange
        List<TargetColumn> columns = new List<TargetColumn>
        {
            new TargetColumn("Code", "VARCHAR", "VARCHAR(3)", null, 3),
            new TargetColumn("Name", "VARCHAR", "VARCHAR(5)", null, 5)
        };
        HashSet<string> truncated = new HashSet<string> { "Code" };

        //Act
        Action action = () => SqlStatementBuilder.BuildMerge("[dbo].[Users]", "#S1_Users", columns, ["Code"], null, false, truncated);

        //Assert
        Assert.That(action, Throws.ArgumentException);
    }

    /// <summary>
    /// The count compares lengths without trailing blanks for text and by bytes for binary
    /// data, and leaves staged deletions out.
    /// </summary>
    [Test]
    public void BuildTruncationCount_TextAndBinary_ComparesWhatIsLost()
    {
        //Arrange
        List<TargetColumn> truncated = new List<TargetColumn>
        {
            new TargetColumn("Name", "VARCHAR", "VARCHAR(5)", null, 5),
            new TargetColumn("Data", "VARBINARY", "VARBINARY(2)", null, 2)
        };

        //Act
        string sql = Flat(SqlStatementBuilder.BuildTruncationCount("#S1_Users", truncated));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(sql, Does.Contain("SUM(CASE WHEN LEN(SRC.[Name]) > LEN(CAST(SRC.[Name] AS VARCHAR(5))) THEN 1 ELSE 0 END)"));
            Assert.That(sql, Does.Contain("SUM(CASE WHEN DATALENGTH(SRC.[Data]) > DATALENGTH(CAST(SRC.[Data] AS VARBINARY(2))) THEN 1 ELSE 0 END)"));
            Assert.That(sql, Does.EndWith("WHERE SRC.[__S1Deleted] = 0;"));
        });
    }

    #endregion
}
