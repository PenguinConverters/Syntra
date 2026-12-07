-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the activated Entra ID directory roles of the tenant. A role is activated
--						from its directory role template when it is first assigned.
-- ========================================================
CREATE TABLE [dbo].[EIDirectoryRole]
(
	[EIDirectoryRoleId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIDirectoryRole_EIDirectoryRoleId] DEFAULT NEWSEQUENTIALID(),
	[EIDirectoryRoleIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIDirectoryRoleUpdated] DATETIME2 NULL CONSTRAINT [DF_EIDirectoryRole_EIDirectoryRoleUpdated] DEFAULT SYSUTCDATETIME(),
	[EIDirectoryRoleUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDirectoryRole_EIDirectoryRoleUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIDirectoryRoleInserted] DATETIME2 NULL CONSTRAINT [DF_EIDirectoryRole_EIDirectoryRoleInserted] DEFAULT SYSUTCDATETIME(),
	[EIDirectoryRoleInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDirectoryRole_EIDirectoryRoleInsertedBy] DEFAULT SUSER_SNAME(),
	[EIDirectoryRoleDeleted] DATETIME2 NULL,
	[EIDirectoryRoleRowVersion] ROWVERSION NOT NULL,
	[EIDirectoryRoleTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[description] NVARCHAR(1024) NULL,
	[roleTemplateId] VARCHAR(36) NULL,
	CONSTRAINT [PK_EIDirectoryRole] PRIMARY KEY CLUSTERED ([EIDirectoryRoleId] ASC),
	CONSTRAINT [UQ_EIDirectoryRole_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIDirectoryRole_EIDirectoryRoleUpdated-UPDATE]	ON [dbo].[EIDirectoryRole]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIDirectoryRoleUpdated] = SYSUTCDATETIME(),
			DST.[EIDirectoryRoleUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIDirectoryRole] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIDirectoryRoleId] = DST.[EIDirectoryRoleId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryRole_displayName] ON [dbo].[EIDirectoryRole]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryRole_roleTemplateId] ON [dbo].[EIDirectoryRole]
(
	[roleTemplateId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryRole_EIDirectoryRoleDeleted] ON [dbo].[EIDirectoryRole]
(
	[EIDirectoryRoleDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the activated Entra ID directory roles of the tenant. A role is activated from its directory role template when it is first assigned.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole', @level2type = N'COLUMN', @level2name = N'EIDirectoryRoleTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the directory role. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the directory role. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The description of the directory role. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the directory role template the role is based on; the same in every tenant. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryRole', @level2type = N'COLUMN', @level2name = N'roleTemplateId'
GO
