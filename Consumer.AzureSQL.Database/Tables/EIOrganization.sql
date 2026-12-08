-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the Entra ID tenant: the organization, its address, its service plans and
--						its verified domains.
-- ========================================================
CREATE TABLE [dbo].[EIOrganization]
(
	[EIOrganizationId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIOrganization_EIOrganizationId] DEFAULT NEWSEQUENTIALID(),
	[EIOrganizationIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIOrganizationUpdated] DATETIME2 NULL CONSTRAINT [DF_EIOrganization_EIOrganizationUpdated] DEFAULT SYSUTCDATETIME(),
	[EIOrganizationUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOrganization_EIOrganizationUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIOrganizationInserted] DATETIME2 NULL CONSTRAINT [DF_EIOrganization_EIOrganizationInserted] DEFAULT SYSUTCDATETIME(),
	[EIOrganizationInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOrganization_EIOrganizationInsertedBy] DEFAULT SUSER_SNAME(),
	[EIOrganizationDeleted] DATETIME2 NULL,
	[EIOrganizationRowVersion] ROWVERSION NOT NULL,
	[EIOrganizationTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[displayName] NVARCHAR(256) NULL,
	[city] NVARCHAR(128) NULL,
	[country] NVARCHAR(100) NULL,
	[street] NVARCHAR(200) NULL,
	[tenantType] VARCHAR(20) NULL,
	[assignedPlans] NVARCHAR(MAX) NULL,
	[provisionedPlans] NVARCHAR(MAX) NULL,
	[verifiedDomains] NVARCHAR(MAX) NULL,
	[directorySizeQuota] NVARCHAR(MAX) NULL,
	[createdDateTime] DATETIME2 NULL,
	CONSTRAINT [PK_EIOrganization] PRIMARY KEY CLUSTERED ([EIOrganizationId] ASC),
	CONSTRAINT [UQ_EIOrganization_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIOrganization_EIOrganizationUpdated-UPDATE]	ON [dbo].[EIOrganization]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIOrganizationUpdated] = SYSUTCDATETIME(),
			DST.[EIOrganizationUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIOrganization] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIOrganizationId] = DST.[EIOrganizationId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIOrganization_EIOrganizationDeleted] ON [dbo].[EIOrganization]
(
	[EIOrganizationDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the Entra ID tenant: the organization, its address, its service plans and its verified domains.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'EIOrganizationTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The tenant identifier, which represents the organization.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The city of the address of the organization.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'city'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The country or region of the address of the organization.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'country'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The street of the address of the organization.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'street'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of the tenant: AAD, AAD B2C or CIAM.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'tenantType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The service plans associated with the tenant, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'assignedPlans'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The service plans provisioned for the tenant, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'provisionedPlans'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The domains associated with the tenant, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'verifiedDomains'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The directory size quota of the organization: used and total, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'directorySizeQuota'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the tenant was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOrganization', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
