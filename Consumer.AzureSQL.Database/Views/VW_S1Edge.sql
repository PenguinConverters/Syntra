CREATE VIEW [dbo].[VW_S1Edge]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [S1Edge] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1EdgeRowVersion] As [RowVersion]
	FROM
		[dbo].[S1Edge]