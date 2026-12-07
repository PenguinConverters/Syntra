# Identity summary: figures for a report

`FN_S1IdentitySummary` returns the identity and access figures of the synchronized directory in
**one row, one column per figure**, ready for the cards of a Power BI report or a slide.
`VA_S1IdentitySummary` returns the same row for the current month to date, without parameters:
the state now, and the joiners and leavers of the month so far.

```sql
-- Now, with this month's joiners and leavers so far (UTC):
SELECT * FROM [dbo].[VA_S1IdentitySummary];

-- November 2026, the users of one location, service accounts by naming pattern:
SELECT * FROM [dbo].[FN_S1IdentitySummary]('2026-11-01', '%,OU=Zurich,%', 'svc%');

-- The last full calendar month:
SELECT * FROM [dbo].[FN_S1IdentitySummary](NULL, NULL, NULL);
```

| Parameter | Means |
|---|---|
| `@Month` | Any day of the month to report; NULL for the last calendar month |
| `@Location` | A `LIKE` pattern on `distinguishedName` for `UsersInLocationCount`, such as `%,OU=Zurich,%`; NULL leaves the column NULL |
| `@ServiceAccount` | A `LIKE` pattern on `sAMAccountName` or `distinguishedName` for `ServiceUserAccountsCount`, such as `svc%`; NULL counts the enabled users whose password never expires and who have no mail address |

`...Count` is the state at the end of the month, `...Monthly` what happened during it.

| Column | Counts |
|---|---|
| `UsersCount`, `ActiveUsersCount`, `DisabledUsersCount` | User accounts; active = enabled, the account can log on |
| `UserJoinersMonthly`, `UserLeaversMonthly` | User accounts first synchronized / removed from the directory in the month |
| `InactiveUsers90DaysCount` | Enabled users whose last logon is more than 90 days before the end of the month |
| `NeverLoggedOnUsersCount` | Enabled users without a logon |
| `PasswordNeverExpiresUsersCount`, `PasswordNotRequiredUsersCount` | Enabled users with these `userAccountControl` flags |
| `PasswordOlderThanYearUsersCount` | Enabled users whose password was set more than 365 days ago |
| `ExpiredUsersCount`, `ExpiringUsers30DaysCount` | Enabled users whose account has expired / expires within 30 days |
| `ProtectedAccountsCount` | Enabled users with `adminCount` 1: members, or former members, of a protected group |
| `Tier0AccountsCount` | Enabled accounts that are tier 0 or control tier 0 in one step ([security graph](security-graph.md)) |
| `AttackPathToTier0AccountsCount` | Enabled accounts that reach tier 0 in more than one step |
| `UnconstrainedDelegationAccountsCount`, `ProtocolTransitionAccountsCount` | Enabled accounts trusted for unconstrained delegation (domain controllers excluded) / to delegate any user |
| `ManagedServiceAccountsCount`, `ServiceUserAccountsCount` | gMSAs / user accounts used as service accounts |
| `UsersInLocationCount` | Enabled users matching `@Location` |
| `ComputersCount`, `DomainControllersCount`, `ServersCount`, `WorkstationsCount`, `DisabledComputersCount` | Computer accounts; servers and workstations are enabled and told apart by operating system |
| `ComputerJoinersMonthly`, `ComputerLeaversMonthly` | Computer accounts first synchronized / removed in the month |
| `GroupsCount`, `EmptyGroupsCount` | Groups, and those without a member |

**Power BI.** Import `VA_S1IdentitySummary` (or the function through a native query with the
month as a parameter) and put each column on a card. For a trend, refresh monthly and append the
row, or call the function once per month.

## What the figures rest on

- **Joiners and leavers** come from the synchronization, not from `whenCreated`: a joiner is an
  object Syntra first saw in the month, a leaver one that disappeared from the directory. The
  first synchronization of a domain brings in all its objects and is not counted as joiners, so
  the figures are meaningful from the month after the first synchronization. A disabled account
  is not a leaver until it is deleted; `DisabledUsersCount` shows them.
- **Logon times** come from `lastLogonTimestamp`, which domain controllers replicate with up to
  14 days of delay: good for 90 days of inactivity, not for a single day.
- **Tier 0 figures** need the security graph to be built (`SP_S1Graph_From_AD_MERGE`); without it
  they are 0.
- Attributes are those of the last synchronization: a user's flags at the end of a past month are
  today's, not the month's.

**A demo on a fresh database.** A database synchronized only recently has no leavers and no past
months to show. [`tools/DummyHistory`](../tools/DummyHistory/README.md) adds removed accounts,
computers, groups and their memberships and permissions to a test or demo database, more than
there are live ones, and can spread the live rows over the past as well.
