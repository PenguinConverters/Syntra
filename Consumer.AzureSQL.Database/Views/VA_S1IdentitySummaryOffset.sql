CREATE VIEW [dbo].[VA_S1IdentitySummaryOffset]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Returns the identity and access figures of FN_S1IdentitySummary for the last
--						7, 30, 90, 180 and 365 days up to now (UTC), one row per span, OffsetDays the
--						number of days: a report filters or slices on OffsetDays to show the joiners
--						and leavers of the span it chooses. The ...Count columns are the state now in
--						every row; the ...Monthly columns are those of the span. Call
--						FN_S1IdentitySummary(DATEADD(DAY, -{days}, SYSUTCDATETIME()), NULL, NULL, NULL)
--						for another span.
-- ========================================================
	SELECT
		OFS.[OffsetDays],
		SMY.*
	FROM
		(
			VALUES
				(7),
				(30),
				(90),
				(180),
				(365)
		) OFS ([OffsetDays])
	CROSS APPLY
		[dbo].[FN_S1IdentitySummary](DATEADD(DAY, -OFS.[OffsetDays], SYSUTCDATETIME()), NULL, NULL, NULL) SMY
