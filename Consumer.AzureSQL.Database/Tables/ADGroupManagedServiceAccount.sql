-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory group managed service accounts
-- ========================================================
CREATE TABLE [dbo].[ADGroupManagedServiceAccount]
(
	[ADGroupManagedServiceAccountId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountId] DEFAULT NEWSEQUENTIALID(),
	[ADGroupManagedServiceAccountIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADGroupManagedServiceAccountUpdated] DATETIME2 NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdated] DEFAULT SYSUTCDATETIME(),
	[ADGroupManagedServiceAccountUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADGroupManagedServiceAccountInserted] DATETIME2 NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountInserted] DEFAULT SYSUTCDATETIME(),
	[ADGroupManagedServiceAccountInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountInsertedBy] DEFAULT SUSER_SNAME(),
	[ADGroupManagedServiceAccountDeleted] DATETIME2 NULL,
	[ADGroupManagedServiceAccountRowVersion] ROWVERSION NOT NULL,
	[ADGroupManagedServiceAccountDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[sAMAccountName] VARCHAR(128) NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[displayName] VARCHAR(256) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	[userAccountControl] INT NULL,
	CONSTRAINT [PK_ADGroupManagedServiceAccount] PRIMARY KEY CLUSTERED ([ADGroupManagedServiceAccountId] ASC),
	CONSTRAINT [UQ_ADGroupManagedServiceAccount_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADGroupManagedServiceAccount_ADGroupManagedServiceAccountUpdated-UPDATE]	ON [dbo].[ADGroupManagedServiceAccount]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADGroupManagedServiceAccountUpdated] = SYSUTCDATETIME(),
			DST.[ADGroupManagedServiceAccountUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADGroupManagedServiceAccount] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADGroupManagedServiceAccountId] = DST.[ADGroupManagedServiceAccountId]
	END
GO
