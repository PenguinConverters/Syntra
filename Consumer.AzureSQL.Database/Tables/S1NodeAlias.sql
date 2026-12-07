-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Stores every identifier a node is known by besides its Identifier, one row
--						each, so that any source finds a node by what it holds: an access control
--						entry by SID, a local group by DOMAIN\name, a delegation by host name, a
--						cloud role assignment by object id. Kind says what the value is:
--						objectGUID, objectSID, NTLogonName (DOMAIN\name as Windows writes it,
--						BUILTIN\Administrators and NT AUTHORITY\SYSTEM included),
--						userPrincipalName, distinguishedName, canonicalName, HostName, Name.
--						A value need not be unique: a well-known SID or BUILTIN\Administrators names
--						one node in every namespace, so a lookup that can tell the namespace passes
--						it. NamespaceIdentity repeats the namespace of the node for that.
--						TableName is the source that maintains the alias, the same as that of its node.
-- ========================================================
CREATE TABLE [dbo].[S1NodeAlias]
(
	[S1NodeAliasId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1NodeAlias_S1NodeAliasId] DEFAULT NEWSEQUENTIALID(),
	[S1NodeAliasIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1NodeAliasUpdated] DATETIME2 NULL CONSTRAINT [DF_S1NodeAlias_S1NodeAliasUpdated] DEFAULT SYSUTCDATETIME(),
	[S1NodeAliasUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1NodeAlias_S1NodeAliasUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1NodeAliasInserted] DATETIME2 NULL CONSTRAINT [DF_S1NodeAlias_S1NodeAliasInserted] DEFAULT SYSUTCDATETIME(),
	[S1NodeAliasInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1NodeAlias_S1NodeAliasInsertedBy] DEFAULT SUSER_SNAME(),
	[S1NodeAliasDeleted] DATETIME2 NULL,
	[S1NodeAliasRowVersion] ROWVERSION NOT NULL,
	[NodeIdentity] INT NOT NULL, --S1NodeIdentity of the node
	[NamespaceIdentity] INT NOT NULL, --S1NamespaceIdentity of the namespace of the node
	[Kind] VARCHAR(32) NOT NULL,
	[Value] VARCHAR(1600) NOT NULL,
	[TableName] VARCHAR(128) NOT NULL,
	CONSTRAINT [PK_S1NodeAlias] PRIMARY KEY CLUSTERED ([S1NodeAliasId] ASC),
	CONSTRAINT [UQ_S1NodeAlias_Kind_Value_NodeIdentity] UNIQUE NONCLUSTERED ([Kind] ASC, [Value] ASC, [NodeIdentity] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1NodeAlias_S1NodeAliasUpdated-UPDATE]	ON [dbo].[S1NodeAlias]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1NodeAliasUpdated] = SYSUTCDATETIME(),
			DST.[S1NodeAliasUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1NodeAlias] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1NodeAliasId] = DST.[S1NodeAliasId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_S1NodeAlias_NodeIdentity] ON [dbo].[S1NodeAlias]
(
	[NodeIdentity] ASC
)
INCLUDE([Kind],[Value])
GO

CREATE NONCLUSTERED INDEX [IX_S1NodeAlias_Value] ON [dbo].[S1NodeAlias]
(
	[Value] ASC
)
INCLUDE([Kind],[NodeIdentity],[NamespaceIdentity],[S1NodeAliasDeleted])
GO
