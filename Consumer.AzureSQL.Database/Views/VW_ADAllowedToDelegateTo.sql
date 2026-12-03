CREATE VIEW [dbo].[VW_ADAllowedToDelegateTo]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Base view over [ADAllowedToDelegateTo] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[ADAllowedToDelegateToRowVersion] As [RowVersion]
	FROM
		[dbo].[ADAllowedToDelegateTo]