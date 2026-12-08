-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID delegated permission grants: the scopes a client service
--						principal may use, on behalf of one user or of all users, when it calls a
--						resource.
-- ========================================================
CREATE TABLE [dbo].[EIOAuth2PermissionGrant]
(
	[EIOAuth2PermissionGrantId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantId] DEFAULT NEWSEQUENTIALID(),
	[EIOAuth2PermissionGrantIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIOAuth2PermissionGrantUpdated] DATETIME2 NULL CONSTRAINT [DF_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantUpdated] DEFAULT SYSUTCDATETIME(),
	[EIOAuth2PermissionGrantUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIOAuth2PermissionGrantInserted] DATETIME2 NULL CONSTRAINT [DF_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantInserted] DEFAULT SYSUTCDATETIME(),
	[EIOAuth2PermissionGrantInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantInsertedBy] DEFAULT SUSER_SNAME(),
	[EIOAuth2PermissionGrantDeleted] DATETIME2 NULL,
	[EIOAuth2PermissionGrantRowVersion] ROWVERSION NOT NULL,
	[EIOAuth2PermissionGrantTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(100) COLLATE Latin1_General_100_BIN2 NOT NULL,
	[clientId] VARCHAR(36) NULL,
	[consentType] VARCHAR(50) NULL,
	[principalId] VARCHAR(36) NULL,
	[resourceId] VARCHAR(36) NULL,
	[scope] NVARCHAR(MAX) NULL,
	[startTime] DATETIME2 NULL,
	[expiryTime] DATETIME2 NULL,
	CONSTRAINT [PK_EIOAuth2PermissionGrant] PRIMARY KEY CLUSTERED ([EIOAuth2PermissionGrantId] ASC),
	CONSTRAINT [UQ_EIOAuth2PermissionGrant_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantUpdated-UPDATE]	ON [dbo].[EIOAuth2PermissionGrant]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIOAuth2PermissionGrantUpdated] = SYSUTCDATETIME(),
			DST.[EIOAuth2PermissionGrantUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIOAuth2PermissionGrant] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIOAuth2PermissionGrantId] = DST.[EIOAuth2PermissionGrantId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIOAuth2PermissionGrant_clientId] ON [dbo].[EIOAuth2PermissionGrant]
(
	[clientId] ASC
)
WHERE [clientId] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIOAuth2PermissionGrant_principalId] ON [dbo].[EIOAuth2PermissionGrant]
(
	[principalId] ASC
)
WHERE [principalId] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIOAuth2PermissionGrant_resourceId] ON [dbo].[EIOAuth2PermissionGrant]
(
	[resourceId] ASC
)
WHERE [resourceId] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIOAuth2PermissionGrant_EIOAuth2PermissionGrantDeleted] ON [dbo].[EIOAuth2PermissionGrant]
(
	[EIOAuth2PermissionGrantDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID delegated permission grants: the scopes a client service principal may use, on behalf of one user or of all users, when it calls a resource.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'EIOAuth2PermissionGrantTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the delegated permission grant. Case-sensitive. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier (not appId) of the client service principal authorized to act on behalf of a signed-in user.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'clientId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whom the client may act on behalf of: AllPrincipals for all users, Principal for the user in principalId.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'consentType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the user the client may act on behalf of, when consentType is Principal; null for AllPrincipals.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'principalId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the resource service principal (the API) the client may call.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'resourceId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Space-separated claim values of the delegated permissions in the access tokens for the resource, such as openid User.Read GroupMember.Read.All.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'scope'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Start of the validity of the grant, in UTC (beta). Ignored by Entra ID.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'startTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'End of the validity of the grant, in UTC (beta). Ignored by Entra ID.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIOAuth2PermissionGrant', @level2type = N'COLUMN', @level2name = N'expiryTime'
GO
