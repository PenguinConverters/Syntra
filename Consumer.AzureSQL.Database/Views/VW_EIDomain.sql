CREATE VIEW [dbo].[VW_EIDomain]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIDomain] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIDomainRowVersion] As [RowVersion]
	FROM
		[dbo].[EIDomain]