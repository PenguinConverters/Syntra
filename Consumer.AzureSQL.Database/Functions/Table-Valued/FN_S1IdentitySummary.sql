CREATE FUNCTION [dbo].[FN_S1IdentitySummary]
(
	@From DATETIME2 = NULL,
	@To DATETIME2 = NULL,
	@Location VARCHAR(1700) = NULL,
	@ServiceAccount VARCHAR(1700) = NULL
)
RETURNS TABLE
As
-- ========================================================
-- Author:				Syntra Team
-- Created:				2026.12.05
-- Project:				Syntra
-- Description:			Returns the identity and access figures of the synchronized directory for one
--						period in one row, one column per figure, for the cards of a report or a
--						presentation. The period runs from @From up to, not including, @To (UTC):
--						@To NULL is now, @From NULL 30 days before @To, so that both NULL are the last
--						30 days; ('2026-11-01', '2026-12-01') is November. ...Count is the state at the
--						end of the period, ...Monthly what happened during it.
--						VA_S1IdentitySummary returns the last 30 days.
--						Active						enabled: the account can log on
--						...JoinersMonthly			objects first synchronized in the period, without
--													the first synchronization of a domain (all its
--													objects)
--						...LeaversMonthly			objects removed from the directory in the period
--						InactiveUsers90Days			enabled users whose last logon is more than 90 days
--													before the end of the period; lastLogonTimestamp is
--													replicated with up to 14 days of delay
--						ProtectedAccounts			enabled users with adminCount 1: members, or former
--													members, of a protected group
--						Tier0Accounts				enabled accounts that are tier 0 or control tier 0
--													in one step, from the security graph
--						AttackPathToTier0Accounts	enabled accounts that reach tier 0 in more steps
--						ServiceUserAccounts			enabled users whose sAMAccountName or
--													distinguishedName is LIKE @ServiceAccount; with
--													@ServiceAccount NULL those whose password never
--													expires and who have no mail address
--						UsersInLocation				enabled users whose distinguishedName is LIKE
--													@Location (%,OU=Zurich,%); NULL without @Location
--						Servers, Workstations		enabled computers by operating system, domain
--													controllers counted apart
-- ========================================================
RETURN
	WITH Period As
	(
		SELECT
			ISNULL(@From, DATEADD(DAY, -30, PRD.[To])) As [From],
			PRD.[To]
		FROM
			(
				SELECT
					ISNULL(@To, SYSUTCDATETIME()) As [To]
			) PRD
	),
	Bound As
	(
		SELECT
			PRD.[From],
			PRD.[To],
			DATEDIFF_BIG(SECOND, '16010101', PRD.[To]) * 10000000 As [ToTime],
			DATEDIFF_BIG(SECOND, '16010101', DATEADD(DAY, -90, PRD.[To])) * 10000000 As [InactiveTime],
			DATEDIFF_BIG(SECOND, '16010101', DATEADD(DAY, -365, PRD.[To])) * 10000000 As [PasswordTime],
			DATEDIFF_BIG(SECOND, '16010101', DATEADD(DAY, 30, PRD.[To])) * 10000000 As [ExpiringTime]
		FROM
			Period PRD
	),
	Account As
	(
		SELECT
			'user' As [Kind],
			USR.[ADUserDomainFQDN] As [DomainFQDN],
			USR.[objectGUID],
			USR.[sAMAccountName],
			USR.[distinguishedName],
			USR.[ADUserInserted] As [Inserted],
			USR.[ADUserDeleted] As [Deleted],
			USR.[userAccountControl],
			USR.[adminCount],
			USR.[mail],
			USR.[accountExpires],
			USR.[lastLogonTimestamp],
			USR.[pwdLastSet],
			CAST(NULL As VARCHAR(64)) As [operatingSystem],
			CAST(1 As BIT) As [HasMembers]
		FROM
			[dbo].[ADUser] USR
		UNION ALL
		SELECT
			'computer',
			CMP.[ADComputerDomainFQDN],
			CMP.[objectGUID],
			CMP.[sAMAccountName],
			CMP.[distinguishedName],
			CMP.[ADComputerInserted],
			CMP.[ADComputerDeleted],
			ISNULL(CMP.[userAccountControl], 0),
			NULL,
			NULL,
			NULL,
			NULL,
			NULL,
			CMP.[operatingSystem],
			1
		FROM
			[dbo].[ADComputer] CMP
		UNION ALL
		SELECT
			'gMSA',
			MSA.[ADGroupManagedServiceAccountDomainFQDN],
			MSA.[objectGUID],
			MSA.[sAMAccountName],
			MSA.[distinguishedName],
			MSA.[ADGroupManagedServiceAccountInserted],
			MSA.[ADGroupManagedServiceAccountDeleted],
			ISNULL(MSA.[userAccountControl], 0),
			NULL,
			NULL,
			NULL,
			NULL,
			NULL,
			NULL,
			1
		FROM
			[dbo].[ADGroupManagedServiceAccount] MSA
		UNION ALL
		SELECT
			'group',
			GRP.[ADGroupDomainFQDN],
			GRP.[objectGUID],
			GRP.[sAMAccountName],
			GRP.[distinguishedName],
			GRP.[ADGroupInserted],
			GRP.[ADGroupDeleted],
			0,
			NULL,
			NULL,
			NULL,
			NULL,
			NULL,
			NULL,
			IIF(EXISTS (SELECT 1 FROM [dbo].[ADMember] MBR WHERE MBR.[groupDistinguishedName] = GRP.[distinguishedName] AND MBR.[ADMemberDeleted] Is NULL), 1, 0)
		FROM
			[dbo].[ADGroup] GRP
	),
	Classified As
	(
		SELECT
			ACC.*,
			MIN(ACC.[Inserted]) OVER (PARTITION BY ACC.[Kind], ACC.[DomainFQDN]) As [FirstSynchronized],
			IIF(ACC.[Inserted] < BND.[To] AND (ACC.[Deleted] Is NULL OR ACC.[Deleted] >= BND.[To]), 1, 0) As [IsPresent],
			IIF(ACC.[userAccountControl] & 2 = 0, 1, 0) As [IsEnabled],
			NOD.[CFactor],
			NOD.[CFactorInherited],
			NOD.[CHops]
		FROM
			Account ACC
		CROSS JOIN
			Bound BND
		LEFT JOIN
			[dbo].[S1Node] NOD
		ON
			NOD.[objectGUID] = ACC.[objectGUID]
		AND
			NOD.[S1NodeDeleted] Is NULL
	)
	SELECT
		BND.[From] As [PeriodFrom],
		BND.[To] As [PeriodTo],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1, 1, 0)) As [UsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1, 1, 0)) As [ActiveUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 0, 1, 0)) As [DisabledUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[Inserted] >= BND.[From] AND CLS.[Inserted] < BND.[To] AND CLS.[Inserted] > DATEADD(DAY, 1, CLS.[FirstSynchronized]), 1, 0)) As [UserJoinersMonthly],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[Deleted] >= BND.[From] AND CLS.[Deleted] < BND.[To], 1, 0)) As [UserLeaversMonthly],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[lastLogonTimestamp] > 0 AND CLS.[lastLogonTimestamp] < BND.[InactiveTime], 1, 0)) As [InactiveUsers90DaysCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND ISNULL(CLS.[lastLogonTimestamp], 0) = 0, 1, 0)) As [NeverLoggedOnUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 65536 <> 0, 1, 0)) As [PasswordNeverExpiresUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 32 <> 0, 1, 0)) As [PasswordNotRequiredUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[pwdLastSet] > 0 AND CLS.[pwdLastSet] < BND.[PasswordTime], 1, 0)) As [PasswordOlderThanYearUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[accountExpires] > 0 AND CLS.[accountExpires] < 9223372036854775807 AND CLS.[accountExpires] < BND.[ToTime], 1, 0)) As [ExpiredUsersCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[accountExpires] >= BND.[ToTime] AND CLS.[accountExpires] < BND.[ExpiringTime], 1, 0)) As [ExpiringUsers30DaysCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[adminCount] = 1, 1, 0)) As [ProtectedAccountsCount],
		SUM(IIF(CLS.[Kind] In ('user', 'computer', 'gMSA') AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND (CLS.[CFactor] = 100 OR (CLS.[CFactorInherited] = 100 AND CLS.[CHops] <= 1)), 1, 0)) As [Tier0AccountsCount],
		SUM(IIF(CLS.[Kind] In ('user', 'computer', 'gMSA') AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[CFactor] < 100 AND CLS.[CFactorInherited] = 100 AND CLS.[CHops] > 1, 1, 0)) As [AttackPathToTier0AccountsCount],
		SUM(IIF(CLS.[Kind] In ('user', 'computer') AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 524288 <> 0 AND CLS.[userAccountControl] & 8192 = 0, 1, 0)) As [UnconstrainedDelegationAccountsCount],
		SUM(IIF(CLS.[Kind] In ('user', 'computer', 'gMSA') AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 16777216 <> 0, 1, 0)) As [ProtocolTransitionAccountsCount],
		SUM(IIF(CLS.[Kind] = 'gMSA' AND CLS.[IsPresent] = 1, 1, 0)) As [ManagedServiceAccountsCount],
		SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND IIF(@ServiceAccount Is NULL, IIF(CLS.[userAccountControl] & 65536 <> 0 AND CLS.[mail] Is NULL, 1, 0), IIF(CLS.[sAMAccountName] LIKE @ServiceAccount OR CLS.[distinguishedName] LIKE @ServiceAccount, 1, 0)) = 1, 1, 0)) As [ServiceUserAccountsCount],
		IIF(@Location Is NULL, NULL, SUM(IIF(CLS.[Kind] = 'user' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[distinguishedName] LIKE @Location, 1, 0))) As [UsersInLocationCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[IsPresent] = 1, 1, 0)) As [ComputersCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 8192 <> 0, 1, 0)) As [DomainControllersCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[userAccountControl] & 8192 = 0 AND CLS.[operatingSystem] LIKE '%Server%', 1, 0)) As [ServersCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 1 AND CLS.[operatingSystem] Is NOT NULL AND CLS.[operatingSystem] NOT LIKE '%Server%', 1, 0)) As [WorkstationsCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[IsPresent] = 1 AND CLS.[IsEnabled] = 0, 1, 0)) As [DisabledComputersCount],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[Inserted] >= BND.[From] AND CLS.[Inserted] < BND.[To] AND CLS.[Inserted] > DATEADD(DAY, 1, CLS.[FirstSynchronized]), 1, 0)) As [ComputerJoinersMonthly],
		SUM(IIF(CLS.[Kind] = 'computer' AND CLS.[Deleted] >= BND.[From] AND CLS.[Deleted] < BND.[To], 1, 0)) As [ComputerLeaversMonthly],
		SUM(IIF(CLS.[Kind] = 'group' AND CLS.[IsPresent] = 1, 1, 0)) As [GroupsCount],
		SUM(IIF(CLS.[Kind] = 'group' AND CLS.[IsPresent] = 1 AND CLS.[HasMembers] = 0, 1, 0)) As [EmptyGroupsCount]
	FROM
		Classified CLS
	CROSS JOIN
		Bound BND
	GROUP BY
		BND.[From],
		BND.[To]
