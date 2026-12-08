CREATE VIEW [dbo].[VW_EIAppRoleAssignment]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Base view over [EIAppRoleAssignment] adding
--						a RowVersion alias
-- ========================================================
	SELECT
		*,
		[EIAppRoleAssignmentRowVersion] As [RowVersion]
	FROM
		[dbo].[EIAppRoleAssignment]