CREATE VIEW [dbo].[VA_EIDirectoryAudit]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIDirectoryAudit],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIDirectoryAudit]
	WHERE
		[EIDirectoryAuditDeleted] Is NULL