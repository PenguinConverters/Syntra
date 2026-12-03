CREATE VIEW [dbo].[VA_S1EdgeType]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_S1EdgeType],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1EdgeType]
	WHERE
		[S1EdgeTypeDeleted] Is NULL