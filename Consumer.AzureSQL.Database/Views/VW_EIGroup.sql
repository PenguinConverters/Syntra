CREATE VIEW [dbo].[VW_EIGroup]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIGroup] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIGroupRowVersion] As [RowVersion]
	FROM
		[dbo].[EIGroup]