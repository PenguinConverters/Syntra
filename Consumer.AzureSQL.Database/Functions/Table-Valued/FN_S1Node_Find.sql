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
-- Description:			Returns the S1Node a person or a source names: by its Identifier
--						(CONTOSO\eve, contoso.com/Groups/Tier1), else by any of its aliases in
--						S1NodeAlias - objectGUID, objectSID, the NT logon name as Windows writes it,
--						userPrincipalName, distinguishedName, host name. An Identifier wins over an
--						alias; where a SID names a principal and the foreign security principal
--						standing for it, the principal is returned. A well-known SID or
--						BUILTIN\Administrators names a node in every domain: name it by its
--						Identifier (CONTOSO\Authenticated Users) to choose the domain.
-- ========================================================
RETURN
	SELECT TOP (1)
		FND.[S1NodeIdentity]
	FROM
		(
			SELECT
				NOD.[S1NodeIdentity],
				0 As [Match],
				NOD.[Type]
			FROM
				[dbo].[S1Node] NOD
			WHERE
				NOD.[Identifier] = @Principal
			AND
				NOD.[S1NodeDeleted] Is NULL
			UNION ALL
			SELECT
				NOD.[S1NodeIdentity],
				1,
				NOD.[Type]
			FROM
				[dbo].[S1NodeAlias] ALS
			JOIN
				[dbo].[S1Node] NOD
			ON
				NOD.[S1NodeIdentity] = ALS.[NodeIdentity]
			WHERE
				ALS.[Value] = @Principal
			AND
				ALS.[S1NodeAliasDeleted] Is NULL
			AND
				NOD.[S1NodeDeleted] Is NULL
		) FND
	ORDER BY
		FND.[Match],
		IIF(FND.[Type] In ('foreignSecurityPrincipal', 'unresolved'), 1, 0),
		FND.[S1NodeIdentity]
