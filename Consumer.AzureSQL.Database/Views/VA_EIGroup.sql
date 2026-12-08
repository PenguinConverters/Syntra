CREATE VIEW [dbo].[VA_EIGroup]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIGroup],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIGroup]
	WHERE
		[EIGroupDeleted] Is NULL