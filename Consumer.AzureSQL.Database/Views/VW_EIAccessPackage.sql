CREATE VIEW [dbo].[VW_EIAccessPackage]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAccessPackage] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAccessPackageRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAccessPackage]