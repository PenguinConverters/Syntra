CREATE VIEW [dbo].[VA_EIDirectoryRole]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIDirectoryRole],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIDirectoryRole]
	WHERE
		[EIDirectoryRoleDeleted] Is NULL