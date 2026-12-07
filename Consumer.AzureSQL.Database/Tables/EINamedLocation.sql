-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the named locations of Entra ID Conditional Access: IP ranges, or
--						countries and regions, that policies include or exclude.
-- ========================================================
CREATE TABLE [dbo].[EINamedLocation]
(
	[EINamedLocationId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EINamedLocation_EINamedLocationId] DEFAULT NEWSEQUENTIALID(),
	[EINamedLocationIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EINamedLocationUpdated] DATETIME2 NULL CONSTRAINT [DF_EINamedLocation_EINamedLocationUpdated] DEFAULT SYSUTCDATETIME(),
	[EINamedLocationUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EINamedLocation_EINamedLocationUpdatedBy] DEFAULT SUSER_SNAME(),
	[EINamedLocationInserted] DATETIME2 NULL CONSTRAINT [DF_EINamedLocation_EINamedLocationInserted] DEFAULT SYSUTCDATETIME(),
	[EINamedLocationInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EINamedLocation_EINamedLocationInsertedBy] DEFAULT SUSER_SNAME(),
	[EINamedLocationDeleted] DATETIME2 NULL,
	[EINamedLocationRowVersion] ROWVERSION NOT NULL,
	[EINamedLocationTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[ODataType] VARCHAR(300) NULL,
	[displayName] NVARCHAR(256) NULL,
	[createdDateTime] DATETIME2 NULL,
	[modifiedDateTime] DATETIME2 NULL,
	[isTrusted] BIT NULL,
	[ipRanges] NVARCHAR(MAX) NULL,
	[countriesAndRegions] NVARCHAR(MAX) NULL,
	[includeUnknownCountriesAndRegions] BIT NULL,
	[countryLookupMethod] VARCHAR(50) NULL,
	CONSTRAINT [PK_EINamedLocation] PRIMARY KEY CLUSTERED ([EINamedLocationId] ASC),
	CONSTRAINT [UQ_EINamedLocation_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EINamedLocation_EINamedLocationUpdated-UPDATE]	ON [dbo].[EINamedLocation]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EINamedLocationUpdated] = SYSUTCDATETIME(),
			DST.[EINamedLocationUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EINamedLocation] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EINamedLocationId] = DST.[EINamedLocationId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EINamedLocation_displayName] ON [dbo].[EINamedLocation]
(
	[displayName] ASC
)
WHERE [displayName] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EINamedLocation_EINamedLocationDeleted] ON [dbo].[EINamedLocation]
(
	[EINamedLocationDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the named locations of Entra ID Conditional Access: IP ranges, or countries and regions, that policies include or exclude.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'EINamedLocationTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the named location. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The OData type of the location: #microsoft.graph.ipNamedLocation or #microsoft.graph.countryNamedLocation.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'ODataType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Human-readable name of the location.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the location was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the location was last modified, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'modifiedDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the location is explicitly trusted. IP locations only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'isTrusted'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The IP address ranges of the location, in IPv4 or IPv6 CIDR format, as JSON. IP locations only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'ipRanges'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The countries and regions of the location, as ISO 3166-2 two-letter codes, as JSON. Country locations only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'countriesAndRegions'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if IP addresses that map to no country or region belong to the location. Country locations only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'includeUnknownCountriesAndRegions'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'How the country of the user is determined: clientIpAddress or authenticatorAppGps. Country locations only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EINamedLocation', @level2type = N'COLUMN', @level2name = N'countryLookupMethod'
GO
