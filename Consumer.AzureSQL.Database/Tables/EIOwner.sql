-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the owners of Entra ID groups, applications and service principals, one
--						row per owned object and owner.
-- ========================================================
CREATE TABLE [dbo].[EIOwner]
(
	[EIOwnerId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIOwner_EIOwnerId] DEFAULT NEWSEQUENTIALID(),
	[EIOwnerIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIOwnerUpdated] DATETIME2 NULL CONSTRAINT [DF_EIOwner_EIOwnerUpdated] DEFAULT SYSUTCDATETIME(),
	[EIOwnerUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOwner_EIOwnerUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIOwnerInserted] DATETIME2 NULL CONSTRAINT [DF_EIOwner_EIOwnerInserted] DEFAULT SYSUTCDATETIME(),
	[EIOwnerInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOwner_EIOwnerInsertedBy] DEFAULT SUSER_SNAME(),
	[EIOwnerDeleted] DATETIME2 NULL,
	[EIOwnerRowVersion] ROWVERSION NOT NULL,
	[EIOwnerTenantId] VARCHAR(36) NULL,
	[objectId] VARCHAR(36) NOT NULL,
	[id] VARCHAR(36) NOT NULL,
	[ObjectClass] VARCHAR(30) NOT NULL,
	[ODataType] VARCHAR(300) NOT NULL,
	CONSTRAINT [PK_EIOwner] PRIMARY KEY CLUSTERED ([EIOwnerId] ASC),
	CONSTRAINT [UQ_EIOwner_objectId_id] UNIQUE NONCLUSTERED ([objectId] ASC, [id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIOwner_EIOwnerUpdated-UPDATE]	ON [dbo].[EIOwner]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIOwnerUpdated] = SYSUTCDATETIME(),
			DST.[EIOwnerUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIOwner] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIOwnerId] = DST.[EIOwnerId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIOwner_id] ON [dbo].[EIOwner]
(
	[id] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIOwner_ObjectClass] ON [dbo].[EIOwner]
(
	[ObjectClass] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIOwner_ODataType] ON [dbo].[EIOwner]
(
	[ODataType] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIOwner_EIOwnerDeleted] ON [dbo].[EIOwner]
(
	[EIOwnerDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the owners of Entra ID groups, applications and service principals, one row per owned object and owner.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner', @level2type = N'COLUMN', @level2name = N'EIOwnerTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the group, application or service principal that is owned.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner', @level2type = N'COLUMN', @level2name = N'objectId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the owner.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The kind of object that is owned, such as Group, Application or ServicePrincipal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner', @level2type = N'COLUMN', @level2name = N'ObjectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The OData type of the owner, such as #microsoft.graph.user or #microsoft.graph.servicePrincipal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOwner', @level2type = N'COLUMN', @level2name = N'ODataType'
GO
