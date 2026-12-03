-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.03
-- Project:				Syntra
-- Description:			The edge types of the security graph. Factor is how likely an attacker holding
--						the From node takes the step, 0 to 100. Adds the types that are missing; a
--						type already there keeps the Factor it was given.
-- ========================================================
MERGE INTO
	[dbo].[S1EdgeType] DST
USING
	(
		VALUES
			('isMemberOf', 100, 'Rights', 'Member of a group: gains every right of the group'),
			('contains', 95, 'Control', 'Container of the object: full control of a container gives an inheritable right on everything below it'),
			('isOwnerOf', 95, 'Control', 'Owner of the object: may change its permissions'),
			('hasFullControlOf', 100, 'Control', 'GenericAll on the object'),
			('canChangePermissionsOf', 95, 'Control', 'WriteDacl: may give itself full control'),
			('canTakeOwnershipOf', 95, 'Control', 'WriteOwner: may make itself owner, then change the permissions'),
			('canWriteAllPropertiesOf', 90, 'Control', 'WriteProperty on every property of an account: logon script, key credentials, service principal names'),
			('canUseAllExtendedRightsOf', 90, 'Control', 'Every extended right of an account, the password reset among them'),
			('canResetPasswordOf', 90, 'Control', 'User-Force-Change-Password: sets a new password and logs on as the account'),
			('canAddMemberTo', 100, 'Control', 'Writes the member attribute of a group: adds itself'),
			('canWriteKeyCredentialOf', 85, 'Control', 'Writes msDS-KeyCredentialLink: authenticates as the account with its own key'),
			('canWriteDelegationOf', 80, 'Control', 'Writes msDS-AllowedToActOnBehalfOfOtherIdentity: grants itself resource-based delegation to the computer'),
			('canWriteServicePrincipalNameOf', 40, 'Control', 'Writes servicePrincipalName: requests a ticket and cracks the password offline'),
			('canReplicateSecretsOf', 100, 'Control', 'DS-Replication-Get-Changes-All on the domain: reads every password hash'),
			('canReadPasswordOf', 100, 'Control', 'Reads the managed password of a group managed service account or the LAPS password of a computer'),
			('canDelegateTo', 60, 'Control', 'Constrained delegation, Kerberos only: impersonates users who authenticate to it'),
			('canDelegateAnyUserTo', 90, 'Control', 'Constrained delegation with protocol transition, or resource-based delegation: impersonates any user'),
			('canCaptureTicketOf', 80, 'Control', 'Unconstrained delegation: a coerced domain controller leaves its ticket on the account'),
			('isTokenExposureTo', 80, 'Control', 'Administrator of a host where the account logs on: takes its token'),
			('isLocalAdminOf', 100, 'Control', 'Member of the local administrators of a host'),
			('canLogOnTo', 50, 'Control', 'May log on to a host interactively or by remote desktop'),
			('canConnectTo', 30, 'Control', 'Reaches a host or service through the network, such as a firewall rule allows'),
			('canDelete', 100, 'Availability', 'Delete or DeleteTree: destroys the object'),
			('canDeleteChildrenOf', 100, 'Availability', 'DeleteChild: destroys objects below the container')
	) SRC ([Name], [Factor], [Impact], [Description])
ON
	DST.[Name] = SRC.[Name]
WHEN NOT MATCHED BY TARGET THEN
	INSERT ([Name], [Factor], [Impact], [Description])
	VALUES (SRC.[Name], SRC.[Factor], SRC.[Impact], SRC.[Description]);
