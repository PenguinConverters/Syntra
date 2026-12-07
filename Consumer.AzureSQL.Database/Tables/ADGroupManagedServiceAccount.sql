-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory group managed service accounts
-- ========================================================
CREATE TABLE [dbo].[ADGroupManagedServiceAccount]
(
	[ADGroupManagedServiceAccountId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountId] DEFAULT NEWSEQUENTIALID(),
	[ADGroupManagedServiceAccountIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADGroupManagedServiceAccountUpdated] DATETIME2 NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdated] DEFAULT SYSUTCDATETIME(),
	[ADGroupManagedServiceAccountUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADGroupManagedServiceAccountInserted] DATETIME2 NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountInserted] DEFAULT SYSUTCDATETIME(),
	[ADGroupManagedServiceAccountInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountInsertedBy] DEFAULT SUSER_SNAME(),
	[ADGroupManagedServiceAccountDeleted] DATETIME2 NULL,
	[ADGroupManagedServiceAccountRowVersion] ROWVERSION NOT NULL,
	[ADGroupManagedServiceAccountDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[displayName] VARCHAR(256) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[userAccountControl] INT NULL,
	CONSTRAINT [PK_ADGroupManagedServiceAccount] PRIMARY KEY CLUSTERED ([ADGroupManagedServiceAccountId] ASC),
	CONSTRAINT [UQ_ADGroupManagedServiceAccount_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdated-UPDATE]	ON [dbo].[ADGroupManagedServiceAccount]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADGroupManagedServiceAccountUpdated] = SYSUTCDATETIME(),
			DST.[ADGroupManagedServiceAccountUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADGroupManagedServiceAccount] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADGroupManagedServiceAccountId] = DST.[ADGroupManagedServiceAccountId]
	END
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory group managed service accounts (class msDS-GroupManagedServiceAccount, ms-DS-Group-Managed-Service-Account): service accounts whose password the domain manages and that several computers may retrieve.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'ADGroupManagedServiceAccountDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectSid (Object-Sid): the security identifier of the security principal, as S-1-... text. Changes when the object moves to another domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'objectSID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): the name of the object within its container, the first part of its distinguished name.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'sAMAccountName (SAM-Account-Name): the logon name of the service account, its name followed by $, unique in the domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'sAMAccountName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-PrincipalName (ms-DS-Principal-Name): the account name of the security principal as DOMAIN\name, or its SID when no name resolves. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'msDS-PrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'userAccountControl (User-Account-Control): flags that control the account, among them 0x2 disabled, 0x20 password not required, 0x200 normal account, 0x1000 workstation trust, 0x2000 domain controller, 0x10000 password never expires, 0x80000 trusted for unconstrained delegation, 0x100000 not delegated, 0x400000 no Kerberos pre-authentication, 0x1000000 trusted to authenticate for delegation.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroupManagedServiceAccount', @level2type = N'COLUMN', @level2name = N'userAccountControl'
GO
