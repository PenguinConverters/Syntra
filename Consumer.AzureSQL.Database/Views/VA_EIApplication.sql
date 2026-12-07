CREATE VIEW [dbo].[VA_EIApplication]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIApplication],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIApplication]
	WHERE
		[EIApplicationDeleted] Is NULL