CREATE PROCEDURE [dbo].[SP_S1Node_From_AD_MERGE]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Updates the S1Namespace, S1Node and S1NodeAlias rows of the synchronized
--						Active Directory domains.
--						Namespaces: one of Type ADDomain per domain, found from the distinguished
--						names of its objects. Its Name is the NetBIOS name the domain's own principals
--						carry in msDS-PrincipalName, else the first label of its DNS name in capitals;
--						its objectSID the domain SID of those principals.
--						Nodes: the security principals of ADUser, ADComputer,
--						ADGroupManagedServiceAccount, ADGroup and ADForeignSecurityPrincipals, the
--						organizational units, every object ADPermission holds rights of, the members
--						ADMember names that no principal table holds, the trustees of ADPermission
--						that no node of the domain is, and every container above them up to the
--						domain. A node belongs to the domain its distinguished name is in and is
--						anchored there by its objectGUID, by the SID of a trustee, or by DN:{dn} of an
--						object known only by its name.
--						Identifier, unique across the graph:
--						{domain}\{sAMAccountName}		a principal of the domain, the groups of its
--														Builtin container included
--														(CONTOSO\Administrators)
--						{domain}\{Windows name}			a well-known SID as the domain sees it
--														(CONTOSO\Authenticated Users, CONTOSO\SELF)
--						{domain}\{SID}					a principal of another domain, standing in
--														as a foreign security principal, or a SID
--														no synchronized table names
--						canonical name					any other object (contoso.com/Groups/Tier1),
--														the distinguished name where two objects
--														share one
--						Aliases: objectGUID, objectSID, NTLogonName (as Windows writes it:
--						BUILTIN\Administrators, NT AUTHORITY\SYSTEM), userPrincipalName,
--						distinguishedName and, for a computer, HostName (its name without $).
--						Rows of other sources are left alone.
-- ========================================================
	SET NOCOUNT ON

	CREATE TABLE #WellKnown
	(
		[Sid] VARCHAR(16) NOT NULL PRIMARY KEY,
		[Name] VARCHAR(64) NOT NULL,
		[Authority] VARCHAR(16) NULL
	)

	INSERT INTO #WellKnown ([Sid], [Name], [Authority])
	VALUES
		('S-1-1-0', 'Everyone', NULL),
		('S-1-2-0', 'LOCAL', NULL),
		('S-1-2-1', 'CONSOLE LOGON', NULL),
		('S-1-3-0', 'CREATOR OWNER', NULL),
		('S-1-3-1', 'CREATOR GROUP', NULL),
		('S-1-3-4', 'OWNER RIGHTS', NULL),
		('S-1-5-1', 'DIALUP', 'NT AUTHORITY'),
		('S-1-5-2', 'NETWORK', 'NT AUTHORITY'),
		('S-1-5-3', 'BATCH', 'NT AUTHORITY'),
		('S-1-5-4', 'INTERACTIVE', 'NT AUTHORITY'),
		('S-1-5-6', 'SERVICE', 'NT AUTHORITY'),
		('S-1-5-7', 'ANONYMOUS LOGON', 'NT AUTHORITY'),
		('S-1-5-8', 'PROXY', 'NT AUTHORITY'),
		('S-1-5-9', 'ENTERPRISE DOMAIN CONTROLLERS', 'NT AUTHORITY'),
		('S-1-5-10', 'SELF', 'NT AUTHORITY'),
		('S-1-5-11', 'Authenticated Users', 'NT AUTHORITY'),
		('S-1-5-12', 'RESTRICTED', 'NT AUTHORITY'),
		('S-1-5-13', 'TERMINAL SERVER USER', 'NT AUTHORITY'),
		('S-1-5-14', 'REMOTE INTERACTIVE LOGON', 'NT AUTHORITY'),
		('S-1-5-15', 'This Organization', 'NT AUTHORITY'),
		('S-1-5-17', 'IUSR', 'NT AUTHORITY'),
		('S-1-5-18', 'SYSTEM', 'NT AUTHORITY'),
		('S-1-5-19', 'LOCAL SERVICE', 'NT AUTHORITY'),
		('S-1-5-20', 'NETWORK SERVICE', 'NT AUTHORITY'),
		('S-1-5-113', 'Local account', 'NT AUTHORITY'),
		('S-1-5-114', 'Local account and member of Administrators group', 'NT AUTHORITY'),
		('S-1-5-32-544', 'Administrators', 'BUILTIN'),
		('S-1-5-32-545', 'Users', 'BUILTIN'),
		('S-1-5-32-546', 'Guests', 'BUILTIN'),
		('S-1-5-32-547', 'Power Users', 'BUILTIN'),
		('S-1-5-32-548', 'Account Operators', 'BUILTIN'),
		('S-1-5-32-549', 'Server Operators', 'BUILTIN'),
		('S-1-5-32-550', 'Print Operators', 'BUILTIN'),
		('S-1-5-32-551', 'Backup Operators', 'BUILTIN'),
		('S-1-5-32-552', 'Replicator', 'BUILTIN'),
		('S-1-5-32-554', 'Pre-Windows 2000 Compatible Access', 'BUILTIN'),
		('S-1-5-32-555', 'Remote Desktop Users', 'BUILTIN'),
		('S-1-5-32-556', 'Network Configuration Operators', 'BUILTIN'),
		('S-1-5-32-557', 'Incoming Forest Trust Builders', 'BUILTIN'),
		('S-1-5-32-558', 'Performance Monitor Users', 'BUILTIN'),
		('S-1-5-32-559', 'Performance Log Users', 'BUILTIN'),
		('S-1-5-32-560', 'Windows Authorization Access Group', 'BUILTIN'),
		('S-1-5-32-561', 'Terminal Server License Servers', 'BUILTIN'),
		('S-1-5-32-562', 'Distributed COM Users', 'BUILTIN'),
		('S-1-5-32-568', 'IIS_IUSRS', 'BUILTIN'),
		('S-1-5-32-569', 'Cryptographic Operators', 'BUILTIN'),
		('S-1-5-32-573', 'Event Log Readers', 'BUILTIN'),
		('S-1-5-32-574', 'Certificate Service DCOM Access', 'BUILTIN'),
		('S-1-5-32-575', 'RDS Remote Access Servers', 'BUILTIN'),
		('S-1-5-32-576', 'RDS Endpoint Servers', 'BUILTIN'),
		('S-1-5-32-577', 'RDS Management Servers', 'BUILTIN'),
		('S-1-5-32-578', 'Hyper-V Administrators', 'BUILTIN'),
		('S-1-5-32-579', 'Access Control Assistance Operators', 'BUILTIN'),
		('S-1-5-32-580', 'Remote Management Users', 'BUILTIN'),
		('S-1-5-32-582', 'Storage Replica Administrators', 'BUILTIN'),
		('S-1-5-32-585', 'OpenSSH Users', 'BUILTIN')

	CREATE TABLE #Object
	(
		[TableName] VARCHAR(128) NOT NULL,
		[objectGUID] VARCHAR(36) NOT NULL,
		[objectSID] VARCHAR(184) NULL,
		[distinguishedName] VARCHAR(1700) NULL,
		[sAMAccountName] VARCHAR(256) NULL,
		[msDS-PrincipalName] VARCHAR(1700) NULL,
		[userPrincipalName] VARCHAR(1024) NULL,
		[canonicalName] VARCHAR(1700) NULL,
		[displayName] VARCHAR(256) NULL,
		[objectClass] VARCHAR(500) NULL,
		[Priority] TINYINT NOT NULL
	)

	INSERT INTO #Object
	SELECT 'ADUser', LOWER([objectGUID]), [objectSID], [distinguishedName], [sAMAccountName], [msDS-PrincipalName], [userPrincipalName], NULL, LEFT(COALESCE([displayName], [cn]), 256), [objectClass], 1 FROM [dbo].[VA_ADUser]
	UNION ALL
	SELECT 'ADComputer', LOWER([objectGUID]), [objectSID], [distinguishedName], [sAMAccountName], [msDS-PrincipalName], NULL, NULL, LEFT(COALESCE([displayName], [cn]), 256), [objectClass], 1 FROM [dbo].[VA_ADComputer]
	UNION ALL
	SELECT 'ADGroupManagedServiceAccount', LOWER([objectGUID]), [objectSID], [distinguishedName], [sAMAccountName], [msDS-PrincipalName], NULL, NULL, LEFT(COALESCE([displayName], [cn]), 256), [objectClass], 1 FROM [dbo].[VA_ADGroupManagedServiceAccount]
	UNION ALL
	SELECT 'ADGroup', LOWER([objectGUID]), [objectSID], [distinguishedName], [sAMAccountName], [msDS-PrincipalName], NULL, NULL, LEFT(COALESCE([displayName], [cn]), 256), [objectClass], 1 FROM [dbo].[VA_ADGroup]
	UNION ALL
	SELECT 'ADForeignSecurityPrincipals', LOWER([objectGUID]), [objectSID], [distinguishedName], NULL, [msDS-PrincipalName], NULL, NULL, LEFT([displayName], 256), [objectClass], 2 FROM [dbo].[VA_ADForeignSecurityPrincipals]
	UNION ALL
	SELECT 'ADOrganizationalUnit', LOWER([objectGUID]), NULL, [distinguishedName], NULL, NULL, NULL, [canonicalName], LEFT([displayName], 256), [objectClass], 3 FROM [dbo].[VA_ADOrganizationalUnit]
	UNION ALL
	SELECT DISTINCT 'ADPermission', LOWER([objectGUID]), NULL, [distinguishedName], NULL, NULL, NULL, NULL, NULL, NULL, 4 FROM [dbo].[VA_ADPermission]

	CREATE TABLE #Node
	(
		[NativeId] VARCHAR(450) NOT NULL,
		[DomainFQDN] VARCHAR(256) NOT NULL,
		[NamespaceIdentity] INT NULL,
		[TableName] VARCHAR(128) NOT NULL,
		[Type] VARCHAR(64) NOT NULL,
		[Identifier] VARCHAR(1700) NULL,
		[DisplayName] VARCHAR(256) NULL,
		[objectGUID] VARCHAR(36) NULL,
		[objectSID] VARCHAR(184) NULL,
		[distinguishedName] VARCHAR(1700) NULL,
		[objectClass] VARCHAR(500) NULL,
		[sAMAccountName] VARCHAR(256) NULL,
		[msDS-PrincipalName] VARCHAR(1700) NULL,
		[userPrincipalName] VARCHAR(1024) NULL,
		[canonicalName] VARCHAR(1700) NULL,
		PRIMARY KEY ([DomainFQDN], [NativeId])
	)

	;WITH Ranked As
	(
		SELECT
			*,
			ROW_NUMBER() OVER (PARTITION BY [objectGUID] ORDER BY [Priority]) As [Rank]
		FROM
			#Object
	)
	INSERT INTO #Node ([NativeId], [DomainFQDN], [TableName], [Type], [DisplayName], [objectGUID], [objectSID], [distinguishedName], [objectClass], [sAMAccountName], [msDS-PrincipalName], [userPrincipalName], [canonicalName])
	SELECT
		OBJ.[objectGUID],
		DOM.[DomainFQDN],
		OBJ.[TableName],
		CASE
			WHEN WKN.[Sid] Is NOT NULL AND OBJ.[TableName] = 'ADForeignSecurityPrincipals' THEN 'wellKnown'
			WHEN OBJ.[objectClass] LIKE '[[]%"]' THEN RIGHT(LEFT(OBJ.[objectClass], LEN(OBJ.[objectClass]) - 2), CHARINDEX('"', REVERSE(LEFT(OBJ.[objectClass], LEN(OBJ.[objectClass]) - 2))) - 1)
			WHEN OBJ.[objectClass] Is NOT NULL THEN OBJ.[objectClass]
			WHEN OBJ.[distinguishedName] LIKE 'OU=%' THEN 'organizationalUnit'
			WHEN OBJ.[distinguishedName] LIKE 'DC=%' THEN 'domainDNS'
			ELSE 'container'
		END,
		COALESCE(WKN.[Name], OBJ.[displayName], IIF(OBJ.[distinguishedName] LIKE 'DC=%', DOM.[DomainFQDN], NULL)),
		OBJ.[objectGUID],
		OBJ.[objectSID],
		OBJ.[distinguishedName],
		OBJ.[objectClass],
		OBJ.[sAMAccountName],
		OBJ.[msDS-PrincipalName],
		OBJ.[userPrincipalName],
		OBJ.[canonicalName]
	FROM
		Ranked OBJ
	CROSS APPLY
		(SELECT CHARINDEX(',DC=', CONCAT(',', OBJ.[distinguishedName])) As [Position]) POS
	CROSS APPLY
		(SELECT LOWER(REPLACE(SUBSTRING(CONCAT(',', OBJ.[distinguishedName]), POS.[Position] + 4, 1700), ',DC=', '.')) As [DomainFQDN]) DOM
	LEFT JOIN
		#WellKnown WKN
	ON
		WKN.[Sid] = OBJ.[objectSID]
	WHERE
		OBJ.[Rank] = 1
	AND
		POS.[Position] > 0

	INSERT INTO #Node ([NativeId], [DomainFQDN], [TableName], [Type], [DisplayName], [objectSID], [distinguishedName])
	SELECT
		IIF(LEN(MBR.[memberDistinguishedName]) <= 446, CONCAT('DN:', MBR.[memberDistinguishedName]), CONCAT('DNH:', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', MBR.[memberDistinguishedName]), 2))),
		DOM.[DomainFQDN],
		'ADMember',
		CASE
			WHEN WKN.[Sid] Is NOT NULL THEN 'wellKnown'
			WHEN SID.[Sid] Is NOT NULL THEN 'foreignSecurityPrincipal'
			ELSE 'unresolved'
		END,
		WKN.[Name],
		SID.[Sid],
		MBR.[memberDistinguishedName]
	FROM
		(SELECT DISTINCT [memberDistinguishedName] FROM [dbo].[VA_ADMember]) MBR
	CROSS APPLY
		(SELECT CHARINDEX(',DC=', CONCAT(',', MBR.[memberDistinguishedName])) As [Position]) POS
	CROSS APPLY
		(SELECT LOWER(REPLACE(SUBSTRING(CONCAT(',', MBR.[memberDistinguishedName]), POS.[Position] + 4, 1700), ',DC=', '.')) As [DomainFQDN]) DOM
	CROSS APPLY
		(SELECT IIF(MBR.[memberDistinguishedName] LIKE 'CN=S-1-%,CN=ForeignSecurityPrincipals,%', SUBSTRING(MBR.[memberDistinguishedName], 4, CHARINDEX(',', MBR.[memberDistinguishedName]) - 4), NULL) As [Sid]) SID
	LEFT JOIN
		#WellKnown WKN
	ON
		WKN.[Sid] = SID.[Sid]
	WHERE
		POS.[Position] > 0
	AND
		NOT EXISTS (SELECT 1 FROM #Node NOD WHERE NOD.[distinguishedName] = MBR.[memberDistinguishedName])

	CREATE TABLE #Parent
	(
		[distinguishedName] VARCHAR(1700) NOT NULL,
		[DomainFQDN] VARCHAR(256) NOT NULL
	)

	DECLARE @Added INT = 1

	WHILE @Added > 0
	BEGIN
		TRUNCATE TABLE #Parent

		INSERT INTO #Parent ([distinguishedName], [DomainFQDN])
		SELECT DISTINCT
			PAR.[distinguishedName],
			NOD.[DomainFQDN]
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

		INSERT INTO #Node ([NativeId], [DomainFQDN], [TableName], [Type], [DisplayName], [distinguishedName])
		SELECT
			IIF(LEN([distinguishedName]) <= 446, CONCAT('DN:', [distinguishedName]), CONCAT('DNH:', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', [distinguishedName]), 2))),
			[DomainFQDN],
			'ADContainer',
			CASE
				WHEN [distinguishedName] LIKE 'OU=%' THEN 'organizationalUnit'
				WHEN [distinguishedName] LIKE 'DC=%' THEN 'domainDNS'
				ELSE 'container'
			END,
			IIF([distinguishedName] LIKE 'DC=%', [DomainFQDN], NULL),
			[distinguishedName]
		FROM
			#Parent

		SET @Added = @@ROWCOUNT
	END

	CREATE TABLE #Domain
	(
		[DomainFQDN] VARCHAR(256) NOT NULL PRIMARY KEY,
		[Name] VARCHAR(256) NOT NULL,
		[objectSID] VARCHAR(184) NULL
	)

	INSERT INTO #Domain ([DomainFQDN], [Name], [objectSID])
	SELECT
		DOM.[DomainFQDN],
		COALESCE(PRN.[Name], UPPER(LEFT(DOM.[DomainFQDN], CHARINDEX('.', CONCAT(DOM.[DomainFQDN], '.')) - 1))),
		PRN.[objectSID]
	FROM
		(SELECT DISTINCT [DomainFQDN] FROM #Node) DOM
	OUTER APPLY
		(
			SELECT TOP (1)
				LEFT(NOD.[msDS-PrincipalName], CHARINDEX('\', NOD.[msDS-PrincipalName]) - 1) As [Name],
				LEFT(NOD.[objectSID], LEN(NOD.[objectSID]) - CHARINDEX('-', REVERSE(NOD.[objectSID]))) As [objectSID]
			FROM
				#Node NOD
			WHERE
				NOD.[DomainFQDN] = DOM.[DomainFQDN]
			AND
				NOD.[TableName] In ('ADUser', 'ADComputer', 'ADGroup', 'ADGroupManagedServiceAccount')
			AND
				NOD.[objectSID] LIKE 'S-1-5-21-%'
			AND
				CHARINDEX('\', NOD.[msDS-PrincipalName]) > 1
			GROUP BY
				LEFT(NOD.[msDS-PrincipalName], CHARINDEX('\', NOD.[msDS-PrincipalName]) - 1),
				LEFT(NOD.[objectSID], LEN(NOD.[objectSID]) - CHARINDEX('-', REVERSE(NOD.[objectSID])))
			ORDER BY
				COUNT(*) DESC
		) PRN

	;WITH Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1Namespace]
		WHERE
			[TableName] = 'ADDomain'
	)
	MERGE INTO
		Destination DST
	USING
		#Domain SRC
	ON
		DST.[NamespaceKey] = CONCAT('ADDomain:', SRC.[DomainFQDN])
	WHEN MATCHED
		AND
			(
				DST.[Name] <> SRC.[Name]
			OR
				ISNULL(DST.[DisplayName], '') <> SRC.[DomainFQDN]
			OR
				ISNULL(DST.[objectSID], '') <> ISNULL(SRC.[objectSID], '')
			OR
				DST.[S1NamespaceDeleted] Is NOT NULL
			)
		THEN
		UPDATE
		SET
			DST.[Name] = SRC.[Name],
			DST.[DisplayName] = SRC.[DomainFQDN],
			DST.[objectSID] = SRC.[objectSID],
			DST.[S1NamespaceDeleted] = NULL
	WHEN NOT MATCHED BY TARGET THEN
		INSERT ([NamespaceKey], [Type], [Name], [DisplayName], [objectSID], [TableName])
		VALUES (CONCAT('ADDomain:', SRC.[DomainFQDN]), 'ADDomain', SRC.[Name], SRC.[DomainFQDN], SRC.[objectSID], 'ADDomain');

	UPDATE
		NOD
	SET
		NOD.[NamespaceIdentity] = NSP.[S1NamespaceIdentity]
	FROM
		#Node NOD
	JOIN
		[dbo].[S1Namespace] NSP
	ON
		NSP.[NamespaceKey] = CONCAT('ADDomain:', NOD.[DomainFQDN])

	INSERT INTO #Node ([NativeId], [DomainFQDN], [NamespaceIdentity], [TableName], [Type], [DisplayName], [objectSID])
	SELECT
		TRU.[trusteeSid],
		TRU.[DomainFQDN],
		TRU.[NamespaceIdentity],
		'WellKnown',
		IIF(WKN.[Sid] Is NULL, 'unresolved', 'wellKnown'),
		WKN.[Name],
		TRU.[trusteeSid]
	FROM
		(
			SELECT DISTINCT
				PRM.[trusteeSid],
				NOD.[DomainFQDN],
				NOD.[NamespaceIdentity]
			FROM
				[dbo].[VA_ADPermission] PRM
			JOIN
				#Node NOD
			ON
				NOD.[objectGUID] = LOWER(PRM.[objectGUID])
		) TRU
	LEFT JOIN
		#WellKnown WKN
	ON
		WKN.[Sid] = TRU.[trusteeSid]
	WHERE
		NOT EXISTS
			(
				SELECT
					1
				FROM
					#Node EXS
				WHERE
					EXS.[objectSID] = TRU.[trusteeSid]
				AND
					(EXS.[NamespaceIdentity] = TRU.[NamespaceIdentity] OR (TRU.[trusteeSid] LIKE 'S-1-5-21-%' AND EXS.[Type] <> 'foreignSecurityPrincipal'))
			)

	UPDATE
		NOD
	SET
		NOD.[Identifier] = CASE
			WHEN NOD.[TableName] In ('ADUser', 'ADComputer', 'ADGroup', 'ADGroupManagedServiceAccount')
				THEN CONCAT(DOM.[Name], '\', COALESCE(NOD.[sAMAccountName], NULLIF(SUBSTRING(NOD.[msDS-PrincipalName], CHARINDEX('\', NOD.[msDS-PrincipalName]) + 1, 1700), ''), NOD.[objectGUID]))
			WHEN NOD.[objectSID] Is NOT NULL
				THEN CONCAT(DOM.[Name], '\', COALESCE(WKN.[Name], NOD.[objectSID]))
			ELSE NULL
		END
	FROM
		#Node NOD
	JOIN
		#Domain DOM
	ON
		DOM.[DomainFQDN] = NOD.[DomainFQDN]
	LEFT JOIN
		#WellKnown WKN
	ON
		WKN.[Sid] = NOD.[objectSID]

	UPDATE
		NOD
	SET
		NOD.[Identifier] = COALESCE(NOD.[canonicalName], CAN.[Name])
	FROM
		#Node NOD
	CROSS APPLY
		(
			SELECT
				CONCAT(NOD.[DomainFQDN], '/' + STRING_AGG(CAST(REPLACE(SUBSTRING(PRT.[value], CHARINDEX('=', PRT.[value]) + 1, 1700), CHAR(1), ',') As VARCHAR(MAX)), '/') WITHIN GROUP (ORDER BY PRT.[ordinal] DESC)) As [Name]
			FROM
				STRING_SPLIT(REPLACE(NOD.[distinguishedName], '\,', CHAR(1)), ',', 1) PRT
			WHERE
				PRT.[value] NOT LIKE 'DC=%'
		) CAN
	WHERE
		NOD.[Identifier] Is NULL

	UPDATE
		NOD
	SET
		NOD.[DisplayName] = PRN.[Identifier]
	FROM
		#Node NOD
	JOIN
		#Node PRN
	ON
		PRN.[objectSID] = NOD.[objectSID]
	AND
		PRN.[TableName] In ('ADUser', 'ADComputer', 'ADGroup', 'ADGroupManagedServiceAccount')
	WHERE
		NOD.[Type] = 'foreignSecurityPrincipal'
	AND
		NOD.[DisplayName] Is NULL

	;WITH Duplicate As
	(
		SELECT
			[Identifier],
			[distinguishedName],
			[NativeId],
			ROW_NUMBER() OVER (PARTITION BY [Identifier] ORDER BY IIF([distinguishedName] Is NULL, 1, 0), [distinguishedName], [NativeId]) As [Rank]
		FROM
			#Node
	)
	UPDATE
		Duplicate
	SET
		[Identifier] = COALESCE([distinguishedName], CONCAT([Identifier], ' (', [NativeId], ')'))
	WHERE
		[Rank] > 1

	;WITH Duplicate As
	(
		SELECT
			[Identifier],
			[NativeId],
			ROW_NUMBER() OVER (PARTITION BY [Identifier] ORDER BY [NativeId]) As [Rank]
		FROM
			#Node
	)
	UPDATE
		Duplicate
	SET
		[Identifier] = CONCAT([Identifier], ' (', [NativeId], ')')
	WHERE
		[Rank] > 1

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
		DST.[NamespaceIdentity] = SRC.[NamespaceIdentity]
	AND
		DST.[NativeId] = SRC.[NativeId]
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
				ISNULL(DST.[DomainFQDN], '') <> SRC.[DomainFQDN]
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
			[NamespaceIdentity],
			[NativeId],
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
			SRC.[NamespaceIdentity],
			SRC.[NativeId],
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

	;WITH Alias As
	(
		SELECT
			NOD.[S1NodeIdentity],
			NOD.[NamespaceIdentity],
			NOD.[TableName],
			ALS.[Kind],
			ALS.[Value]
		FROM
			#Node SRC
		JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[NamespaceIdentity] = SRC.[NamespaceIdentity]
		AND
			NOD.[NativeId] = SRC.[NativeId]
		LEFT JOIN
			#WellKnown WKN
		ON
			WKN.[Sid] = SRC.[objectSID]
		CROSS APPLY
			(
				VALUES
					('objectGUID', SRC.[objectGUID]),
					('objectSID', SRC.[objectSID]),
					('NTLogonName', COALESCE(NULLIF(SRC.[msDS-PrincipalName], SRC.[objectSID]), IIF(WKN.[Sid] Is NULL, NULL, CONCAT(WKN.[Authority] + '\', WKN.[Name])))),
					('userPrincipalName', SRC.[userPrincipalName]),
					('distinguishedName', IIF(LEN(SRC.[distinguishedName]) <= 1600, SRC.[distinguishedName], NULL)),
					('HostName', IIF(SRC.[TableName] = 'ADComputer', IIF(SRC.[sAMAccountName] LIKE '%$', LEFT(SRC.[sAMAccountName], LEN(SRC.[sAMAccountName]) - 1), SRC.[sAMAccountName]), NULL))
			) ALS ([Kind], [Value])
		WHERE
			ALS.[Value] Is NOT NULL
	),
	Source As
	(
		SELECT DISTINCT
			*
		FROM
			Alias
	),
	Destination As
	(
		SELECT
			*
		FROM
			[dbo].[S1NodeAlias]
		WHERE
			[TableName] In ('ADUser', 'ADComputer', 'ADGroupManagedServiceAccount', 'ADGroup', 'ADForeignSecurityPrincipals', 'ADOrganizationalUnit', 'ADPermission', 'ADMember', 'ADContainer', 'WellKnown')
	)
	MERGE INTO
		Destination DST
	USING
		Source SRC
	ON
		DST.[NodeIdentity] = SRC.[S1NodeIdentity]
	AND
		DST.[Kind] = SRC.[Kind]
	AND
		DST.[Value] = SRC.[Value]
	WHEN MATCHED AND (DST.[TableName] <> SRC.[TableName] OR DST.[NamespaceIdentity] <> SRC.[NamespaceIdentity] OR DST.[S1NodeAliasDeleted] Is NOT NULL) THEN
		UPDATE
		SET
			DST.[TableName] = SRC.[TableName],
			DST.[NamespaceIdentity] = SRC.[NamespaceIdentity],
			DST.[S1NodeAliasDeleted] = NULL
	WHEN NOT MATCHED BY TARGET THEN
		INSERT ([NodeIdentity], [NamespaceIdentity], [Kind], [Value], [TableName])
		VALUES (SRC.[S1NodeIdentity], SRC.[NamespaceIdentity], SRC.[Kind], SRC.[Value], SRC.[TableName])
	WHEN NOT MATCHED BY SOURCE THEN
		DELETE;

	DELETE
		NSP
	FROM
		[dbo].[S1Namespace] NSP
	WHERE
		NSP.[TableName] = 'ADDomain'
	AND
		NOT EXISTS (SELECT 1 FROM [dbo].[S1Node] NOD WHERE NOD.[NamespaceIdentity] = NSP.[S1NamespaceIdentity])

RETURN 0
