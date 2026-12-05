CREATE FUNCTION [dbo].[FN_S1Node_Graph]
(
	@Factor CHAR(1) = 'C',
	@MinFactor TINYINT = 1,
	@GroupMembers BIT = 1
)
RETURNS TABLE
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Returns the graph of every attack path to a critical node, as an edge list
--						to draw or to load into a report: every active edge whose target is critical
--						itself or reaches a critical node, so that the edges together hold every path,
--						however many there are, while no path is listed on its own.
--						@Factor C follows confidentiality and integrity, A availability; a node is
--						critical when its factor, or the most a path from it is worth, is
--						@MinFactor or more. An edge counts by the impact of its type: Control gains
--						the target, Rights what the target may do (AFactorRights for A), Availability
--						only the power to destroy the target, for A.
--						@GroupMembers 1 draws as one node per group the members that are not groups,
--						are not critical themselves and lead on only through their membership:
--						Identifier "members of {group}", Members their number, instead of one node and
--						edge each, so a group of fifty thousand users stays one line. An edge into such
--						a member, the contains of its organizational unit or a right on the account,
--						is drawn into "members of {group}" once per source and type, Members the
--						number of members it reaches. 0 lists every member.
--						Nodes are named by Identifier and Label; FromIdentity and ToIdentity relate
--						the rows to VX_S1Node within this database (NULL for a group of members).
--						VX_S1Path returns the single best path of each node instead.
-- ========================================================
RETURN
	WITH Edge As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[ToIdentity],
			EDG.[Type],
			ISNULL(EDG.[Factor], TYP.[Factor]) As [Likelihood]
		FROM
			[dbo].[S1Edge] EDG
		JOIN
			[dbo].[S1EdgeType] TYP
		ON
			TYP.[Name] = EDG.[Type]
		JOIN
			[dbo].[S1Node] FRM
		ON
			FRM.[S1NodeIdentity] = EDG.[FromIdentity]
		JOIN
			[dbo].[S1Node] TOO
		ON
			TOO.[S1NodeIdentity] = EDG.[ToIdentity]
		WHERE
			EDG.[S1EdgeDeleted] Is NULL
		AND
			TYP.[S1EdgeTypeDeleted] Is NULL
		AND
			FRM.[S1NodeDeleted] Is NULL
		AND
			TOO.[S1NodeDeleted] Is NULL
		AND
			FRM.[IsExcluded] = 0
		AND
			ISNULL(EDG.[Factor], TYP.[Factor]) > 0
		AND
			(
				(
					@Factor = 'C'
				AND
					TYP.[Impact] In ('Control', 'Rights')
				AND
					(TOO.[CFactor] >= @MinFactor OR TOO.[CFactorInherited] >= @MinFactor)
				)
			OR
				(
					@Factor = 'A'
				AND
					(
						(TYP.[Impact] = 'Control' AND (TOO.[AFactor] >= @MinFactor OR TOO.[AFactorInherited] >= @MinFactor))
					OR
						(TYP.[Impact] = 'Rights' AND (TOO.[AFactorRights] >= @MinFactor OR TOO.[AFactorInherited] >= @MinFactor))
					OR
						(TYP.[Impact] = 'Availability' AND TOO.[AFactor] >= @MinFactor)
					)
				)
			)
	),
	Role As
	(
		SELECT
			[FromIdentity],
			MAX(IIF([Type] = 'isMemberOf', 0, 1)) As [HoldsRight]
		FROM
			Edge
		GROUP BY
			[FromIdentity]
	),
	Plain As
	(
		SELECT
			ROL.[FromIdentity]
		FROM
			Role ROL
		JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[S1NodeIdentity] = ROL.[FromIdentity]
		WHERE
			@GroupMembers = 1
		AND
			ROL.[HoldsRight] = 0
		AND
			NOD.[Type] <> 'group'
		AND
			IIF(@Factor = 'A', NOD.[AFactor], NOD.[CFactor]) < @MinFactor
	),
	Membership As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[ToIdentity],
			EDG.[Likelihood]
		FROM
			Edge EDG
		JOIN
			Plain PLN
		ON
			PLN.[FromIdentity] = EDG.[FromIdentity]
	),
	Grouped As
	(
		SELECT
			MEM.[ToIdentity],
			MAX(MEM.[Likelihood]) As [Likelihood],
			COUNT(*) As [Members],
			MAX(IIF(@Factor = 'A', FRM.[AFactorInherited], FRM.[CFactorInherited])) As [FactorInherited]
		FROM
			Membership MEM
		JOIN
			[dbo].[S1Node] FRM
		ON
			FRM.[S1NodeIdentity] = MEM.[FromIdentity]
		GROUP BY
			MEM.[ToIdentity]
	),
	Redirected As
	(
		SELECT
			EDG.[FromIdentity],
			EDG.[Type],
			MEM.[ToIdentity] As [GroupIdentity],
			MAX(EDG.[Likelihood]) As [Likelihood],
			COUNT(DISTINCT EDG.[ToIdentity]) As [Members]
		FROM
			Edge EDG
		JOIN
			Membership MEM
		ON
			MEM.[FromIdentity] = EDG.[ToIdentity]
		GROUP BY
			EDG.[FromIdentity],
			EDG.[Type],
			MEM.[ToIdentity]
	)
	SELECT
		@Factor As [Factor],
		EDG.[FromIdentity],
		FRM.[Identifier] As [FromIdentifier],
		FRM.[Label] As [FromLabel],
		FRM.[Type] As [FromType],
		IIF(@Factor = 'A', FRM.[AFactor], FRM.[CFactor]) As [FromFactor],
		IIF(@Factor = 'A', FRM.[AFactorInherited], FRM.[CFactorInherited]) As [FromFactorInherited],
		1 As [Members],
		EDG.[Type] As [EdgeType],
		EDG.[Likelihood],
		EDG.[ToIdentity],
		TOO.[Identifier] As [ToIdentifier],
		TOO.[Label] As [ToLabel],
		TOO.[Type] As [ToType],
		IIF(@Factor = 'A', TOO.[AFactor], TOO.[CFactor]) As [ToFactor],
		IIF(@Factor = 'A', TOO.[AFactorInherited], TOO.[CFactorInherited]) As [ToFactorInherited]
	FROM
		Edge EDG
	JOIN
		[dbo].[S1Node] FRM
	ON
		FRM.[S1NodeIdentity] = EDG.[FromIdentity]
	JOIN
		[dbo].[S1Node] TOO
	ON
		TOO.[S1NodeIdentity] = EDG.[ToIdentity]
	WHERE
		NOT EXISTS (SELECT 1 FROM Plain PLN WHERE PLN.[FromIdentity] = EDG.[FromIdentity])
	AND
		NOT EXISTS (SELECT 1 FROM Plain PLN WHERE PLN.[FromIdentity] = EDG.[ToIdentity])
	UNION ALL
	SELECT
		@Factor,
		NULL,
		LEFT(CONCAT('members of ', TOO.[Identifier]), 1700),
		LEFT(CONCAT(GRP.[Members], IIF(GRP.[Members] = 1, ' member', ' members')), 256),
		'members',
		0,
		GRP.[FactorInherited],
		GRP.[Members],
		'isMemberOf',
		GRP.[Likelihood],
		GRP.[ToIdentity],
		TOO.[Identifier],
		TOO.[Label],
		TOO.[Type],
		IIF(@Factor = 'A', TOO.[AFactor], TOO.[CFactor]),
		IIF(@Factor = 'A', TOO.[AFactorInherited], TOO.[CFactorInherited])
	FROM
		Grouped GRP
	JOIN
		[dbo].[S1Node] TOO
	ON
		TOO.[S1NodeIdentity] = GRP.[ToIdentity]
	UNION ALL
	SELECT
		@Factor,
		RDR.[FromIdentity],
		FRM.[Identifier],
		FRM.[Label],
		FRM.[Type],
		IIF(@Factor = 'A', FRM.[AFactor], FRM.[CFactor]),
		IIF(@Factor = 'A', FRM.[AFactorInherited], FRM.[CFactorInherited]),
		RDR.[Members],
		RDR.[Type],
		RDR.[Likelihood],
		NULL,
		LEFT(CONCAT('members of ', GRP.[Identifier]), 1700),
		LEFT(CONCAT(CNT.[Members], IIF(CNT.[Members] = 1, ' member', ' members')), 256),
		'members',
		0,
		CNT.[FactorInherited]
	FROM
		Redirected RDR
	JOIN
		[dbo].[S1Node] FRM
	ON
		FRM.[S1NodeIdentity] = RDR.[FromIdentity]
	JOIN
		[dbo].[S1Node] GRP
	ON
		GRP.[S1NodeIdentity] = RDR.[GroupIdentity]
	JOIN
		Grouped CNT
	ON
		CNT.[ToIdentity] = RDR.[GroupIdentity]
