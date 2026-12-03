CREATE VIEW [dbo].[VA_S1Node]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_S1Node],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1Node]
	WHERE
		[S1NodeDeleted] Is NULL