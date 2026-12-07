CREATE VIEW [dbo].[VW_EIAppRole]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAppRole] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAppRoleRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAppRole]