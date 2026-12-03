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
--						name no node has becomes a new node of TableName @TableName, Type @FromType or
--						@ToType and NodeKey {TableName}:{name}, such as a host or a network zone.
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

	IF @FromIdentity Is NULL
	BEGIN
		INSERT INTO [dbo].[S1Node] ([NodeKey], [TableName], [Type], [Identifier])
		VALUES (LEFT(CONCAT(@TableName, ':', @From), 450), @TableName, @FromType, @From)

		SET @FromIdentity = (SELECT [S1NodeIdentity] FROM [dbo].[S1Node] WHERE [NodeKey] = LEFT(CONCAT(@TableName, ':', @From), 450))
	END

	IF @ToIdentity Is NULL
	BEGIN
		INSERT INTO [dbo].[S1Node] ([NodeKey], [TableName], [Type], [Identifier])
		VALUES (LEFT(CONCAT(@TableName, ':', @To), 450), @TableName, @ToType, @To)

		SET @ToIdentity = (SELECT [S1NodeIdentity] FROM [dbo].[S1Node] WHERE [NodeKey] = LEFT(CONCAT(@TableName, ':', @To), 450))
	END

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
