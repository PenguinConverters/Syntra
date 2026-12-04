CREATE VIEW [dbo].[VA_S1NodeAlias]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Active rows of [VW_S1NodeAlias],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1NodeAlias]
	WHERE
		[S1NodeAliasDeleted] Is NULL