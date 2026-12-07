CREATE VIEW [dbo].[VA_EIServicePrincipal]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIServicePrincipal],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIServicePrincipal]
	WHERE
		[EIServicePrincipalDeleted] Is NULL