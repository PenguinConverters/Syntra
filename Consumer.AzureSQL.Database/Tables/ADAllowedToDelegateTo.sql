-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the services an Active Directory account may present
--						delegated credentials to (Kerberos constrained delegation):
--						one row per account and service of msDS-AllowedToDelegateTo
-- ========================================================
CREATE TABLE [dbo].[ADAllowedToDelegateTo]
(
	[ADAllowedToDelegateToId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADAllowedToDelegateTo_ADAllowedToDelegateToId] DEFAULT NEWSEQUENTIALID(),
	[ADAllowedToDelegateToIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADAllowedToDelegateToUpdated] DATETIME2 NULL CONSTRAINT [DF_ADAllowedToDelegateTo_ADAllowedToDelegateToUpdated] DEFAULT SYSUTCDATETIME(),
	[ADAllowedToDelegateToUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADAllowedToDelegateTo_ADAllowedToDelegateToUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADAllowedToDelegateToInserted] DATETIME2 NULL CONSTRAINT [DF_ADAllowedToDelegateTo_ADAllowedToDelegateToInserted] DEFAULT SYSUTCDATETIME(),
	[ADAllowedToDelegateToInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADAllowedToDelegateTo_ADAllowedToDelegateToInsertedBy] DEFAULT SUSER_SNAME(),
	[ADAllowedToDelegateToDeleted] DATETIME2 NULL,
	[ADAllowedToDelegateToRowVersion] ROWVERSION NOT NULL,
	[ADAllowedToDelegateToDomainFQDN] VARCHAR(256) NOT NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[service] VARCHAR(512) NOT NULL, --a service principal name, such as cifs/fs01.corp.example.com
	CONSTRAINT [PK_ADAllowedToDelegateTo] PRIMARY KEY CLUSTERED ([ADAllowedToDelegateToId] ASC),
	CONSTRAINT [UQ_ADAllowedToDelegateTo_objectGUID_service_ADAllowedToDelegateToDomainFQDN] UNIQUE NONCLUSTERED ([objectGUID] ASC, [service] ASC, [ADAllowedToDelegateToDomainFQDN] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADAllowedToDelegateTo_ADAllowedToDelegateToUpdated-UPDATE]	ON [dbo].[ADAllowedToDelegateTo]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADAllowedToDelegateToUpdated] = SYSUTCDATETIME(),
			DST.[ADAllowedToDelegateToUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADAllowedToDelegateTo] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADAllowedToDelegateToId] = DST.[ADAllowedToDelegateToId]
	END
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the services an Active Directory account may present delegated credentials to (Kerberos constrained delegation): one row per account and service of msDS-AllowedToDelegateTo (ms-DS-Allowed-To-Delegate-To).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADAllowedToDelegateTo'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADAllowedToDelegateTo', @level2type = N'COLUMN', @level2name = N'ADAllowedToDelegateToDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid) of the account that may delegate, as GUID text.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADAllowedToDelegateTo', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name) of the account that may delegate.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADAllowedToDelegateTo', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'One value of msDS-AllowedToDelegateTo (ms-DS-Allowed-To-Delegate-To): the service principal name of a service the account may delegate to, such as cifs/fs01.contoso.com.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADAllowedToDelegateTo', @level2type = N'COLUMN', @level2name = N'service'
GO
