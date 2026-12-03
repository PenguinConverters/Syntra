CREATE PROCEDURE [dbo].[SP_S1Graph_From_AD_MERGE]
(
	@MaxHops TINYINT = 32
)
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Rebuilds the security graph from the synchronized Active Directory tables and
--						scores it, in the order the steps depend on each other:
--						1 SP_S1Node_From_AD_MERGE					nodes
--						2 SP_S1Node_Factor_UPDATE					rules: tier 0 and excluded nodes
--						3 SP_S1Edge_From_ADPermission_MERGE		rights, through S1EdgeRule
--						4 SP_S1Edge_From_ADDelegation_MERGE		Kerberos delegation
--						5 SP_S1Edge_contains_From_AD_MERGE			containers
--						6 SP_S1Edge_isMemberOf_From_ADMember_MERGE	memberships, nested and implicit
--						7 SP_S1Node_Factor_UPDATE					own factors with what the edges hold
--						8 SP_S1Node_FactorInherited_UPDATE			inherited factors and best paths
--						Nodes and edges of other sources are kept and scored with the rest.
--						Run it after the synchronization of the AD tables.
-- ========================================================
	SET NOCOUNT ON

	EXEC [dbo].[SP_S1Node_From_AD_MERGE]
	EXEC [dbo].[SP_S1Node_Factor_UPDATE]
	EXEC [dbo].[SP_S1Edge_From_ADPermission_MERGE]
	EXEC [dbo].[SP_S1Edge_From_ADDelegation_MERGE]
	EXEC [dbo].[SP_S1Edge_contains_From_AD_MERGE]
	EXEC [dbo].[SP_S1Edge_isMemberOf_From_ADMember_MERGE]
	EXEC [dbo].[SP_S1Node_Factor_UPDATE]
	EXEC [dbo].[SP_S1Node_FactorInherited_UPDATE] @MaxHops = @MaxHops

RETURN 0
