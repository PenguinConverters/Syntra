CREATE VIEW [dbo].[VW_S1Node]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [S1Node] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1NodeRowVersion] As [RowVersion]
	FROM
		[dbo].[S1Node]