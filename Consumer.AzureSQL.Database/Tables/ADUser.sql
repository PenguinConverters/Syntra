-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory user objects
-- ========================================================
CREATE TABLE [dbo].[ADUser]
(
	[ADUserId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADUser_ADUserId] DEFAULT NEWSEQUENTIALID(),
	[ADUserIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADUserUpdated] DATETIME2 NULL CONSTRAINT [DF_ADUser_ADUserUpdated] DEFAULT SYSUTCDATETIME(),
	[ADUserUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADUser_ADUserUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADUserInserted] DATETIME2 NULL CONSTRAINT [DF_ADUser_ADUserInserted] DEFAULT SYSUTCDATETIME(),
	[ADUserInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADUser_ADUserInsertedBy] DEFAULT SUSER_SNAME(),
	[ADUserDeleted] DATETIME2 NULL,
	[ADUserRowVersion] ROWVERSION NOT NULL,
	[ADUserDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[adminCount] INT NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[userPrincipalName] VARCHAR(512) NULL,
	[mail] VARCHAR(513) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[userAccountControl] INT NOT NULL CONSTRAINT [DF_ADUser_userAccountControl] DEFAULT 0,
	[objectClass] VARCHAR(500),
	[accountExpires] BIGINT NULL,
	[lastLogonTimestamp] BIGINT NULL,
	[pwdLastSet] BIGINT NULL,
	CONSTRAINT [PK_ADUser] PRIMARY KEY CLUSTERED ([ADUserId] ASC),
	CONSTRAINT [UQ_ADUser_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADUser_ADUserUpdated-UPDATE]	ON [dbo].[ADUser]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADUserUpdated] = SYSUTCDATETIME(),
			DST.[ADUserUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADUser] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADUserId] = DST.[ADUserId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADUser_distinguishedName ON [dbo].[ADUser]
(
	[distinguishedName] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory user objects (class user, User): the accounts of people and of services that run under a user account.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'ADUserDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectSid (Object-Sid): the security identifier of the security principal, as S-1-... text. Changes when the object moves to another domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'objectSID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): the name of the object within its container, the first part of its distinguished name.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'sAMAccountName (SAM-Account-Name): the logon name used by earlier clients and servers (pre-Windows 2000 name), unique in the domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'sAMAccountName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-parentdistname (ms-DS-Parent-Dist-Name): the distinguished name of the container that holds the object. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'msDS-parentdistname'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'adminCount (Admin-Count): 1 when the account is or was a member of a protected group, so that SDProp replaced its access list with that of AdminSDHolder. The directory never clears it.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'adminCount'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'description (Description): free text describing the object. Multi-valued in the schema; the first value is stored.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'userPrincipalName (User-Principal-Name): the Internet-style logon name of the account, name@suffix, unique in the forest.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'userPrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'mail (E-mail-Addresses): the primary email address of the account.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'mail'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-PrincipalName (ms-DS-Principal-Name): the account name of the security principal as DOMAIN\name, or its SID when no name resolves. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'msDS-PrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'userAccountControl (User-Account-Control): flags that control the account, among them 0x2 disabled, 0x20 password not required, 0x200 normal account, 0x1000 workstation trust, 0x2000 domain controller, 0x10000 password never expires, 0x80000 trusted for unconstrained delegation, 0x100000 not delegated, 0x400000 no Kerberos pre-authentication, 0x1000000 trusted to authenticate for delegation.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'userAccountControl'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'accountExpires (Account-Expires): when the account expires, as a Windows file time (100-nanosecond intervals since 1601-01-01 UTC). 0 and 9223372036854775807 mean never.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'accountExpires'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'lastLogonTimestamp (Last-Logon-Timestamp): the last logon of the account, as a Windows file time. Replicated, but updated only when older than 9 to 14 days, so it trails the actual last logon by up to two weeks.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'lastLogonTimestamp'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'pwdLastSet (Pwd-Last-Set): when the password was last set, as a Windows file time. 0 means the password must be changed at the next logon.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADUser', @level2type = N'COLUMN', @level2name = N'pwdLastSet'
GO
