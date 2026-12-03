CREATE VIEW [dbo].[VA_ADPermission]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_ADPermission],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_ADPermission]
	WHERE
		[ADPermissionDeleted] Is NULL