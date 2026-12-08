CREATE VIEW [dbo].[VW_EIServicePrincipal]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIServicePrincipal] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIServicePrincipalRowVersion] As [RowVersion]
	FROM
		[dbo].[EIServicePrincipal]