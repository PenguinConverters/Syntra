-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			S
-- ========================================================
CREATE TABLE [dbo].[EIDomain]
(
	[EIDomainId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIDomain_EIDomainId] DEFAULT NEWSEQUENTIALID(),
	[EIDomainIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIDomainUpdated] DATETIME2 NULL CONSTRAINT [DF_EIDomain_EIDomainUpdated] DEFAULT SYSUTCDATETIME(),
	[EIDomainUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDomain_EIDomainUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIDomainInserted] DATETIME2 NULL CONSTRAINT [DF_EIDomain_EIDomainInserted] DEFAULT SYSUTCDATETIME(),
	[EIDomainInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDomain_EIDomainInsertedBy] DEFAULT SUSER_SNAME(),
	[EIDomainDeleted] DATETIME2 NULL,
	[EIDomainRowVersion] ROWVERSION NOT NULL,
	[EIDomainTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(255) NOT NULL,
	[authenticationType] VARCHAR(20) NULL,
	[availabilityStatus] NVARCHAR(256) NULL,
	[isAdminManaged] BIT NULL,
	[isDefault] BIT NULL,
	[isInitial] BIT NULL,
	[isRoot] BIT NULL,
	[isVerified] BIT NULL,
	[passwordNotificationWindowInDays] INT NULL,
	[passwordValidityPeriodInDays] INT NULL,
	[supportedServices] NVARCHAR(MAX) NULL,
	[state] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIDomain] PRIMARY KEY CLUSTERED ([EIDomainId] ASC),
	CONSTRAINT [UQ_EIDomain_id_EIDomainTenantId] UNIQUE NONCLUSTERED ([id] ASC, [EIDomainTenantId] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIDomain_EIDomainUpdated-UPDATE]	ON [dbo].[EIDomain]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIDomainUpdated] = SYSUTCDATETIME(),
			DST.[EIDomainUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIDomain] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIDomainId] = DST.[EIDomainId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIDomain_EIDomainDeleted] ON [dbo].[EIDomain]
(
	[EIDomainDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the domains associated with the Entra ID tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'EIDomainTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The fully qualified name of the domain, such as contoso.com. Immutable.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The authentication type of the domain: Managed, when Entra ID authenticates the users, or Federated, when an identity provider such as AD FS does.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'authenticationType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Null, except when the domain was verified with the verify action.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'availabilityStatus'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'false if the DNS record management of the domain is delegated to Microsoft 365; otherwise, true.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'isAdminManaged'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the domain is the default domain for user creation. One per tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'isDefault'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the domain is the initial domain Microsoft Online Services created, such as contoso.onmicrosoft.com. One per tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'isInitial'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the domain is a verified root domain; false if it is a subdomain or unverified.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'isRoot'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the ownership of the domain is verified.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'isVerified'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The number of days before a password expires that its user is notified.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'passwordNotificationWindowInDays'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The number of days a password is valid before it must be changed.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'passwordValidityPeriodInDays'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The capabilities assigned to the domain, such as Email, OfficeCommunicationsOnline or Intune, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'supportedServices'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The status of asynchronous operations scheduled for the domain, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDomain', @level2type = N'COLUMN', @level2name = N'state'
GO
