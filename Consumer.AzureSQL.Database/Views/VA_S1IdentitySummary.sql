CREATE VIEW [dbo].[VA_S1IdentitySummary]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.05
-- Project:				Syntra
-- Description:			Returns the identity and access figures of FN_S1IdentitySummary for the last
--						calendar month (UTC) in one row, one column per figure, to load into a report
--						without parameters. Call FN_S1IdentitySummary for another month, the users of
--						a location or a naming pattern of service accounts.
-- ========================================================
	SELECT
		SMY.*
	FROM
		[dbo].[FN_S1IdentitySummary](NULL, NULL, NULL) SMY
