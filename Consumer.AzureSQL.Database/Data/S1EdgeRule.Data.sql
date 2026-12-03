-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			The rights of ADPermission that become edges of the security graph. A class in
--						targetClass covers its subclasses: user covers inetOrgPerson, computer and
--						msDS-GroupManagedServiceAccount. Adds the rules that are missing; a rule
--						already there keeps whether it is enabled.
-- ========================================================
MERGE INTO
	[dbo].[S1EdgeRule] DST
USING
	(
		VALUES
			('nTSecurityDescriptor', 'Owner', '', '%', 'isOwnerOf'),
			('nTSecurityDescriptor', 'GenericAll', '', '%', 'hasFullControlOf'),
			('nTSecurityDescriptor', 'WriteDacl', '', '%', 'canChangePermissionsOf'),
			('nTSecurityDescriptor', 'WriteOwner', '', '%', 'canTakeOwnershipOf'),
			('nTSecurityDescriptor', 'WriteProperty', '', 'user', 'canWriteAllPropertiesOf'),
			('nTSecurityDescriptor', 'GenericWrite', '', 'user', 'canWriteAllPropertiesOf'),
			('nTSecurityDescriptor', 'WriteProperty', '', 'group', 'canAddMemberTo'),
			('nTSecurityDescriptor', 'GenericWrite', '', 'group', 'canAddMemberTo'),
			('nTSecurityDescriptor', 'WriteProperty', 'member', 'group', 'canAddMemberTo'),
			('nTSecurityDescriptor', 'Self', 'member', 'group', 'canAddMemberTo'),
			('nTSecurityDescriptor', 'Self', 'Self-Membership', 'group', 'canAddMemberTo'),
			('nTSecurityDescriptor', 'ExtendedRight', '', 'user', 'canUseAllExtendedRightsOf'),
			('nTSecurityDescriptor', 'ExtendedRight', '', 'domainDNS', 'canReplicateSecretsOf'),
			('nTSecurityDescriptor', 'ExtendedRight', 'User-Force-Change-Password', 'user', 'canResetPasswordOf'),
			('nTSecurityDescriptor', 'ExtendedRight', 'DS-Replication-Get-Changes-All', 'domainDNS', 'canReplicateSecretsOf'),
			('nTSecurityDescriptor', 'WriteProperty', 'msDS-KeyCredentialLink', 'user', 'canWriteKeyCredentialOf'),
			('nTSecurityDescriptor', 'WriteProperty', 'msDS-AllowedToActOnBehalfOfOtherIdentity', 'computer', 'canWriteDelegationOf'),
			('nTSecurityDescriptor', 'WriteProperty', 'User-Account-Restrictions', 'computer', 'canWriteDelegationOf'),
			('nTSecurityDescriptor', 'WriteProperty', 'servicePrincipalName', 'user', 'canWriteServicePrincipalNameOf'),
			('nTSecurityDescriptor', 'ExtendedRight', 'ms-Mcs-AdmPwd', 'computer', 'canReadPasswordOf'),
			('nTSecurityDescriptor', 'ExtendedRight', 'msLAPS-Password', 'computer', 'canReadPasswordOf'),
			('nTSecurityDescriptor', 'ExtendedRight', 'msLAPS-EncryptedPassword', 'computer', 'canReadPasswordOf'),
			('nTSecurityDescriptor', 'Delete', '', '%', 'canDelete'),
			('nTSecurityDescriptor', 'DeleteTree', '', '%', 'canDelete'),
			('nTSecurityDescriptor', 'DeleteChild', '', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'user', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'inetOrgPerson', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'computer', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'group', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'msDS-GroupManagedServiceAccount', '%', 'canDeleteChildrenOf'),
			('nTSecurityDescriptor', 'DeleteChild', 'organizationalUnit', '%', 'canDeleteChildrenOf'),
			('msDS-AllowedToActOnBehalfOfOtherIdentity', 'GenericAll', '', '%', 'canDelegateAnyUserTo'),
			('msDS-AllowedToActOnBehalfOfOtherIdentity', 'ExtendedRight', '', '%', 'canDelegateAnyUserTo'),
			('msDS-GroupMSAMembership', 'GenericAll', '', '%', 'canReadPasswordOf'),
			('msDS-GroupMSAMembership', 'ReadProperty', '', '%', 'canReadPasswordOf'),
			('msDS-GroupMSAMembership', 'ExtendedRight', '', '%', 'canReadPasswordOf')
	) SRC ([securityAttribute], [accessRight], [objectTypeName], [targetClass], [EdgeType])
ON
	DST.[securityAttribute] = SRC.[securityAttribute]
AND
	DST.[accessRight] = SRC.[accessRight]
AND
	DST.[objectTypeName] = SRC.[objectTypeName]
AND
	DST.[targetClass] = SRC.[targetClass]
WHEN NOT MATCHED BY TARGET THEN
	INSERT ([securityAttribute], [accessRight], [objectTypeName], [targetClass], [EdgeType])
	VALUES (SRC.[securityAttribute], SRC.[accessRight], SRC.[objectTypeName], SRC.[targetClass], SRC.[EdgeType]);
