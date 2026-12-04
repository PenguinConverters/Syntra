CREATE PROCEDURE [dbo].[SP_S1Edge_isMemberOf_From_ADMember_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Edge rows of source ADMember, isMemberOf from member to group:
--						- every membership ADMember holds, nested groups included, one edge each;
--						- the principal a foreign security principal stands for, when its domain is
--						  synchronized too, to that foreign security principal;
--						- the memberships the member attribute never lists, added only towards a group
--						  that is the start of a Control edge, so that they cost nothing otherwise:
--						  every principal to Everyone and Authenticated Users, users to Domain Users
--						  and computers to Domain Computers of their domain (the primary group).
--						Everyone and Authenticated Users are nodes of each domain (CONTOSO\Everyone):
--						a principal is added as a member of those of its own domain only. Principals
--						of a trusting or trusted domain are not, until trusts are synchronized.
--						Run it after the procedures building the other edges.
-- ========================================================
	SET NOCOUNT ON

	CREATE TABLE #Controlling
	(
		[S1NodeIdentity] INT NOT NULL PRIMARY KEY,
		[objectSID] VARCHAR(184) NULL,
		[NamespaceIdentity] INT NOT NULL
	)

	INSERT INTO #Controlling ([S1NodeIdentity], [objectSID], [NamespaceIdentity])
	SELECT DISTINCT
		NOD.[S1NodeIdentity],
		NOD.[objectSID],
		NOD.[NamespaceIdentity]
	FROM
		[dbo].[S1Node] NOD
	JOIN
		[dbo].[S1Edge] EDG
	ON
		EDG.[FromIdentity] = NOD.[S1NodeIdentity]
	AND
		EDG.[TableName] <> 'ADMember'
	AND
		EDG.[S1EdgeDeleted] Is NULL
	JOIN
		[dbo].[S1EdgeType] TYP
	ON
		TYP.[Name] = EDG.[Type]
	AND
		TYP.[Impact] In ('Control', 'Rights')
	WHERE
		NOD.[objectSID] = 'S-1-1-0'
	OR
		NOD.[objectSID] = 'S-1-5-11'
	OR
		NOD.[objectSID] LIKE 'S-1-5-21-%-513'
	OR
		NOD.[objectSID] LIKE 'S-1-5-21-%-515'

	;WITH Target As
	(
		SELECT
			MEM.[S1NodeIdentity] As [FromIdentity],
			GRP.[S1NodeIdentity] As [ToIdentity],
			CAST(NULL As VARCHAR(400)) As [Reason]
		FROM
			[dbo].[VA_ADMember] MBR
		JOIN
			[dbo].[S1Node] GRP
		ON
			GRP.[distinguishedName] = MBR.[groupDistinguishedName]
		JOIN
			[dbo].[S1Node] MEM
		ON
			MEM.[distinguishedName] = MBR.[memberDistinguishedName]
		UNION ALL
		SELECT
			PRN.[S1NodeIdentity],
			FSP.[S1NodeIdentity],
			'The foreign security principal stands for this principal'
		FROM
			[dbo].[S1Node] FSP
		JOIN
			[dbo].[S1Node] PRN
		ON
			PRN.[objectSID] = FSP.[objectSID]
		AND
			PRN.[S1NodeIdentity] <> FSP.[S1NodeIdentity]
		AND
			PRN.[Type] NOT In ('foreignSecurityPrincipal', 'unresolved')
		WHERE
			FSP.[Type] = 'foreignSecurityPrincipal'
		UNION ALL
		SELECT
			PRN.[S1NodeIdentity],
			CTL.[S1NodeIdentity],
			CASE
				WHEN CTL.[objectSID] = 'S-1-1-0' THEN 'Every principal is a member of Everyone'
				WHEN CTL.[objectSID] = 'S-1-5-11' THEN 'Every principal is a member of Authenticated Users'
				ELSE 'The primary group of the principal'
			END
		FROM
			#Controlling CTL
		JOIN
			[dbo].[S1Node] PRN
		ON
			PRN.[S1NodeDeleted] Is NULL
		AND
			(
				(
					CTL.[objectSID] In ('S-1-1-0', 'S-1-5-11')
				AND
					PRN.[NamespaceIdentity] = CTL.[NamespaceIdentity]
				AND
					(PRN.[objectClass] LIKE '%"user"%' OR PRN.[Type] In ('user', 'computer', 'inetOrgPerson', 'msDS-GroupManagedServiceAccount', 'unresolved'))
				)
			OR
				(
					CTL.[objectSID] LIKE '%-513'
				AND
					PRN.[NamespaceIdentity] = CTL.[NamespaceIdentity]
				AND
					(PRN.[Type] In ('user', 'inetOrgPerson', 'unresolved'))
				)
			OR
				(
					CTL.[objectSID] LIKE '%-515'
				AND
					PRN.[NamespaceIdentity] = CTL.[NamespaceIdentity]
				AND
					PRN.[Type] = 'computer'
				)
			)
	),
	Source As
	(
		SELECT
			[FromIdentity],
			[ToIdentity],
			NULLIF(MAX(ISNULL([Reason], '')), '') As [Reason]
		FROM
			Target
		WHERE
			[FromIdentity] <> [ToIdentity]
		GROUP BY
			[FromIdentity],
			[ToIdentity]
	),
	Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Edge]
		WHERE
			[TableName] = 'ADMember'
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
		DST.[Type] = 'isMemberOf'
	WHEN MATCHED AND ISNULL(DST.[Reason], '') <> ISNULL(SRC.[Reason], '') THEN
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
			'isMemberOf',
			'ADMember',
			SRC.[Reason]
		)
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

RETURN 0
