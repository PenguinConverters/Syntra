-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			The built-in tier 0 of Active Directory - the principals and objects whose
--						control is control of the domain - and the well-known principals that are no
--						attacker. Add a row of your own for a sensitive group, server or service
--						account (CFactor) or for one whose loss stops many (AFactor). Adds the rules
--						that are missing; a rule already there keeps the factors it was given. The tier 0
--						rules apply in namespaces of type ADDomain only, where a SID such as
--						S-1-5-32-544 is the Administrators group of the domain and not the local group
--						of a server; a rule seeded before namespaces existed is limited the same way.
-- ========================================================
MERGE INTO
	[dbo].[S1NodeRule] DST
USING
	(
		VALUES
			('Domain Admins', 'objectSID', 'S-1-5-21-%-512', 100, 100, 0, 'Administers the domain'),
			('Enterprise Admins', 'objectSID', 'S-1-5-21-%-519', 100, 100, 0, 'Administers the forest'),
			('Schema Admins', 'objectSID', 'S-1-5-21-%-518', 100, 100, 0, 'Changes the schema of the forest'),
			('Domain Controllers', 'objectSID', 'S-1-5-21-%-516', 100, 100, 0, 'The domain controllers'),
			('Enterprise Domain Controllers', 'objectSID', 'S-1-5-9', 100, 100, 0, 'Every domain controller of the forest'),
			('Read-only Domain Controllers', 'objectSID', 'S-1-5-21-%-521', 80, NULL, 0, 'Hold the passwords their policy allows'),
			('Administrator', 'objectSID', 'S-1-5-21-%-500', 100, NULL, 0, 'The built-in administrator of the domain'),
			('krbtgt', 'objectSID', 'S-1-5-21-%-502', 100, NULL, 0, 'Its key signs every ticket of the domain'),
			('Key Admins', 'objectSID', 'S-1-5-21-%-526', 100, NULL, 0, 'Writes key credentials of every account'),
			('Enterprise Key Admins', 'objectSID', 'S-1-5-21-%-527', 100, NULL, 0, 'Writes key credentials of every account of the forest'),
			('Group Policy Creator Owners', 'objectSID', 'S-1-5-21-%-520', 80, NULL, 0, 'Creates group policies'),
			('Administrators', 'objectSID', 'S-1-5-32-544', 100, 100, 0, 'Administers the domain controllers'),
			('Account Operators', 'objectSID', 'S-1-5-32-548', 100, NULL, 0, 'Creates and changes most accounts and logs on to domain controllers'),
			('Server Operators', 'objectSID', 'S-1-5-32-549', 100, NULL, 0, 'Administers the domain controllers'),
			('Print Operators', 'objectSID', 'S-1-5-32-550', 90, NULL, 0, 'Loads drivers on the domain controllers'),
			('Backup Operators', 'objectSID', 'S-1-5-32-551', 100, NULL, 0, 'Reads every file of the domain controllers'),
			('Hyper-V Administrators', 'objectSID', 'S-1-5-32-578', 80, NULL, 0, 'Administers virtual machines, domain controllers among them'),
			('Domain', 'Type', 'domainDNS', 100, 100, 0, 'The domain object: its permissions include replication of every secret'),
			('AdminSDHolder', 'distinguishedName', 'CN=AdminSDHolder,CN=System,DC=%', 100, NULL, 0, 'Its permissions are copied to every protected account'),
			('Domain Controllers container', 'distinguishedName', 'OU=Domain Controllers,DC=%', 100, 100, 0, 'Holds the domain controllers'),
			('Domain controller', 'distinguishedName', '%,OU=Domain Controllers,DC=%', 100, NULL, 0, 'A domain controller'),
			('SYSTEM', 'objectSID', 'S-1-5-18', NULL, NULL, 1, 'The operating system of each computer, no attacker of its own'),
			('SELF', 'objectSID', 'S-1-5-10', NULL, NULL, 1, 'Stands for the object itself'),
			('CREATOR OWNER', 'objectSID', 'S-1-3-0', NULL, NULL, 1, 'Placeholder replaced by the creator of an object'),
			('CREATOR GROUP', 'objectSID', 'S-1-3-1', NULL, NULL, 1, 'Placeholder replaced by the primary group of the creator'),
			('OWNER RIGHTS', 'objectSID', 'S-1-3-4', NULL, NULL, 1, 'Limits what the owner of an object may do; no principal')
	) SRC ([Name], [ColumnName], [Value], [CFactor], [AFactor], [IsExcluded], [Description])
ON
	DST.[Name] = SRC.[Name]
WHEN MATCHED AND DST.[NamespaceType] Is NULL AND SRC.[IsExcluded] = 0 THEN
	UPDATE
	SET
		DST.[NamespaceType] = 'ADDomain'
WHEN NOT MATCHED BY TARGET THEN
	INSERT ([Name], [ColumnName], [Value], [NamespaceType], [CFactor], [AFactor], [IsExcluded], [Description])
	VALUES (SRC.[Name], SRC.[ColumnName], SRC.[Value], IIF(SRC.[IsExcluded] = 0, 'ADDomain', NULL), SRC.[CFactor], SRC.[AFactor], SRC.[IsExcluded], SRC.[Description]);
