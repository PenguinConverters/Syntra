CREATE VIEW [dbo].[VW_EIDirectoryAudit]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIDirectoryAudit] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIDirectoryAuditRowVersion] As [RowVersion]
	FROM
		[dbo].[EIDirectoryAudit]