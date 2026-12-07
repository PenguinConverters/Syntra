CREATE VIEW [dbo].[VW_EIAdministrativeUnit]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAdministrativeUnit] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAdministrativeUnitRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAdministrativeUnit]