CREATE VIEW [dbo].[VA_S1IdentitySummary]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.05
-- Project:				Syntra
-- Description:			Returns the identity and access figures of FN_S1IdentitySummary for the
--						current month to date (UTC) in one row, one column per figure, to load into a
--						report without parameters: the state now, and the joiners and leavers of the
--						month so far. Call FN_S1IdentitySummary for a past month, the users of a
--						location or a naming pattern of service accounts.
-- ========================================================
	SELECT
		SMY.*
	FROM
		[dbo].[FN_S1IdentitySummary](CAST(SYSUTCDATETIME() As DATE), NULL, NULL) SMY
