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
| `S1Node` | Security principals, the containers that hold them, the domain, well-known SIDs, and any node another source adds (a host, a network zone) |
| `S1Edge` | The edges, each with the source (`TableName`) it came from and the reason it exists |
| `S1EdgeType` | The edge types, the likelihood an attacker takes each (`Factor`, 0-100) and its `Impact` |
| `S1EdgeRule` | Which rights of `ADPermission` become which edge type |
| `S1NodeRule` | Scores given by hand or by pattern: tier 0, sensitive objects, excluded principals |

`S1EdgeType`, `S1EdgeRule` and `S1NodeRule` are seeded by the post-deployment script, which adds
only the rows that are missing: factors and rules changed in a database survive a redeployment.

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
memberships (125,000 nodes, 305,000 edges) on SQL Server LocalDB: the whole rebuild takes about
95 seconds, the propagation alone 13. `FN_S1Node_Reach` takes about a second for a principal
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

A principal is named by `DOMAIN\name`, objectSID, objectGUID or distinguished name.

### Drawing the graph and reporting on it

The whole graph (`VX_S1Edge`, one row per edge) is too large to draw: a directory of 60,000
accounts has some 250,000 edges, most of them memberships. `VX_S1Path` returns the graph of the
attack paths instead: for every node and factor, the one edge to the next node of its single most
critical path - at most two rows per node, a few hundred in practice. Following `ToIdentity` from
row to row walks a path to its target, so paths that share a step share the row and the rows draw as
a tree of attack paths rather than a list.

```sql
-- The attack-path graph: where compromise leads, by sensitivity (C) and availability (A)
SELECT [Factor], [FromIdentifier], [FromType], [FromFactorInherited], [EdgeType], [Likelihood],
       [ToIdentifier], [ToType], [ToFactorInherited], [Hops], [TargetIdentifier], [TargetFactor]
FROM [dbo].[VX_S1Path]
WHERE [IsEscalation] = 1;
```

For a report (Power BI or any tool that draws a network from an edge list), load `VX_S1Path` as
the edge table and `VX_S1Node` as the node table, related by `FromIdentity` and `ToIdentity` to
`S1NodeIdentity` (one of the two relationships inactive). The source and target of the network
are `FromIdentifier` and `ToIdentifier`; `Likelihood` suits the width of a line, `EdgeType` or
`Factor` its colour, and `ToFactorInherited` or `TargetImpact` the size of a node. For the full
reach of one principal, call `FN_S1Node_Reach` from the report with the principal as a parameter:
each of its rows is an edge from `FromIdentity` to `S1NodeIdentity`.

## Configuration

**Score a sensitive object or group.** Add an `S1NodeRule`; the node takes the highest factors of
the rules matching it. `ColumnName` is one of `NodeKey`, `Identifier`, `DisplayName`,
`objectGUID`, `objectSID`, `distinguishedName`, `Type`, `TableName`; `Value` is a `LIKE` pattern.

```sql
INSERT INTO [dbo].[S1NodeRule] ([Name], [ColumnName], [Value], [CFactor], [AFactor], [Description])
VALUES
    ('Payment database sysadmins', 'Identifier', 'CONTOSO\SG-Payment-Sysadmins', 90, NULL, 'Full control of the payment database'),
    ('Tier 1 servers', 'distinguishedName', '%,OU=Tier1,OU=Servers,DC=contoso,DC=com', 70, NULL, NULL),
    ('Core switching', 'Identifier', 'CORE-SW-%', NULL, 95, 'Its loss stops every site');
```

`IsExcluded = 1` keeps a node from starting an edge.

**Add an edge from another source** - a firewall rule, local administrators, a session on a host.
A name no node has becomes a node of that source:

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
- Group Policy objects and their links are not modelled yet.
