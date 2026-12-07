CREATE VIEW [dbo].[VA_S1IdentitySummary]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.05
-- Project:				Syntra
-- Description:			Returns the identity and access figures of FN_S1IdentitySummary for the last
--						30 days up to now (UTC) in one row, one column per figure, to load into a
--						report without parameters: the state now, and the joiners and leavers of the
--						last 30 days. VA_S1IdentitySummaryOffset returns other spans side by side; call
--						FN_S1IdentitySummary for any period, the users of a location or a naming
--						pattern of service accounts.
-- ========================================================
	SELECT
		SMY.*
	FROM
		[dbo].[FN_S1IdentitySummary](NULL, NULL, NULL, NULL) SMY
