CREATE VIEW [dbo].[VW_EIUser]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIUser] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIUserRowVersion] As [RowVersion]
	FROM
		[dbo].[EIUser]