CREATE VIEW [dbo].[VA_S1NodeRule]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_S1NodeRule],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1NodeRule]
	WHERE
		[S1NodeRuleDeleted] Is NULL