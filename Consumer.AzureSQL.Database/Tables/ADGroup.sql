-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory group objects
-- ========================================================
CREATE TABLE [dbo].[ADGroup]
(
	[ADGroupId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADGroup_ADGroupId] DEFAULT NEWSEQUENTIALID(),
	[ADGroupIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADGroupUpdated] DATETIME2 NULL CONSTRAINT [DF_ADGroup_ADGroupUpdated] DEFAULT SYSUTCDATETIME(),
	[ADGroupUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroup_ADGroupUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADGroupInserted] DATETIME2 NULL CONSTRAINT [DF_ADGroup_ADGroupInserted] DEFAULT SYSUTCDATETIME(),
	[ADGroupInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroup_ADGroupInsertedBy] DEFAULT SUSER_SNAME(),
	[ADGroupDeleted] DATETIME2 NULL,
	[ADGroupRowVersion] ROWVERSION NOT NULL,
	[ADGroupDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[groupType] BIGINT NOT NULL CONSTRAINT [DF_ADGroup_groupType] DEFAULT 0,
	CONSTRAINT [PK_ADGroup] PRIMARY KEY CLUSTERED ([ADGroupId] ASC),
	CONSTRAINT [UQ_ADGroup_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADGroup_ADGroupUpdated-UPDATE]	ON [dbo].[ADGroup]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADGroupUpdated] = SYSUTCDATETIME(),
			DST.[ADGroupUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADGroup] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADGroupId] = DST.[ADGroupId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADGroup_distinguishedName ON [dbo].[ADGroup]
(
	[distinguishedName] ASC
)
GO
