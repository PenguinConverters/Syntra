CREATE VIEW [dbo].[VA_ADAllowedToDelegateTo]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Active rows of [VW_ADAllowedToDelegateTo],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_ADAllowedToDelegateTo]
	WHERE
		[ADAllowedToDelegateToDeleted] Is NULL