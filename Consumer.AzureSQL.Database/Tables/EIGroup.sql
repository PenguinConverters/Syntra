-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID groups: Microsoft 365 groups, security groups and mail-enabled
--						security groups, with assigned or dynamic membership.
-- ========================================================
CREATE TABLE [dbo].[EIGroup]
(
	[EIGroupId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIGroup_EIGroupId] DEFAULT NEWSEQUENTIALID(),
	[EIGroupIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIGroupUpdated] DATETIME2 NULL CONSTRAINT [DF_EIGroup_EIGroupUpdated] DEFAULT SYSUTCDATETIME(),
	[EIGroupUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIGroup_EIGroupUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIGroupInserted] DATETIME2 NULL CONSTRAINT [DF_EIGroup_EIGroupInserted] DEFAULT SYSUTCDATETIME(),
	[EIGroupInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIGroup_EIGroupInsertedBy] DEFAULT SUSER_SNAME(),
	[EIGroupDeleted] DATETIME2 NULL,
	[EIGroupRowVersion] ROWVERSION NOT NULL,
	[EIGroupTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[description] NVARCHAR(2000) NULL,
	[membershipRule] NVARCHAR(MAX) NULL,
	[securityEnabled] BIT NOT NULL CONSTRAINT [DF_EIGroup_securityEnabled] DEFAULT 1,
	[mailEnabled] BIT NOT NULL CONSTRAINT [DF_EIGroup_mailEnabled] DEFAULT 0,
	[isAssignableToRole] BIT NULL,
	[groupTypes] VARCHAR(100) NULL,
	[createdDateTime] DATETIME2 NULL,
	[onPremisesLastSyncDateTime] DATETIME2 NULL,
	CONSTRAINT [PK_EIGroup] PRIMARY KEY CLUSTERED ([EIGroupId] ASC),
	CONSTRAINT [UQ_EIGroup_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIGroup_EIGroupUpdated-UPDATE]	ON [dbo].[EIGroup]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIGroupUpdated] = SYSUTCDATETIME(),
			DST.[EIGroupUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIGroup] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIGroupId] = DST.[EIGroupId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIGroup_displayName] ON [dbo].[EIGroup]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIGroup_EIGroupDeleted] ON [dbo].[EIGroup]
(
	[EIGroupDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID groups: Microsoft 365 groups, security groups and mail-enabled security groups, with assigned or dynamic membership.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'EIGroupTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the group. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'An optional description of the group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The rule that determines the members of a dynamic group (groupTypes contains DynamicMembership).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'membershipRule'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the group is a security group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'securityEnabled'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the group is mail-enabled.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'mailEnabled'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the group can be assigned to a Microsoft Entra role. Set at creation, immutable.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'isAssignableToRole'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The group type and membership, as JSON: Unified for a Microsoft 365 group, DynamicMembership for dynamic membership; empty for a security or distribution group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'groupTypes'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the group was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the group was last synchronized with the on-premises directory, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIGroup', @level2type = N'COLUMN', @level2name = N'onPremisesLastSyncDateTime'
GO
