-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the Entra ID directory audit log: the activities users and applications
--						performed in the directory, one row per logged activity.
-- ========================================================
CREATE TABLE [dbo].[EIDirectoryAudit]
(
	[EIDirectoryAuditId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIDirectoryAudit_EIDirectoryAuditId] DEFAULT NEWSEQUENTIALID(),
	[EIDirectoryAuditIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIDirectoryAuditUpdated] DATETIME2 NULL CONSTRAINT [DF_EIDirectoryAudit_EIDirectoryAuditUpdated] DEFAULT SYSUTCDATETIME(),
	[EIDirectoryAuditUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDirectoryAudit_EIDirectoryAuditUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIDirectoryAuditInserted] DATETIME2 NULL CONSTRAINT [DF_EIDirectoryAudit_EIDirectoryAuditInserted] DEFAULT SYSUTCDATETIME(),
	[EIDirectoryAuditInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDirectoryAudit_EIDirectoryAuditInsertedBy] DEFAULT SUSER_SNAME(),
	[EIDirectoryAuditDeleted] DATETIME2 NULL,
	[EIDirectoryAuditRowVersion] ROWVERSION NOT NULL,
	[EIDirectoryAuditTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(200) NOT NULL,
	[activityDateTime] DATETIME2 NULL,
	[activityDisplayName] NVARCHAR(256) NULL,
	[category] NVARCHAR(256) NULL,
	[correlationId] VARCHAR(36) NULL,
	[initiatedBy] NVARCHAR(MAX) NULL,
	[loggedByService] NVARCHAR(256) NULL,
	[result] VARCHAR(20) NULL,
	[resultReason] NVARCHAR(MAX) NULL,
	[additionalDetails] NVARCHAR(MAX) NULL,
	[targetResources] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIDirectoryAudit] PRIMARY KEY CLUSTERED ([EIDirectoryAuditId] ASC),
	CONSTRAINT [UQ_EIDirectoryAudit_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIDirectoryAudit_EIDirectoryAuditUpdated-UPDATE]	ON [dbo].[EIDirectoryAudit]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIDirectoryAuditUpdated] = SYSUTCDATETIME(),
			DST.[EIDirectoryAuditUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIDirectoryAudit] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIDirectoryAuditId] = DST.[EIDirectoryAuditId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryAudit_activityDateTime] ON [dbo].[EIDirectoryAudit]
(
	[activityDateTime] ASC
)
WHERE [activityDateTime] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryAudit_activityDisplayName] ON [dbo].[EIDirectoryAudit]
(
	[activityDisplayName] ASC
)
WHERE [activityDisplayName] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryAudit_category] ON [dbo].[EIDirectoryAudit]
(
	[category] ASC
)
WHERE [category] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIDirectoryAudit_EIDirectoryAuditDeleted] ON [dbo].[EIDirectoryAudit]
(
	[EIDirectoryAuditDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the Entra ID directory audit log: the activities users and applications performed in the directory, one row per logged activity.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'EIDirectoryAuditTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the activity.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the activity was performed, in UTC.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'activityDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name of the activity or operation, such as Create User or Add member to group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'activityDisplayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The resource category the activity targets, such as UserManagement, GroupManagement, ApplicationManagement or RoleManagement.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'category'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier that correlates the activities of one operation across services.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'correlationId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The user or application that initiated the activity, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'initiatedBy'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The service that logged the activity, such as Core Directory, Self-service Password Management or Privileged Identity Management.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'loggedByService'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The result of the activity: success, failure or timeout.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'result'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The reason for the result when it is failure or timeout.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'resultReason'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Additional details of the activity, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'additionalDetails'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The resources the activity changed, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDirectoryAudit', @level2type = N'COLUMN', @level2name = N'targetResources'
GO
