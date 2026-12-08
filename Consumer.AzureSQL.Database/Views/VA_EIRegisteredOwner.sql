CREATE VIEW [dbo].[VA_EIRegisteredOwner]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIRegisteredOwner],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIRegisteredOwner]
	WHERE
		[EIRegisteredOwnerDeleted] Is NULL