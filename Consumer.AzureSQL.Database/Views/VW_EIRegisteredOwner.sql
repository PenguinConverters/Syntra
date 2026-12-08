CREATE VIEW [dbo].[VW_EIRegisteredOwner]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIRegisteredOwner] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIRegisteredOwnerRowVersion] As [RowVersion]
	FROM
		[dbo].[EIRegisteredOwner]