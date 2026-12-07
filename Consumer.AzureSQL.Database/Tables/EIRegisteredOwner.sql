-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the registered owners of Entra ID devices: the user who joined the device
--						to the cloud or registered a personal device, one row per device and owner.
-- ========================================================
CREATE TABLE [dbo].[EIRegisteredOwner]
(
	[EIRegisteredOwnerId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIRegisteredOwner_EIRegisteredOwnerId] DEFAULT NEWSEQUENTIALID(),
	[EIRegisteredOwnerIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIRegisteredOwnerUpdated] DATETIME2 NULL CONSTRAINT [DF_EIRegisteredOwner_EIRegisteredOwnerUpdated] DEFAULT SYSUTCDATETIME(),
	[EIRegisteredOwnerUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIRegisteredOwner_EIRegisteredOwnerUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIRegisteredOwnerInserted] DATETIME2 NULL CONSTRAINT [DF_EIRegisteredOwner_EIRegisteredOwnerInserted] DEFAULT SYSUTCDATETIME(),
	[EIRegisteredOwnerInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIRegisteredOwner_EIRegisteredOwnerInsertedBy] DEFAULT SUSER_SNAME(),
	[EIRegisteredOwnerDeleted] DATETIME2 NULL,
	[EIRegisteredOwnerRowVersion] ROWVERSION NOT NULL,
	[EIRegisteredOwnerTenantId] VARCHAR(36) NULL,
	[objectId] VARCHAR(36) NOT NULL,
	[id] VARCHAR(36) NOT NULL,
	[ObjectClass] VARCHAR(30) NOT NULL,
	[ODataType] VARCHAR(300) NOT NULL,
	CONSTRAINT [PK_EIRegisteredOwner] PRIMARY KEY CLUSTERED ([EIRegisteredOwnerId] ASC),
	CONSTRAINT [UQ_EIRegisteredOwner_objectId_id] UNIQUE NONCLUSTERED ([objectId] ASC, [id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIRegisteredOwner_EIRegisteredOwnerUpdated-UPDATE]	ON [dbo].[EIRegisteredOwner]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIRegisteredOwnerUpdated] = SYSUTCDATETIME(),
			DST.[EIRegisteredOwnerUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIRegisteredOwner] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIRegisteredOwnerId] = DST.[EIRegisteredOwnerId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIRegisteredOwner_id] ON [dbo].[EIRegisteredOwner]
(
	[id] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIRegisteredOwner_ObjectClass] ON [dbo].[EIRegisteredOwner]
(
	[ObjectClass] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIRegisteredOwner_ODataType] ON [dbo].[EIRegisteredOwner]
(
	[ODataType] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIRegisteredOwner_EIRegisteredOwnerDeleted] ON [dbo].[EIRegisteredOwner]
(
	[EIRegisteredOwnerDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the registered owners of Entra ID devices: the user who joined the device to the cloud or registered a personal device, one row per device and owner.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner', @level2type = N'COLUMN', @level2name = N'EIRegisteredOwnerTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the device that is owned.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner', @level2type = N'COLUMN', @level2name = N'objectId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the registered owner.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The kind of object that is owned, such as Device.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner', @level2type = N'COLUMN', @level2name = N'ObjectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The OData type of the registered owner, such as #microsoft.graph.user.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIRegisteredOwner', @level2type = N'COLUMN', @level2name = N'ODataType'
GO
