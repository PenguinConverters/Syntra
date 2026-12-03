CREATE FUNCTION [dbo].[FN_S1Node_Find]
(
	@Principal VARCHAR(1700)
)
RETURNS TABLE
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns the S1Node a person names: by NodeKey, objectGUID, objectSID,
--						distinguishedName or Identifier (DOMAIN\name). Where a SID names a principal
--						and the foreign security principal standing for it, the principal is returned.
-- ========================================================
RETURN
	SELECT TOP (1)
		[S1NodeIdentity]
	FROM
		[dbo].[S1Node]
	WHERE
		[S1NodeDeleted] Is NULL
	AND
		(
			[NodeKey] = @Principal
		OR
			[objectGUID] = @Principal
		OR
			[objectSID] = @Principal
		OR
			[distinguishedName] = @Principal
		OR
			[Identifier] = @Principal
		)
	ORDER BY
		IIF([Type] In ('foreignSecurityPrincipal', 'unresolved'), 1, 0),
		[S1NodeIdentity]
