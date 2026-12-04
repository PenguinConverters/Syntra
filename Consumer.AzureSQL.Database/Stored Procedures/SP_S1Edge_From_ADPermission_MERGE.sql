CREATE PROCEDURE [dbo].[SP_S1Edge_From_ADPermission_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Edge rows of source ADPermission: every Allow right an enabled
--						S1EdgeRule matches becomes an edge from the trustee to each object the right
--						applies to. inheritanceType decides those objects:
--						None				the object
--						All					the object and every object below it
--						Descendents			every object below it
--						SelfAndChildren		the object and the objects directly below it
--						Children			the objects directly below it
--						inheritedObjectTypeName limits the objects below to one class.
--						No edge starts at a node that is excluded, or that already holds CFactor 100:
--						a tier 0 principal gains nothing more, and leaving its rights out keeps the
--						graph small where they cover every object of the domain.
--						A right limited to a property, set, right or class whose name ADPermission does not
--						hold is matched by its GUID, never as a right limited to nothing; an unnamed class of
--						inheritedObjectType likewise limits the objects below to none the graph can name.
--						A node of Type unresolved (a member no principal table holds) matches every
--						class; synchronize ADUser and ADComputer to type them.
--						The trustee is found in the namespace of the object: a well-known or Builtin
--						SID names the node of that domain (CONTOSO\Authenticated Users), a domain SID
--						the node of that domain if it has one, else the principal of another domain.
-- ========================================================
	SET NOCOUNT ON

	CREATE TABLE #Sid
	(
		[NamespaceIdentity] INT NOT NULL,
		[objectSID] VARCHAR(184) NOT NULL,
		[S1NodeIdentity] INT NOT NULL,
		PRIMARY KEY ([NamespaceIdentity], [objectSID])
	)

	INSERT INTO #Sid ([NamespaceIdentity], [objectSID], [S1NodeIdentity])
	SELECT
		NSP.[S1NamespaceIdentity],
		SID.[objectSID],
		SID.[S1NodeIdentity]
	FROM
		[dbo].[S1Namespace] NSP
	CROSS APPLY
		(
			SELECT
				[objectSID],
				[S1NodeIdentity],
				ROW_NUMBER() OVER (PARTITION BY [objectSID] ORDER BY IIF([NamespaceIdentity] = NSP.[S1NamespaceIdentity], 0, 1), IIF([Type] In ('foreignSecurityPrincipal', 'unresolved'), 1, 0), [S1NodeIdentity]) As [Rank]
			FROM
				[dbo].[S1Node]
			WHERE
				[objectSID] Is NOT NULL
			AND
				[S1NodeDeleted] Is NULL
			AND
				([NamespaceIdentity] = NSP.[S1NamespaceIdentity] OR [objectSID] LIKE 'S-1-5-21-%')
		) SID
	WHERE
		NSP.[Type] = 'ADDomain'
	AND
		NSP.[S1NamespaceDeleted] Is NULL
	AND
		SID.[Rank] = 1

	CREATE TABLE #Grant
	(
		[FromIdentity] INT NOT NULL,
		[ObjectIdentity] INT NOT NULL,
		[EdgeType] VARCHAR(40) NOT NULL,
		[targetClass] VARCHAR(64) NOT NULL,
		[inheritanceType] VARCHAR(16) NOT NULL,
		[inheritedObjectTypeName] VARCHAR(256) NULL,
		[Reason] VARCHAR(400) NOT NULL
	)

	INSERT INTO #Grant ([FromIdentity], [ObjectIdentity], [EdgeType], [targetClass], [inheritanceType], [inheritedObjectTypeName], [Reason])
	SELECT DISTINCT
		TRU.[S1NodeIdentity],
		OBJ.[S1NodeIdentity],
		RUL.[EdgeType],
		RUL.[targetClass],
		PRM.[inheritanceType],
		IIF(PRM.[inheritedObjectType] = '00000000-0000-0000-0000-000000000000', NULL, ISNULL(PRM.[inheritedObjectTypeName], PRM.[inheritedObjectType])),
		LEFT(CONCAT(PRM.[accessRight], IIF(PRM.[objectTypeName] Is NULL, '', CONCAT(' ', PRM.[objectTypeName])),
			IIF(PRM.[securityAttribute] = 'nTSecurityDescriptor', '', CONCAT(' in ', PRM.[securityAttribute])),
			' on ', PRM.[distinguishedName],
			IIF(PRM.[inheritanceType] = 'None', '', CONCAT(' (', PRM.[inheritanceType], IIF(PRM.[inheritedObjectTypeName] Is NULL, '', CONCAT(' ', PRM.[inheritedObjectTypeName])), ')'))), 400)
	FROM
		[dbo].[VA_ADPermission] PRM
	JOIN
		[dbo].[S1EdgeRule] RUL
	ON
		RUL.[IsEnabled] = 1
	AND
		RUL.[S1EdgeRuleDeleted] Is NULL
	AND
		PRM.[securityAttribute] LIKE RUL.[securityAttribute]
	AND
		PRM.[accessRight] LIKE RUL.[accessRight]
	AND
		IIF(PRM.[objectType] = '00000000-0000-0000-0000-000000000000', '', ISNULL(PRM.[objectTypeName], PRM.[objectType])) LIKE RUL.[objectTypeName]
	JOIN
		[dbo].[S1Node] OBJ
	ON
		OBJ.[objectGUID] = LOWER(PRM.[objectGUID])
	JOIN
		#Sid SID
	ON
		SID.[NamespaceIdentity] = OBJ.[NamespaceIdentity]
	AND
		SID.[objectSID] = PRM.[trusteeSid]
	JOIN
		[dbo].[S1Node] TRU
	ON
		TRU.[S1NodeIdentity] = SID.[S1NodeIdentity]
	WHERE
		PRM.[accessControlType] = 'Allow'
	AND
		TRU.[IsExcluded] = 0
	AND
		TRU.[CFactor] < 100
	AND
		TRU.[S1NodeIdentity] <> OBJ.[S1NodeIdentity]

	CREATE TABLE #Below
	(
		[AncestorIdentity] INT NOT NULL,
		[S1NodeIdentity] INT NOT NULL,
		[Depth] INT NOT NULL,
		PRIMARY KEY ([AncestorIdentity], [S1NodeIdentity])
	)

	INSERT INTO #Below ([AncestorIdentity], [S1NodeIdentity], [Depth])
	SELECT DISTINCT
		GRT.[ObjectIdentity],
		CHL.[S1NodeIdentity],
		1
	FROM
		#Grant GRT
	JOIN
		[dbo].[S1Node] CHL
	ON
		CHL.[ParentIdentity] = GRT.[ObjectIdentity]
	WHERE
		GRT.[inheritanceType] <> 'None'

	DECLARE @Rows INT = @@ROWCOUNT
	DECLARE @Depth INT = 1

	WHILE @Rows > 0 AND @Depth < 64
	BEGIN
		SET @Depth += 1

		INSERT INTO #Below ([AncestorIdentity], [S1NodeIdentity], [Depth])
		SELECT
			BLW.[AncestorIdentity],
			CHL.[S1NodeIdentity],
			@Depth
		FROM
			#Below BLW
		JOIN
			[dbo].[S1Node] CHL
		ON
			CHL.[ParentIdentity] = BLW.[S1NodeIdentity]
		WHERE
			BLW.[Depth] = @Depth - 1
		AND
			EXISTS (SELECT 1 FROM #Grant GRT WHERE GRT.[ObjectIdentity] = BLW.[AncestorIdentity] AND GRT.[inheritanceType] In ('All', 'Descendents'))

		SET @Rows = @@ROWCOUNT
	END

	;WITH Target As
	(
		SELECT
			GRT.[FromIdentity],
			GRT.[ObjectIdentity] As [ToIdentity],
			GRT.[EdgeType],
			GRT.[targetClass],
			NULL As [inheritedObjectTypeName],
			GRT.[Reason]
		FROM
			#Grant GRT
		WHERE
			GRT.[inheritanceType] In ('None', 'All', 'SelfAndChildren')
		UNION ALL
		SELECT
			GRT.[FromIdentity],
			BLW.[S1NodeIdentity],
			GRT.[EdgeType],
			GRT.[targetClass],
			GRT.[inheritedObjectTypeName],
			GRT.[Reason]
		FROM
			#Grant GRT
		JOIN
			#Below BLW
		ON
			BLW.[AncestorIdentity] = GRT.[ObjectIdentity]
		AND
			(
				(GRT.[inheritanceType] In ('All', 'Descendents'))
			OR
				(GRT.[inheritanceType] In ('SelfAndChildren', 'Children') AND BLW.[Depth] = 1)
			)
	),
	Source As
	(
		SELECT
			TGT.[FromIdentity],
			TGT.[ToIdentity],
			TGT.[EdgeType] As [Type],
			MIN(TGT.[Reason]) As [Reason]
		FROM
			Target TGT
		JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[S1NodeIdentity] = TGT.[ToIdentity]
		WHERE
			TGT.[FromIdentity] <> TGT.[ToIdentity]
		AND
			(
				TGT.[targetClass] = '%'
			OR
				NOD.[Type] In (TGT.[targetClass], 'unresolved')
			OR
				NOD.[objectClass] LIKE CONCAT('%"', TGT.[targetClass], '"%')
			)
		AND
			(
				TGT.[inheritedObjectTypeName] Is NULL
			OR
				NOD.[Type] In (TGT.[inheritedObjectTypeName], 'unresolved')
			OR
				NOD.[objectClass] LIKE CONCAT('%"', TGT.[inheritedObjectTypeName], '"%')
			)
		GROUP BY
			TGT.[FromIdentity],
			TGT.[ToIdentity],
			TGT.[EdgeType]
	),
	Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Edge]
		WHERE
			[TableName] = 'ADPermission'
	)
	MERGE INTO
		Destination DST
	USING
		Source SRC
	ON
		DST.[FromIdentity] = SRC.[FromIdentity]
	AND
		DST.[ToIdentity] = SRC.[ToIdentity]
	AND
		DST.[Type] = SRC.[Type]
	WHEN MATCHED AND ISNULL(DST.[Reason], '') <> SRC.[Reason] THEN
		UPDATE
		SET
			DST.[Reason] = SRC.[Reason]
	WHEN NOT MATCHED BY TARGET THEN
		INSERT
		(
			[FromIdentity],
			[ToIdentity],
			[Type],
			[TableName],
			[Reason]
		)
		VALUES
		(
			SRC.[FromIdentity],
			SRC.[ToIdentity],
			SRC.[Type],
			'ADPermission',
			SRC.[Reason]
		)
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

RETURN 0
