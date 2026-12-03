CREATE VIEW [dbo].[VA_S1Edge]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_S1Edge],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1Edge]
	WHERE
		[S1EdgeDeleted] Is NULL