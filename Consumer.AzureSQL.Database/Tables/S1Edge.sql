-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the edges of the security graph. An edge reads "From gains To": a member
--						gains the rights of its group, a trustee holding full control gains the object,
--						an administrator of a host gains the tokens of the users logged on to it.
--						TableName is the source of the edge; a procedure rebuilding the edges of one
--						source leaves those of every other source alone, so edges added by hand or by
--						another system (firewall, local groups) stay. Factor overrides the likelihood
--						of the type for this edge, 0 to 100.
-- ========================================================
CREATE TABLE [dbo].[S1Edge]
(
	[S1EdgeId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_S1Edge_S1EdgeId] DEFAULT NEWSEQUENTIALID(),
	[S1EdgeIdentity] INT IDENTITY(0, 1) NOT NULL,
	[S1EdgeUpdated] DATETIME2 NULL CONSTRAINT [DF_S1Edge_S1EdgeUpdated] DEFAULT SYSUTCDATETIME(),
	[S1EdgeUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Edge_S1EdgeUpdatedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeInserted] DATETIME2 NULL CONSTRAINT [DF_S1Edge_S1EdgeInserted] DEFAULT SYSUTCDATETIME(),
	[S1EdgeInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_S1Edge_S1EdgeInsertedBy] DEFAULT SUSER_SNAME(),
	[S1EdgeDeleted] DATETIME2 NULL,
	[S1EdgeRowVersion] ROWVERSION NOT NULL,
	[FromIdentity] INT NOT NULL, --S1NodeIdentity of the node that gains
	[ToIdentity] INT NOT NULL, --S1NodeIdentity of the node gained
	[Type] VARCHAR(40) NOT NULL, --S1EdgeType.Name
	[TableName] VARCHAR(128) NOT NULL, --the source: ADMember, ADPermission, ADContainer, ADDelegation, or the table or system that added it
	[Factor] TINYINT NULL, --NULL takes the Factor of the type
	[Reason] VARCHAR(400) NULL, --what the edge was derived from
	CONSTRAINT [PK_S1Edge] PRIMARY KEY CLUSTERED ([S1EdgeId] ASC),
	CONSTRAINT [UQ_S1Edge_FromIdentity_ToIdentity_Type_TableName] UNIQUE NONCLUSTERED ([FromIdentity] ASC, [ToIdentity] ASC, [Type] ASC, [TableName] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_S1Edge_S1EdgeUpdated-UPDATE]	ON [dbo].[S1Edge]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[S1EdgeUpdated] = SYSUTCDATETIME(),
			DST.[S1EdgeUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[S1Edge] DST
		JOIN
			Inserted SRC
		ON
			SRC.[S1EdgeId] = DST.[S1EdgeId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_S1Edge_ToIdentity] ON [dbo].[S1Edge]
(
	[ToIdentity] ASC
)
INCLUDE([FromIdentity],[Type],[Factor],[S1EdgeDeleted])
GO
