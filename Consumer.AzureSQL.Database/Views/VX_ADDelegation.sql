CREATE VIEW [dbo].[VX_ADDelegation]
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			Returns every Kerberos delegation of the synchronized domains,
--						one row per account and what it may delegate to:
--						Unconstrained					userAccountControl TRUSTED_FOR_DELEGATION, to any service
--						Constrained						msDS-AllowedToDelegateTo, Kerberos only
--						ConstrainedProtocolTransition	msDS-AllowedToDelegateTo with
--														TRUSTED_TO_AUTH_FOR_DELEGATION, any protocol
--						ResourceBased					msDS-AllowedToActOnBehalfOfOtherIdentity of the
--														target names the account
--						A domain controller holds TRUSTED_FOR_DELEGATION by design;
--						isDomainController tells it apart
-- ========================================================
	WITH ACC As
	(
		SELECT
			[objectGUID],
			[objectSID],
			[distinguishedName],
			[objectClass],
			[userAccountControl],
			[ADUserDomainFQDN] As [DomainFQDN]
		FROM
			[dbo].[VA_ADUser]
		UNION ALL
		SELECT
			[objectGUID],
			[objectSID],
			[distinguishedName],
			[objectClass],
			[userAccountControl],
			[ADComputerDomainFQDN] As [DomainFQDN]
		FROM
			[dbo].[VA_ADComputer]
		UNION ALL
		SELECT
			[objectGUID],
			[objectSID],
			[distinguishedName],
			[objectClass],
			[userAccountControl],
			[ADGroupManagedServiceAccountDomainFQDN] As [DomainFQDN]
		FROM
			[dbo].[VA_ADGroupManagedServiceAccount]
	)
	SELECT
		[delegationType] = 'Unconstrained',
		[accountObjectGUID] = ACC.[objectGUID],
		[accountObjectSID] = ACC.[objectSID],
		[accountDistinguishedName] = ACC.[distinguishedName],
		[accountObjectClass] = ACC.[objectClass],
		[isDomainController] = CAST(IIF(ACC.[userAccountControl] & 8192 = 8192, 1, 0) As BIT),
		[targetObjectGUID] = CAST(NULL As VARCHAR(36)),
		[targetDistinguishedName] = CAST(NULL As VARCHAR(1700)),
		[targetService] = CAST(NULL As VARCHAR(512)),
		[DomainFQDN] = ACC.[DomainFQDN]
	FROM
		ACC
	WHERE
		ACC.[userAccountControl] & 524288 = 524288
	UNION ALL
	SELECT
		[delegationType] = IIF(ACC.[userAccountControl] & 16777216 = 16777216, 'ConstrainedProtocolTransition', 'Constrained'),
		[accountObjectGUID] = DLG.[objectGUID],
		[accountObjectSID] = ACC.[objectSID],
		[accountDistinguishedName] = DLG.[distinguishedName],
		[accountObjectClass] = ACC.[objectClass],
		[isDomainController] = CAST(IIF(ACC.[userAccountControl] & 8192 = 8192, 1, 0) As BIT),
		[targetObjectGUID] = CAST(NULL As VARCHAR(36)),
		[targetDistinguishedName] = CAST(NULL As VARCHAR(1700)),
		[targetService] = DLG.[service],
		[DomainFQDN] = DLG.[ADAllowedToDelegateToDomainFQDN]
	FROM
		[dbo].[VA_ADAllowedToDelegateTo] DLG
	LEFT JOIN
		ACC
	ON
		ACC.[objectGUID] = DLG.[objectGUID]
	UNION ALL
	SELECT DISTINCT
		[delegationType] = 'ResourceBased',
		[accountObjectGUID] = ACC.[objectGUID],
		[accountObjectSID] = PRM.[trusteeSid],
		[accountDistinguishedName] = ACC.[distinguishedName],
		[accountObjectClass] = ACC.[objectClass],
		[isDomainController] = CAST(IIF(ACC.[userAccountControl] & 8192 = 8192, 1, 0) As BIT),
		[targetObjectGUID] = PRM.[objectGUID],
		[targetDistinguishedName] = PRM.[distinguishedName],
		[targetService] = CAST(NULL As VARCHAR(512)),
		[DomainFQDN] = PRM.[ADPermissionDomainFQDN]
	FROM
		[dbo].[VA_ADPermission] PRM
	LEFT JOIN
		ACC
	ON
		ACC.[objectSID] = PRM.[trusteeSid]
	WHERE
		PRM.[securityAttribute] = 'msDS-AllowedToActOnBehalfOfOtherIdentity'
		And PRM.[accessControlType] = 'Allow'
		And PRM.[accessRight] <> 'Owner'
