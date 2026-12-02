-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory user objects
-- ========================================================
CREATE TABLE [dbo].[ADUser]
(
	[ADUserId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADUser_ADUserId] DEFAULT NEWSEQUENTIALID(),
	[ADUserIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADUserUpdated] DATETIME2 NULL CONSTRAINT [DF_ADUser_ADUserUpdated] DEFAULT SYSUTCDATETIME(),
	[ADUserUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADUser_ADUserUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADUserInserted] DATETIME2 NULL CONSTRAINT [DF_ADUser_ADUserInserted] DEFAULT SYSUTCDATETIME(),
	[ADUserInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADUser_ADUserInsertedBy] DEFAULT SUSER_SNAME(),
	[ADUserDeleted] DATETIME2 NULL,
	[ADUserRowVersion] ROWVERSION NOT NULL,
	[ADUserDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[adminCount] INT NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[userPrincipalName] VARCHAR(512) NULL,
	[mail] VARCHAR(513) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[userAccountControl] INT NOT NULL CONSTRAINT [DF_ADUser_userAccountControl] DEFAULT 0,
	[objectClass] VARCHAR(500),
	[accountExpires] BIGINT NULL,
	[lastLogonTimestamp] BIGINT NULL,
	[pwdLastSet] BIGINT NULL,
	CONSTRAINT [PK_ADUser] PRIMARY KEY CLUSTERED ([ADUserId] ASC),
	CONSTRAINT [UQ_ADUser_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADUser_ADUserUpdated-UPDATE]	ON [dbo].[ADUser]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADUserUpdated] = SYSUTCDATETIME(),
			DST.[ADUserUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADUser] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADUserId] = DST.[ADUserId]
	END
GO

CREATE NONCLUSTERED INDEX IX_ADUser_distinguishedName ON [dbo].[ADUser]
(
	[distinguishedName] ASC
)
GO
