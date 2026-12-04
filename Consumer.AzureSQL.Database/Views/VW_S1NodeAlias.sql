CREATE VIEW [dbo].[VW_S1NodeAlias]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Base view over [S1NodeAlias] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1NodeAliasRowVersion] As [RowVersion]
	FROM
		[dbo].[S1NodeAlias]