CREATE VIEW [dbo].[VW_EIOrganization]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIOrganization] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIOrganizationRowVersion] As [RowVersion]
	FROM
		[dbo].[EIOrganization]