CREATE VIEW [dbo].[VA_EIDevice]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIDevice],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIDevice]
	WHERE
		[EIDeviceDeleted] Is NULL