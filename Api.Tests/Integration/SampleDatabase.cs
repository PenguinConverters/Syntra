namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// The objects of the database the integration fixture runs against: one of every kind the API
/// exposes.
/// </summary>
internal static class SampleDatabase
{
    #region Fields

    /// <summary>
    /// The batches that create the objects, in order.
    /// </summary>
    public static readonly string[] Batches =
    [
        """
        CREATE TABLE dbo.S1Sample
        (
            S1SampleId VARCHAR(36) NOT NULL PRIMARY KEY,
            Name NVARCHAR(100) NOT NULL,
            Category VARCHAR(20) NULL,
            Amount DECIMAL(9, 2) NOT NULL,
            Created DATETIME2(3) NOT NULL,
            Active BIT NOT NULL,
            S1SampleRowVersion ROWVERSION NOT NULL
        );
        """,
        """
        WITH Numbers As
        (
            SELECT TOP (250)
                ROW_NUMBER() OVER (ORDER By (SELECT NULL)) As N
            FROM
                sys.all_objects
        )
        INSERT INTO
            dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
        SELECT
            '00000000-0000-0000-0000-' + RIGHT('000000000000' + CAST(N As VARCHAR(12)), 12),
            N'Item ' + RIGHT('000' + CAST(N As VARCHAR(3)), 3),
            CASE WHEN N % 5 = 0 THEN NULL ELSE CHAR(65 + N % 3) END,
            N * 1.5,
            DATEADD(MINUTE, N, CAST('2026-01-01' As DATETIME2(3))),
            N % 2
        FROM
            Numbers;
        """,
        """
        EXEC sys.sp_addextendedproperty
            @name = N'MS_Description', @value = N'Sample rows.',
            @level0type = N'SCHEMA', @level0name = N'dbo',
            @level1type = N'TABLE', @level1name = N'S1Sample';
        """,
        """
        CREATE VIEW dbo.VA_S1Sample
        As
            SELECT
                *,
                S1SampleRowVersion As [RowVersion]
            FROM
                dbo.S1Sample
            WHERE
                Active = 1;
        """,
        """
        CREATE VIEW dbo.VW_S1SampleSummary
        As
            SELECT
                Category,
                COUNT(*) As Items,
                SUM(Amount) As Total
            FROM
                dbo.S1Sample
            GROUP By
                Category;
        """,
        """
        CREATE VIEW dbo.VW_S1Session
        As
            SELECT
                SUSER_SNAME() As [Login],
                APP_NAME() As [Program],
                CAST(SESSION_CONTEXT(N'Leak') As NVARCHAR(50)) As [Leak],
                @@TRANCOUNT As [OpenTransactions];
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Session_Leak_UPDATE
        As
        BEGIN
            SET NOCOUNT ON;

            EXEC sys.sp_set_session_context @key = N'Leak', @value = N'left behind';

            BEGIN TRANSACTION;

            UPDATE dbo.S1Sample SET Name = N'uncommitted' WHERE S1SampleId = '00000000-0000-0000-0000-000000000001';

            THROW 50400, 'Failed with a transaction open.', 1;
        END
        """,
        """
        CREATE VIEW dbo.VW_S1Large
        As
            SELECT
                ROW_NUMBER() OVER (ORDER By SMP.S1SampleId, MUL.N) As Id,
                REPLICATE(CAST('x' As VARCHAR(8000)), 8000) As Filler
            FROM
                dbo.S1Sample SMP
            CROSS JOIN
                (VALUES (1), (2), (3), (4), (5), (6)) MUL (N);
        """,
        """
        EXEC sys.sp_addextendedproperty
            @name = N'Syntra.Key', @value = N'Id',
            @level0type = N'SCHEMA', @level0name = N'dbo',
            @level1type = N'VIEW', @level1name = N'VW_S1Large';
        """,
        """
        CREATE VIEW dbo.VW_S1Broken
        As
            SELECT
                S1SampleId As S1BrokenId,
                REPLICATE(CAST('y' As VARCHAR(500)), 500) As Filler,
                1000 / (200 - CAST(RIGHT(S1SampleId, 3) As INT)) As Quotient
            FROM
                dbo.S1Sample;
        """,
        """
        CREATE FUNCTION dbo.FN_S1Sample_ByCategory
        (
            @Category VARCHAR(20) = 'A',
            @MinAmount DECIMAL(9, 2) = 0
        )
        RETURNS TABLE
        As
        RETURN
            SELECT
                S1SampleId,
                Name,
                Category,
                Amount,
                [Link=>Open=>.Method] = 'GET',
                [Link=>Open=>.Parameter=>@S1SampleId] = S1SampleId,
                [Odd Name] = Name
            FROM
                dbo.S1Sample
            WHERE
                Category = @Category
            AND
                Amount >= @MinAmount;
        """,
        """
        EXEC sys.sp_addextendedproperty
            @name = N'Syntra.Key', @value = N'S1SampleId',
            @level0type = N'SCHEMA', @level0name = N'dbo',
            @level1type = N'FUNCTION', @level1name = N'FN_S1Sample_ByCategory';
        """,
        """
        CREATE FUNCTION dbo.FN_S1Sample_Slow ()
        RETURNS @Result TABLE (S1SampleId VARCHAR(36) NOT NULL)
        As
        BEGIN
            INSERT INTO @Result SELECT S1SampleId FROM dbo.S1Sample;
            RETURN;
        END
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Sample_CREATE
            @S1SampleId VARCHAR(36),
            @Name NVARCHAR(100),
            @Amount DECIMAL(9, 2) = 0,
            @Total INT = NULL OUTPUT
        As
        BEGIN
            SET NOCOUNT ON;

            INSERT INTO
                dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
            VALUES
                (@S1SampleId, @Name, NULL, @Amount, SYSUTCDATETIME(), 0);

            SELECT @Total = COUNT(*) FROM dbo.S1Sample;

            SELECT
                S1SampleId,
                Name
            FROM
                dbo.S1Sample
            WHERE
                S1SampleId = @S1SampleId;

            RETURN 7;
        END
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Sample_UPDATE
            @S1SampleId VARCHAR(36),
            @Name NVARCHAR(100)
        As
        BEGIN
            SET NOCOUNT ON;

            UPDATE dbo.S1Sample SET Name = @Name WHERE S1SampleId = @S1SampleId;

            IF @@ROWCOUNT = 0
                THROW 50404, 'No such sample.', 1;
        END
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Sample_DELETE
            @S1SampleId VARCHAR(36)
        As
        BEGIN
            SET NOCOUNT ON;

            DELETE FROM dbo.S1Sample WHERE S1SampleId = @S1SampleId;
        END
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Sample_Fail_UPDATE
        As
        BEGIN
            SET NOCOUNT ON;

            SELECT 1 As One;

            THROW 50409, 'Raised after a result.', 1;
        END
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Sample_Declared
        As
        BEGIN
            SET NOCOUNT ON;

            SELECT 1 As Done;
        END
        """,
        """
        EXEC sys.sp_addextendedproperty
            @name = N'Syntra.Method', @value = N'PUT',
            @level0type = N'SCHEMA', @level0name = N'dbo',
            @level1type = N'PROCEDURE', @level1name = N'SP_S1Sample_Declared';
        """,
        """
        CREATE PROCEDURE dbo.SP_S1Error_UPDATE
            @Kind VARCHAR(20)
        As
        BEGIN
            SET NOCOUNT ON;

            DECLARE @Checked TABLE (Positive INT NOT NULL CHECK (Positive > 0));

            IF @Kind = 'duplicate'
                INSERT INTO dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
                VALUES ('00000000-0000-0000-0000-000000000001', N'Again', NULL, 1, SYSUTCDATETIME(), 0);

            IF @Kind = 'required'
                INSERT INTO dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
                VALUES (CAST(NEWID() As VARCHAR(36)), NULL, NULL, 1, SYSUTCDATETIME(), 0);

            IF @Kind = 'toolong'
                INSERT INTO dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
                VALUES (CAST(NEWID() As VARCHAR(36)), N'Long', REPLICATE('x', 50), 1, SYSUTCDATETIME(), 0);

            IF @Kind = 'constraint'
                INSERT INTO @Checked (Positive) VALUES (0);

            IF @Kind = 'convert'
                SELECT CAST('not a number' As INT) As Converted;

            IF @Kind = 'range'
                SELECT CAST(99999999999 As INT) As Converted;

            IF @Kind = 'divide'
                SELECT 1 / (LEN(@Kind) - 6) As Quotient;

            IF @Kind = 'severe'
                RAISERROR('Secret detail of a severe failure.', 17, 1);

            IF @Kind = 'business'
                THROW 50422, 'The amount has to be positive.', 1;

            IF @Kind = 'mixed'
            BEGIN
                RAISERROR('The request cannot be decided twice.', 16, 1);

                INSERT INTO dbo.S1Sample (S1SampleId, Name, Category, Amount, Created, Active)
                VALUES ('00000000-0000-0000-0000-000000000001', N'Again', NULL, 1, SYSUTCDATETIME(), 0);
            END
        END
        """
    ];

    #endregion
}
