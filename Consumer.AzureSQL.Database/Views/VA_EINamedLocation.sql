CREATE VIEW [dbo].[VA_EINamedLocation]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EINamedLocation],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EINamedLocation]
	WHERE
		[EINamedLocationDeleted] Is NULL