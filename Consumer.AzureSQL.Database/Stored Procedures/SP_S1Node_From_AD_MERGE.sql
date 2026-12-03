CREATE PROCEDURE [dbo].[SP_S1Node_From_AD_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Node rows of the synchronized Active Directory domains:
--						the security principals of ADUser, ADComputer, ADGroupManagedServiceAccount,
--						ADGroup and ADForeignSecurityPrincipals, the organizational units, every object
--						ADPermission holds rights of, the members ADMember names that no principal table
--						holds, the trustees of ADPermission that are no object (well-known SIDs), and
--						every container above them up to the domain. A node is keyed by its objectGUID
--						where one is known, else by SID:{sid} or DN:{distinguishedName}.
--						Nodes of other sources (TableName outside the list below) are left alone.
-- ========================================================
	SET NOCOUNT ON

	CREATE TABLE #Node
	(
		[NodeKey] VARCHAR(450) NOT NULL PRIMARY KEY,
		[TableName] VARCHAR(128) NOT NULL,
		[Type] VARCHAR(64) NOT NULL,
		[Identifier] VARCHAR(1700) NOT NULL,
		[DisplayName] VARCHAR(256) NULL,
		[objectGUID] VARCHAR(36) NULL,
		[objectSID] VARCHAR(184) NULL,
		[distinguishedName] VARCHAR(1700) NULL,
		[objectClass] VARCHAR(500) NULL,
		[DomainFQDN] VARCHAR(256) NULL
	)

	CREATE TABLE #Principal
	(
		[TableName] VARCHAR(128) NOT NULL,
		[objectGUID] VARCHAR(36) NOT NULL,
		[objectSID] VARCHAR(184) NULL,
		[distinguishedName] VARCHAR(1700) NULL,
		[msDS-PrincipalName] VARCHAR(1700) NULL,
		[displayName] VARCHAR(256) NULL,
		[objectClass] VARCHAR(500) NULL,
		[DomainFQDN] VARCHAR(256) NULL,
		[Priority] TINYINT NOT NULL
	)

	INSERT INTO #Principal
	SELECT 'ADUser', LOWER([objectGUID]), [objectSID], [distinguishedName], [msDS-PrincipalName], LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADUserDomainFQDN], 1 FROM [dbo].[VA_ADUser]
	UNION ALL
	SELECT 'ADComputer', LOWER([objectGUID]), [objectSID], [distinguishedName], [msDS-PrincipalName], LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADComputerDomainFQDN], 1 FROM [dbo].[VA_ADComputer]
	UNION ALL
	SELECT 'ADGroupManagedServiceAccount', LOWER([objectGUID]), [objectSID], [distinguishedName], [msDS-PrincipalName], LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADGroupManagedServiceAccountDomainFQDN], 1 FROM [dbo].[VA_ADGroupManagedServiceAccount]
	UNION ALL
	SELECT 'ADGroup', LOWER([objectGUID]), [objectSID], [distinguishedName], [msDS-PrincipalName], LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADGroupDomainFQDN], 1 FROM [dbo].[VA_ADGroup]
	UNION ALL
	SELECT 'ADForeignSecurityPrincipals', LOWER([objectGUID]), [objectSID], [distinguishedName], COALESCE([msDS-PrincipalName], [objectSID]), LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADForeignSecurityPrincipalsDomainFQDN], 2 FROM [dbo].[VA_ADForeignSecurityPrincipals]
	UNION ALL
	SELECT 'ADOrganizationalUnit', LOWER([objectGUID]), NULL, [distinguishedName], [distinguishedName], LEFT(COALESCE([displayName], [cn]), 256), [objectClass], [ADOrganizationalUnitDomainFQDN], 3 FROM [dbo].[VA_ADOrganizationalUnit]
	UNION ALL
	SELECT DISTINCT 'ADPermission', LOWER([objectGUID]), NULL, [distinguishedName], [distinguishedName], NULL, NULL, [ADPermissionDomainFQDN], 4 FROM [dbo].[VA_ADPermission]

	;WITH Ranked As
	(
		SELECT
			*,
			ROW_NUMBER() OVER (PARTITION BY [objectGUID] ORDER BY [Priority]) As [Rank]
		FROM
			#Principal
	)
	INSERT INTO #Node ([NodeKey], [TableName], [Type], [Identifier], [DisplayName], [objectGUID], [objectSID], [distinguishedName], [objectClass], [DomainFQDN])
	SELECT
		[objectGUID],
		[TableName],
		CASE
			WHEN [objectClass] LIKE '[[]%"]' THEN RIGHT(LEFT([objectClass], LEN([objectClass]) - 2), CHARINDEX('"', REVERSE(LEFT([objectClass], LEN([objectClass]) - 2))) - 1)
			WHEN [objectClass] Is NOT NULL THEN [objectClass]
			WHEN [distinguishedName] LIKE 'OU=%' THEN 'organizationalUnit'
			WHEN [distinguishedName] LIKE 'DC=%' THEN 'domainDNS'
			ELSE 'container'
		END,
		COALESCE([msDS-PrincipalName], [objectSID], [distinguishedName], [objectGUID]),
		[displayName],
		[objectGUID],
		[objectSID],
		[distinguishedName],
		[objectClass],
		[DomainFQDN]
	FROM
		Ranked
	WHERE
		[Rank] = 1

	INSERT INTO #Node ([NodeKey], [TableName], [Type], [Identifier], [objectSID], [distinguishedName], [DomainFQDN])
	SELECT
		IIF(LEN(MBR.[memberDistinguishedName]) <= 446, CONCAT('DN:', MBR.[memberDistinguishedName]), CONCAT('DNH:', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', MBR.[memberDistinguishedName]), 2))),
		'ADMember',
		IIF(MBR.[memberDistinguishedName] LIKE 'CN=S-1-%,CN=ForeignSecurityPrincipals,%', 'foreignSecurityPrincipal', 'unresolved'),
		MBR.[memberDistinguishedName],
		IIF(MBR.[memberDistinguishedName] LIKE 'CN=S-1-%,CN=ForeignSecurityPrincipals,%', SUBSTRING(MBR.[memberDistinguishedName], 4, CHARINDEX(',', MBR.[memberDistinguishedName]) - 4), NULL),
		MBR.[memberDistinguishedName],
		MIN(MBR.[ADMemberDomainFQDN])
	FROM
		[dbo].[VA_ADMember] MBR
	WHERE
		NOT EXISTS (SELECT 1 FROM #Node NOD WHERE NOD.[distinguishedName] = MBR.[memberDistinguishedName])
	GROUP BY
		MBR.[memberDistinguishedName]

	INSERT INTO #Node ([NodeKey], [TableName], [Type], [Identifier], [DisplayName], [objectSID])
	SELECT
		CONCAT('SID:', PRM.[trusteeSid]),
		'WellKnown',
		IIF(WKN.[Name] Is NULL, 'unresolved', 'wellKnown'),
		COALESCE(WKN.[Name], PRM.[trusteeSid]),
		WKN.[Name],
		PRM.[trusteeSid]
	FROM
		(SELECT DISTINCT [trusteeSid] FROM [dbo].[VA_ADPermission]) PRM
	LEFT JOIN
		(
			VALUES
				('S-1-1-0', 'Everyone'),
				('S-1-3-0', 'CREATOR OWNER'),
				('S-1-3-1', 'CREATOR GROUP'),
				('S-1-5-7', 'ANONYMOUS LOGON'),
				('S-1-5-9', 'Enterprise Domain Controllers'),
				('S-1-5-10', 'SELF'),
				('S-1-5-11', 'Authenticated Users'),
				('S-1-5-18', 'SYSTEM'),
				('S-1-5-32-544', 'BUILTIN\Administrators'),
				('S-1-5-32-545', 'BUILTIN\Users'),
				('S-1-5-32-548', 'BUILTIN\Account Operators'),
				('S-1-5-32-549', 'BUILTIN\Server Operators'),
				('S-1-5-32-550', 'BUILTIN\Print Operators'),
				('S-1-5-32-551', 'BUILTIN\Backup Operators'),
				('S-1-5-32-554', 'BUILTIN\Pre-Windows 2000 Compatible Access'),
				('S-1-5-32-560', 'BUILTIN\Windows Authorization Access Group'),
				('S-1-5-32-561', 'BUILTIN\Terminal Server License Servers')
		) WKN ([Sid], [Name])
	ON
		WKN.[Sid] = PRM.[trusteeSid]
	WHERE
		NOT EXISTS (SELECT 1 FROM #Node NOD WHERE NOD.[objectSID] = PRM.[trusteeSid])

	CREATE TABLE #Parent
	(
		[distinguishedName] VARCHAR(1700) NOT NULL,
		[DomainFQDN] VARCHAR(256) NULL
	)

	DECLARE @Added INT = 1

	WHILE @Added > 0
	BEGIN
		TRUNCATE TABLE #Parent

		INSERT INTO #Parent ([distinguishedName], [DomainFQDN])
		SELECT
			PAR.[distinguishedName],
			MIN(NOD.[DomainFQDN])
		FROM
			#Node NOD
		CROSS APPLY
			(SELECT CHARINDEX(',', REPLACE(NOD.[distinguishedName], '\,', '##')) As [Comma]) POS
		CROSS APPLY
			(SELECT SUBSTRING(NOD.[distinguishedName], POS.[Comma] + 1, 1700) As [distinguishedName]) PAR
		WHERE
			NOD.[distinguishedName] NOT LIKE 'DC=%'
		AND
			POS.[Comma] > 0
		AND
			NOT EXISTS (SELECT 1 FROM #Node EXS WHERE EXS.[distinguishedName] = PAR.[distinguishedName])
		GROUP BY
			PAR.[distinguishedName]

		INSERT INTO #Node ([NodeKey], [TableName], [Type], [Identifier], [distinguishedName], [DomainFQDN])
		SELECT
			IIF(LEN([distinguishedName]) <= 446, CONCAT('DN:', [distinguishedName]), CONCAT('DNH:', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', [distinguishedName]), 2))),
			'ADContainer',
			CASE
				WHEN [distinguishedName] LIKE 'OU=%' THEN 'organizationalUnit'
				WHEN [distinguishedName] LIKE 'DC=%' THEN 'domainDNS'
				ELSE 'container'
			END,
			[distinguishedName],
			[distinguishedName],
			[DomainFQDN]
		FROM
			#Parent

		SET @Added = @@ROWCOUNT
	END

	;WITH Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Node]
		WHERE
			[TableName] In ('ADUser', 'ADComputer', 'ADGroupManagedServiceAccount', 'ADGroup', 'ADForeignSecurityPrincipals', 'ADOrganizationalUnit', 'ADPermission', 'ADMember', 'ADContainer', 'WellKnown')
	)
	MERGE INTO
		Destination DST
	USING
		#Node SRC
	ON
		DST.[NodeKey] = SRC.[NodeKey]
	WHEN MATCHED
		AND
			(
				DST.[TableName] <> SRC.[TableName]
			OR
				DST.[Type] <> SRC.[Type]
			OR
				DST.[Identifier] <> SRC.[Identifier]
			OR
				ISNULL(DST.[DisplayName], '') <> ISNULL(SRC.[DisplayName], '')
			OR
				ISNULL(DST.[objectGUID], '') <> ISNULL(SRC.[objectGUID], '')
			OR
				ISNULL(DST.[objectSID], '') <> ISNULL(SRC.[objectSID], '')
			OR
				ISNULL(DST.[distinguishedName], '') <> ISNULL(SRC.[distinguishedName], '')
			OR
				ISNULL(DST.[objectClass], '') <> ISNULL(SRC.[objectClass], '')
			OR
				ISNULL(DST.[DomainFQDN], '') <> ISNULL(SRC.[DomainFQDN], '')
			)
		THEN
		UPDATE
		SET
			DST.[TableName] = SRC.[TableName],
			DST.[Type] = SRC.[Type],
			DST.[Identifier] = SRC.[Identifier],
			DST.[DisplayName] = SRC.[DisplayName],
			DST.[objectGUID] = SRC.[objectGUID],
			DST.[objectSID] = SRC.[objectSID],
			DST.[distinguishedName] = SRC.[distinguishedName],
			DST.[objectClass] = SRC.[objectClass],
			DST.[DomainFQDN] = SRC.[DomainFQDN]
	WHEN NOT MATCHED BY TARGET THEN
		INSERT
		(
			[NodeKey],
			[TableName],
			[Type],
			[Identifier],
			[DisplayName],
			[objectGUID],
			[objectSID],
			[distinguishedName],
			[objectClass],
			[DomainFQDN]
		)
		VALUES
		(
			SRC.[NodeKey],
			SRC.[TableName],
			SRC.[Type],
			SRC.[Identifier],
			SRC.[DisplayName],
			SRC.[objectGUID],
			SRC.[objectSID],
			SRC.[distinguishedName],
			SRC.[objectClass],
			SRC.[DomainFQDN]
		)
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

	UPDATE
		NOD
	SET
		NOD.[ParentIdentity] = PAR.[S1NodeIdentity]
	FROM
		[dbo].[S1Node] NOD
	CROSS APPLY
		(SELECT CHARINDEX(',', REPLACE(NOD.[distinguishedName], '\,', '##')) As [Comma]) POS
	LEFT JOIN
		[dbo].[S1Node] PAR
	ON
		PAR.[distinguishedName] = SUBSTRING(NOD.[distinguishedName], POS.[Comma] + 1, 1700)
	AND
		NOD.[distinguishedName] NOT LIKE 'DC=%'
	AND
		POS.[Comma] > 0
	WHERE
		NOD.[distinguishedName] Is NOT NULL
	AND
		ISNULL(NOD.[ParentIdentity], -1) <> ISNULL(PAR.[S1NodeIdentity], -1)

RETURN 0
