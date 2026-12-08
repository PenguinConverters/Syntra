CREATE VIEW [dbo].[VW_EIDirectoryRole]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIDirectoryRole] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIDirectoryRoleRowVersion] As [RowVersion]
	FROM
		[dbo].[EIDirectoryRole]