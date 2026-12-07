CREATE VIEW [dbo].[VW_EIDevice]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIDevice] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIDeviceRowVersion] As [RowVersion]
	FROM
		[dbo].[EIDevice]