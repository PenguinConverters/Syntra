CREATE VIEW [dbo].[VW_EIOwner]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIOwner] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIOwnerRowVersion] As [RowVersion]
	FROM
		[dbo].[EIOwner]