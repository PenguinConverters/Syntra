CREATE VIEW [dbo].[VA_EIAppRoleAssignment]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Active rows of [VW_EIAppRoleAssignment],
--						excluding soft-deleted records
-- ========================================================
	SELECT
		*
	FROM
		[dbo].[VW_EIAppRoleAssignment]
	WHERE
		[EIAppRoleAssignmentDeleted] Is NULL