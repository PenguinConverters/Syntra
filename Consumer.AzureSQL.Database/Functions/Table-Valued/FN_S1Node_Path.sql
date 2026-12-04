CREATE FUNCTION [dbo].[FN_S1Node_Path]
(
	@Principal VARCHAR(1700),
	@Factor CHAR(1) = 'C'
)
RETURNS TABLE
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the single most critical path of the named node, one row per step,
--						as SP_S1Node_FactorInherited_UPDATE found it: @Factor C follows CNextIdentity
--						to the node of the highest CFactor it reaches weighed by likelihood
--						(confidentiality and integrity), A follows ANextIdentity (availability).
--						Step 0 is the node itself; EdgeType is the step from the row before.
--						Likelihood is the product of the steps so far, Risk what the path is worth
--						when it ends at that node. The node is named as FN_S1Node_Find takes it.
-- ========================================================
RETURN
	WITH Step As
	(
		SELECT
			0 As [Step],
			NOD.[S1NodeIdentity],
			CAST(NULL As VARCHAR(40)) As [EdgeType],
			CAST(1.0 As FLOAT) As [Likelihood],
			IIF(@Factor = 'A', NOD.[ANextIdentity], NOD.[CNextIdentity]) As [NextIdentity],
			IIF(@Factor = 'A', NOD.[ANextEdgeType], NOD.[CNextEdgeType]) As [NextEdgeType],
			IIF(@Factor = 'A', NOD.[ANextFactor], NOD.[CNextFactor]) As [NextFactor],
			IIF(@Factor = 'A', NOD.[ATargetIdentity], NOD.[CTargetIdentity]) As [TargetIdentity]
		FROM
			[dbo].[FN_S1Node_Find](@Principal) FND
		JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[S1NodeIdentity] = FND.[S1NodeIdentity]
		UNION ALL
		SELECT
			STP.[Step] + 1,
			NOD.[S1NodeIdentity],
			STP.[NextEdgeType],
			STP.[Likelihood] * STP.[NextFactor] / 100.0,
			IIF(@Factor = 'A', NOD.[ANextIdentity], NOD.[CNextIdentity]),
			IIF(@Factor = 'A', NOD.[ANextEdgeType], NOD.[CNextEdgeType]),
			IIF(@Factor = 'A', NOD.[ANextFactor], NOD.[CNextFactor]),
			STP.[TargetIdentity]
		FROM
			Step STP
		JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[S1NodeIdentity] = STP.[NextIdentity]
		WHERE
			STP.[S1NodeIdentity] <> STP.[TargetIdentity]
		AND
			STP.[Step] < 64
	)
	SELECT
		STP.[Step],
		STP.[S1NodeIdentity],
		NOD.[Identifier],
		NOD.[Label],
		NOD.[DisplayName],
		NOD.[Type],
		STP.[EdgeType],
		STP.[Likelihood],
		NOD.[CFactor],
		NOD.[AFactor],
		NOD.[Impact],
		CAST(ROUND(STP.[Likelihood] * IIF(@Factor = 'A', NOD.[AFactor], NOD.[CFactor]), 0) As TINYINT) As [Risk],
		IIF(STP.[S1NodeIdentity] = STP.[TargetIdentity], 1, 0) As [IsTarget]
	FROM
		Step STP
	JOIN
		[dbo].[S1Node] NOD
	ON
		NOD.[S1NodeIdentity] = STP.[S1NodeIdentity]
