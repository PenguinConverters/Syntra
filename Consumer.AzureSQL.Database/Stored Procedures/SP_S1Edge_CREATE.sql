CREATE PROCEDURE [dbo].[SP_S1Edge_CREATE]
(
	@From VARCHAR(1700),
	@To VARCHAR(1700),
	@Type VARCHAR(40),
	@TableName VARCHAR(128) = 'Manual',
	@Factor TINYINT = NULL,
	@Reason VARCHAR(400) = NULL,
	@FromType VARCHAR(64) = 'external',
	@ToType VARCHAR(64) = 'external'
)
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Adds or updates one edge of the security graph from a source the directory
--						does not hold: a firewall rule, a local administrators group, a token exposure,
--						a hand-made finding. @From and @To are named as FN_S1Node_Find takes them; a
--						name no node has becomes a new node of TableName @TableName and Type @FromType
--						or @ToType, such as a host or a network zone. Its namespace is the part of the
--						name before \ (APP01\Administrators is in APP01), else @TableName (Zone-Office
--						becomes Firewall\Zone-Office); a namespace of that Name is used where one
--						exists and added as Type Source where none does. A host named as a computer
--						of the directory knows (APP01) is that computer: it is found by its HostName.
--						A name given without a namespace stays an alias of its node, so that
--						Zone-Office finds Firewall\Zone-Office.
--						The edge belongs to @TableName, so the procedures rebuilding the edges of the
--						directory leave it alone. @Factor overrides the likelihood of @Type, 0 to 100.
--						Run SP_S1Node_Factor_UPDATE and SP_S1Node_FactorInherited_UPDATE afterwards,
--						or SP_S1Graph_From_AD_MERGE, to score it.
-- ========================================================
	SET NOCOUNT ON

	IF NOT EXISTS (SELECT 1 FROM [dbo].[S1EdgeType] WHERE [Name] = @Type AND [S1EdgeTypeDeleted] Is NULL)
	BEGIN
		RAISERROR('The edge type %s is not in S1EdgeType.', 16, 1, @Type)
		RETURN 1
	END

	IF @Factor > 100
	BEGIN
		RAISERROR('The factor is a likelihood from 0 to 100.', 16, 1)
		RETURN 1
	END

	DECLARE @FromIdentity INT = (SELECT [S1NodeIdentity] FROM [dbo].[FN_S1Node_Find](@From))
	DECLARE @ToIdentity INT = (SELECT [S1NodeIdentity] FROM [dbo].[FN_S1Node_Find](@To))

	DECLARE @New TABLE
	(
		[Name] VARCHAR(1700) NOT NULL,
		[Type] VARCHAR(64) NOT NULL,
		[Prefix] VARCHAR(256) NOT NULL,
		[Rest] VARCHAR(1700) NOT NULL
	)

	INSERT INTO @New ([Name], [Type], [Prefix], [Rest])
	SELECT
		NEW.[Name],
		MIN(NEW.[Type]),
		LEFT(IIF(CHARINDEX('\', NEW.[Name]) > 1, LEFT(NEW.[Name], CHARINDEX('\', NEW.[Name]) - 1), @TableName), 256),
		IIF(CHARINDEX('\', NEW.[Name]) > 1, SUBSTRING(NEW.[Name], CHARINDEX('\', NEW.[Name]) + 1, 1700), NEW.[Name])
	FROM
		(VALUES (@From, @FromType, @FromIdentity), (@To, @ToType, @ToIdentity)) NEW ([Name], [Type], [Identity])
	WHERE
		NEW.[Identity] Is NULL
	GROUP BY
		NEW.[Name]

	INSERT INTO [dbo].[S1Namespace] ([NamespaceKey], [Type], [Name], [TableName])
	SELECT DISTINCT
		CONCAT('Source:', NEW.[Prefix]),
		'Source',
		NEW.[Prefix],
		@TableName
	FROM
		@New NEW
	WHERE
		NOT EXISTS (SELECT 1 FROM [dbo].[S1Namespace] NSP WHERE NSP.[Name] = NEW.[Prefix])

	INSERT INTO [dbo].[S1Node] ([NamespaceIdentity], [NativeId], [TableName], [Type], [Identifier])
	SELECT
		NSP.[S1NamespaceIdentity],
		LEFT(NEW.[Rest], 450),
		@TableName,
		NEW.[Type],
		CONCAT(NEW.[Prefix], '\', NEW.[Rest])
	FROM
		@New NEW
	JOIN
		[dbo].[S1Namespace] NSP
	ON
		NSP.[Name] = NEW.[Prefix]

	INSERT INTO [dbo].[S1NodeAlias] ([NodeIdentity], [NamespaceIdentity], [Kind], [Value], [TableName])
	SELECT
		NOD.[S1NodeIdentity],
		NOD.[NamespaceIdentity],
		'Name',
		LEFT(NEW.[Rest], 1600),
		@TableName
	FROM
		@New NEW
	JOIN
		[dbo].[S1Node] NOD
	ON
		NOD.[Identifier] = CONCAT(NEW.[Prefix], '\', NEW.[Rest])
	WHERE
		NEW.[Name] = NEW.[Rest]

	SET @FromIdentity = ISNULL(@FromIdentity, (SELECT [S1NodeIdentity] FROM [dbo].[FN_S1Node_Find](@From)))
	SET @ToIdentity = ISNULL(@ToIdentity, (SELECT [S1NodeIdentity] FROM [dbo].[FN_S1Node_Find](@To)))

	MERGE INTO
		[dbo].[S1Edge] DST
	USING
		(SELECT @FromIdentity As [FromIdentity], @ToIdentity As [ToIdentity], @Type As [Type], @TableName As [TableName]) SRC
	ON
		DST.[FromIdentity] = SRC.[FromIdentity]
	AND
		DST.[ToIdentity] = SRC.[ToIdentity]
	AND
		DST.[Type] = SRC.[Type]
	AND
		DST.[TableName] = SRC.[TableName]
	WHEN MATCHED THEN
		UPDATE
		SET
			DST.[Factor] = @Factor,
			DST.[Reason] = @Reason,
			DST.[S1EdgeDeleted] = NULL
	WHEN NOT MATCHED BY TARGET THEN
		INSERT ([FromIdentity], [ToIdentity], [Type], [TableName], [Factor], [Reason])
		VALUES (SRC.[FromIdentity], SRC.[ToIdentity], SRC.[Type], SRC.[TableName], @Factor, @Reason);

RETURN 0
