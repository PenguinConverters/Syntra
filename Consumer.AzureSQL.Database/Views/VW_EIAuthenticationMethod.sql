CREATE VIEW [dbo].[VW_EIAuthenticationMethod]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAuthenticationMethod] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAuthenticationMethodRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAuthenticationMethod]