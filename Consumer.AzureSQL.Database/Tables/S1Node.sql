-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the nodes of the security graph: security principals, the containers
--						that hold them and any node a source or a person adds (a host, a firewall zone).
--						CFactor and AFactor are what compromising the node itself costs, 0 to 100:
--						confidentiality and integrity (a sensitive object), and availability (how many
--						principals it controls or holds). The Inherited factors are the worst a node
--						reaches through the graph, weighed by the likelihood of every step; Next points
--						to the next node of that single path.
--						A node is anchored by its namespace and NativeId, the identifier its source gives
--						it: the objectGUID of a directory object, the SID of a principal that appears
--						only in access control entries, DN:{distinguishedName} of a container known only
--						by its name, the name a source gave a node it added. Identifier is what every
--						output names the node by, unique across the graph: {namespace}\{name} for a
--						security principal (CONTOSO\eve, CONTOSO\Administrators, CONTOSO\Authenticated
--						Users), the canonical name for an object that is no principal
--						(contoso.com/Groups/Tier1). Label is the short name a drawing shows. Every other
--						identifier of a node is in S1NodeAlias; S1NodeIdentity, which the edges use,
--						is valid only inside this database.
-- ========================================================
CREATE TABLE [dbo].[S1Node]
(
	[S1NodeId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1Node_S1NodeId] DEFAULT NEWSEQUENTIALID(),
	[S1NodeIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1NodeUpdated] DATETIME2 NULL CONSTRAINT [DF_S1Node_S1NodeUpdated] DEFAULT SYSUTCDATETIME(),
	[S1NodeUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Node_S1NodeUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1NodeInserted] DATETIME2 NULL CONSTRAINT [DF_S1Node_S1NodeInserted] DEFAULT SYSUTCDATETIME(),
	[S1NodeInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Node_S1NodeInsertedBy] DEFAULT SUSER_SNAME(),
	[S1NodeDeleted] DATETIME2 NULL,
	[S1NodeRowVersion] ROWVERSION NOT NULL,
	[NamespaceIdentity] INT NOT NULL, --S1NamespaceIdentity of the namespace that issued the node's identifiers
	[NativeId] VARCHAR(450) NOT NULL, --objectGUID of a directory object; the SID, DN:{dn} or DNH:{hash of the dn}, or the name a source gave it otherwise
	[TableName] VARCHAR(128) NOT NULL, --the source of the node: ADUser, ADGroup, ADContainer, WellKnown, or the table or system that added it
	[Type] VARCHAR(64) NOT NULL, --structural class: user, group, computer, organizationalUnit, container, domainDNS, host, ...
	[Identifier] VARCHAR(1700) NOT NULL, --what every output names the node by: {namespace}\{name} for a principal, the canonical name otherwise
	[DisplayName] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NULL,
	[objectSID] VARCHAR(184) NULL,
	[distinguishedName] VARCHAR(1700) NULL,
	[objectClass] VARCHAR(500) NULL, --JSON array of every class of the object, matched by the class filters of S1EdgeRule
	[DomainFQDN] VARCHAR(256) NULL,
	[ParentIdentity] INT NULL, --the container the node sits in
	[IsExcluded] BIT NOT NULL CONSTRAINT [DF_S1Node_IsExcluded] DEFAULT 0, --never the start of an edge: SYSTEM, SELF, CREATOR OWNER
	[Impact] INT NOT NULL CONSTRAINT [DF_S1Node_Impact] DEFAULT 0, --principals the node holds or controls directly
	[CFactor] TINYINT NOT NULL CONSTRAINT [DF_S1Node_CFactor] DEFAULT 0,
	[AFactor] TINYINT NOT NULL CONSTRAINT [DF_S1Node_AFactor] DEFAULT 0,
	[AFactorRights] TINYINT NOT NULL CONSTRAINT [DF_S1Node_AFactorRights] DEFAULT 0, --the part of AFactor a member gains: rules and what the node controls, not what it holds
	[CFactorInherited] TINYINT NOT NULL CONSTRAINT [DF_S1Node_CFactorInherited] DEFAULT 0,
	[AFactorInherited] TINYINT NOT NULL CONSTRAINT [DF_S1Node_AFactorInherited] DEFAULT 0,
	[CNextIdentity] INT NULL,
	[ANextIdentity] INT NULL,
	[CNextEdgeType] VARCHAR(40) NULL,
	[ANextEdgeType] VARCHAR(40) NULL,
	[CNextFactor] TINYINT NULL, --the likelihood of the first step, 0 to 100
	[ANextFactor] TINYINT NULL,
	[CTargetIdentity] INT NULL, --the node whose CFactor the path ends at
	[ATargetIdentity] INT NULL,
	[CHops] TINYINT NULL,
	[AHops] TINYINT NULL,
	[Label] As CAST(LEFT(COALESCE([DisplayName], IIF(CHARINDEX('/', [Identifier]) > 0, RIGHT([Identifier], CHARINDEX('/', REVERSE([Identifier])) - 1), IIF(CHARINDEX('\', [Identifier]) > 0, SUBSTRING([Identifier], CHARINDEX('\', [Identifier]) + 1, 1700), [Identifier]))), 256) As VARCHAR(256)) PERSISTED NOT NULL, --what a drawing shows: the display name, else the last part of the Identifier
	CONSTRAINT [PK_S1Node] PRIMARY KEY CLUSTERED ([S1NodeId] ASC),
	CONSTRAINT [UQ_S1Node_NamespaceIdentity_NativeId] UNIQUE NONCLUSTERED ([NamespaceIdentity] ASC, [NativeId] ASC),
	CONSTRAINT [UQ_S1Node_Identifier] UNIQUE NONCLUSTERED ([Identifier] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1Node_S1NodeUpdated-UPDATE]	ON [dbo].[S1Node]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1NodeUpdated] = SYSUTCDATETIME(),
			DST.[S1NodeUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1Node] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1NodeId] = DST.[S1NodeId]
	END
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_S1Node_S1NodeIdentity] ON [dbo].[S1Node]
(
	[S1NodeIdentity] ASC
)
INCLUDE([NamespaceIdentity],[Type],[IsExcluded],[CFactor],[AFactor],[Impact],[ParentIdentity])
GO

CREATE NONCLUSTERED INDEX [IX_S1Node_objectSID] ON [dbo].[S1Node]
(
	[objectSID] ASC
)
WHERE [objectSID] Is NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_S1Node_distinguishedName] ON [dbo].[S1Node]
(
	[distinguishedName] ASC
)
WHERE [distinguishedName] Is NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_S1Node_objectGUID] ON [dbo].[S1Node]
(
	[objectGUID] ASC
)
WHERE [objectGUID] Is NOT NULL
GO
