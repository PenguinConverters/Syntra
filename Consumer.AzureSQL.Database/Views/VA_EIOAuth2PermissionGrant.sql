CREATE VIEW [dbo].[VA_EIOAuth2PermissionGrant]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIOAuth2PermissionGrant],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIOAuth2PermissionGrant]
	WHERE
		[EIOAuth2PermissionGrantDeleted] Is NULL