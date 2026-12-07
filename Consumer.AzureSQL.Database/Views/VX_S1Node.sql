CREATE VIEW [dbo].[VX_S1Node]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the active nodes of the security graph with their risk, 0 to 100:
--						CFactorOverall		the higher of the own CFactor and the inherited one:
--											how sensitive what the node is or reaches
--						AFactorOverall		the same for availability
--						RiskFactor			the higher of both
--						IsEscalation		1 when the node reaches more than it is: its inherited
--											factor exceeds its own - a principal whose compromise
--											leads further, the start of a lateral movement path
--						with the first step and the end of the single most critical path of each.
--						Order by RiskFactor and IsEscalation to rank attack paths; FN_S1Node_Path
--						lists a path step by step, FN_S1Node_Reach everything a principal reaches.
-- ========================================================
	SELECT
		NOD.[S1NodeId],
		NOD.[S1NodeIdentity],
		NSP.[Name] As [Namespace],
		NSP.[Type] As [NamespaceType],
		NOD.[NativeId],
		NOD.[TableName],
		NOD.[Type],
		NOD.[Identifier],
		NOD.[Label],
		NOD.[DisplayName],
		NOD.[objectGUID],
		NOD.[objectSID],
		NOD.[distinguishedName],
		NOD.[DomainFQDN],
		NOD.[IsExcluded],
		NOD.[Impact],
		NOD.[CFactor],
		NOD.[CFactorInherited],
		FCT.[CFactorOverall],
		NOD.[AFactor],
		NOD.[AFactorInherited],
		FCT.[AFactorOverall],
		IIF(FCT.[CFactorOverall] > FCT.[AFactorOverall], FCT.[CFactorOverall], FCT.[AFactorOverall]) As [RiskFactor],
		IIF(NOD.[CFactorInherited] > NOD.[CFactor] OR NOD.[AFactorInherited] > NOD.[AFactor], 1, 0) As [IsEscalation],
		NOD.[CHops],
		NOD.[CNextEdgeType],
		NOD.[CNextIdentity],
		CNX.[Identifier] As [CNextIdentifier],
		CNX.[Label] As [CNextLabel],
		NOD.[CTargetIdentity],
		CTG.[Identifier] As [CTargetIdentifier],
		CTG.[Label] As [CTargetLabel],
		CTG.[CFactor] As [CTargetCFactor],
		NOD.[AHops],
		NOD.[ANextEdgeType],
		NOD.[ANextIdentity],
		ANX.[Identifier] As [ANextIdentifier],
		ANX.[Label] As [ANextLabel],
		NOD.[ATargetIdentity],
		ATG.[Identifier] As [ATargetIdentifier],
		ATG.[Label] As [ATargetLabel],
		ATG.[AFactor] As [ATargetAFactor],
		ATG.[Impact] As [ATargetImpact]
	FROM
		[dbo].[VA_S1Node] NOD
	CROSS APPLY
		(
			SELECT
				IIF(NOD.[CFactorInherited] > NOD.[CFactor], NOD.[CFactorInherited], NOD.[CFactor]) As [CFactorOverall],
				IIF(NOD.[AFactorInherited] > NOD.[AFactor], NOD.[AFactorInherited], NOD.[AFactor]) As [AFactorOverall]
		) FCT
	JOIN
		[dbo].[S1Namespace] NSP
	ON
		NSP.[S1NamespaceIdentity] = NOD.[NamespaceIdentity]
	LEFT JOIN
		[dbo].[S1Node] CNX
	ON
		CNX.[S1NodeIdentity] = NOD.[CNextIdentity]
	LEFT JOIN
		[dbo].[S1Node] CTG
	ON
		CTG.[S1NodeIdentity] = NOD.[CTargetIdentity]
	LEFT JOIN
		[dbo].[S1Node] ANX
	ON
		ANX.[S1NodeIdentity] = NOD.[ANextIdentity]
	LEFT JOIN
		[dbo].[S1Node] ATG
	ON
		ATG.[S1NodeIdentity] = NOD.[ATargetIdentity]
