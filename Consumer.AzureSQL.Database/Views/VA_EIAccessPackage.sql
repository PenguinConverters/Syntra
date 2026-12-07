CREATE VIEW [dbo].[VA_EIAccessPackage]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAccessPackage],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAccessPackage]
	WHERE
		[EIAccessPackageDeleted] Is NULL