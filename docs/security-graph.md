# Security graph: attack paths and risk

The security graph turns the synchronized directory into nodes and edges, and scores every node
by what an attacker holding it can reach. It answers three questions in SQL:

- **From one principal:** which groups it is in, nested ones included, what their rights let it
  take over, and on through every chain of control - each with the single path it is reached by
  (`FN_S1Node_Reach`).
- **Its worst case:** the most critical path of a principal, step by step (`FN_S1Node_Path`).
- **For the whole directory:** a ranking of the principals whose compromise leads furthest, which
  is where lateral movement starts (`VX_S1Node`).

Everything lives in `Consumer.AzureSQL.Database` with the `S1` prefix.

## Model

An edge reads **"From gains To"**:

```
user -isMemberOf-> group -canResetPasswordOf-> service account -isMemberOf-> Domain Admins
```

| Table | Holds |
|---|---|
| `S1Namespace` | The authorities that name nodes: a domain, a host with local groups, a source such as a firewall |
| `S1Node` | Security principals, the containers that hold them, the domain, well-known SIDs, and any node another source adds (a host, a network zone) |
| `S1NodeAlias` | Every other identifier a node is known by: objectGUID, objectSID, NT logon name, user principal name, distinguished name, host name |
| `S1Edge` | The edges, each with the source (`TableName`) it came from and the reason it exists |
| `S1EdgeType` | The edge types, the likelihood an attacker takes each (`Factor`, 0-100) and its `Impact` |
| `S1EdgeRule` | Which rights of `ADPermission` become which edge type |
| `S1NodeRule` | Scores given by hand or by pattern: tier 0, sensitive objects, excluded principals |

`S1EdgeType`, `S1EdgeRule` and `S1NodeRule` are seeded by the post-deployment script, which adds
only the rows that are missing: factors and rules changed in a database survive a redeployment.

### Identity: what a node is called and what it is anchored by

Every source names things its own way: an access control entry holds a SID, a membership a
distinguished name, a local group `APP01\Administrators`, a delegation a host name, a cloud role
assignment an object id. A node therefore has one anchor, one name and any number of aliases.

| Column | Holds | Example |
|---|---|---|
| `NamespaceIdentity` + `NativeId` | **The anchor**, unique: the namespace that issued the node and the identifier its source gives it, stable across renames and moves | domain `CONTOSO` + objectGUID |
| `Identifier` | **The name**, unique, in the form Windows writes a logon name: `{namespace}\{name}` | `CONTOSO\eve` |
| `Label` | A short name to draw: `DisplayName`, else the last part of `Identifier` | `Eve Adams` |
| `S1NodeAlias` | Every other identifier, one row each, `Kind` saying what it is | `objectSID` `S-1-5-21-…-1104` |

A **namespace** (`S1Namespace`) is an authority that issues names: an Active Directory domain
(`Type` `ADDomain`, `Name` its NetBIOS name), a host with local groups and accounts, a source such
as a firewall manager. Its `Name` is the prefix of the `Identifier` of each of its nodes, so that
two sources never claim the same name.

| Node | `NativeId` | `Identifier` |
|---|---|---|
| user, computer, group, gMSA | objectGUID | `CONTOSO\eve`, `CONTOSO\APP01$`, `CONTOSO\Domain Admins` (sAMAccountName) |
| BUILTIN group | objectGUID | `CONTOSO\Administrators` - BUILTIN is per domain, so it is named by the domain |
| well-known SID | the SID | `CONTOSO\Authenticated Users`, `CONTOSO\SYSTEM` - one per domain, as each domain trusts its own |
| foreign security principal | objectGUID | `CONTOSO\S-1-5-21-…-1104`; `DisplayName` the principal it stands for, `FABRIKAM\bob` |
| organizational unit, container, domain | objectGUID, or `DN:{dn}` | `contoso.com/Servers/Tier1` (canonical name) |
| node of another source | its name | `APP01\Administrators`, `Firewall\Zone-Office` |

The SID is the identifier security data mostly holds, which is why the edges are joined on it, in
the namespace of the object the right is on: an access control entry for Authenticated Users in
`CONTOSO` is an edge from `CONTOSO\Authenticated Users`. A well-known SID such as `S-1-5-32-544`
is therefore never shared across domains, and a node rule can be limited to one kind of namespace
(`S1NodeRule.NamespaceType`): BUILTIN\Administrators of a domain is tier 0, Administrators of a
member server is not.

**Finding a node.** `FN_S1Node_Find` takes any of them: `Identifier`, then any alias - objectGUID,
objectSID, `BUILTIN\Administrators` and `NT AUTHORITY\SYSTEM` as Windows writes them, user
principal name, distinguished name, host name. A SID that names both a principal and the foreign
security principal standing for it returns the principal.

**Adding a source.** A new source adds its namespace (or uses one that exists), anchors its nodes
by its own identifier and adds what else it knows as aliases. A node it shares with another source
- a host that is also a computer of the directory, a cloud account synchronized from a user - is
found through the alias and gets the edge, so the graph stays one graph. Where two nodes of
different namespaces are the same identity and neither source can tell, an edge between them
records it, as `isMemberOf` from a principal to its foreign security principal does.

`S1NodeIdentity` relates the rows within one database: edges reference it, as it is small and
fast. It is not a name: export by `Identifier`, or by namespace and `NativeId`.

### Where the edges come from

| Source (`TableName`) | Procedure | Edges |
|---|---|---|
| `ADMember` | `SP_S1Edge_isMemberOf_From_ADMember_MERGE` | `isMemberOf` for every membership, nested groups included; from a principal to the foreign security principal standing for it in another synchronized domain; and the memberships `member` never lists - Everyone, Authenticated Users, the primary groups Domain Users and Domain Computers - added only towards such a group when it holds a right, so they cost nothing otherwise |
| `ADPermission` | `SP_S1Edge_From_ADPermission_MERGE` | One edge per Allow right an `S1EdgeRule` matches, from the trustee to every object the right applies to |
| `ADDelegation` | `SP_S1Edge_From_ADDelegation_MERGE` | `canDelegateTo`, `canDelegateAnyUserTo` (protocol transition) to the computers of the services in `msDS-AllowedToDelegateTo`; `canCaptureTicketOf` from an unconstrained account to the domain controllers |
| `ADContainer` | `SP_S1Edge_contains_From_AD_MERGE` | `contains` from each container to what is directly below it |
| anything else | `SP_S1Edge_CREATE` | Edges from a source the directory does not hold |

How a right applies follows its inheritance: `None` the object, `All` the object and everything
below, `Descendents` everything below, `SelfAndChildren` and `Children` one level.
`inheritedObjectTypeName` limits the objects below to one class. Resource-based delegation
(`msDS-AllowedToActOnBehalfOfOtherIdentity`) and readers of a gMSA password
(`msDS-GroupMSAMembership`) come through `S1EdgeRule` like any other right.

**Kept small on purpose.** No edge starts at a node of `CFactor` 100 - a tier 0 principal gains
nothing more, and its rights cover every object of the domain - nor at an excluded one (SYSTEM,
SELF, CREATOR OWNER). Deny rights are not read, so a path may exist that a deny entry blocks:
the graph errs on the side of reporting it.

### Rights that become edges

| Right (`accessRight` / `objectTypeName`) | Object | Edge type |
|---|---|---|
| Owner | any | `isOwnerOf` |
| GenericAll | any | `hasFullControlOf` |
| WriteDacl | any | `canChangePermissionsOf` |
| WriteOwner | any | `canTakeOwnershipOf` |
| WriteProperty, GenericWrite (unlimited) | user, computer | `canWriteAllPropertiesOf` |
| WriteProperty, GenericWrite (unlimited), WriteProperty `member`, Self `member` | group | `canAddMemberTo` |
| ExtendedRight (unlimited) | user, computer | `canUseAllExtendedRightsOf` |
| ExtendedRight `User-Force-Change-Password` | user, computer | `canResetPasswordOf` |
| ExtendedRight (unlimited), `DS-Replication-Get-Changes-All` | domain | `canReplicateSecretsOf` |
| WriteProperty `msDS-KeyCredentialLink` | user, computer | `canWriteKeyCredentialOf` |
| WriteProperty `msDS-AllowedToActOnBehalfOfOtherIdentity`, `User-Account-Restrictions` | computer | `canWriteDelegationOf` |
| WriteProperty `servicePrincipalName` | user | `canWriteServicePrincipalNameOf` |
| ExtendedRight `ms-Mcs-AdmPwd`, `msLAPS-Password`, `msLAPS-EncryptedPassword` | computer | `canReadPasswordOf` |
| any right in `msDS-GroupMSAMembership` | gMSA | `canReadPasswordOf` |
| any right in `msDS-AllowedToActOnBehalfOfOtherIdentity` | computer | `canDelegateAnyUserTo` |
| Delete, DeleteTree | any | `canDelete` |
| DeleteChild (unlimited or a principal class) | container | `canDeleteChildrenOf` |

A class covers its subclasses (`user` covers `inetOrgPerson`, `computer` and gMSA). A right
limited to a type whose name `ADPermission` does not hold is matched by its GUID, never as an
unlimited right; the provider names every well-known GUID even when it cannot read the schema,
so this concerns rows synchronized by an earlier build and per-forest schema extensions -
synchronize again, or add a rule naming the GUID.

## Scoring

Every factor is 0-100, so that it maps onto the impact and likelihood scales of a risk
assessment.

### What a node is worth: CFactor and AFactor

| Factor | Means | Comes from |
|---|---|---|
| `CFactor` | Confidentiality and integrity: a sensitive object whose control is a breach on its own | `S1NodeRule` |
| `AFactor` | Availability: how much is lost when the node is taken | `S1NodeRule`, or what the node holds, whichever is higher |
| `AFactorRights` | The part of `AFactor` a member gains: what the node controls, not what it holds | the same, without the members and the objects below |

**One sensitive object or many ordinary ones.** A node can be critical in two ways, and the two
factors keep them apart. `CFactor` marks the single object that matters: Domain Admins, krbtgt,
a domain controller, a payment server's service account. `AFactor` grows with breadth: `Impact`
counts the principals a node holds (below a container, members of a group) or controls through
one edge, and

```
AFactor = 100 * log(1 + Impact) / log(1 + principals in the graph)
```

so that controlling every principal is 100, a thousand of fifty thousand about 64, and ten about
22. The logarithm makes a large share of the directory count without letting one account count
for nothing.

The seeded `S1NodeRule` rows give `CFactor` 100 to the built-in tier 0: Domain Admins, Enterprise
Admins, Schema Admins, Administrators, Account, Server and Backup Operators, the domain
controllers, krbtgt, the built-in Administrator, Key Admins, the domain object, AdminSDHolder and
the Domain Controllers container. Print Operators, Group Policy Creator Owners, read-only domain
controllers and Hyper-V Administrators get 80-90.

### What a path is worth

Each edge type has a likelihood (`S1EdgeType.Factor`, overridable per edge): `isMemberOf` is
certain (100), a password reset nearly so (90), a targeted Kerberoast after writing a service
principal name much less (40). A path is worth the product of its likelihoods times the factor of
the node it ends at:

```
Eve -isMemberOf(100)-> Workstation Admins -isLocalAdminOf(100)-> APP01 -isTokenExposureTo(80)-> Administrator (CFactor 100)
     = 1.0 * 1.0 * 0.8 * 100 = 80
```

`CFactorInherited` and `AFactorInherited` are the most any path from the node is worth; the
`CNext*`, `CTarget*` and `CHops` columns (and their `A` counterparts) hold its first step, its
end and its length. In risk terms the inherited factor is **likelihood × impact** of the worst
case that starts at the node.

What a step passes on depends on the impact of its type:

| `Impact` | The step gains | Path goes on |
|---|---|---|
| `Control` | the node itself: its `CFactor` and `AFactor` | yes |
| `Rights` | what the node may do: its `CFactor`, its `AFactorRights` - a member of a group with ten thousand members gains the group's rights, not the power to delete the group | yes |
| `Availability` | only the power to destroy the node: its `AFactor` | no |

### Why it scales

`SP_S1Node_FactorInherited_UPDATE` does not enumerate paths. It repeats one set-based step: every
node takes the best of its edges' targets, and only edges whose target changed in the step before
are looked at again. Since a likelihood never exceeds 1, no path gains by going round a cycle, and
every node is settled after as many steps as its best path is long (at most `@MaxHops`, default
32). The cost is the number of edges times the length of the longest best path - not the number
of paths, which is what makes a recursive walk over nested groups explode.

`FN_S1Node_Reach` walks breadth-first from one principal and visits each node once, so its cost
is the size of what the principal reaches. It stops at a node of `CFactor` 100 (pass
`@StopAtCFactor = 255` to walk through): reaching Domain Admins is the finding.

Measured on a lab directory of 59,000 users, 59,000 computers, 6,000 groups and 179,000
memberships (125,000 nodes, 305,000 edges, 620,000 aliases) on SQL Server LocalDB: a rebuild over
an existing graph takes about 95 seconds, the first build into empty tables about three minutes,
the propagation alone 8 seconds. `FN_S1Node_Reach` takes about a second for a principal
reaching a few hundred nodes, 2 seconds for 2,300, and 37 seconds for the whole domain (125,000).

## Use

```sql
-- After the AD synchronization:
EXEC [dbo].[SP_S1Graph_From_AD_MERGE];

-- The principals whose compromise leads furthest:
SELECT TOP (50) [Identifier], [Type], [RiskFactor], [CFactorInherited], [CHops], [CNextEdgeType], [CTargetIdentifier],
       [AFactorInherited], [ATargetIdentifier], [ATargetImpact]
FROM [dbo].[VX_S1Node]
WHERE [IsEscalation] = 1 AND [Type] In ('user', 'computer', 'group', 'msDS-GroupManagedServiceAccount')
ORDER BY [RiskFactor] DESC, [CHops];

-- The single most critical path of one principal, step by step (C: sensitivity, A: availability):
SELECT * FROM [dbo].[FN_S1Node_Path]('CONTOSO\eve', 'C') ORDER BY [Step];

-- Everything one principal reaches, nested groups included, with the path to each:
SELECT [Hops], [Identifier], [EdgeType], [Likelihood], [CRisk], [ARisk], [Path]
FROM [dbo].[FN_S1Node_Reach]('CONTOSO\eve', DEFAULT, DEFAULT)
ORDER BY [CRisk] DESC, [ARisk] DESC, [Hops];

-- How much of the directory one principal controls:
SELECT COUNT(*) As [Controlled], MAX([CRisk]) As [CRisk], MAX([ARisk]) As [ARisk]
FROM [dbo].[FN_S1Node_Reach]('CONTOSO\eve', DEFAULT, DEFAULT)
WHERE [Hops] > 0 AND [IsControlled] = 1 AND [IsPrincipal] = 1;
```

A principal is named by any identifier `FN_S1Node_Find` takes (see
[Identity](#identity-what-a-node-is-called-and-what-it-is-anchored-by)).

### Drawing the graph and reporting on it

The whole graph (`VX_S1Edge`, one row per edge) is too large to draw: a directory of 60,000
accounts has some 300,000 edges, most of them memberships. Two smaller graphs answer the
questions a drawing is for:

| Source | Holds | Rows on the lab directory |
|---|---|---|
| `FN_S1Node_Graph(@Factor, @MinFactor, @GroupMembers)` | **Every** attack path to a critical node: every edge whose target is critical or reaches a critical node | 29 for `'C', 1`; 300 for `'A', 50` |
| `VX_S1Path` | The single best path of each node: one edge per node and factor | about 500 |

`FN_S1Node_Graph` keeps every path, however many there are, without listing any path on its own:
paths that share a step share the row. An edge counts by the impact of its type - a membership
reaches what the group may do (`AFactorRights`), not the power to delete the group, so the 83,000
memberships of groups that are merely large do not appear at `'A', 50`. With `@GroupMembers = 1`
the members that are no groups, are not critical themselves and lead on only through their
membership are drawn as one node per group, `members of CONTOSO\Domain Admins` with `Members`
their number, and an edge into such a member - the `contains` of its organizational unit, a right
on the account - is drawn into that node once per source and type. A group of fifty thousand
stays one line.

```sql
-- Every attack path to a tier 0 or sensitive object:
SELECT [FromIdentifier], [FromLabel], [FromType], [Members], [EdgeType], [Likelihood],
       [ToIdentifier], [ToLabel], [ToType], [ToFactor], [ToFactorInherited]
FROM [dbo].[FN_S1Node_Graph]('C', 1, 1);

-- Every path to what takes down half of the directory or more:
SELECT * FROM [dbo].[FN_S1Node_Graph]('A', 50, 1);
```

For a report (Power BI or any tool that draws a network from an edge list), load the rows as the
edge table: the source and target of the network are `FromIdentifier` and `ToIdentifier`, which
are unique and stable, so the drawing survives a rebuild; show `FromLabel` and `ToLabel`.
`Likelihood` suits the width of a line, `EdgeType` its colour, `ToFactorInherited` or `Members`
the size of a node. For more about a node, relate `FromIdentity` and `ToIdentity` to
`VX_S1Node.S1NodeIdentity` (NULL for a node of members). For the full reach of one principal, call
`FN_S1Node_Reach` with the principal as a parameter: each of its rows is an edge from
`FromIdentity` to `S1NodeIdentity`.

## Configuration

**Score a sensitive object or group.** Add an `S1NodeRule`; the node takes the highest factors of
the rules matching it. `ColumnName` is one of `NativeId`, `Identifier`, `DisplayName`,
`objectGUID`, `objectSID`, `distinguishedName`, `Type`, `TableName`; `Value` is a `LIKE` pattern.
`NamespaceType` limits a rule to the nodes of one kind of namespace (`ADDomain`), NULL to none.

```sql
INSERT INTO [dbo].[S1NodeRule] ([Name], [ColumnName], [Value], [CFactor], [AFactor], [NamespaceType], [Description])
VALUES
    ('Payment database sysadmins', 'Identifier', 'CONTOSO\SG-Payment-Sysadmins', 90, NULL, NULL, 'Full control of the payment database'),
    ('Tier 1 servers', 'distinguishedName', '%,OU=Tier1,OU=Servers,DC=contoso,DC=com', 70, NULL, NULL, NULL),
    ('Core switching', 'Identifier', 'Network\CORE-SW-%', NULL, 95, NULL, 'Its loss stops every site');
```

`IsExcluded = 1` keeps a node from starting an edge.

**Add an edge from another source** - a firewall rule, local administrators, a session on a host.
Each name is looked up with `FN_S1Node_Find`, so `APP01` is the computer of the directory by its
host name. A name no node has becomes a node: `APP01\Administrators` in the namespace `APP01`,
a name without `\` in the namespace of the source, `Zone-Office` as `Firewall\Zone-Office`, with
`Zone-Office` kept as an alias. The namespace is added where none of that name exists.

```sql
EXEC [dbo].[SP_S1Edge_CREATE] @From = 'CONTOSO\SG-Workstation-Admins', @To = 'APP01', @Type = 'isLocalAdminOf',
     @TableName = 'LocalGroup', @ToType = 'host', @Reason = 'Local administrators of APP01';
EXEC [dbo].[SP_S1Edge_CREATE] @From = 'APP01', @To = 'CONTOSO\adm-alice', @Type = 'isTokenExposureTo',
     @TableName = 'LocalGroup', @FromType = 'host', @Reason = 'adm-alice logs on to APP01';
EXEC [dbo].[SP_S1Edge_CREATE] @From = 'Zone-Office', @To = 'APP01', @Type = 'canConnectTo',
     @TableName = 'Firewall', @Factor = 30, @Reason = 'TCP 3389 allowed';
```

For a recurring source, write a procedure `SP_S1Edge_{Type}_From_{Table}_MERGE` that merges the
edges of its own `TableName`, as the AD procedures do. The rebuild of the directory edges leaves
every other source alone; `SP_S1Graph_From_AD_MERGE` scores them all together.

**Tune the likelihoods** in `S1EdgeType.Factor`, or per edge in `S1Edge.Factor`. **Change which
rights become edges** in `S1EdgeRule` (`IsEnabled`, or a new row - `objectTypeName` and
`targetClass` take `LIKE` patterns).

## Limits

- Deny rights are not read; a path may be reported that a deny entry blocks.
- The memberships of a group are counted directly for `Impact`, not through nesting.
- `FN_S1Node_Reach` reaches each node by the fewest steps, and among those by the most likely;
  `FN_S1Node_Path` follows the most likely path, which may be longer.
- A member of a group that no principal table holds is of `Type` unresolved and matches every
  class of a rule. Synchronize `ADUser` and `ADComputer` to type the members.
- The computer of a constrained delegation is found by the first label of the service's host
  name; a service on an alias is not followed.
- One synchronized forest is one set of namespaces; two nodes of different sources that are the
  same identity are joined only where an alias tells, or by an edge a source adds.
- Rebuilding the graph from an earlier version empties `S1Node` and `S1Edge` once, in the
  pre-deployment script: run `SP_S1Graph_From_AD_MERGE` after the deployment, and add again the
  edges of other sources.
- Group Policy objects and their links are not modelled yet.
