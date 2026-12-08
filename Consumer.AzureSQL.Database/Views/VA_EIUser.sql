CREATE VIEW [dbo].[VA_EIUser]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIUser],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIUser]
	WHERE
		[EIUserDeleted] Is NULL