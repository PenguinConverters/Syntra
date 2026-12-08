-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID administrative units: containers of users, groups and devices
--						that restrict the scope of a role assignment to their members.
-- ========================================================
CREATE TABLE [dbo].[EIAdministrativeUnit]
(
	[EIAdministrativeUnitId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAdministrativeUnit_EIAdministrativeUnitId] DEFAULT NEWSEQUENTIALID(),
	[EIAdministrativeUnitIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAdministrativeUnitUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAdministrativeUnit_EIAdministrativeUnitUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAdministrativeUnitUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAdministrativeUnit_EIAdministrativeUnitUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAdministrativeUnitInserted] DATETIME2 NULL CONSTRAINT [DF_EIAdministrativeUnit_EIAdministrativeUnitInserted] DEFAULT SYSUTCDATETIME(),
	[EIAdministrativeUnitInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAdministrativeUnit_EIAdministrativeUnitInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAdministrativeUnitDeleted] DATETIME2 NULL,
	[EIAdministrativeUnitRowVersion] ROWVERSION NOT NULL,
	[EIAdministrativeUnitTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[description] NVARCHAR(1024) NULL,
	[membershipRule] NVARCHAR(MAX) NULL,
	[membershipType] VARCHAR(20) NULL,
	[membershipRuleProcessingState] VARCHAR(20) NULL,
	[isMemberManagementRestricted] BIT NULL,
	[visibility] VARCHAR(20) NULL,
	[deletedDateTime] DATETIME2 NULL,
	CONSTRAINT [PK_EIAdministrativeUnit] PRIMARY KEY CLUSTERED ([EIAdministrativeUnitId] ASC),
	CONSTRAINT [UQ_EIAdministrativeUnit_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAdministrativeUnit_EIAdministrativeUnitUpdated-UPDATE]	ON [dbo].[EIAdministrativeUnit]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAdministrativeUnitUpdated] = SYSUTCDATETIME(),
			DST.[EIAdministrativeUnitUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAdministrativeUnit] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAdministrativeUnitId] = DST.[EIAdministrativeUnitId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAdministrativeUnit_displayName] ON [dbo].[EIAdministrativeUnit]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAdministrativeUnit_EIAdministrativeUnitDeleted] ON [dbo].[EIAdministrativeUnit]
(
	[EIAdministrativeUnitDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID administrative units: containers of users, groups and devices that restrict the scope of a role assignment to their members.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'EIAdministrativeUnitTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the administrative unit. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Display name of the administrative unit.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'An optional description of the administrative unit.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'description'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The dynamic membership rule of the administrative unit, when its membership is dynamic.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'membershipRule'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Membership type of the administrative unit: Dynamic or Assigned. Assigned when null.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'membershipType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the dynamic membership rule is processed: On or Paused.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'membershipRuleProcessingState'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the administrative unit is a restricted management administrative unit: only administrators scoped on it manage its members.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'isMemberManagementRestricted'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the administrative unit and its members are hidden: HiddenMembership, or public when null.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'visibility'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the administrative unit was deleted, in UTC. Null while it is not deleted.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAdministrativeUnit', @level2type = N'COLUMN', @level2name = N'deletedDateTime'
GO
