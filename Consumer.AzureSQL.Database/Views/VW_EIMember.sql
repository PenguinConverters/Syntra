CREATE VIEW [dbo].[VW_EIMember]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIMember] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIMemberRowVersion] As [RowVersion]
	FROM
		[dbo].[EIMember]