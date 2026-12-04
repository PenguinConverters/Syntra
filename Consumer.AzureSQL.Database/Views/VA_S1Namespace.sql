CREATE VIEW [dbo].[VA_S1Namespace]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Active rows of [VW_S1Namespace],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_S1Namespace]
	WHERE
		[S1NamespaceDeleted] Is NULL