CREATE VIEW [dbo].[VW_S1EdgeRule]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [S1EdgeRule] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1EdgeRuleRowVersion] As [RowVersion]
	FROM
		[dbo].[S1EdgeRule]