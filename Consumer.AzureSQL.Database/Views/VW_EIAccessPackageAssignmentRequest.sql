CREATE VIEW [dbo].[VW_EIAccessPackageAssignmentRequest]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAccessPackageAssignmentRequest] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAccessPackageAssignmentRequestRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAccessPackageAssignmentRequest]