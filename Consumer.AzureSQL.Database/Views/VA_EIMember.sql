CREATE VIEW [dbo].[VA_EIMember]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIMember],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIMember]
	WHERE
		[EIMemberDeleted] Is NULL