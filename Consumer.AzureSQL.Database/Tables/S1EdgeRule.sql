-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores which rights of ADPermission become edges of the security graph, and of
--						which type. A right becomes an edge when an enabled rule matches it:
--						securityAttribute		LIKE pattern of the attribute the right was read from
--						accessRight				the right, as ADPermission names it
--						objectTypeName			LIKE pattern of what the right is limited to, by name or,
--												where ADPermission holds no name, by GUID; '' for a right
--												not limited to a property, set or extended right
--						targetClass				the class the object the edge points to must be of,
--												matched against its objectClass array; '%' for any
--						Only Allow rights are read. Seeded by the post-deployment script.
-- ========================================================
CREATE TABLE [dbo].[S1EdgeRule]
(
	[S1EdgeRuleId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1EdgeRule_S1EdgeRuleId] DEFAULT NEWSEQUENTIALID(),
	[S1EdgeRuleIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1EdgeRuleUpdated] DATETIME2 NULL CONSTRAINT [DF_S1EdgeRule_S1EdgeRuleUpdated] DEFAULT SYSUTCDATETIME(),
	[S1EdgeRuleUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1EdgeRule_S1EdgeRuleUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeRuleInserted] DATETIME2 NULL CONSTRAINT [DF_S1EdgeRule_S1EdgeRuleInserted] DEFAULT SYSUTCDATETIME(),
	[S1EdgeRuleInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1EdgeRule_S1EdgeRuleInsertedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeRuleDeleted] DATETIME2 NULL,
	[S1EdgeRuleRowVersion] ROWVERSION NOT NULL,
	[securityAttribute] VARCHAR(64) NOT NULL,
	[accessRight] VARCHAR(32) NOT NULL,
	[objectTypeName] VARCHAR(256) NOT NULL,
	[targetClass] VARCHAR(64) NOT NULL,
	[EdgeType] VARCHAR(40) NOT NULL,
	[IsEnabled] BIT NOT NULL CONSTRAINT [DF_S1EdgeRule_IsEnabled] DEFAULT 1,
	CONSTRAINT [PK_S1EdgeRule] PRIMARY KEY CLUSTERED ([S1EdgeRuleId] ASC),
	CONSTRAINT [UQ_S1EdgeRule_securityAttribute_accessRight_objectTypeName_targetClass] UNIQUE NONCLUSTERED ([securityAttribute] ASC, [accessRight] ASC, [objectTypeName] ASC, [targetClass] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1EdgeRule_S1EdgeRuleUpdated-UPDATE]	ON [dbo].[S1EdgeRule]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1EdgeRuleUpdated] = SYSUTCDATETIME(),
			DST.[S1EdgeRuleUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1EdgeRule] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1EdgeRuleId] = DST.[S1EdgeRuleId]
	END
GO
