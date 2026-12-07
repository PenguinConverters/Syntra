-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory computer objects
-- ========================================================
CREATE TABLE [dbo].[ADComputer]
(
	[ADComputerId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADComputer_ADComputerId] DEFAULT NEWSEQUENTIALID(),
	[ADComputerIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADComputerUpdated] DATETIME2 NULL CONSTRAINT [DF_ADComputer_ADComputerUpdated] DEFAULT SYSUTCDATETIME(),
	[ADComputerUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADComputer_ADComputerUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADComputerInserted] DATETIME2 NULL CONSTRAINT [DF_ADComputer_ADComputerInserted] DEFAULT SYSUTCDATETIME(),
	[ADComputerInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADComputer_ADComputerInsertedBy] DEFAULT SUSER_SNAME(),
	[ADComputerDeleted] DATETIME2 NULL,
	[ADComputerRowVersion] ROWVERSION NOT NULL,
	[ADComputerDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[displayName] VARCHAR(256) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[description] VARCHAR(1024) NULL,
	[operatingSystem] VARCHAR(64) NULL,
	[operatingSystemVersion] VARCHAR(64) NULL,
	[managedBy] VARCHAR(1700) NULL, --2048 required but 1700 could be indexed
	[userAccountControl] INT NULL,
	CONSTRAINT [PK_ADComputer] PRIMARY KEY CLUSTERED ([ADComputerId] ASC),
	CONSTRAINT [UQ_ADComputer_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADComputer_ADComputerUpdated-UPDATE]	ON [dbo].[ADComputer]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADComputerUpdated] = SYSUTCDATETIME(),
			DST.[ADComputerUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADComputer] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADComputerId] = DST.[ADComputerId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_ADComputer_distinguishedName] ON [dbo].[ADComputer]
(
	[distinguishedName] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory computer objects (class computer, Computer): the accounts of workstations, member servers and domain controllers.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'ADComputerDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectSid (Object-Sid): the security identifier of the security principal, as S-1-... text. Changes when the object moves to another domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'objectSID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): the name of the object within its container, the first part of its distinguished name.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'sAMAccountName (SAM-Account-Name): the logon name of the computer account, its name followed by $, unique in the domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'sAMAccountName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-PrincipalName (ms-DS-Principal-Name): the account name of the security principal as DOMAIN\name, or its SID when no name resolves. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'msDS-PrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'description (Description): free text describing the object. Multi-valued in the schema; the first value is stored.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'operatingSystem (Operating-System): the name of the operating system the computer reports, such as Windows Server 2022 Standard.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'operatingSystem'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'operatingSystemVersion (Operating-System-Version): the version of the operating system the computer reports, such as 10.0 (20348).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'operatingSystemVersion'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'managedBy (Managed-By): the distinguished name of the user, group or contact responsible for the object.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'managedBy'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'userAccountControl (User-Account-Control): flags that control the account, among them 0x2 disabled, 0x20 password not required, 0x200 normal account, 0x1000 workstation trust, 0x2000 domain controller, 0x10000 password never expires, 0x80000 trusted for unconstrained delegation, 0x100000 not delegated, 0x400000 no Kerberos pre-authentication, 0x1000000 trusted to authenticate for delegation.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADComputer', @level2type = N'COLUMN', @level2name = N'userAccountControl'
GO
