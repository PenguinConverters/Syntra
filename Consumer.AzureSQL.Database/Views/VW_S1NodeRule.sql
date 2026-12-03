CREATE VIEW [dbo].[VW_S1NodeRule]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [S1NodeRule] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1NodeRuleRowVersion] As [RowVersion]
	FROM
		[dbo].[S1NodeRule]