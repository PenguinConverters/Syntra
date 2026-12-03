-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory computer objects
-- ========================================================
CREATE TABLE [dbo].[ADComputer]
(
	[ADComputerId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADComputer_ADComputerId] DEFAULT NEWSEQUENTIALID(),
	[ADComputerIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADComputerUpdated] DATETIME2 NULL CONSTRAINT [DF_ADComputer_ADComputerUpdated] DEFAULT SYSUTCDATETIME(),
	[ADComputerUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADComputer_ADComputerUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADComputerInserted] DATETIME2 NULL CONSTRAINT [DF_ADComputer_ADComputerInserted] DEFAULT SYSUTCDATETIME(),
	[ADComputerInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADComputer_ADComputerInsertedBy] DEFAULT SUSER_SNAME(),
	[ADComputerDeleted] DATETIME2 NULL,
	[ADComputerRowVersion] ROWVERSION NOT NULL,
	[ADComputerDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[displayName] VARCHAR(256) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[description] VARCHAR(1024) NULL,
	[operatingSystem] VARCHAR(64) NULL,
	[operatingSystemVersion] VARCHAR(64) NULL,
	[managedBy] VARCHAR(1700) NULL, --2048 required but 1700 could be indexed
	[userAccountControl] INT NULL,
	CONSTRAINT [PK_ADComputer] PRIMARY KEY CLUSTERED ([ADComputerId] ASC),
	CONSTRAINT [UQ_ADComputer_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADComputer_ADComputerUpdated-UPDATE]	ON [dbo].[ADComputer]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADComputerUpdated] = SYSUTCDATETIME(),
			DST.[ADComputerUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADComputer] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADComputerId] = DST.[ADComputerId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_ADComputer_distinguishedName] ON [dbo].[ADComputer]
(
	[distinguishedName] ASC
)
GO
