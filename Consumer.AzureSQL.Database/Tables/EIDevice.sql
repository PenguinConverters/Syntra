-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID devices: computers, phones and tablets registered in or joined
--						to the tenant.
-- ========================================================
CREATE TABLE [dbo].[EIDevice]
(
	[EIDeviceId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIDevice_EIDeviceId] DEFAULT NEWSEQUENTIALID(),
	[EIDeviceIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIDeviceUpdated] DATETIME2 NULL CONSTRAINT [DF_EIDevice_EIDeviceUpdated] DEFAULT SYSUTCDATETIME(),
	[EIDeviceUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDevice_EIDeviceUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIDeviceInserted] DATETIME2 NULL CONSTRAINT [DF_EIDevice_EIDeviceInserted] DEFAULT SYSUTCDATETIME(),
	[EIDeviceInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIDevice_EIDeviceInsertedBy] DEFAULT SUSER_SNAME(),
	[EIDeviceDeleted] DATETIME2 NULL,
	[EIDeviceRowVersion] ROWVERSION NOT NULL,
	[EIDeviceTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[deviceId] VARCHAR(100) NULL,
	[displayName] NVARCHAR(256) NULL,
	[accountEnabled] BIT NOT NULL CONSTRAINT [DF_EIDevice_accountEnabled] DEFAULT 1,
	[alternativeSecurityIds] NVARCHAR(MAX) NULL,
	[approximateLastSignInDateTime] DATETIME2 NULL,
	[complianceExpirationDateTime] DATETIME2 NULL,
	[deviceCategory] NVARCHAR(256) NULL,
	[deviceMetadata] NVARCHAR(2000) NULL,
	[deviceOwnership] VARCHAR(30) NULL,
	[deviceVersion] INT NULL,
	[enrollmentProfileName] NVARCHAR(256) NULL,
	[enrollmentType] VARCHAR(100) NULL,
	[isCompliant] BIT NULL,
	[isManaged] BIT NULL,
	[isRooted] BIT NULL,
	[managementType] VARCHAR(100) NULL,
	[manufacturer] NVARCHAR(100) NULL,
	[mdmAppId] VARCHAR(100) NULL,
	[model] NVARCHAR(100) NULL,
	[onPremisesLastSyncDateTime] DATETIME2 NULL,
	[onPremisesSyncEnabled] BIT NULL,
	[operatingSystem] NVARCHAR(100) NULL,
	[operatingSystemVersion] NVARCHAR(50) NULL,
	[physicalIds] NVARCHAR(MAX) NULL,
	[profileType] VARCHAR(100) NULL,
	[registrationDateTime] DATETIME2 NULL,
	[systemLabels] NVARCHAR(MAX) NULL,
	[hostnames] NVARCHAR(MAX) NULL,
	[trustType] VARCHAR(100) NULL,
	[name] NVARCHAR(256) NULL,
	[status] VARCHAR(20) NULL,
	[platform] VARCHAR(100) NULL,
	[kind] VARCHAR(100) NULL,
	[extensionAttributes] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIDevice] PRIMARY KEY CLUSTERED ([EIDeviceId] ASC),
	CONSTRAINT [UQ_EIDevice_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIDevice_EIDeviceUpdated-UPDATE]	ON [dbo].[EIDevice]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIDeviceUpdated] = SYSUTCDATETIME(),
			DST.[EIDeviceUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIDevice] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIDeviceId] = DST.[EIDeviceId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIDevice_deviceId] ON [dbo].[EIDevice]
(
	[deviceId] ASC
)
WHERE [deviceId] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIDevice_displayName] ON [dbo].[EIDevice]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIDevice_EIDeviceDeleted] ON [dbo].[EIDevice]
(
	[EIDeviceDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID devices: computers, phones and tablets registered in or joined to the tenant.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'EIDeviceTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the device object. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier the Azure Device Registration Service sets at registration; an alternate key of the device.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'deviceId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the device.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the account of the device is enabled; otherwise, false.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'accountEnabled'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'For internal use only, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'alternativeSecurityIds'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The approximate date and time of the last sign-in of the device, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'approximateLastSignInDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the device is no longer deemed compliant, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'complianceExpirationDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'User-defined category, set by Intune to add devices to groups automatically.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'deviceCategory'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'For internal use only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'deviceMetadata'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Ownership of the device, set by Intune: unknown, company or personal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'deviceOwnership'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'For internal use only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'deviceVersion'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The enrollment profile applied to the device, such as a Windows Autopilot profile name. Set by Intune.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'enrollmentProfileName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The enrollment type of the device, set by Intune, such as userEnrollment, windowsAzureADJoin or windowsCoManagement.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'enrollmentType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the device complies with the Mobile Device Management (MDM) policies; otherwise, false. Set by Intune or an approved MDM.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'isCompliant'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the device is managed by a Mobile Device Management (MDM) app; otherwise, false.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'isManaged'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the device is rooted or jail-broken. Set by Intune (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'isRooted'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The management channel of the device, set by Intune, such as mdm, eas or configurationManagerClient.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'managementType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The manufacturer of the device. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'manufacturer'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the application used to register the device in MDM. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'mdmAppId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The model of the device. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'model'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the device was last synchronized with the on-premises directory, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'onPremisesLastSyncDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the device is synchronized from an on-premises directory; false if it no longer is; null if it never was. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'onPremisesSyncEnabled'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of operating system of the device.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'operatingSystem'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The version of the operating system of the device.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'operatingSystemVersion'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'For internal use only, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'physicalIds'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The profile type of the device: RegisteredDevice, SecureVM, Printer, Shared or IoT.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'profileType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the device was registered, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'registrationDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The labels the system applied to the device, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'systemLabels'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The host names of the device, as JSON (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'hostnames'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of trust of the device: Workplace (registered personal device), AzureAd (joined to Entra ID only) or ServerAd (joined to an on-premises domain and Entra ID). Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'trustType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Friendly name of the device; returned only for a user signed in with a Microsoft account (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'name'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the device is online or offline; returned only for a user signed in with a Microsoft account (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'status'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The platform of the device; returned only for a user signed in with a Microsoft account (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'platform'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The form factor of the device; returned only for a user signed in with a Microsoft account (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'kind'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Extension attributes 1 to 15 of the device, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIDevice', @level2type = N'COLUMN', @level2name = N'extensionAttributes'
GO
