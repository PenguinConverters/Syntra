-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.05
-- Project:				Syntra
-- Description:			Fills the synchronized Active Directory tables of a test or demo database with
--						dummy history: rows that were removed from the directory, {Table}Deleted set,
--						more of them than there are live rows, so that leavers, joiners and trends
--						have something to show. Never run it against a production database.
--						Each dummy row is a copy of a live row of the same table with a new
--						objectGUID, a new SID and a suffix ~{n} on its names and the first part of its
--						distinguished name, so it stays in the organizational unit of the original.
--						Its {Table}Deleted lies in the last @Months months, its {Table}Inserted up to
--						@MaxLifetimeDays days before. The memberships and the permissions of a copied
--						object are copied with it; a table that still has fewer dummy rows than
--						@Factor times its live rows gets more copies of its own rows.
--						Every dummy row carries @Marker in {Table}InsertedBy and {Table}UpdatedBy: a
--						run first removes the dummy rows of an earlier run, and @RemoveOnly = 1 only
--						removes them. Live rows are not changed, unless @BackdateLive = 1.
--						@BackdateLive = 1 moves the {Table}Inserted of the live rows of the first
--						synchronization of a table - all of them, in a database filled at once - to a
--						random time up to @MaxLifetimeDays before it, so that the history and the live
--						rows tell one story: accounts that existed before the dummy ones were removed,
--						and joiners in every month instead of all on one day. It cannot be undone, and
--						is meant for a database whose data is itself a test or a demo.
-- ========================================================
SET NOCOUNT ON
SET XACT_ABORT ON

DECLARE @Factor DECIMAL(5, 2) = 1.5
DECLARE @Months INT = 24
DECLARE @MaxLifetimeDays INT = 1460
DECLARE @Marker VARCHAR(200) = 'Syntra dummy history'
DECLARE @RemoveOnly BIT = 0
DECLARE @BackdateLive BIT = 0

IF @Factor <= 1 OR @Factor > 50
	THROW 50000, 'Factor must be more than 1 and at most 50: the history is to outnumber the live rows.', 1

DECLARE @Table TABLE
(
	[Ordinal] INT NOT NULL PRIMARY KEY,
	[TableName] SYSNAME NOT NULL,
	[Kind] VARCHAR(16) NOT NULL
)

INSERT INTO @Table ([Ordinal], [TableName], [Kind])
VALUES
	(1, 'ADOrganizationalUnit', 'object'),
	(2, 'ADUser', 'object'),
	(3, 'ADComputer', 'object'),
	(4, 'ADGroup', 'object'),
	(5, 'ADGroupManagedServiceAccount', 'object'),
	(6, 'ADForeignSecurityPrincipals', 'object'),
	(7, 'ADMember', 'member'),
	(8, 'ADPermission', 'reference'),
	(9, 'ADAllowedToDelegateTo', 'reference')

DELETE FROM @Table WHERE OBJECT_ID(CONCAT('[dbo].', QUOTENAME([TableName]))) Is NULL

DECLARE @Sql NVARCHAR(MAX)
DECLARE @Columns NVARCHAR(MAX)
DECLARE @Expressions NVARCHAR(MAX)
DECLARE @T SYSNAME
DECLARE @Kind VARCHAR(16)
DECLARE @Ordinal INT
DECLARE @Live INT
DECLARE @Missing INT

DECLARE @DistinguishedName NVARCHAR(MAX) = N'LEFT(ISNULL(STUFF(SRC.{c}, NULLIF(CHARINDEX('','', REPLACE(SRC.{c}, ''\,'', CHAR(1) + CHAR(1))), 0), 0, CLN.[Suffix]), CONCAT(SRC.{c}, CLN.[Suffix])), {len})'
DECLARE @Sid NVARCHAR(MAX) = N'IIF(SRC.{c} LIKE ''S-1-5-21-%'', LEFT(CONCAT(LEFT(SRC.{c}, LEN(SRC.{c}) - CHARINDEX(''-'', REVERSE(SRC.{c}))), ''-'', 100000000 + CLN.[N]), {len}), SRC.{c})'
DECLARE @Append NVARCHAR(MAX) = N'IIF(SRC.{c} Is NULL, NULL, LEFT(CONCAT(SRC.{c}, CLN.[Suffix]), {len}))'
DECLARE @Insert NVARCHAR(MAX) = N'IIF(SRC.{c} Is NULL, NULL, LEFT(CASE WHEN RIGHT(SRC.{c}, 1) = ''$'' THEN STUFF(SRC.{c}, LEN(SRC.{c}), 0, CLN.[Suffix]) WHEN CHARINDEX(''@'', SRC.{c}) > 0 THEN STUFF(SRC.{c}, CHARINDEX(''@'', SRC.{c}), 0, CLN.[Suffix]) ELSE CONCAT(SRC.{c}, CLN.[Suffix]) END, {len}))'

CREATE TABLE #Copy
(
	[Copy] INT NOT NULL PRIMARY KEY
)

INSERT INTO #Copy ([Copy])
SELECT TOP (60)
	ROW_NUMBER() OVER (ORDER BY (SELECT NULL))
FROM
	sys.all_objects

CREATE TABLE #Clone
(
	[N] INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
	[TableName] SYSNAME NOT NULL,
	[SourceId] UNIQUEIDENTIFIER NOT NULL,
	[SourceGUID] VARCHAR(36) NULL,
	[SourceHash] BINARY(32) NULL,
	[NewGUID] VARCHAR(36) NULL,
	[Suffix] VARCHAR(16) NULL,
	[Inserted] DATETIME2 NULL,
	[Deleted] DATETIME2 NOT NULL
)

BEGIN TRANSACTION

SELECT
	@Sql = STRING_AGG(CAST(CONCAT('DELETE FROM [dbo].', QUOTENAME([TableName]), ' WHERE ', QUOTENAME(CONCAT([TableName], 'InsertedBy')), ' = @Marker') As NVARCHAR(MAX)), CHAR(10))
FROM
	@Table

EXEC sp_executesql @Sql, N'@Marker VARCHAR(200)', @Marker

IF @RemoveOnly = 0
BEGIN
	SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Kind] = 'object')

	WHILE @Ordinal Is NOT NULL
	BEGIN
		SELECT @T = [TableName] FROM @Table WHERE [Ordinal] = @Ordinal

		SET @Sql = CONCAT(N'
			INSERT INTO #Clone ([TableName], [SourceId], [SourceGUID], [SourceHash], [NewGUID], [Deleted])
			SELECT
				@T,
				SRC.', QUOTENAME(CONCAT(@T, 'Id')), N',
				SRC.[objectGUID],
				HASHBYTES(''SHA2_256'', SRC.[distinguishedName]),
				LOWER(CONVERT(VARCHAR(36), NEWID())),
				DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (@Months * 43200)), SYSUTCDATETIME())
			FROM
				[dbo].', QUOTENAME(@T), N' SRC
			JOIN
				#Copy CPY
			ON
				CPY.[Copy] <= CEILING(@Factor)
			WHERE
				SRC.', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL
			AND
				(CPY.[Copy] <= FLOOR(@Factor) OR ABS(CHECKSUM(NEWID(), SRC.', QUOTENAME(CONCAT(@T, 'Id')), N', CPY.[Copy])) % 1000 < (@Factor - FLOOR(@Factor)) * 1000)')

		EXEC sp_executesql @Sql, N'@T SYSNAME, @Factor DECIMAL(5, 2), @Months INT', @T, @Factor, @Months

		SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Kind] = 'object' AND [Ordinal] > @Ordinal)
	END

	UPDATE #Clone SET [Suffix] = CONCAT('~', [N]), [Inserted] = DATEADD(DAY, -(30 + ABS(CHECKSUM(NEWID())) % @MaxLifetimeDays), [Deleted])

	CREATE INDEX [IX_Clone_SourceHash] ON #Clone ([SourceHash]) INCLUDE ([Suffix], [Inserted], [Deleted], [NewGUID])
	CREATE INDEX [IX_Clone_SourceGUID] ON #Clone ([SourceGUID]) INCLUDE ([Suffix], [Inserted], [Deleted], [NewGUID])

	SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Kind] <> 'object')

	WHILE @Ordinal Is NOT NULL
	BEGIN
		SELECT @T = [TableName], @Kind = [Kind] FROM @Table WHERE [Ordinal] = @Ordinal

		SET @Sql = CONCAT(N'
			INSERT INTO #Clone ([TableName], [SourceId], [NewGUID], [Suffix], [Inserted], [Deleted])
			SELECT
				@T,
				SRC.', QUOTENAME(CONCAT(@T, 'Id')), N',
				OBJ.[NewGUID],
				OBJ.[Suffix],
				OBJ.[Inserted],
				OBJ.[Deleted]
			FROM
				[dbo].', QUOTENAME(@T), N' SRC
			JOIN
				#Clone OBJ
			ON
				', IIF(@Kind = 'member', N'OBJ.[SourceHash] = HASHBYTES(''SHA2_256'', SRC.[memberDistinguishedName])', N'OBJ.[SourceGUID] = SRC.[objectGUID]'), N'
			WHERE
				SRC.', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL')

		EXEC sp_executesql @Sql, N'@T SYSNAME', @T

		SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Kind] <> 'object' AND [Ordinal] > @Ordinal)
	END

	SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table)

	WHILE @Ordinal Is NOT NULL
	BEGIN
		SELECT @T = [TableName] FROM @Table WHERE [Ordinal] = @Ordinal

		SET @Sql = CONCAT(N'SELECT @Live = COUNT(*) FROM [dbo].', QUOTENAME(@T), N' WHERE ', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL')
		EXEC sp_executesql @Sql, N'@Live INT OUTPUT', @Live OUTPUT

		SET @Missing = CEILING(@Live * @Factor) - (SELECT COUNT(*) FROM #Clone WHERE [TableName] = @T)

		IF @Live > 0 AND @Missing > 0
		BEGIN
			SET @Sql = CONCAT(N'
				INSERT INTO #Clone ([TableName], [SourceId], [NewGUID], [Deleted])
				SELECT TOP (@Missing)
					@T,
					SRC.', QUOTENAME(CONCAT(@T, 'Id')), N',
					LOWER(CONVERT(VARCHAR(36), NEWID())),
					DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (@Months * 43200)), SYSUTCDATETIME())
				FROM
					[dbo].', QUOTENAME(@T), N' SRC
				JOIN
					#Copy CPY
				ON
					CPY.[Copy] <= CEILING(@Factor) + 1
				WHERE
					SRC.', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL
				ORDER BY
					NEWID()')

			EXEC sp_executesql @Sql, N'@T SYSNAME, @Missing INT, @Factor DECIMAL(5, 2), @Months INT', @T, @Missing, @Factor, @Months
		END

		SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Ordinal] > @Ordinal)
	END

	UPDATE #Clone SET [Suffix] = CONCAT('~', [N]), [Inserted] = DATEADD(DAY, -(30 + ABS(CHECKSUM(NEWID())) % @MaxLifetimeDays), [Deleted]) WHERE [Suffix] Is NULL

	SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table)

	WHILE @Ordinal Is NOT NULL
	BEGIN
		SELECT @T = [TableName] FROM @Table WHERE [Ordinal] = @Ordinal

		SELECT
			@Columns = STRING_AGG(CAST(QUOTENAME(COL.[name]) As NVARCHAR(MAX)), ', ') WITHIN GROUP (ORDER BY COL.[column_id]),
			@Expressions = STRING_AGG(CAST(REPLACE(REPLACE(
				CASE
					WHEN COL.[name] = CONCAT(@T, 'Inserted') THEN N'CLN.[Inserted]'
					WHEN COL.[name] In (CONCAT(@T, 'Updated'), CONCAT(@T, 'Deleted')) THEN N'CLN.[Deleted]'
					WHEN COL.[name] In (CONCAT(@T, 'InsertedBy'), CONCAT(@T, 'UpdatedBy')) THEN N'@Marker'
					WHEN COL.[name] = 'objectGUID' THEN N'ISNULL(CLN.[NewGUID], SRC.[objectGUID])'
					WHEN COL.[name] In ('distinguishedName', 'memberDistinguishedName') THEN @DistinguishedName
					WHEN COL.[name] = 'objectSID' THEN @Sid
					WHEN COL.[name] In ('cn', 'name', 'displayName', 'canonicalName') THEN @Append
					WHEN COL.[name] In ('sAMAccountName', 'msDS-PrincipalName', 'userPrincipalName', 'mail') THEN @Insert
					ELSE N'SRC.{c}'
				END,
				N'{c}', QUOTENAME(COL.[name])),
				N'{len}', CAST(IIF(COL.[max_length] = -1, 4000, IIF(TYP.[name] In ('nvarchar', 'nchar'), COL.[max_length] / 2, COL.[max_length])) As NVARCHAR(10))) As NVARCHAR(MAX)), ', ') WITHIN GROUP (ORDER BY COL.[column_id])
		FROM
			sys.columns COL
		JOIN
			sys.types TYP
		ON
			TYP.[user_type_id] = COL.[user_type_id]
		WHERE
			COL.[object_id] = OBJECT_ID(CONCAT('[dbo].', QUOTENAME(@T)))
		AND
			COL.[is_identity] = 0
		AND
			COL.[is_computed] = 0
		AND
			TYP.[name] NOT In ('timestamp', 'rowversion')
		AND
			COL.[name] <> CONCAT(@T, 'Id')

		SET @Sql = CONCAT(N'
			INSERT INTO [dbo].', QUOTENAME(@T), N' (', @Columns, N')
			SELECT
				', @Expressions, N'
			FROM
				#Clone CLN
			JOIN
				[dbo].', QUOTENAME(@T), N' SRC
			ON
				SRC.', QUOTENAME(CONCAT(@T, 'Id')), N' = CLN.[SourceId]
			WHERE
				CLN.[TableName] = @T')

		EXEC sp_executesql @Sql, N'@T SYSNAME, @Marker VARCHAR(200)', @T, @Marker

		IF @BackdateLive = 1
		BEGIN
			SET @Sql = CONCAT(N'
				DECLARE @First DATETIME2 = (SELECT MIN(', QUOTENAME(CONCAT(@T, 'Inserted')), N') FROM [dbo].', QUOTENAME(@T), N' WHERE ', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL)

				UPDATE
					[dbo].', QUOTENAME(@T), N'
				SET
					', QUOTENAME(CONCAT(@T, 'Inserted')), N' = DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID(), ', QUOTENAME(CONCAT(@T, 'Id')), N')) % (@MaxLifetimeDays * 1440)), ', QUOTENAME(CONCAT(@T, 'Inserted')), N')
				WHERE
					', QUOTENAME(CONCAT(@T, 'Deleted')), N' Is NULL
				AND
					', QUOTENAME(CONCAT(@T, 'Inserted')), N' < DATEADD(DAY, 1, @First)')

			EXEC sp_executesql @Sql, N'@MaxLifetimeDays INT', @MaxLifetimeDays
		END

		SET @Ordinal = (SELECT MIN([Ordinal]) FROM @Table WHERE [Ordinal] > @Ordinal)
	END
END

COMMIT TRANSACTION

SELECT
	@Sql = STRING_AGG(CAST(CONCAT(
		'SELECT ''', [TableName], ''' As [TableName], ',
		'ISNULL(SUM(IIF(', QUOTENAME(CONCAT([TableName], 'Deleted')), ' Is NULL, 1, 0)), 0) As [Live], ',
		'ISNULL(SUM(IIF(', QUOTENAME(CONCAT([TableName], 'InsertedBy')), ' = @Marker, 1, 0)), 0) As [DummyHistory], ',
		'ISNULL(SUM(IIF(', QUOTENAME(CONCAT([TableName], 'Deleted')), ' Is NOT NULL, 1, 0)), 0) As [Deleted] ',
		'FROM [dbo].', QUOTENAME([TableName])) As NVARCHAR(MAX)), CHAR(10) + 'UNION ALL' + CHAR(10)) WITHIN GROUP (ORDER BY [Ordinal])
FROM
	@Table

EXEC sp_executesql @Sql, N'@Marker VARCHAR(200)', @Marker

DROP TABLE #Clone
DROP TABLE #Copy
