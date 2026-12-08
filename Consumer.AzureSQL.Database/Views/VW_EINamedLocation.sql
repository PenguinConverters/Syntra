CREATE VIEW [dbo].[VW_EINamedLocation]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EINamedLocation] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EINamedLocationRowVersion] As [RowVersion]
	FROM
		[dbo].[EINamedLocation]