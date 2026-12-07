-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores the authentication methods registered for Entra ID users, one row per
--						user and method: phone, Microsoft Authenticator, FIDO2, Windows Hello for
--						Business, email, password and others, told apart by their OData type.
-- ========================================================
CREATE TABLE [dbo].[EIAuthenticationMethod]
(
	[EIAuthenticationMethodId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIAuthenticationMethod_EIAuthenticationMethodId] DEFAULT NEWSEQUENTIALID(),
	[EIAuthenticationMethodIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIAuthenticationMethodUpdated] DATETIME2 NULL CONSTRAINT [DF_EIAuthenticationMethod_EIAuthenticationMethodUpdated] DEFAULT SYSUTCDATETIME(),
	[EIAuthenticationMethodUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAuthenticationMethod_EIAuthenticationMethodUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIAuthenticationMethodInserted] DATETIME2 NULL CONSTRAINT [DF_EIAuthenticationMethod_EIAuthenticationMethodInserted] DEFAULT SYSUTCDATETIME(),
	[EIAuthenticationMethodInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIAuthenticationMethod_EIAuthenticationMethodInsertedBy] DEFAULT SUSER_SNAME(),
	[EIAuthenticationMethodDeleted] DATETIME2 NULL,
	[EIAuthenticationMethodRowVersion] ROWVERSION NOT NULL,
	[EIAuthenticationMethodTenantId] VARCHAR(36) NULL,
	[objectId] VARCHAR(36) NOT NULL,
	[id] VARCHAR(65) NOT NULL,
	[ODataType] VARCHAR(300) NOT NULL,
	[phoneNumber] VARCHAR(50) NULL,
	[phoneType] VARCHAR(35) NULL,
	[smsSignInState] VARCHAR(35) NULL,
	CONSTRAINT [PK_EIAuthenticationMethod] PRIMARY KEY CLUSTERED ([EIAuthenticationMethodId] ASC),
	CONSTRAINT [UQ_EIAuthenticationMethod_objectId_id] UNIQUE NONCLUSTERED ([objectId] ASC, [id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIAuthenticationMethod_EIAuthenticationMethodUpdated-UPDATE]	ON [dbo].[EIAuthenticationMethod]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIAuthenticationMethodUpdated] = SYSUTCDATETIME(),
			DST.[EIAuthenticationMethodUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIAuthenticationMethod] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIAuthenticationMethodId] = DST.[EIAuthenticationMethodId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIAuthenticationMethod_ODataType] ON [dbo].[EIAuthenticationMethod]
(
	[ODataType] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIAuthenticationMethod_phoneNumber] ON [dbo].[EIAuthenticationMethod]
(
	[phoneNumber] ASC
)
WHERE [phoneNumber] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIAuthenticationMethod_EIAuthenticationMethodDeleted] ON [dbo].[EIAuthenticationMethod]
(
	[EIAuthenticationMethodDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the authentication methods registered for Entra ID users, one row per user and method: phone, Microsoft Authenticator, FIDO2, Windows Hello for Business, email, password and others, told apart by their OData type.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'EIAuthenticationMethodTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the user the authentication method is registered for.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'objectId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the authentication method. Fixed for some method types, so unique per user only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The OData type of the method, such as #microsoft.graph.phoneAuthenticationMethod.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'ODataType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The phone number to text or call for authentication, in the format +{country code} {number}x{extension}. Phone methods only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'phoneNumber'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The type of the phone: mobile, alternateMobile or office. Phone methods only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'phoneType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the phone is ready for SMS sign-in: notSupported, notAllowedByPolicy, notEnabled, phoneNumberNotUnique, ready or notConfigured. Phone methods only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIAuthenticationMethod', @level2type = N'COLUMN', @level2name = N'smsSignInState'
GO
