CREATE VIEW [dbo].[VW_S1Namespace]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Base view over [S1Namespace] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[S1NamespaceRowVersion] As [RowVersion]
	FROM
		[dbo].[S1Namespace]