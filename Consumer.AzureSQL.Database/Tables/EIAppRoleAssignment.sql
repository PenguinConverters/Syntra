-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID app role assignments: an app role of a resource service
--						principal granted to a user, a group or a client service principal.
-- ========================================================
CREATE TABLE [dbo].[EIAppRoleAssignment]
(
	[EIAppRoleAssignmentId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAppRoleAssignment_EIAppRoleAssignmentId] DEFAULT NEWSEQUENTIALID(),
	[EIAppRoleAssignmentIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAppRoleAssignmentUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAppRoleAssignment_EIAppRoleAssignmentUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAppRoleAssignmentUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAppRoleAssignment_EIAppRoleAssignmentUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAppRoleAssignmentInserted] DATETIME2 NULL CONSTRAINT [DF_EIAppRoleAssignment_EIAppRoleAssignmentInserted] DEFAULT SYSUTCDATETIME(),
	[EIAppRoleAssignmentInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAppRoleAssignment_EIAppRoleAssignmentInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAppRoleAssignmentDeleted] DATETIME2 NULL,
	[EIAppRoleAssignmentRowVersion] ROWVERSION NOT NULL,
	[EIAppRoleAssignmentTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
	[appRoleId] VARCHAR(36) NULL,
	[principalId] VARCHAR(36) NULL,
	[principalType] VARCHAR(36) NULL,
	[principalDisplayName] NVARCHAR(256) NULL,
	[resourceId] VARCHAR(36) NULL,
	[resourceDisplayName] NVARCHAR(256) NULL,
	[createdDateTime] DATETIME2 NULL,
	CONSTRAINT [PK_EIAppRoleAssignment] PRIMARY KEY CLUSTERED ([EIAppRoleAssignmentId] ASC),
	CONSTRAINT [UQ_EIAppRoleAssignment_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAppRoleAssignment_EIAppRoleAssignmentUpdated-UPDATE]	ON [dbo].[EIAppRoleAssignment]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAppRoleAssignmentUpdated] = SYSUTCDATETIME(),
			DST.[EIAppRoleAssignmentUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAppRoleAssignment] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAppRoleAssignmentId] = DST.[EIAppRoleAssignmentId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRoleAssignment_principalId] ON [dbo].[EIAppRoleAssignment]
(
	[principalId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRoleAssignment_resourceId] ON [dbo].[EIAppRoleAssignment]
(
	[resourceId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAppRoleAssignment_EIAppRoleAssignmentDeleted] ON [dbo].[EIAppRoleAssignment]
(
	[EIAppRoleAssignmentDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID app role assignments: an app role of a resource service principal granted to a user, a group or a client service principal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'EIAppRoleAssignmentTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the app role assignment. Case-sensitive. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the app role granted. 00000000-0000-0000-0000-000000000000 is the default access role of a resource that declares no roles.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'appRoleId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the user, group or service principal granted the app role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'principalId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of the assigned principal: User, Group or ServicePrincipal. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'principalType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the user, group or service principal granted the app role. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'principalDisplayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the resource service principal that declares the app role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'resourceId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the resource service principal that declares the app role.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'resourceDisplayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the app role assignment was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAppRoleAssignment', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
