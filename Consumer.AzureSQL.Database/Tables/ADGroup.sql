-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory group objects
-- ========================================================
CREATE TABLE [dbo].[ADGroup]
(
	[ADGroupId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADGroup_ADGroupId] DEFAULT NEWSEQUENTIALID(),
	[ADGroupIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADGroupUpdated] DATETIME2 NULL CONSTRAINT [DF_ADGroup_ADGroupUpdated] DEFAULT SYSUTCDATETIME(),
	[ADGroupUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroup_ADGroupUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADGroupInserted] DATETIME2 NULL CONSTRAINT [DF_ADGroup_ADGroupInserted] DEFAULT SYSUTCDATETIME(),
	[ADGroupInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroup_ADGroupInsertedBy] DEFAULT SUSER_SNAME(),
	[ADGroupDeleted] DATETIME2 NULL,
	[ADGroupRowVersion] ROWVERSION NOT NULL,
	[ADGroupDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[groupType] BIGINT NOT NULL CONSTRAINT [DF_ADGroup_groupType] DEFAULT 0,
	CONSTRAINT [PK_ADGroup] PRIMARY KEY CLUSTERED ([ADGroupId] ASC),
	CONSTRAINT [UQ_ADGroup_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADGroup_ADGroupUpdated-UPDATE]	ON [dbo].[ADGroup]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADGroupUpdated] = SYSUTCDATETIME(),
			DST.[ADGroupUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADGroup] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADGroupId] = DST.[ADGroupId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADGroup_distinguishedName ON [dbo].[ADGroup]
(
	[distinguishedName] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory group objects (class group, Group): security and distribution groups of global, domain local or universal scope.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'ADGroupDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectSid (Object-Sid): the security identifier of the security principal, as S-1-... text. Changes when the object moves to another domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'objectSID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): the name of the object within its container, the first part of its distinguished name.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'sAMAccountName (SAM-Account-Name): the logon name used by earlier clients and servers (pre-Windows 2000 name), unique in the domain.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'sAMAccountName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-parentdistname (ms-DS-Parent-Dist-Name): the distinguished name of the container that holds the object. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'msDS-parentdistname'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'description (Description): free text describing the object. Multi-valued in the schema; the first value is stored.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-PrincipalName (ms-DS-Principal-Name): the account name of the security principal as DOMAIN\name, or its SID when no name resolves. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'msDS-PrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'groupType (Group-Type): the scope and type of the group as flags: 0x2 global, 0x4 domain local, 0x8 universal, 0x1 created by the system; 0x80000000 a security group, otherwise a distribution group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADGroup', @level2type = N'COLUMN', @level2name = N'groupType'
GO
