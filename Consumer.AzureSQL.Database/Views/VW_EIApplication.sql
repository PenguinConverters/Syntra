CREATE VIEW [dbo].[VW_EIApplication]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIApplication] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIApplicationRowVersion] As [RowVersion]
	FROM
		[dbo].[EIApplication]