-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory foreign security principals
-- ========================================================
CREATE TABLE [dbo].[ADForeignSecurityPrincipals]
(
	[ADForeignSecurityPrincipalsId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsId] DEFAULT NEWSEQUENTIALID(),
	[ADForeignSecurityPrincipalsIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADForeignSecurityPrincipalsUpdated] DATETIME2 NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdated] DEFAULT SYSUTCDATETIME(),
	[ADForeignSecurityPrincipalsUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADForeignSecurityPrincipalsInserted] DATETIME2 NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsInserted] DEFAULT SYSUTCDATETIME(),
	[ADForeignSecurityPrincipalsInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsInsertedBy] DEFAULT SUSER_SNAME(),
	[ADForeignSecurityPrincipalsDeleted] DATETIME2 NULL,
	[ADForeignSecurityPrincipalsRowVersion] ROWVERSION NOT NULL,
	[ADForeignSecurityPrincipalsDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	CONSTRAINT [PK_ADForeignSecurityPrincipals] PRIMARY KEY CLUSTERED ([ADForeignSecurityPrincipalsId] ASC),
	CONSTRAINT [UQ_ADForeignSecurityPrincipals_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdated-UPDATE]	ON [dbo].[ADForeignSecurityPrincipals]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADForeignSecurityPrincipalsUpdated] = SYSUTCDATETIME(),
			DST.[ADForeignSecurityPrincipalsUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADForeignSecurityPrincipals] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADForeignSecurityPrincipalsId] = DST.[ADForeignSecurityPrincipalsId]
	END
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Active Directory foreign security principals (class foreignSecurityPrincipal, Foreign-Security-Principal): the stand-ins for security principals of a trusted domain or for well-known SIDs, made members of local groups.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'ADForeignSecurityPrincipalsDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid): the unique identifier the directory assigns to the object at creation, as GUID text. Never changes, also not on a rename or move; the anchor of the row.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectSid (Object-Sid): the security identifier of the principal in the trusted domain, or the well-known SID, as S-1-... text.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'objectSID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'cn (Common-Name): the SID of the principal it stands for, as S-1-... text.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'cn'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name): the full path of the object in the directory, such as CN=Doe\, John,OU=Staff,DC=contoso,DC=com. Changes when the object is renamed or moved.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-parentdistname (ms-DS-Parent-Dist-Name): the distinguished name of the container that holds the object. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'msDS-parentdistname'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'displayName (Display-Name): the name shown for the object in address books and administrative tools.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'description (Description): free text describing the object. Multi-valued in the schema; the first value is stored.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'msDS-PrincipalName (ms-DS-Principal-Name): the account name of the security principal as DOMAIN\name, or its SID when no name resolves. Constructed by the directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'msDS-PrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectClass (Object-Class): the classes of the object, from top to the most specific, as a JSON array.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADForeignSecurityPrincipals', @level2type = N'COLUMN', @level2name = N'objectClass'
GO
