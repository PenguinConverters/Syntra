CREATE VIEW [dbo].[VA_EIAuthenticationMethod]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAuthenticationMethod],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAuthenticationMethod]
	WHERE
		[EIAuthenticationMethodDeleted] Is NULL