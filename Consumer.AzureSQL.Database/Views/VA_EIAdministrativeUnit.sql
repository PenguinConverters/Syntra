CREATE VIEW [dbo].[VA_EIAdministrativeUnit]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAdministrativeUnit],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAdministrativeUnit]
	WHERE
		[EIAdministrativeUnitDeleted] Is NULL