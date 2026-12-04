-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the scores given to nodes by hand or by pattern: a rule matches a node
--						when the column it names is LIKE its Value. A node takes the highest CFactor
--						and AFactor of the enabled rules matching it; NULL leaves the factor to the
--						other rules and to what the graph derives. IsExcluded keeps a node from being
--						the start of an edge (SYSTEM, SELF, CREATOR OWNER), so no path runs through it.
--						Name one object exactly with ColumnName Identifier, objectGUID or objectSID and
--						its value. NamespaceType limits the rule to the nodes of one type of namespace:
--						S-1-5-32-544 is the Administrators group of a domain (tier 0) in a namespace of
--						type ADDomain, and the local Administrators group of a server in one of type
--						Host. NULL applies the rule in every namespace.
--						Seeded by the post-deployment script with the built-in tier 0 principals.
-- ========================================================
CREATE TABLE [dbo].[S1NodeRule]
(
	[S1NodeRuleId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1NodeRule_S1NodeRuleId] DEFAULT NEWSEQUENTIALID(),
	[S1NodeRuleIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1NodeRuleUpdated] DATETIME2 NULL CONSTRAINT [DF_S1NodeRule_S1NodeRuleUpdated] DEFAULT SYSUTCDATETIME(),
	[S1NodeRuleUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1NodeRule_S1NodeRuleUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1NodeRuleInserted] DATETIME2 NULL CONSTRAINT [DF_S1NodeRule_S1NodeRuleInserted] DEFAULT SYSUTCDATETIME(),
	[S1NodeRuleInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1NodeRule_S1NodeRuleInsertedBy] DEFAULT SUSER_SNAME(),
	[S1NodeRuleDeleted] DATETIME2 NULL,
	[S1NodeRuleRowVersion] ROWVERSION NOT NULL,
	[Name] VARCHAR(100) NOT NULL,
	[ColumnName] VARCHAR(128) NOT NULL,
	[Value] VARCHAR(1700) NOT NULL,
	[NamespaceType] VARCHAR(64) NULL, --S1Namespace.Type the rule applies in; NULL for every namespace
	[CFactor] TINYINT NULL,
	[AFactor] TINYINT NULL,
	[IsExcluded] BIT NOT NULL CONSTRAINT [DF_S1NodeRule_IsExcluded] DEFAULT 0,
	[IsEnabled] BIT NOT NULL CONSTRAINT [DF_S1NodeRule_IsEnabled] DEFAULT 1,
	[Description] VARCHAR(400) NULL,
	CONSTRAINT [PK_S1NodeRule] PRIMARY KEY CLUSTERED ([S1NodeRuleId] ASC),
	CONSTRAINT [UQ_S1NodeRule_Name] UNIQUE NONCLUSTERED ([Name] ASC),
	CONSTRAINT [CK_S1NodeRule_ColumnName] CHECK ([ColumnName] In ('NativeId', 'Identifier', 'DisplayName', 'objectGUID', 'objectSID', 'distinguishedName', 'Type', 'TableName')),
	CONSTRAINT [CK_S1NodeRule_CFactor] CHECK ([CFactor] <= 100),
	CONSTRAINT [CK_S1NodeRule_AFactor] CHECK ([AFactor] <= 100)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1NodeRule_S1NodeRuleUpdated-UPDATE]	ON [dbo].[S1NodeRule]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1NodeRuleUpdated] = SYSUTCDATETIME(),
			DST.[S1NodeRuleUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1NodeRule] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1NodeRuleId] = DST.[S1NodeRuleId]
	END
GO
