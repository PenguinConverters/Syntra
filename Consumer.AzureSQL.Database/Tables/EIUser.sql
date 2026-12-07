-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.07
-- Project:				Syntra
-- Description:			Stores Entra ID users: the members and guests of the tenant, cloud-only or
--						synchronized from an on-premises directory.
-- ========================================================
CREATE TABLE [dbo].[EIUser]
(
	[EIUserId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_EIUser_EIUserId] DEFAULT NEWSEQUENTIALID(),
	[EIUserIdentity] INT IDENTITY(0, 1) NOT NULL,
	[EIUserUpdated] DATETIME2 NULL CONSTRAINT [DF_EIUser_EIUserUpdated] DEFAULT SYSUTCDATETIME(),
	[EIUserUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIUser_EIUserUpdatedBy] DEFAULT SUSER_SNAME(),
	[EIUserInserted] DATETIME2 NULL CONSTRAINT [DF_EIUser_EIUserInserted] DEFAULT SYSUTCDATETIME(),
	[EIUserInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_EIUser_EIUserInsertedBy] DEFAULT SUSER_SNAME(),
	[EIUserDeleted] DATETIME2 NULL,
	[EIUserRowVersion] ROWVERSION NOT NULL,
	[EIUserTenantId] VARCHAR(36) NULL,
	[id] VARCHAR(36) NOT NULL,
	[userPrincipalName] VARCHAR(512) NULL,
	[displayName] NVARCHAR(256) NULL,
	[accountEnabled] BIT NOT NULL CONSTRAINT [DF_EIUser_accountEnabled] DEFAULT 1,
	[userType] VARCHAR(40) NULL,
	[createdDateTime] DATETIME2 NULL,
	[signInSessionsValidFromDateTime] DATETIME2 NULL,
	[lastPasswordChangeDateTime] DATETIME2 NULL,
	[employeeId] NVARCHAR(36) NULL,
	[mail] VARCHAR(513) NULL,
	[businessPhones] NVARCHAR(MAX) NULL,
	[mobilePhone] NVARCHAR(64) NULL,
	[country] NVARCHAR(128) NULL,
	[city] NVARCHAR(128) NULL,
	[streetAddress] NVARCHAR(1024) NULL,
	[department] NVARCHAR(128) NULL,
	[onPremisesSamAccountName] VARCHAR(128) NULL,
	[onPremisesImmutableId] VARCHAR(100) NULL,
	[onPremisesDistinguishedName] VARCHAR(1700) NULL,
	[onPremisesExtensionAttributes] NVARCHAR(MAX) NULL,
	[assignedLicenses] NVARCHAR(MAX) NULL,
	[assignedPlans] NVARCHAR(MAX) NULL,
	[provisionedPlans] NVARCHAR(MAX) NULL,
	[identities] NVARCHAR(MAX) NULL,
	[signInActivity] NVARCHAR(MAX) NULL,
	[isResourceAccount] BIT NULL,
	[customSecurityAttributes] NVARCHAR(MAX) NULL,
	CONSTRAINT [PK_EIUser] PRIMARY KEY CLUSTERED ([EIUserId] ASC),
	CONSTRAINT [UQ_EIUser_id] UNIQUE NONCLUSTERED ([id] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_EIUser_EIUserUpdated-UPDATE]	ON [dbo].[EIUser]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[EIUserUpdated] = SYSUTCDATETIME(),
			DST.[EIUserUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[EIUser] DST
		JOIN
			Inserted SRC
		ON
			SRC.[EIUserId] = DST.[EIUserId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_EIUser_userPrincipalName] ON [dbo].[EIUser]
(
	[userPrincipalName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIUser_displayName] ON [dbo].[EIUser]
(
	[displayName] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_EIUser_onPremisesSamAccountName] ON [dbo].[EIUser]
(
	[onPremisesSamAccountName] ASC
)
WHERE [onPremisesSamAccountName] IS NOT NULL
GO

CREATE NONCLUSTERED INDEX [IX_EIUser_EIUserDeleted] ON [dbo].[EIUser]
(
	[EIUserDeleted] ASC
)
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores Entra ID users: the members and guests of the tenant, cloud-only or synchronized from an on-premises directory.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Identifier of the Entra ID tenant the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'EIUserTenantId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Unique identifier of the user. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'id'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The user principal name (UPN): the Internet-style sign-in name of the user, based on RFC 822.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'userPrincipalName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name displayed in the address book for the user, usually the combination of given name, middle initial and surname.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'displayName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'true if the account is enabled; otherwise, false.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'accountEnabled'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Classifies the user in the directory: Member or Guest.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'userType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the user was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'createdDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Refresh tokens and session cookies issued before this date and time, in UTC, are invalid. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'signInSessionsValidFromDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time the user last changed the password, or the password was created, in UTC. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'lastPasswordChangeDateTime'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The employee identifier the organization assigned to the user.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'employeeId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The SMTP address of the user, such as jeff@contoso.com.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'mail'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The telephone numbers of the user, as JSON. Only one number can be set.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'businessPhones'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The primary cellular telephone number of the user.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'mobilePhone'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The country or region the user is located in, such as US or UK.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'country'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The city the user is located in.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'city'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The street address of the place of business of the user.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'streetAddress'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name of the department the user works in.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'department'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The sAMAccountName synchronized from the on-premises directory. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'onPremisesSamAccountName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Associates the on-premises Active Directory account of the user with the Entra ID user; the source anchor of the synchronization.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'onPremisesImmutableId'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The distinguished name in the on-premises Active Directory, for users synchronized by Microsoft Entra Connect. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'onPremisesDistinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Extension attributes 1 to 15 of the user, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'onPremisesExtensionAttributes'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The licenses assigned to the user, inherited group-based licenses included, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'assignedLicenses'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The service plans assigned to the user, as JSON. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'assignedPlans'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The service plans provisioned for the user, as JSON. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'provisionedPlans'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The identities the user can sign in with, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'identities'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The date and time and the request identifier of the last sign-ins of the user, interactive and non-interactive, as JSON. Read-only.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'signInActivity'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Reserved for future use; not to be used.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'isResourceAccount'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The custom security attributes assigned to the user, as JSON.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'EIUser', @level2type = N'COLUMN', @level2name = N'customSecurityAttributes'
GO
