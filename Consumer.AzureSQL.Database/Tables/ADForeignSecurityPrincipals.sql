-- ========================================================
-- Author:				Gregor Spyra
-- Created:				2026.08.26
-- Project:				Syntra
-- Description:			Stores Active Directory foreign security principals
-- ========================================================
CREATE TABLE [dbo].[ADForeignSecurityPrincipals]
(
	[ADForeignSecurityPrincipalsId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsId] DEFAULT NEWSEQUENTIALID(),
	[ADForeignSecurityPrincipalsIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADForeignSecurityPrincipalsUpdated] DATETIME2 NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdated] DEFAULT SYSUTCDATETIME(),
	[ADForeignSecurityPrincipalsUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADForeignSecurityPrincipalsInserted] DATETIME2 NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsInserted] DEFAULT SYSUTCDATETIME(),
	[ADForeignSecurityPrincipalsInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsInsertedBy] DEFAULT SUSER_SNAME(),
	[ADForeignSecurityPrincipalsDeleted] DATETIME2 NULL,
	[ADForeignSecurityPrincipalsRowVersion] ROWVERSION NOT NULL,
	[ADForeignSecurityPrincipalsDomainFQDN] VARCHAR(256) NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[objectSID] VARCHAR(100) NULL,
	[cn] VARCHAR(128) NOT NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[msDS-parentdistname] VARCHAR(2048) NULL,
	[displayName] VARCHAR(256) NULL,
	[description] VARCHAR(1024) NULL,
	[msDS-PrincipalName] VARCHAR(128) NULL,
	[objectClass] VARCHAR(500),
	CONSTRAINT [PK_ADForeignSecurityPrincipals] PRIMARY KEY CLUSTERED ([ADForeignSecurityPrincipalsId] ASC),
	CONSTRAINT [UQ_ADForeignSecurityPrincipals_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADForeignSecurityPrincipals_ADForeignSecurityPrincipalsUpdated-UPDATE]	ON [dbo].[ADForeignSecurityPrincipals]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADForeignSecurityPrincipalsUpdated] = SYSUTCDATETIME(),
			DST.[ADForeignSecurityPrincipalsUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADForeignSecurityPrincipals] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADForeignSecurityPrincipalsId] = DST.[ADForeignSecurityPrincipalsId]
	END
GO
