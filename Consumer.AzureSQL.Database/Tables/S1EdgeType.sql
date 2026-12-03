-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the types of the edges of the security graph and how likely an attacker
--						holding the From node takes the step, 0 to 100. Impact Control means the step
--						gains the To node with everything it holds, so the path goes on; Rights means it
--						gains what the To node may do but not the node itself (a member gains the rights
--						of its group, not the group), so the path goes on without the AFactor of the To
--						node, which counts what is lost when the node itself is taken; Availability
--						means the step can only destroy the To node (delete it), so the path ends there
--						and counts for the availability factor alone. Seeded by the post-deployment
--						script; a changed Factor is kept.
-- ========================================================
CREATE TABLE [dbo].[S1EdgeType]
(
	[S1EdgeTypeId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1EdgeType_S1EdgeTypeId] DEFAULT NEWSEQUENTIALID(),
	[S1EdgeTypeIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1EdgeTypeUpdated] DATETIME2 NULL CONSTRAINT [DF_S1EdgeType_S1EdgeTypeUpdated] DEFAULT SYSUTCDATETIME(),
	[S1EdgeTypeUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1EdgeType_S1EdgeTypeUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeTypeInserted] DATETIME2 NULL CONSTRAINT [DF_S1EdgeType_S1EdgeTypeInserted] DEFAULT SYSUTCDATETIME(),
	[S1EdgeTypeInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1EdgeType_S1EdgeTypeInsertedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeTypeDeleted] DATETIME2 NULL,
	[S1EdgeTypeRowVersion] ROWVERSION NOT NULL,
	[Name] VARCHAR(40) NOT NULL,
	[Factor] TINYINT NOT NULL CONSTRAINT [DF_S1EdgeType_Factor] DEFAULT 75,
	[Impact] VARCHAR(16) NOT NULL CONSTRAINT [DF_S1EdgeType_Impact] DEFAULT 'Control',
	[Description] VARCHAR(400) NULL,
	CONSTRAINT [PK_S1EdgeType] PRIMARY KEY CLUSTERED ([S1EdgeTypeId] ASC),
	CONSTRAINT [UQ_S1EdgeType_Name] UNIQUE NONCLUSTERED ([Name] ASC),
	CONSTRAINT [CK_S1EdgeType_Factor] CHECK ([Factor] <= 100),
	CONSTRAINT [CK_S1EdgeType_Impact] CHECK ([Impact] In ('Control', 'Rights', 'Availability'))
)

GO

CREATE TRIGGER [dbo].[Trigger_S1EdgeType_S1EdgeTypeUpdated-UPDATE]	ON [dbo].[S1EdgeType]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1EdgeTypeUpdated] = SYSUTCDATETIME(),
			DST.[S1EdgeTypeUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1EdgeType] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1EdgeTypeId] = DST.[S1EdgeTypeId]
	END
GO
