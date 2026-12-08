-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the direct members of Entra ID groups, directory roles and administrative
--						units, one row per container and member.
-- ========================================================
CREATE TABLE [dbo].[EIMember]
(
	[EIMemberId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIMember_EIMemberId] DEFAULT NEWSEQUENTIALID(),
	[EIMemberIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIMemberUpdated] DATETIME2 NULL CONSTRAINT [DF_EIMember_EIMemberUpdated] DEFAULT SYSUTCDATETIME(),
	[EIMemberUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIMember_EIMemberUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIMemberInserted] DATETIME2 NULL CONSTRAINT [DF_EIMember_EIMemberInserted] DEFAULT SYSUTCDATETIME(),
	[EIMemberInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIMember_EIMemberInsertedBy] DEFAULT SUSER_SNAME(),
	[EIMemberDeleted] DATETIME2 NULL,
	[EIMemberRowVersion] ROWVERSION NOT NULL,
	[EIMemberTenantId] VARCHAR(36) NULL,
	[objectId] VARCHAR(36) NOT NULL,
	[id] VARCHAR(36) NOT NULL,
	[ObjectClass] VARCHAR(30) NOT NULL,
	[ODataType] VARCHAR(300) NOT NULL,
	CONSTRAINT [PK_EIMember] PRIMARY KEY CLUSTERED ([EIMemberId] ASC),
	CONSTRAINT [UQ_EIMember_objectId_id] UNIQUE NONCLUSTERED ([objectId] ASC, [id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIMember_EIMemberUpdated-UPDATE]	ON [dbo].[EIMember]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIMemberUpdated] = SYSUTCDATETIME(),
			DST.[EIMemberUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIMember] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIMemberId] = DST.[EIMemberId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIMember_id] ON [dbo].[EIMember]
(
	[id] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIMember_ObjectClass] ON [dbo].[EIMember]
(
	[ObjectClass] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIMember_ODataType] ON [dbo].[EIMember]
(
	[ODataType] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIMember_EIMemberDeleted] ON [dbo].[EIMember]
(
	[EIMemberDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the direct members of Entra ID groups, directory roles and administrative units, one row per container and member.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember', @level2type = N'COLUMN', @level2name = N'EIMemberTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the group, directory role or administrative unit that holds the member.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember', @level2type = N'COLUMN', @level2name = N'objectId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the member.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The kind of object that holds the member, such as Group.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember', @level2type = N'COLUMN', @level2name = N'ObjectClass'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The OData type of the member, such as #microsoft.graph.user, #microsoft.graph.group or #microsoft.graph.servicePrincipal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIMember', @level2type = N'COLUMN', @level2name = N'ODataType'
GO
