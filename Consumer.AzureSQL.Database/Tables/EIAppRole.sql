-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the application roles that applications declare, one row per application
--						and role: the roles that can be assigned to users, groups or service principals.
-- ========================================================
CREATE TABLE [dbo].[EIAppRole]
(
	[EIAppRoleId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAppRole_EIAppRoleId] DEFAULT NEWSEQUENTIALID(),
	[EIAppRoleIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAppRoleUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAppRole_EIAppRoleUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAppRoleUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAppRole_EIAppRoleUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAppRoleInserted] DATETIME2 NULL CONSTRAINT [DF_EIAppRole_EIAppRoleInserted] DEFAULT SYSUTCDATETIME(),
	[EIAppRoleInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAppRole_EIAppRoleInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAppRoleDeleted] DATETIME2 NULL,
	[EIAppRoleRowVersion] ROWVERSION NOT NULL,
	[EIAppRoleTenantId] VARCHAR(36) NULL,
	[appId] VARCHAR(36) NOT NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[value] NVARCHAR(256) NULL,
	[servicePrincipalId] VARCHAR(36) NULL,
	[servicePrincipalDisplayName] NVARCHAR(256) NULL,
	[applicationId] VARCHAR(36) NULL,
	[applicationDisplayName] NVARCHAR(256) NULL,
	CONSTRAINT [PK_EIAppRole] PRIMARY KEY CLUSTERED ([EIAppRoleId] ASC),
	CONSTRAINT [UQ_EIAppRole_appId_id] UNIQUE NONCLUSTERED ([appId] ASC, [id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAppRole_EIAppRoleUpdated-UPDATE]	ON [dbo].[EIAppRole]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAppRoleUpdated] = SYSUTCDATETIME(),
			DST.[EIAppRoleUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAppRole] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAppRoleId] = DST.[EIAppRoleId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRole_displayName] ON [dbo].[EIAppRole]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRole_servicePrincipalId] ON [dbo].[EIAppRole]
(
	[servicePrincipalId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRole_applicationId] ON [dbo].[EIAppRole]
(
	[applicationId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRole_EIAppRoleDeleted] ON [dbo].[EIAppRole]
(
	[EIAppRoleDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the application roles that applications declare, one row per application and role: the roles that can be assigned to users, groups or service principals.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'EIAppRoleTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The application (client) identifier of the application that declares the role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'appId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the role within the appRoles collection of the application.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the role, shown in the app role assignment and consent experiences.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The value of the roles claim in the tokens of an assigned user or service principal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'value'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the service principal of the application in the tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'servicePrincipalId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the service principal of the application in the tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'servicePrincipalDisplayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the application object that declares the role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'applicationId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the application object that declares the role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRole', @level2type = N'COLUMN', @level2name = N'applicationDisplayName'
GO
