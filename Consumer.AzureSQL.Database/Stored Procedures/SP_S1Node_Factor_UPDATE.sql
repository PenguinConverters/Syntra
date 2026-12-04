CREATE PROCEDURE [dbo].[SP_S1Node_Factor_UPDATE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the own factors of every node, 0 to 100:
--						CFactor		confidentiality and integrity: the highest CFactor of the enabled
--									S1NodeRule rows matching the node, else 0
--						AFactor		availability: the highest AFactor of the matching rules, or what the
--									node holds, whichever is higher: what is lost when the node is taken
--						AFactorRights	the same from what the node controls alone, leaving out what it holds:
--									what a member of the node gains, since a member gains its rights and
--									not the node
--						IsExcluded	set when any matching rule excludes the node
--						Impact is what the node holds: the principals below a container, the direct
--						members of a group, or the principals the node controls through one Control
--						edge (contains left out) - the highest of the three. AFactor
--						derived from it grows with its logarithm, so that holding every principal of
--						the graph is 100 and holding ten of fifty thousand is about 22: a large share
--						of the directory counts, a single account barely.
-- ========================================================
	SET NOCOUNT ON

	DECLARE @Principals FLOAT

	CREATE TABLE #Rule
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[CFactor] TINYINT NULL,
		[AFactor] TINYINT NULL,
		[IsExcluded] BIT NOT NULL
	)

	INSERT INTO #Rule ([S1NodeIdentity], [CFactor], [AFactor], [IsExcluded])
	SELECT
		NOD.[S1NodeIdentity],
		NULLIF(MAX(ISNULL(CAST(RUL.[CFactor] As INT), -1)), -1),
		NULLIF(MAX(ISNULL(CAST(RUL.[AFactor] As INT), -1)), -1),
		CAST(MAX(CAST(RUL.[IsExcluded] As TINYINT)) As BIT)
	FROM
		[dbo].[S1NodeRule] RUL
	JOIN
		[dbo].[S1Node] NOD
	ON
		CASE RUL.[ColumnName]
			WHEN 'NativeId' THEN NOD.[NativeId]
			WHEN 'Identifier' THEN NOD.[Identifier]
			WHEN 'DisplayName' THEN NOD.[DisplayName]
			WHEN 'objectGUID' THEN NOD.[objectGUID]
			WHEN 'objectSID' THEN NOD.[objectSID]
			WHEN 'distinguishedName' THEN NOD.[distinguishedName]
			WHEN 'Type' THEN NOD.[Type]
			WHEN 'TableName' THEN NOD.[TableName]
		END LIKE RUL.[Value]
	JOIN
		[dbo].[S1Namespace] NSP
	ON
		NSP.[S1NamespaceIdentity] = NOD.[NamespaceIdentity]
	WHERE
		RUL.[IsEnabled] = 1
	AND
		(RUL.[NamespaceType] Is NULL OR RUL.[NamespaceType] = NSP.[Type])
	AND
		RUL.[S1NodeRuleDeleted] Is NULL
	AND
		NOD.[S1NodeDeleted] Is NULL
	GROUP BY
		NOD.[S1NodeIdentity]

	CREATE TABLE #Held
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[ParentIdentity] INT NULL,
		[Depth] INT NULL,
		[IsPrincipal] BIT NOT NULL,
		[Below] INT NOT NULL,
		[Members] INT NOT NULL,
		[Controlled] INT NOT NULL
	)

	INSERT INTO #Held ([S1NodeIdentity], [ParentIdentity], [IsPrincipal], [Below], [Members], [Controlled])
	SELECT
		[S1NodeIdentity],
		[ParentIdentity],
		IIF([Type] In ('user', 'computer', 'inetOrgPerson', 'msDS-GroupManagedServiceAccount', 'group', 'foreignSecurityPrincipal', 'wellKnown', 'unresolved') OR [objectClass] LIKE '%"user"%', 1, 0),
		0,
		0,
		0
	FROM
		[dbo].[S1Node]
	WHERE
		[S1NodeDeleted] Is NULL

	SELECT @Principals = SUM(CAST([IsPrincipal] As INT)) FROM #Held

	UPDATE
		CHL
	SET
		CHL.[Depth] = 0
	FROM
		#Held CHL
	WHERE
		NOT EXISTS (SELECT 1 FROM #Held PAR WHERE PAR.[S1NodeIdentity] = CHL.[ParentIdentity])

	DECLARE @Depth INT = 0
	DECLARE @Rows INT = 1

	WHILE @Rows > 0 AND @Depth < 64
	BEGIN
		UPDATE
			CHL
		SET
			CHL.[Depth] = @Depth + 1
		FROM
			#Held CHL
		JOIN
			#Held PAR
		ON
			PAR.[S1NodeIdentity] = CHL.[ParentIdentity]
		WHERE
			PAR.[Depth] = @Depth
		AND
			CHL.[Depth] Is NULL

		SET @Rows = @@ROWCOUNT
		SET @Depth += 1
	END

	WHILE @Depth > 0
	BEGIN
		SET @Depth -= 1

		;WITH Children As
		(
			SELECT
				[ParentIdentity],
				SUM([Below] + CAST([IsPrincipal] As INT)) As [Below]
			FROM
				#Held
			WHERE
				[Depth] = @Depth + 1
			GROUP BY
				[ParentIdentity]
		)
		UPDATE
			PAR
		SET
			PAR.[Below] = CHL.[Below]
		FROM
			#Held PAR
		JOIN
			Children CHL
		ON
			CHL.[ParentIdentity] = PAR.[S1NodeIdentity]
	END

	;WITH Members As
	(
		SELECT
			EDG.[ToIdentity] As [S1NodeIdentity],
			COUNT(DISTINCT EDG.[FromIdentity]) As [Members]
		FROM
			[dbo].[S1Edge] EDG
		WHERE
			EDG.[Type] = 'isMemberOf'
		AND
			EDG.[S1EdgeDeleted] Is NULL
		GROUP BY
			EDG.[ToIdentity]
	)
	UPDATE
		HLD
	SET
		HLD.[Members] = MBR.[Members]
	FROM
		#Held HLD
	JOIN
		Members MBR
	ON
		MBR.[S1NodeIdentity] = HLD.[S1NodeIdentity]

	;WITH Controlled As
	(
		SELECT
			EDG.[FromIdentity] As [S1NodeIdentity],
			COUNT(DISTINCT EDG.[ToIdentity]) As [Controlled]
		FROM
			[dbo].[S1Edge] EDG
		JOIN
			[dbo].[S1EdgeType] TYP
		ON
			TYP.[Name] = EDG.[Type]
		AND
			TYP.[Impact] = 'Control'
		JOIN
			#Held TGT
		ON
			TGT.[S1NodeIdentity] = EDG.[ToIdentity]
		AND
			TGT.[IsPrincipal] = 1
		WHERE
			EDG.[Type] <> 'contains'
		AND
			EDG.[S1EdgeDeleted] Is NULL
		GROUP BY
			EDG.[FromIdentity]
	)
	UPDATE
		HLD
	SET
		HLD.[Controlled] = CTL.[Controlled]
	FROM
		#Held HLD
	JOIN
		Controlled CTL
	ON
		CTL.[S1NodeIdentity] = HLD.[S1NodeIdentity]

	;WITH Factor As
	(
		SELECT
			HLD.[S1NodeIdentity],
			IMP.[Impact],
			ISNULL(RUL.[CFactor], 0) As [CFactor],
			CAST(IIF(ISNULL(RUL.[AFactor], 0) > DRV.[AFactor], ISNULL(RUL.[AFactor], 0), DRV.[AFactor]) As TINYINT) As [AFactor],
			CAST(IIF(ISNULL(RUL.[AFactor], 0) > DRV.[AFactorRights], ISNULL(RUL.[AFactor], 0), DRV.[AFactorRights]) As TINYINT) As [AFactorRights],
			ISNULL(RUL.[IsExcluded], 0) As [IsExcluded]
		FROM
			#Held HLD
		CROSS APPLY
			(SELECT IIF(HLD.[Below] > HLD.[Members], IIF(HLD.[Below] > HLD.[Controlled], HLD.[Below], HLD.[Controlled]), IIF(HLD.[Members] > HLD.[Controlled], HLD.[Members], HLD.[Controlled])) As [Impact]) IMP
		CROSS APPLY
			(
				SELECT
					CAST(IIF(@Principals > 1, ROUND(100.0 * LOG(1.0 + IIF(IMP.[Impact] > @Principals, @Principals, IMP.[Impact])) / LOG(1.0 + @Principals), 0), 0) As TINYINT) As [AFactor],
					CAST(IIF(@Principals > 1, ROUND(100.0 * LOG(1.0 + IIF(HLD.[Controlled] > @Principals, @Principals, HLD.[Controlled])) / LOG(1.0 + @Principals), 0), 0) As TINYINT) As [AFactorRights]
			) DRV
		LEFT JOIN
			#Rule RUL
		ON
			RUL.[S1NodeIdentity] = HLD.[S1NodeIdentity]
	)
	UPDATE
		NOD
	SET
		NOD.[Impact] = FAC.[Impact],
		NOD.[CFactor] = FAC.[CFactor],
		NOD.[AFactor] = FAC.[AFactor],
		NOD.[AFactorRights] = FAC.[AFactorRights],
		NOD.[IsExcluded] = FAC.[IsExcluded]
	FROM
		[dbo].[S1Node] NOD
	JOIN
		Factor FAC
	ON
		FAC.[S1NodeIdentity] = NOD.[S1NodeIdentity]
	WHERE
		NOD.[Impact] <> FAC.[Impact]
	OR
		NOD.[CFactor] <> FAC.[CFactor]
	OR
		NOD.[AFactor] <> FAC.[AFactor]
	OR
		NOD.[AFactorRights] <> FAC.[AFactorRights]
	OR
		NOD.[IsExcluded] <> FAC.[IsExcluded]

RETURN 0
