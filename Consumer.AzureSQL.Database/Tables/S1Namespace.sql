-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.04
-- Project:				Syntra
-- Description:			Stores the namespaces of the security graph: the authorities that issue the
--						names and identifiers of nodes, so that a name is unique within its namespace.
--						An Active Directory domain is one, a host with local groups and accounts is
--						another; a tenant, a subscription, a database instance or a firewall manager
--						is one more as sources are added. A node is anchored by its namespace and the
--						identifier its source gives it (S1Node.NativeId).
--						Name is the prefix of the Identifier of every node of the namespace: the
--						NetBIOS name of a domain (CONTOSO\eve), the host name of a host
--						(APP01\Administrators), the source of nodes added by hand or by another system.
--						NamespaceKey anchors the namespace itself: {Type}:{DNS name} for a domain.
-- ========================================================
CREATE TABLE [dbo].[S1Namespace]
(
	[S1NamespaceId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1Namespace_S1NamespaceId] DEFAULT NEWSEQUENTIALID(),
	[S1NamespaceIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1NamespaceUpdated] DATETIME2 NULL CONSTRAINT [DF_S1Namespace_S1NamespaceUpdated] DEFAULT SYSUTCDATETIME(),
	[S1NamespaceUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Namespace_S1NamespaceUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1NamespaceInserted] DATETIME2 NULL CONSTRAINT [DF_S1Namespace_S1NamespaceInserted] DEFAULT SYSUTCDATETIME(),
	[S1NamespaceInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Namespace_S1NamespaceInsertedBy] DEFAULT SUSER_SNAME(),
	[S1NamespaceDeleted] DATETIME2 NULL,
	[S1NamespaceRowVersion] ROWVERSION NOT NULL,
	[NamespaceKey] VARCHAR(450) NOT NULL, --{Type}:{what identifies it}: ADDomain:contoso.com, Source:Firewall
	[Type] VARCHAR(64) NOT NULL, --ADDomain, Host, Source, and the type of any namespace a source adds
	[Name] VARCHAR(256) NOT NULL, --the prefix of the Identifier of its nodes: CONTOSO, APP01, Firewall
	[DisplayName] VARCHAR(256) NULL, --the DNS name of a domain or host
	[objectSID] VARCHAR(184) NULL, --the SID of a domain or of the account database of a host
	[TableName] VARCHAR(128) NOT NULL, --the source that maintains the namespace
	CONSTRAINT [PK_S1Namespace] PRIMARY KEY CLUSTERED ([S1NamespaceId] ASC),
	CONSTRAINT [UQ_S1Namespace_NamespaceKey] UNIQUE NONCLUSTERED ([NamespaceKey] ASC),
	CONSTRAINT [UQ_S1Namespace_Name] UNIQUE NONCLUSTERED ([Name] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1Namespace_S1NamespaceUpdated-UPDATE]	ON [dbo].[S1Namespace]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1NamespaceUpdated] = SYSUTCDATETIME(),
			DST.[S1NamespaceUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1Namespace] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1NamespaceId] = DST.[S1NamespaceId]
	END
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_S1Namespace_S1NamespaceIdentity] ON [dbo].[S1Namespace]
(
	[S1NamespaceIdentity] ASC
)
INCLUDE([Type],[Name])
GO
