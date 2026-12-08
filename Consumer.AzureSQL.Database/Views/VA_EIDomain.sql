CREATE VIEW [dbo].[VA_EIDomain]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIDomain],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIDomain]
	WHERE
		[EIDomainDeleted] Is NULL