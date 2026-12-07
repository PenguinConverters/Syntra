-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID application registrations: the definition of an application,
--						from which a service principal is created in every tenant that uses it.
-- ========================================================
CREATE TABLE [dbo].[EIApplication]
(
	[EIApplicationId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIApplication_EIApplicationId] DEFAULT NEWSEQUENTIALID(),
	[EIApplicationIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIApplicationUpdated] DATETIME2 NULL CONSTRAINT [DF_EIApplication_EIApplicationUpdated] DEFAULT SYSUTCDATETIME(),
	[EIApplicationUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIApplication_EIApplicationUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIApplicationInserted] DATETIME2 NULL CONSTRAINT [DF_EIApplication_EIApplicationInserted] DEFAULT SYSUTCDATETIME(),
	[EIApplicationInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIApplication_EIApplicationInsertedBy] DEFAULT SUSER_SNAME(),
	[EIApplicationDeleted] DATETIME2 NULL,
	[EIApplicationRowVersion] ROWVERSION NOT NULL,
	[EIApplicationTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[appId] VARCHAR(36) NULL,
	[displayName] NVARCHAR(256) NULL,
	[createdDateTime] DATETIME2 NULL,
	[appRoles] NVARCHAR(MAX) NULL,
	[tags] NVARCHAR(MAX) NULL,
	[signInAudience] VARCHAR(50) NULL,
	[optionalClaims] NVARCHAR(MAX) NULL,
	[web] NVARCHAR(MAX) NULL,
	[requiredResourceAccess] NVARCHAR(MAX) NULL,
	[publisherDomain] VARCHAR(256) NULL,
	[keyCredentials] NVARCHAR(MAX) NULL,
	[passwordCredentials] NVARCHAR(MAX) NULL,
	[onPremisesPublishing] NVARCHAR(MAX) NULL,
	[api] NVARCHAR(MAX) NULL,
	[addIns] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIApplication] PRIMARY KEY CLUSTERED ([EIApplicationId] ASC),
	CONSTRAINT [UQ_EIApplication_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIApplication_EIApplicationUpdated-UPDATE]	ON [dbo].[EIApplication]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIApplicationUpdated] = SYSUTCDATETIME(),
			DST.[EIApplicationUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIApplication] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIApplicationId] = DST.[EIApplicationId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIApplication_appId] ON [dbo].[EIApplication]
(
	[appId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIApplication_displayName] ON [dbo].[EIApplication]
(
	[displayName] ASC
)
WHERE [displayName] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIApplication_EIApplicationDeleted] ON [dbo].[EIApplication]
(
	[EIApplicationDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID application registrations: the definition of an application, from which a service principal is created in every tenant that uses it.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'EIApplicationTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the application object. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The application (client) identifier that Entra ID assigns to the application. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'appId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the application.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the application was registered, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The roles the application declares, which can be assigned to users, groups or service principals, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'appRoles'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Custom strings that categorize and identify the application, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'tags'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The Microsoft accounts the application supports: AzureADMyOrg, AzureADMultipleOrgs, AzureADandPersonalMicrosoftAccount or PersonalMicrosoftAccount.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'signInAudience'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The optional claims the application requests in its tokens, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'optionalClaims'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The settings of a web application: home page, logout URL, redirect URIs and implicit grant, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'web'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The resources the application needs access to, with the delegated permissions and application roles it needs on each, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'requiredResourceAccess'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The verified publisher domain of the application. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'publisherDomain'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The key credentials (certificates) of the application, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'keyCredentials'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The password credentials (client secrets) of the application, as JSON. Graph returns a hint of a secret, never the secret.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'passwordCredentials'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The settings of an application published through Microsoft Entra application proxy, as JSON (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'onPremisesPublishing'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The settings of an application that implements a web API, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'api'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Custom behavior a consuming service uses to call the application in specific contexts, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIApplication', @level2type = N'COLUMN', @level2name = N'addIns'
GO
