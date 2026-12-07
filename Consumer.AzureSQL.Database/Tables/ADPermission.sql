-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Stores the rights the security descriptors of Active Directory objects give:
--						one row per object, attribute, trustee and right
-- ========================================================
CREATE TABLE [dbo].[ADPermission]
(
	[ADPermissionId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADPermission_ADPermissionId] DEFAULT NEWSEQUENTIALID(),
	[ADPermissionIdentity] INT IDENTITY(0, 1) NOT NULL,
	[ADPermissionUpdated] DATETIME2 NULL CONSTRAINT [DF_ADPermission_ADPermissionUpdated] DEFAULT SYSUTCDATETIME(),
	[ADPermissionUpdatedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADPermission_ADPermissionUpdatedBy] DEFAULT SUSER_SNAME(),
	[ADPermissionInserted] DATETIME2 NULL CONSTRAINT [DF_ADPermission_ADPermissionInserted] DEFAULT SYSUTCDATETIME(),
	[ADPermissionInsertedBy] VARCHAR(200) NULL CONSTRAINT [DF_ADPermission_ADPermissionInsertedBy] DEFAULT SUSER_SNAME(),
	[ADPermissionDeleted] DATETIME2 NULL,
	[ADPermissionRowVersion] ROWVERSION NOT NULL,
	[ADPermissionDomainFQDN] VARCHAR(256) NOT NULL,
	[objectGUID] VARCHAR(36) NOT NULL,
	[distinguishedName] VARCHAR(1700) NOT NULL, --2048 required but 1700 could be indexed
	[securityAttribute] VARCHAR(64) NOT NULL, --nTSecurityDescriptor, msDS-AllowedToActOnBehalfOfOtherIdentity, msDS-GroupMSAMembership
	[trusteeSid] VARCHAR(184) NOT NULL,
	[accessControlType] VARCHAR(5) NOT NULL, --Allow | Deny
	[accessRight] VARCHAR(32) NOT NULL, --one access right, GenericAll or Owner
	[objectType] VARCHAR(36) NOT NULL, --all zeros when the right is not limited to a property, right or class
	[objectTypeName] VARCHAR(256) NULL,
	[inheritedObjectType] VARCHAR(36) NOT NULL, --all zeros when the right applies to objects of every class
	[inheritedObjectTypeName] VARCHAR(256) NULL,
	[inheritanceType] VARCHAR(16) NOT NULL, --None | All | Descendents | SelfAndChildren | Children
	[isInherited] BIT NOT NULL CONSTRAINT [DF_ADPermission_isInherited] DEFAULT 0,
	CONSTRAINT [PK_ADPermission] PRIMARY KEY CLUSTERED ([ADPermissionId] ASC),
	--The anchor of a right is the object, the attribute, the trustee, the right with what limits it, and the domain.
	--Its nine columns do not fit the UQ_{Table}_{Column[_Column]} name within 128 characters.
	CONSTRAINT [UQ_ADPermission_Anchor] UNIQUE NONCLUSTERED ([objectGUID] ASC, [securityAttribute] ASC, [trusteeSid] ASC, [accessControlType] ASC, [accessRight] ASC, [objectType] ASC, [inheritedObjectType] ASC, [inheritanceType] ASC, [ADPermissionDomainFQDN] ASC)
)

GO

CREATE TRIGGER [dbo].[Trigger_ADPermission_ADPermissionUpdated-UPDATE]	ON [dbo].[ADPermission]	FOR UPDATE
As
	BEGIN
		SET NOCOUNT ON

		IF NOT EXISTS (SELECT 1 FROM Inserted)
			RETURN

		UPDATE
			DST
		SET
			DST.[ADPermissionUpdated] = SYSUTCDATETIME(),
			DST.[ADPermissionUpdatedBy] = SUSER_SNAME()
		FROM
			[dbo].[ADPermission] DST
		JOIN
			Inserted SRC
		ON
			SRC.[ADPermissionId] = DST.[ADPermissionId]
	END
GO

CREATE NONCLUSTERED INDEX [IX_ADPermission_trusteeSid] ON [dbo].[ADPermission]
(
	[trusteeSid] ASC
)
INCLUDE([objectGUID],[securityAttribute],[accessControlType],[accessRight],[objectType],[ADPermissionDeleted])
GO

EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Stores the rights the security descriptors of Active Directory objects give: one row per object, attribute, trustee and right.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Fully qualified name of the domain the row was read from, set by the configuration.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'ADPermissionDomainFQDN'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'objectGUID (Object-Guid) of the object whose security descriptor gives the right, as GUID text.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'objectGUID'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'distinguishedName (Obj-Dist-Name) of the object whose security descriptor gives the right.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'distinguishedName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The attribute of security descriptor syntax the right was read from: nTSecurityDescriptor (NT-Security-Descriptor), msDS-AllowedToActOnBehalfOfOtherIdentity (who may act on behalf of other identities to the services of the account, resource-based constrained delegation) or msDS-GroupMSAMembership (who may retrieve the password of a group managed service account).', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'securityAttribute'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The security identifier of who the right is given to, as S-1-... text.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'trusteeSid'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the access control entry allows or denies the right: Allow or Deny.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'accessControlType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'One access right of the access mask, such as WriteProperty, ExtendedRight or WriteDacl; GenericAll for full control; Owner for the owner of the object.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'accessRight'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The schemaIDGUID or rightsGuid of the property, property set, extended right, validated write or child class the right is limited to; all zeros when it is not limited.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'objectType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name of objectType, such as member or User-Force-Change-Password; null when the right is not limited or the GUID does not resolve.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'objectTypeName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The schemaIDGUID of the class of the objects below that the right applies to; all zeros when it applies to every class.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'inheritedObjectType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'The name of inheritedObjectType, such as user; null for every class or when the GUID does not resolve.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'inheritedObjectTypeName'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'How the right passes to the objects below: None, All, Descendents, SelfAndChildren or Children.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'inheritanceType'
GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Whether the right was inherited from an object above rather than set on the object itself.', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ADPermission', @level2type = N'COLUMN', @level2name = N'isInherited'
GO
