CREATE VIEW [dbo].[VA_EIAccessPackageAssignmentRequest]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAccessPackageAssignmentRequest],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAccessPackageAssignmentRequest]
	WHERE
		[EIAccessPackageAssignmentRequestDeleted] Is NULL