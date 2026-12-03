CREATE VIEW [dbo].[VW_S1EdgeType]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [S1EdgeType] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1EdgeTypeRowVersion] As [RowVersion]
	FROM
		[dbo].[S1EdgeType]