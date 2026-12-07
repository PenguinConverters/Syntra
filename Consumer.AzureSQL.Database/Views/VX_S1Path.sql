CREATE VIEW [dbo].[VX_S1Path]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the steps of the single most critical path of every active node, one row
--						per node and factor: the edge from the node to the next node of its path, for
--						the CFactor (Factor 'C') and for the AFactor (Factor 'A'). Following ToIdentity
--						from row to row walks a path to its target, so the rows together form the graph
--						of the attack paths - a small edge list to draw or to load into a report, where
--						S1Edge holds every edge. It is the best path of each node, not every path:
--						FN_S1Node_Graph returns every edge on a path to a critical node.
--						FromFactor, ToFactor		what compromising the node itself costs
--						FromFactorInherited			the worst the node reaches through this path
--						IsEscalation				1 when the From node reaches more than it is
--						Likelihood					how likely the step is taken, 0 to 100
--						Hops, Target...				the length and the end of the path from the From node
--						Filter on IsEscalation = 1 for the paths that lead somewhere, on Factor for one
--						factor, or on FromType for the principals the paths start at.
-- ========================================================
	SELECT
		PTH.[Factor],
		NOD.[S1NodeIdentity] As [FromIdentity],
		NOD.[Identifier] As [FromIdentifier],
		NOD.[Label] As [FromLabel],
		NOD.[DisplayName] As [FromDisplayName],
		NOD.[Type] As [FromType],
		PTH.[Own] As [FromFactor],
		PTH.[Inherited] As [FromFactorInherited],
		IIF(PTH.[Inherited] > PTH.[Own], 1, 0) As [IsEscalation],
		PTH.[EdgeType],
		PTH.[Likelihood],
		TOO.[S1NodeIdentity] As [ToIdentity],
		TOO.[Identifier] As [ToIdentifier],
		TOO.[Label] As [ToLabel],
		TOO.[DisplayName] As [ToDisplayName],
		TOO.[Type] As [ToType],
		IIF(PTH.[Factor] = 'C', TOO.[CFactor], TOO.[AFactor]) As [ToFactor],
		IIF(PTH.[Factor] = 'C', TOO.[CFactorInherited], TOO.[AFactorInherited]) As [ToFactorInherited],
		PTH.[Hops],
		TGT.[S1NodeIdentity] As [TargetIdentity],
		TGT.[Identifier] As [TargetIdentifier],
		TGT.[Label] As [TargetLabel],
		TGT.[Type] As [TargetType],
		IIF(PTH.[Factor] = 'C', TGT.[CFactor], TGT.[AFactor]) As [TargetFactor],
		TGT.[Impact] As [TargetImpact]
	FROM
		[dbo].[VA_S1Node] NOD
	CROSS APPLY
		(
			VALUES
				('C', NOD.[CFactor], NOD.[CFactorInherited], NOD.[CNextIdentity], NOD.[CNextEdgeType], NOD.[CNextFactor], NOD.[CTargetIdentity], NOD.[CHops]),
				('A', NOD.[AFactor], NOD.[AFactorInherited], NOD.[ANextIdentity], NOD.[ANextEdgeType], NOD.[ANextFactor], NOD.[ATargetIdentity], NOD.[AHops])
		) PTH ([Factor], [Own], [Inherited], [NextIdentity], [EdgeType], [Likelihood], [TargetIdentity], [Hops])
	JOIN
		[dbo].[S1Node] TOO
	ON
		TOO.[S1NodeIdentity] = PTH.[NextIdentity]
	LEFT JOIN
		[dbo].[S1Node] TGT
	ON
		TGT.[S1NodeIdentity] = PTH.[TargetIdentity]
