CREATE FUNCTION [dbo].[FN_S1Node_Reach]
(
	@Principal VARCHAR(1700),
	@MaxHops TINYINT = 16,
	@StopAtCFactor TINYINT = 100
)
RETURNS @Reach TABLE
(
	[Hops] TINYINT NOT NULL,
	[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
	[Identifier] VARCHAR(1700) NOT NULL,
	[Label] VARCHAR(256) NOT NULL,
	[DisplayName] VARCHAR(256) NULL,
	[Type] VARCHAR(64) NOT NULL,
	[TableName] VARCHAR(128) NOT NULL,
	[EdgeType] VARCHAR(40) NULL,
	[FromIdentity] INT NULL,
	[Likelihood] FLOAT NOT NULL,
	[IsControlled] BIT NOT NULL,
	[IsPrincipal] BIT NOT NULL,
	[CFactor] TINYINT NOT NULL,
	[AFactor] TINYINT NOT NULL,
	[Impact] INT NOT NULL,
	[CRisk] TINYINT NOT NULL,
	[ARisk] TINYINT NOT NULL,
	[Path] VARCHAR(MAX) NOT NULL
)
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns every node the named security principal reaches through the security
--						graph - its nested groups, what their rights let it take over, and on - one row
--						per node with the single path it is reached by:
--						Hops			steps from the principal; the principal itself is 0
--						EdgeType		the last step, from FromIdentity
--						Likelihood		product of the likelihoods of the steps, 0 to 1
--						IsControlled	1 when the principal gains the node, 0 when it can only destroy
--										it (an Availability edge); such a node is not walked on from
--						CRisk, ARisk	Likelihood times the CFactor and AFactor of the node: what
--										reaching it is worth for the principal; a group reached as a
--										member counts its AFactorRights, since a member gains its rights
--										and not the group
--						Path			Identifier -EdgeType-> Identifier ... from the principal
--						The walk is breadth-first: a node is reached by the fewest steps, and among
--						those by the most likely. It does not walk on from a node of CFactor
--						@StopAtCFactor or above, since such a node already owns the domain; pass 255
--						to walk through. Every node is visited once, so the cost is the size of what
--						the principal reaches, however many paths lead there.
--						The principal is named as FN_S1Node_Find takes it.
-- ========================================================
BEGIN
	DECLARE @Start INT = (SELECT [S1NodeIdentity] FROM [dbo].[FN_S1Node_Find](@Principal))
	DECLARE @Hop TINYINT = 0
	DECLARE @Rows INT = 1

	IF @Start Is NULL
		RETURN

	DECLARE @Node TABLE
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[Hops] TINYINT NOT NULL,
		[FromIdentity] INT NULL,
		[EdgeType] VARCHAR(40) NULL,
		[Likelihood] FLOAT NOT NULL,
		[IsControlled] BIT NOT NULL,
		[Impact] VARCHAR(16) NULL,
		[Path] VARCHAR(MAX) NOT NULL
	)

	DECLARE @Frontier TABLE
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[Likelihood] FLOAT NOT NULL,
		[Path] VARCHAR(MAX) NOT NULL
	)

	DECLARE @Step TABLE
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[FromIdentity] INT NOT NULL,
		[EdgeType] VARCHAR(40) NOT NULL,
		[Likelihood] FLOAT NOT NULL,
		[IsControlled] BIT NOT NULL,
		[Impact] VARCHAR(16) NOT NULL,
		[Path] VARCHAR(MAX) NOT NULL
	)

	INSERT INTO @Node ([S1NodeIdentity], [Hops], [Likelihood], [IsControlled], [Path])
	SELECT [S1NodeIdentity], 0, 1.0, 1, [Identifier] FROM [dbo].[S1Node] WHERE [S1NodeIdentity] = @Start

	INSERT INTO @Frontier ([S1NodeIdentity], [Likelihood], [Path])
	SELECT [S1NodeIdentity], [Likelihood], [Path] FROM @Node

	WHILE @Rows > 0 AND @Hop < @MaxHops
	BEGIN
		DELETE FROM @Step

		INSERT INTO @Step ([S1NodeIdentity], [FromIdentity], [EdgeType], [Likelihood], [IsControlled], [Impact], [Path])
		SELECT
			STP.[ToIdentity],
			STP.[FromIdentity],
			STP.[Type],
			STP.[Likelihood],
			STP.[IsControlled],
			STP.[Impact],
			CONCAT(STP.[Path], ' -', STP.[Type], '-> ', TOO.[Identifier])
		FROM
			(
				SELECT
					EDG.[ToIdentity],
					EDG.[FromIdentity],
					EDG.[Type],
					FRM.[Likelihood] * ISNULL(EDG.[Factor], TYP.[Factor]) / 100.0 As [Likelihood],
					IIF(TYP.[Impact] = 'Availability', 0, 1) As [IsControlled],
					TYP.[Impact],
					FRM.[Path],
					ROW_NUMBER() OVER (PARTITION BY EDG.[ToIdentity] ORDER BY IIF(TYP.[Impact] = 'Availability', 1, 0), FRM.[Likelihood] * ISNULL(EDG.[Factor], TYP.[Factor]) DESC, EDG.[FromIdentity]) As [Rank]
				FROM
					@Frontier FRM
				JOIN
					[dbo].[S1Node] FNO
				ON
					FNO.[S1NodeIdentity] = FRM.[S1NodeIdentity]
				JOIN
					[dbo].[S1Edge] EDG
				ON
					EDG.[FromIdentity] = FRM.[S1NodeIdentity]
				JOIN
					[dbo].[S1EdgeType] TYP
				ON
					TYP.[Name] = EDG.[Type]
				WHERE
					FNO.[IsExcluded] = 0
				AND
					(@Hop = 0 OR FNO.[CFactor] < @StopAtCFactor)
				AND
					EDG.[S1EdgeDeleted] Is NULL
				AND
					TYP.[S1EdgeTypeDeleted] Is NULL
				AND
					ISNULL(EDG.[Factor], TYP.[Factor]) > 0
			) STP
		JOIN
			[dbo].[S1Node] TOO
		ON
			TOO.[S1NodeIdentity] = STP.[ToIdentity]
		WHERE
			STP.[Rank] = 1
		AND
			TOO.[S1NodeDeleted] Is NULL
		AND
			NOT EXISTS (SELECT 1 FROM @Node NOD WHERE NOD.[S1NodeIdentity] = STP.[ToIdentity] AND (NOD.[IsControlled] = 1 OR STP.[IsControlled] = 0))
		OPTION (RECOMPILE)

		UPDATE
			NOD
		SET
			NOD.[Hops] = @Hop + 1,
			NOD.[FromIdentity] = STP.[FromIdentity],
			NOD.[EdgeType] = STP.[EdgeType],
			NOD.[Likelihood] = STP.[Likelihood],
			NOD.[IsControlled] = 1,
			NOD.[Impact] = STP.[Impact],
			NOD.[Path] = STP.[Path]
		FROM
			@Node NOD
		JOIN
			@Step STP
		ON
			STP.[S1NodeIdentity] = NOD.[S1NodeIdentity]
		OPTION (RECOMPILE)

		INSERT INTO @Node ([S1NodeIdentity], [Hops], [FromIdentity], [EdgeType], [Likelihood], [IsControlled], [Impact], [Path])
		SELECT
			STP.[S1NodeIdentity],
			@Hop + 1,
			STP.[FromIdentity],
			STP.[EdgeType],
			STP.[Likelihood],
			STP.[IsControlled],
			STP.[Impact],
			STP.[Path]
		FROM
			@Step STP
		WHERE
			NOT EXISTS (SELECT 1 FROM @Node NOD WHERE NOD.[S1NodeIdentity] = STP.[S1NodeIdentity])
		OPTION (RECOMPILE)

		DELETE FROM @Frontier

		INSERT INTO @Frontier ([S1NodeIdentity], [Likelihood], [Path])
		SELECT [S1NodeIdentity], [Likelihood], [Path] FROM @Step WHERE [IsControlled] = 1

		SET @Rows = @@ROWCOUNT
		SET @Hop += 1
	END

	INSERT INTO @Reach
	SELECT
		NOD.[Hops],
		NOD.[S1NodeIdentity],
		SNO.[Identifier],
		SNO.[Label],
		SNO.[DisplayName],
		SNO.[Type],
		SNO.[TableName],
		NOD.[EdgeType],
		NOD.[FromIdentity],
		NOD.[Likelihood],
		NOD.[IsControlled],
		IIF(SNO.[Type] In ('user', 'computer', 'inetOrgPerson', 'msDS-GroupManagedServiceAccount', 'group', 'foreignSecurityPrincipal', 'wellKnown', 'unresolved') OR SNO.[objectClass] LIKE '%"user"%', 1, 0),
		SNO.[CFactor],
		SNO.[AFactor],
		SNO.[Impact],
		CAST(ROUND(NOD.[Likelihood] * SNO.[CFactor], 0) As TINYINT),
		CAST(ROUND(NOD.[Likelihood] * IIF(NOD.[Impact] = 'Rights', SNO.[AFactorRights], SNO.[AFactor]), 0) As TINYINT),
		NOD.[Path]
	FROM
		@Node NOD
	JOIN
		[dbo].[S1Node] SNO
	ON
		SNO.[S1NodeIdentity] = NOD.[S1NodeIdentity]

	RETURN
END
