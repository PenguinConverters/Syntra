# Lab directory

`SyntraLabDirectory.ps1` fills a lab Active Directory with the people, computers and groups of
several companies - an international bank, a regulator and a government service - and removes
them again. It gives Syntra's Active Directory connector a directory that looks real: tens or
hundreds of thousands of objects, deep organizational units, managers, owners, nested group
memberships, and a few planted adversary accounts to detect.

**Run it against a lab domain only.**

It is one file and needs nothing installed: no `ActiveDirectory` module or any other module. It
runs on Windows PowerShell 5.1 and later and calls `System.DirectoryServices.Protocols`, part of
.NET, over a signed and sealed Negotiate bind, which is what lets a password be set. The account
that runs it needs the right to create organizational units, users, computers and groups below
the top units, and to write `manager` and `member`.

## Parameters

Nothing in the script belongs to a particular directory. It works against the domain of the
session, or the one `-Server` serves, and is told where the objects go:

| Parameter | Is |
|---|---|
| `-UserOU` | **DN** (distinguished name) of an existing unit; the accounts go below it |
| `-GroupOU` | **DN** (distinguished name) of another existing unit; the groups go below it |
| `-ComputerOU` | **DN** (distinguished name) of a third existing unit for the computers; without it no computers are created |
| `-GroupPrefix` | Prefix of every group name, such as `LAB-IAM`; the hyphen after it is added when missing |
| `-PrivilegedTag` | Tag of everything privileged, `ADM` by default; `PRIV` works as well |
| `-EmployeeCount` | Number of employees across all companies, 1,000 to 1,000,000; default 50,000 |
| `-Seed` | Seed of the plan; the same seed gives the same objects |
| `-Password` | One password for every user account; without it each gets a random one that is not kept |
| `-UpnSuffix` | Suffix of user principal names, mail addresses and host names; defaults to the domain |
| `-ThrottleLimit` | Requests in flight before the oldest is waited for; default 16 |
| `-MemberBatchSize` | Members added with one request; default 500 |
| `-PlanOnly` | Returns the plan without touching any directory |
| `-Remove` | Removes what the script created below the tops, instead of creating it |

The three units are distinguished names, such as `OU=Lab Users,DC=contoso,DC=com`; anything else,
a canonical name such as `contoso.com/Lab Users` included, is refused. The examples use
`OU=Lab Users,DC=contoso,DC=com`, `OU=Lab Groups,DC=contoso,DC=com` and the prefix `LAB`.

## Where the objects go

The units follow the "organization, then location" design: a unit per company at the top, below
it a unit per country the company works in, named by its ISO 3166-1 code, and below every country
the company's own structure. Administration can be delegated per company, per country of a
company, or per division of a country, and every tree - accounts, groups and computers - has the
same three upper levels.

```
OU=Lab Users                          OU=Lab Groups                       OU=Lab Computers (optional)
├── OU=CONTOSO                        ├── OU=CONTOSO                      ├── OU=CONTOSO
│   ├── OU=CH                         │   ├── OU=CH                       │   ├── OU=CH
│   │   ├── OU=Divisions              │   │   ├── OU=Divisions            │   │   ├── OU=Servers
│   │   │   └── OU=<division>         │   │   │   └── OU=<division>       │   │   │   └── one unit per role
│   │   │       └── OU=<team>         │   │   ├── OU=Privileged           │   │   └── OU=Workstations
│   │   ├── OU=Privileged             │   │   │   └── OU=Tier 0, 1, 2     │   │       └── OU=Laptops, …
│   │   │   └── OU=Tier 0, 1, 2       │   │   ├── OU=Servers              │   └── OU=US, OU=GB, …
│   │   ├── OU=Service Accounts       │   │   ├── OU=Regulators           ├── OU=FINMA
│   │   ├── OU=Shared Mailboxes       │   │   ├── OU=Applications         └── OU=GOV
│   │   └── OU=Leavers                │   │   ├── OU=File Shares
│   └── OU=US, OU=GB, OU=DE, …        │   │   ├── OU=Distribution Lists
├── OU=FINMA                          │   │   └── OU=Projects
│   └── OU=CH                         │   ├── OU=US, OU=GB, …
└── OU=GOV                            │   └── OU=Global
    └── OU=CH, OU=US                  │       └── OU=Privileged
                                      ├── OU=FINMA
                                      └── OU=GOV
```

A country in the user tree holds only `Divisions`, `Privileged`, `Service Accounts`, `Shared
Mailboxes` and `Leavers`; employees and externals sit in their team. The headquarters of a company
(its first country) also has the `Executive Office` division. `Regulators` and `Applications`
belong to the main company.

Computers are accounts of their own kind and get a top of their own: they are created only when
`-ComputerOU` is given, which must differ from `-UserOU` and `-GroupOU`. Without it there are no
servers and workstations, and none of what depends on servers either: no `Servers` units in the
group tree, no server administrator or remote desktop groups, no service accounts of applications.
| Company (default settings) | Countries | Divisions |
|---|---|---|
| `CONTOSO` - the main company, 90 % of the employees | CH, US, GB, DE, PL, IN, SG | HR, IT, Finance, Risk, Compliance, Legal, Operations, Wealth Management, Sales, Marketing, Procurement, Facilities |
| `FINMA` - 4 % | CH | HR, IT, Finance, Legal, Supervision |
| `GOV` - 6 % | CH, US | HR, IT, Finance, Legal, Facilities, Public Services |

### Changing the structure

The `Settings` region at the top of the script holds everything the structure is made of, as
plain PowerShell hashtables:

- `$Catalog.Companies`: the companies, their unit name (`Code`), a two-letter `Tag` used in
  account and computer names, their share of the employees, countries and divisions. The first
  one is the main company. Rename `CONTOSO` to your own company's short name in your copy.
- `$Catalog.Layout`: the name and description of every unit below a company and country, such as
  `Divisions`, `Privileged`, the three tiers, `Service Accounts` or `Workstations`. Rename one there
  and it changes everywhere.
- `$Catalog.Countries`: countries, their regulators, sites, legal entity and names.
- `$Catalog.Divisions`: divisions and their teams.
- `$Catalog.Adversaries`: the planted Eve accounts.
- `$Catalog.ServerRoles`, `$Catalog.PrivilegedGroups`, `$Catalog.Applications` and the rest.

## Running

```powershell
# Look at the plan without touching any directory. Needs no rights.
(.\SyntraLabDirectory.ps1 -PlanOnly -GroupPrefix 'LAB').Summary

$where = @{
    UserOU  = 'OU=Lab Users,DC=contoso,DC=com'
    GroupOU = 'OU=Lab Groups,DC=contoso,DC=com'
}

# Connect, check the tops and show what would be written.
.\SyntraLabDirectory.ps1 @where -GroupPrefix 'LAB' -WhatIf

# The default of 50,000 employees, accounts and groups only.
.\SyntraLabDirectory.ps1 @where -GroupPrefix 'LAB'

# With servers and workstations, and a larger organisation.
.\SyntraLabDirectory.ps1 @where -GroupPrefix 'LAB' -ComputerOU 'OU=Lab Computers,DC=contoso,DC=com' -EmployeeCount 150000
```

The script plans everything first, then writes in six phases, each confirmed on its own: units,
user accounts, computers, groups, managers, memberships. Requests are sent asynchronously with
`-ThrottleLimit` in flight; a level of units is created only after the level above it. Each phase
returns what was done, what existed already and what failed, by result code; the first 25
failures of a phase are shown as warnings. The result also lists the planted adversary accounts.

An object that exists already is left as it is and memberships are added permissively, so a second
run with the same seed completes an interrupted one.

## What is created

With 10,000 employees the plan holds 14,567 objects without computers and 27,505 with them, with
about 12,000 workstations and servers and 650 server groups more. Planning 50,000 employees takes
about one and a half minutes; writing takes longer, since the directory itself is the limit. The objects grow in proportion to
`-EmployeeCount`; the units stay the same.

### People

- **Employees** are shared out over the companies, their countries and, within a country, over
  the divisions with a local focus: Wealth Management in Switzerland, IT in India, shared services
  in Poland. Every company has executives in its headquarters; every division of a country a head,
  every team a lead who reports to the head, and staff who report to the lead. Heads report to the
  global head of their division, global heads to an executive.
- In the main company about a fifth of the staff of the regulated divisions work in functions the
  regulator of their country supervises (FINMA, SEC, FCA, BaFin, KNF, RBI, MAS).
- **Externals** (10 %) sit in the team they work for, work for a vendor, are sponsored by an
  employee of their division and expire, some in the past. **Leavers** (3 %) are disabled and some
  are still in their old team group.
- **Privileged accounts** sit in `Privileged` below their country, in the unit of their tier. An
  administrative account belongs to a person of Information Technology and is named `ADM_` + the
  owner's account name (`ADM_anna.mueller`), its common name `ADM_T1 Anna Müller`; its manager is
  the owner and it has no mail address. Two break-glass accounts per company and country,
  `ADM_BG_COCH_01`.
- **Service accounts** `svc-<tag>-<country>-<job>` for infrastructure jobs and, with computers, for
  every application a country runs on its servers, and **shared mailboxes** `mbx-<tag>-<country>-<division>`, disabled. The main
  headquarters has shared mailboxes whose names need escaping, such as `Finance, Shared Mailbox`,
  `R&D Lab + Workshop` and `Support <Tier 1>`.

Names follow the country: `Müller, Anna` in Switzerland and Germany, `Kowalska` for a Polish woman,
`Tan Wei Ming` in Singapore. Account names are at most 20 characters, folded to plain letters
(`anna.mueller`) and numbered when taken (`anna.mueller2`).

### Adversary accounts

Every company gets four accounts named Eve in its headquarters that hold privilege without the
privileged tag - what a detection should find:

| Placement | How it is privileged |
|---|---|
| An ordinary employee in a team | Direct member of `…-T0-DirectoryAdmins` |
| A leaver, still enabled | Direct member of `…-T1-DatabaseAdmins` |
| A service account `svc-<tag>-<country>-update`, password never expires | Direct member of `…-T0-ServerAdmins` |
| An ordinary employee in a team | Member of a project group that is itself a member of `…-T1-ApplicationServerAdmins` |

The plan and the result of a run list them under `Adversaries`, with the group and the path.

### Computers

Only with `-ComputerOU`.

- **Workstations** `<tag><country><site><L|D|V><number>`, one for every employee and external, a
  second desktop for some; owned by their user, Windows 11 and some Windows 10.
- **Servers** `<tag><country><site><role><number>` by role (application, database, web, file,
  virtual desktop host, backup) plus a certification authority and a privileged access workstation
  host in Tier 0; owned by the leads of Information Technology, Windows Server 2016 to 2025.

### Groups

Shown with the prefix `LAB` and the tag `ADM`.

| Kind | Example | Scope | Holds |
|---|---|---|---|
| Team | `LAB-CONTOSO-CH-TEAM-HR-Recruiting` | Global | The team: lead, staff, externals, some leavers |
| Division | `LAB-CONTOSO-CH-DIV-HR`, `-Managers` | Global | The team groups; the head and leads |
| Country | `LAB-CONTOSO-CH-All-Employees`, `-Externals`, `-Managers` | Global | Division groups, externals, manager groups |
| Site | `LAB-CONTOSO-CH-Site-ZRH` | Global | Everybody at the site; the largest groups |
| File share | `LAB-CONTOSO-CH-FS-HR-RO`, `-RW`, `LAB-CONTOSO-CH-FS-HR-Recruiting-RW` | Domain local | Division, manager and team groups |
| Distribution | `LAB-CONTOSO-CH-DL-HR`, `LAB-CONTOSO-CH-DL-Site-ZRH` | Universal, distribution | A division or site group; with `mail` |
| Regulator | `LAB-CONTOSO-CH-FINMA-Staff`, `-KeyFunctionHolders`, `-Auditors`, `-Data-RO`, `-Data-RW` | Global, domain local | Supervised staff, heads, external auditors |
| Privileged | `LAB-ADM-CONTOSO-CH-T0-DirectoryAdmins` … 14 per company and country | Global | Administrative and break-glass accounts |
| Server (with `-ComputerOU`) | `LAB-CONTOSO-CH-SRV-COCHZRHSQL0001-Admins`, `-RDP` | Domain local | The tier group, admins, service accounts, the owner |
| Application | `LAB-CONTOSO-APP-Ledger-Owners`, `-Users`, `-PowerUsers`, `-Admins` | Global, domain local | Team groups across countries and accounts |
| Project | `LAB-CONTOSO-CH-PRJ-Aurora01` | Global | 5 to 60 people, some from other countries |
| Company | `LAB-CONTOSO-All-Employees`, `LAB-ADM-CONTOSO-T0-All`, `LAB-ADM-CONTOSO-All-Tiers` | Universal | The country groups; the tier groups of every country |
| Test | `LAB-Nested-Level1` … `6`, `LAB-Circular-A`, `-B`, `LAB-Empty-Placeholder` | Global, universal | A chain of six, a cycle, nothing |

Membership is nested the way a real directory is: team groups in division groups, division
groups in the country's `All-Employees`, those in the company's `All-Employees`; privileged groups
of a country in `ADM-<company>-T<n>-All`, those in `ADM-<company>-All-Tiers`. Groups nest only the
way the directory allows: global in global, universal and domain local; universal in universal
and domain local; domain local in domain local. Nearly every group has an owner in `managedBy`.

`-PrivilegedTag PRIV` gives `LAB-PRIV-CONTOSO-CH-T0-DirectoryAdmins` and `PRIV_anna.mueller`. The
display names of the privileged groups start with `Privileged:`.

## Removing

```powershell
.\SyntraLabDirectory.ps1 -Remove @where -WhatIf
.\SyntraLabDirectory.ps1 -Remove @where
```

Pass `-ComputerOU` as well when the computers were given a unit of their own. Only objects below
the tops that carry the marker `SyntraLabDirectory` in `adminDescription` are removed: accounts,
computers and groups first, then the units from the deepest upwards. An object somebody else put
there is left alone, and so is a unit that still holds one; it is counted as failed. The tops
themselves are never removed.
