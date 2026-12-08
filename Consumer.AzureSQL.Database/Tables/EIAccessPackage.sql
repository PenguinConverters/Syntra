-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID entitlement management access packages: the groups, applications
--						and sites a user requests together, governed by the policies of the package.
-- ========================================================
CREATE TABLE [dbo].[EIAccessPackage]
(
	[EIAccessPackageId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAccessPackage_EIAccessPackageId] DEFAULT NEWSEQUENTIALID(),
	[EIAccessPackageIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAccessPackageUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAccessPackage_EIAccessPackageUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAccessPackageUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAccessPackage_EIAccessPackageUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAccessPackageInserted] DATETIME2 NULL CONSTRAINT [DF_EIAccessPackage_EIAccessPackageInserted] DEFAULT SYSUTCDATETIME(),
	[EIAccessPackageInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAccessPackage_EIAccessPackageInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAccessPackageDeleted] DATETIME2 NULL,
	[EIAccessPackageRowVersion] ROWVERSION NOT NULL,
	[EIAccessPackageTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[description] NVARCHAR(1024) NULL,
	[isHidden] BIT NULL,
	[catalogId] VARCHAR(36) NULL,
	[isRoleScopesVisible] BIT NULL,
	[createdDateTime] DATETIME2 NULL,
	[createdBy] NVARCHAR(256) NULL,
	[modifiedDateTime] DATETIME2 NULL,
	[modifiedBy] NVARCHAR(256) NULL,
	CONSTRAINT [PK_EIAccessPackage] PRIMARY KEY CLUSTERED ([EIAccessPackageId] ASC),
	CONSTRAINT [UQ_EIAccessPackage_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAccessPackage_EIAccessPackageUpdated-UPDATE]	ON [dbo].[EIAccessPackage]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAccessPackageUpdated] = SYSUTCDATETIME(),
			DST.[EIAccessPackageUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAccessPackage] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAccessPackageId] = DST.[EIAccessPackageId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAccessPackage_displayName] ON [dbo].[EIAccessPackage]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAccessPackage_catalogId] ON [dbo].[EIAccessPackage]
(
	[catalogId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAccessPackage_EIAccessPackageDeleted] ON [dbo].[EIAccessPackage]
(
	[EIAccessPackageDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID entitlement management access packages: the groups, applications and sites a user requests together, governed by the policies of the package.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'EIAccessPackageTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the access package. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the access package.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The description of the access package.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the access package is hidden from the requestor.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'isHidden'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the access package catalog that holds the access package (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'catalogId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the role scopes of the access package are visible (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'isRoleScopesVisible'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the access package was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The user or application that created the access package (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'createdBy'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the access package was last modified, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'modifiedDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The user or application that last modified the access package (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAccessPackage', @level2type = N'COLUMN', @level2name = N'modifiedBy'
GO
