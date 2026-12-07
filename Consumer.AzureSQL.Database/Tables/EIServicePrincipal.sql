-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID service principals: the instance of an application in the
--						tenant, which receives the role assignments and permission grants and in whose
--						name the application signs in.
-- ========================================================
CREATE TABLE [dbo].[EIServicePrincipal]
(
	[EIServicePrincipalId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIServicePrincipal_EIServicePrincipalId] DEFAULT NEWSEQUENTIALID(),
	[EIServicePrincipalIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIServicePrincipalUpdated] DATETIME2 NULL CONSTRAINT [DF_EIServicePrincipal_EIServicePrincipalUpdated] DEFAULT SYSUTCDATETIME(),
	[EIServicePrincipalUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIServicePrincipal_EIServicePrincipalUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIServicePrincipalInserted] DATETIME2 NULL CONSTRAINT [DF_EIServicePrincipal_EIServicePrincipalInserted] DEFAULT SYSUTCDATETIME(),
	[EIServicePrincipalInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIServicePrincipal_EIServicePrincipalInsertedBy] DEFAULT SUSER_SNAME(),
	[EIServicePrincipalDeleted] DATETIME2 NULL,
	[EIServicePrincipalRowVersion] ROWVERSION NOT NULL,
	[EIServicePrincipalTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[appId] VARCHAR(36) NULL,
	[displayName] NVARCHAR(256) NULL,
	[servicePrincipalType] VARCHAR(40) NULL,
	[appOwnerOrganizationId] VARCHAR(36) NULL,
	[appRoleAssignmentRequired] BIT NOT NULL CONSTRAINT [DF_EIServicePrincipal_appRoleAssignmentRequired] DEFAULT 0,
	[appRoles] NVARCHAR(MAX) NULL,
	[alternativeNames] NVARCHAR(MAX) NULL,
	[tags] NVARCHAR(MAX) NULL,
	[homepage] NVARCHAR(2048) NULL,
	[replyUrls] NVARCHAR(MAX) NULL,
	[servicePrincipalNames] NVARCHAR(MAX) NULL,
	[createdDateTime] DATETIME2 NULL,
	[notes] NVARCHAR(MAX) NULL,
	[publisherName] NVARCHAR(256) NULL,
	[signInAudience] VARCHAR(50) NULL,
	[publishedPermissionScopes] NVARCHAR(MAX) NULL,
	[keyCredentials] NVARCHAR(MAX) NULL,
	[passwordCredentials] NVARCHAR(MAX) NULL,
	[notificationEmailAddresses] NVARCHAR(MAX) NULL,
	[preferredSingleSignOnMode] VARCHAR(20) NULL,
	[preferredTokenSigningKeyEndDateTime] DATETIME2 NULL,
	[preferredTokenSigningKeyThumbprint] VARCHAR(64) NULL,
	[customSecurityAttributes] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIServicePrincipal] PRIMARY KEY CLUSTERED ([EIServicePrincipalId] ASC),
	CONSTRAINT [UQ_EIServicePrincipal_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIServicePrincipal_EIServicePrincipalUpdated-UPDATE]	ON [dbo].[EIServicePrincipal]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIServicePrincipalUpdated] = SYSUTCDATETIME(),
			DST.[EIServicePrincipalUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIServicePrincipal] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIServicePrincipalId] = DST.[EIServicePrincipalId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIServicePrincipal_appId] ON [dbo].[EIServicePrincipal]
(
	[appId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIServicePrincipal_displayName] ON [dbo].[EIServicePrincipal]
(
	[displayName] ASC
)
WHERE [displayName] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIServicePrincipal_EIServicePrincipalDeleted] ON [dbo].[EIServicePrincipal]
(
	[EIServicePrincipalDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID service principals: the instance of an application in the tenant, which receives the role assignments and permission grants and in whose name the application signs in.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'EIServicePrincipalTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the service principal. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The application (client) identifier of the application the service principal is an instance of.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'appId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The display name of the service principal.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'What the service principal represents: Application, ManagedIdentity, Legacy or SocialIdp.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'servicePrincipalType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The tenant the application is registered in. Service principals backed by an application only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'appOwnerOrganizationId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether a user or service principal needs an app role assignment before it can sign in to the application or get tokens for it.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'appRoleAssignmentRequired'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The roles the application linked to the service principal exposes, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'appRoles'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Names that find a managed identity by its subscription, resource group or full resource identifier, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'alternativeNames'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Custom strings that categorize and identify the service principal, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'tags'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The home page or landing page of the application.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'homepage'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The URLs that user tokens are sent to for sign-in, or the redirect URIs for OAuth 2.0 authorization codes and access tokens, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'replyUrls'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The identifierUris copied from the application, and names added for hybrid applications, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'servicePrincipalNames'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the service principal was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Free text about the service principal, typically for operational purposes.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'notes'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name of the Entra ID tenant that published the application.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'publisherName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The Microsoft accounts the application supports: AzureADMyOrg, AzureADMultipleOrgs, AzureADandPersonalMicrosoftAccount or PersonalMicrosoftAccount. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'signInAudience'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The delegated permissions the application exposes, as JSON (beta; oauth2PermissionScopes in v1.0).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'publishedPermissionScopes'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The key credentials (certificates) of the service principal, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'keyCredentials'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The password credentials of the service principal, as JSON. Graph returns a hint of a secret, never the secret.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'passwordCredentials'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The email addresses Entra ID notifies when the active certificate is near its expiration, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'notificationEmailAddresses'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The single sign-on mode configured for the application: password, saml, notSupported or oidc.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'preferredSingleSignOnMode'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The expiration of the key credential used for token signing, marked by preferredTokenSigningKeyThumbprint, in UTC (beta).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'preferredTokenSigningKeyEndDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The thumbprint of the certificate a SAML application signs its SAML responses with.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'preferredTokenSigningKeyThumbprint'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The custom security attributes assigned to the service principal, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIServicePrincipal', @level2type = N'COLUMN', @level2name = N'customSecurityAttributes'
GO
