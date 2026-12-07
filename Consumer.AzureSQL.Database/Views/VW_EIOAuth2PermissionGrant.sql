CREATE VIEW [dbo].[VW_EIOAuth2PermissionGrant]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIOAuth2PermissionGrant] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIOAuth2PermissionGrantRowVersion] As [RowVersion]
	FROM
		[dbo].[EIOAuth2PermissionGrant]