CREATE VIEW [dbo].[VA_EIAppRole]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAppRole],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAppRole]
	WHERE
		[EIAppRoleDeleted] Is NULL