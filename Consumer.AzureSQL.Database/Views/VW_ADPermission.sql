CREATE VIEW [dbo].[VW_ADPermission]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [ADPermission] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[ADPermissionRowVersion] As [RowVersion]
	FROM
		[dbo].[ADPermission]