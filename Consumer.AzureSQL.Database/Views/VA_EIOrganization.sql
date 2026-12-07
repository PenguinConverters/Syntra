CREATE VIEW [dbo].[VA_EIOrganization]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIOrganization],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIOrganization]
	WHERE
		[EIOrganizationDeleted] Is NULL