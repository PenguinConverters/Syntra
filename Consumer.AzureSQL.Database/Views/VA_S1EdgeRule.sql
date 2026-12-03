CREATE VIEW [dbo].[VA_S1EdgeRule]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_S1EdgeRule],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1EdgeRule]
	WHERE
		[S1EdgeRuleDeleted] Is NULL