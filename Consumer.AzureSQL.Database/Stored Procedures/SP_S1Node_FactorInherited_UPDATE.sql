CREATE PROCEDURE [dbo].[SP_S1Node_FactorInherited_UPDATE]
(
	@MaxHops TINYINT = 32
)
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the inherited factors of every node: the worst it reaches through the
--						graph, weighed by the likelihood of every step on the way.
--						A path from node N to node T over edges of likelihood p1 ... pk (Factor / 100)
--						is worth p1 * ... * pk times the factor of T. CFactorInherited is the most a
--						path from N is worth, not counting N itself; CNextIdentity, CNextEdgeType and
--						CNextFactor are its first step, CTargetIdentity its end and CHops its length,
--						so that following CNextIdentity from any node walks its single most critical
--						path. AFactorInherited and the A columns are the same for availability.
--						What a step gains depends on the impact of its type:
--						Control			the To node: its CFactor and AFactor, and what it reaches
--						Rights			what the To node may do: its CFactor (a member of a tier 0
--										group is tier 0), its AFactorRights, and what it reaches -
--										not its AFactor, which counts what is lost when the node
--										itself is taken
--						Availability	the AFactor of the To node, and the path ends there
--						The values are found by repeating one set-based step over the edges whose
--						target changed in the step before, at most @MaxHops times: a likelihood never
--						exceeds 1, so a path never gains by going round a cycle, and every node is
--						settled after as many steps as its best path is long. The cost is the number
--						of edges times the length of the longest best path, not the number of paths.
-- ========================================================
	SET NOCOUNT ON

	CREATE TABLE #Value
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[COwn] FLOAT NOT NULL,
		[AOwn] FLOAT NOT NULL,
		[ARights] FLOAT NOT NULL,
		[CChain] FLOAT NOT NULL,
		[CTarget] INT NULL,
		[CHops] INT NOT NULL,
		[AChain] FLOAT NOT NULL,
		[ATarget] INT NULL,
		[AHops] INT NOT NULL
	)

	INSERT INTO #Value ([S1NodeIdentity], [COwn], [AOwn], [ARights], [CChain], [CHops], [AChain], [AHops])
	SELECT
		[S1NodeIdentity],
		[CFactor],
		[AFactor],
		[AFactorRights],
		0,
		0,
		0,
		0
	FROM
		[dbo].[S1Node]
	WHERE
		[S1NodeDeleted] Is NULL

	CREATE TABLE #Edge
	(
		[ToIdentity] INT NOT NULL,
		[FromIdentity] INT NOT NULL,
		[Type] VARCHAR(40) NOT NULL,
		[Likelihood] FLOAT NOT NULL,
		[Impact] VARCHAR(16) NOT NULL,
		PRIMARY KEY ([ToIdentity], [FromIdentity], [Type])
	)

	INSERT INTO #Edge ([ToIdentity], [FromIdentity], [Type], [Likelihood], [Impact])
	SELECT
		EDG.[ToIdentity],
		EDG.[FromIdentity],
		EDG.[Type],
		MAX(ISNULL(EDG.[Factor], TYP.[Factor])) / 100.0,
		TYP.[Impact]
	FROM
		[dbo].[S1Edge] EDG
	JOIN
		[dbo].[S1EdgeType] TYP
	ON
		TYP.[Name] = EDG.[Type]
	AND
		TYP.[S1EdgeTypeDeleted] Is NULL
	JOIN
		[dbo].[S1Node] FRM
	ON
		FRM.[S1NodeIdentity] = EDG.[FromIdentity]
	AND
		FRM.[IsExcluded] = 0
	AND
		FRM.[S1NodeDeleted] Is NULL
	JOIN
		#Value TOO
	ON
		TOO.[S1NodeIdentity] = EDG.[ToIdentity]
	WHERE
		EDG.[S1EdgeDeleted] Is NULL
	AND
		EDG.[FromIdentity] <> EDG.[ToIdentity]
	AND
		ISNULL(EDG.[Factor], TYP.[Factor]) > 0
	GROUP BY
		EDG.[ToIdentity],
		EDG.[FromIdentity],
		EDG.[Type],
		TYP.[Impact]

	CREATE TABLE #Step
	(
		[FromIdentity] INT NOT NULL,
		[ToIdentity] INT NOT NULL,
		[Type] VARCHAR(40) NOT NULL,
		[Likelihood] FLOAT NOT NULL,
		[Value] FLOAT NOT NULL,
		[Target] INT NULL,
		[Hops] INT NOT NULL
	)

	CREATE TABLE #Changed ([S1NodeIdentity] INT NOT NULL PRIMARY KEY)
	CREATE TABLE #Next ([S1NodeIdentity] INT NOT NULL PRIMARY KEY)

	DECLARE @Hop INT = 0
	DECLARE @Rows INT

	INSERT INTO #Changed SELECT [S1NodeIdentity] FROM #Value WHERE [COwn] > 0
	SET @Rows = @@ROWCOUNT

	WHILE @Rows > 0 AND @Hop <= @MaxHops
	BEGIN
		SET @Hop += 1
		TRUNCATE TABLE #Next

		;WITH Candidate As
		(
			SELECT
				EDG.[FromIdentity],
				GAIN.[Value] * EDG.[Likelihood] As [Value],
				GAIN.[Target],
				GAIN.[Hops],
				ROW_NUMBER() OVER (PARTITION BY EDG.[FromIdentity] ORDER BY GAIN.[Value] * EDG.[Likelihood] DESC, GAIN.[Hops], EDG.[ToIdentity]) As [Rank]
			FROM
				#Changed CHG
			JOIN
				#Edge EDG
			ON
				EDG.[ToIdentity] = CHG.[S1NodeIdentity]
			AND
				EDG.[Impact] In ('Control', 'Rights')
			JOIN
				#Value TOO
			ON
				TOO.[S1NodeIdentity] = EDG.[ToIdentity]
			CROSS APPLY
				(
					SELECT
						IIF(TOO.[COwn] >= TOO.[CChain], TOO.[COwn], TOO.[CChain]) As [Value],
						IIF(TOO.[COwn] >= TOO.[CChain], TOO.[S1NodeIdentity], TOO.[CTarget]) As [Target],
						IIF(TOO.[COwn] >= TOO.[CChain], 1, TOO.[CHops] + 1) As [Hops]
				) GAIN
		)
		UPDATE
			VAL
		SET
			VAL.[CChain] = CND.[Value],
			VAL.[CTarget] = CND.[Target],
			VAL.[CHops] = CND.[Hops]
		OUTPUT
			Inserted.[S1NodeIdentity] INTO #Next
		FROM
			#Value VAL
		JOIN
			Candidate CND
		ON
			CND.[FromIdentity] = VAL.[S1NodeIdentity]
		AND
			CND.[Rank] = 1
		WHERE
			CND.[Value] > VAL.[CChain] + 0.000001

		SET @Rows = @@ROWCOUNT
		TRUNCATE TABLE #Changed
		INSERT INTO #Changed SELECT [S1NodeIdentity] FROM #Next
	END

	;WITH Destroy As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[Likelihood] * TOO.[AOwn] As [Value],
			EDG.[ToIdentity],
			ROW_NUMBER() OVER (PARTITION BY EDG.[FromIdentity] ORDER BY EDG.[Likelihood] * TOO.[AOwn] DESC, EDG.[ToIdentity]) As [Rank]
		FROM
			#Edge EDG
		JOIN
			#Value TOO
		ON
			TOO.[S1NodeIdentity] = EDG.[ToIdentity]
		WHERE
			EDG.[Impact] = 'Availability'
		AND
			TOO.[AOwn] > 0
	)
	UPDATE
		VAL
	SET
		VAL.[AChain] = DST.[Value],
		VAL.[ATarget] = DST.[ToIdentity],
		VAL.[AHops] = 1
	FROM
		#Value VAL
	JOIN
		Destroy DST
	ON
		DST.[FromIdentity] = VAL.[S1NodeIdentity]
	AND
		DST.[Rank] = 1

	SET @Hop = 0
	TRUNCATE TABLE #Changed
	INSERT INTO #Changed SELECT [S1NodeIdentity] FROM #Value WHERE [AOwn] > 0 OR [ARights] > 0 OR [AChain] > 0
	SET @Rows = @@ROWCOUNT

	WHILE @Rows > 0 AND @Hop <= @MaxHops
	BEGIN
		SET @Hop += 1
		TRUNCATE TABLE #Next

		;WITH Candidate As
		(
			SELECT
				EDG.[FromIdentity],
				GAIN.[Value] * EDG.[Likelihood] As [Value],
				GAIN.[Target],
				GAIN.[Hops],
				ROW_NUMBER() OVER (PARTITION BY EDG.[FromIdentity] ORDER BY GAIN.[Value] * EDG.[Likelihood] DESC, GAIN.[Hops], EDG.[ToIdentity]) As [Rank]
			FROM
				#Changed CHG
			JOIN
				#Edge EDG
			ON
				EDG.[ToIdentity] = CHG.[S1NodeIdentity]
			AND
				EDG.[Impact] In ('Control', 'Rights')
			JOIN
				#Value TOO
			ON
				TOO.[S1NodeIdentity] = EDG.[ToIdentity]
			CROSS APPLY
				(SELECT IIF(EDG.[Impact] = 'Rights', TOO.[ARights], TOO.[AOwn]) As [Own]) OWN
			CROSS APPLY
				(
					SELECT
						IIF(OWN.[Own] >= TOO.[AChain], OWN.[Own], TOO.[AChain]) As [Value],
						IIF(OWN.[Own] >= TOO.[AChain], TOO.[S1NodeIdentity], TOO.[ATarget]) As [Target],
						IIF(OWN.[Own] >= TOO.[AChain], 1, TOO.[AHops] + 1) As [Hops]
				) GAIN
		)
		UPDATE
			VAL
		SET
			VAL.[AChain] = CND.[Value],
			VAL.[ATarget] = CND.[Target],
			VAL.[AHops] = CND.[Hops]
		OUTPUT
			Inserted.[S1NodeIdentity] INTO #Next
		FROM
			#Value VAL
		JOIN
			Candidate CND
		ON
			CND.[FromIdentity] = VAL.[S1NodeIdentity]
		AND
			CND.[Rank] = 1
		WHERE
			CND.[Value] > VAL.[AChain] + 0.000001

		SET @Rows = @@ROWCOUNT
		TRUNCATE TABLE #Changed
		INSERT INTO #Changed SELECT [S1NodeIdentity] FROM #Next
	END

	;WITH CStep As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[ToIdentity],
			EDG.[Type],
			EDG.[Likelihood],
			GAIN.[Value] * EDG.[Likelihood] As [Value],
			GAIN.[Target],
			GAIN.[Hops],
			ROW_NUMBER() OVER (PARTITION BY EDG.[FromIdentity] ORDER BY GAIN.[Value] * EDG.[Likelihood] DESC, GAIN.[Hops], EDG.[Likelihood] DESC, EDG.[ToIdentity]) As [Rank]
		FROM
			#Edge EDG
		JOIN
			#Value TOO
		ON
			TOO.[S1NodeIdentity] = EDG.[ToIdentity]
		CROSS APPLY
			(
				SELECT
					IIF(TOO.[COwn] >= TOO.[CChain], TOO.[COwn], TOO.[CChain]) As [Value],
					IIF(TOO.[COwn] >= TOO.[CChain], TOO.[S1NodeIdentity], TOO.[CTarget]) As [Target],
					IIF(TOO.[COwn] >= TOO.[CChain], 1, TOO.[CHops] + 1) As [Hops]
			) GAIN
		WHERE
			EDG.[Impact] In ('Control', 'Rights')
		AND
			GAIN.[Value] > 0
	),
	AStep As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[ToIdentity],
			EDG.[Type],
			EDG.[Likelihood],
			GAIN.[Value] * EDG.[Likelihood] As [Value],
			GAIN.[Target],
			GAIN.[Hops],
			ROW_NUMBER() OVER (PARTITION BY EDG.[FromIdentity] ORDER BY GAIN.[Value] * EDG.[Likelihood] DESC, GAIN.[Hops], EDG.[Likelihood] DESC, EDG.[ToIdentity]) As [Rank]
		FROM
			#Edge EDG
		JOIN
			#Value TOO
		ON
			TOO.[S1NodeIdentity] = EDG.[ToIdentity]
		CROSS APPLY
			(SELECT CASE EDG.[Impact] WHEN 'Rights' THEN TOO.[ARights] ELSE TOO.[AOwn] END As [Own], IIF(EDG.[Impact] = 'Availability', 0, TOO.[AChain]) As [Chain]) OWN
		CROSS APPLY
			(
				SELECT
					IIF(OWN.[Own] >= OWN.[Chain], OWN.[Own], OWN.[Chain]) As [Value],
					IIF(OWN.[Own] >= OWN.[Chain], TOO.[S1NodeIdentity], TOO.[ATarget]) As [Target],
					IIF(OWN.[Own] >= OWN.[Chain], 1, TOO.[AHops] + 1) As [Hops]
			) GAIN
		WHERE
			GAIN.[Value] > 0
	),
	Result As
	(
		SELECT
			VAL.[S1NodeIdentity],
			CAST(ROUND(ISNULL(CST.[Value], 0), 0) As TINYINT) As [CFactorInherited],
			CST.[ToIdentity] As [CNextIdentity],
			CST.[Type] As [CNextEdgeType],
			CAST(ROUND(CST.[Likelihood] * 100, 0) As TINYINT) As [CNextFactor],
			CST.[Target] As [CTargetIdentity],
			CAST(IIF(CST.[Hops] > 255, 255, CST.[Hops]) As TINYINT) As [CHops],
			CAST(ROUND(ISNULL(AST.[Value], 0), 0) As TINYINT) As [AFactorInherited],
			AST.[ToIdentity] As [ANextIdentity],
			AST.[Type] As [ANextEdgeType],
			CAST(ROUND(AST.[Likelihood] * 100, 0) As TINYINT) As [ANextFactor],
			AST.[Target] As [ATargetIdentity],
			CAST(IIF(AST.[Hops] > 255, 255, AST.[Hops]) As TINYINT) As [AHops]
		FROM
			#Value VAL
		LEFT JOIN
			CStep CST
		ON
			CST.[FromIdentity] = VAL.[S1NodeIdentity]
		AND
			CST.[Rank] = 1
		LEFT JOIN
			AStep AST
		ON
			AST.[FromIdentity] = VAL.[S1NodeIdentity]
		AND
			AST.[Rank] = 1
	)
	UPDATE
		NOD
	SET
		NOD.[CFactorInherited] = RES.[CFactorInherited],
		NOD.[CNextIdentity] = RES.[CNextIdentity],
		NOD.[CNextEdgeType] = RES.[CNextEdgeType],
		NOD.[CNextFactor] = RES.[CNextFactor],
		NOD.[CTargetIdentity] = RES.[CTargetIdentity],
		NOD.[CHops] = RES.[CHops],
		NOD.[AFactorInherited] = RES.[AFactorInherited],
		NOD.[ANextIdentity] = RES.[ANextIdentity],
		NOD.[ANextEdgeType] = RES.[ANextEdgeType],
		NOD.[ANextFactor] = RES.[ANextFactor],
		NOD.[ATargetIdentity] = RES.[ATargetIdentity],
		NOD.[AHops] = RES.[AHops]
	FROM
		[dbo].[S1Node] NOD
	JOIN
		Result RES
	ON
		RES.[S1NodeIdentity] = NOD.[S1NodeIdentity]
	WHERE
		NOD.[CFactorInherited] <> RES.[CFactorInherited]
	OR
		ISNULL(NOD.[CNextIdentity], -1) <> ISNULL(RES.[CNextIdentity], -1)
	OR
		ISNULL(NOD.[CNextEdgeType], '') <> ISNULL(RES.[CNextEdgeType], '')
	OR
		ISNULL(NOD.[CNextFactor], 0) <> ISNULL(RES.[CNextFactor], 0)
	OR
		ISNULL(NOD.[CTargetIdentity], -1) <> ISNULL(RES.[CTargetIdentity], -1)
	OR
		ISNULL(NOD.[CHops], 0) <> ISNULL(RES.[CHops], 0)
	OR
		NOD.[AFactorInherited] <> RES.[AFactorInherited]
	OR
		ISNULL(NOD.[ANextIdentity], -1) <> ISNULL(RES.[ANextIdentity], -1)
	OR
		ISNULL(NOD.[ANextEdgeType], '') <> ISNULL(RES.[ANextEdgeType], '')
	OR
		ISNULL(NOD.[ANextFactor], 0) <> ISNULL(RES.[ANextFactor], 0)
	OR
		ISNULL(NOD.[ATargetIdentity], -1) <> ISNULL(RES.[ATargetIdentity], -1)
	OR
		ISNULL(NOD.[AHops], 0) <> ISNULL(RES.[AHops], 0)

RETURN 0
