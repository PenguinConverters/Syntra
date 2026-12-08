CREATE VIEW [dbo].[VA_EIOwner]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIOwner],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIOwner]
	WHERE
		[EIOwnerDeleted] Is NULL