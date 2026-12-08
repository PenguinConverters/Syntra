# Sample jobs

Complete job configurations to test a connector with and to start a production job from. Every
file is a whole job: source, target, anchor, soft delete and reconciliation, with a comment on
each setting that has to change.

| Folder | Jobs | Tables |
|---|---|---|
| `ActiveDirectory/` | `ADUser`, `ADGroup`, `ADComputer`, `ADOrganizationalUnit`, `ADGroupManagedServiceAccount`, `ADForeignSecurityPrincipals`, `ADMember`, `ADPermission`, `ADAllowedToDelegateTo` | The tables of the same names in `Consumer.AzureSQL.Database`; `ADResourceBasedDelegation` and `ADGroupManagedServiceAccountPasswordReader` also write `ADPermission` |
| `EntraID/` | One job per `EI` table, a delta and a full job where both are needed | The `EI` tables of `Consumer.AzureSQL.Database`, see [entra-id-tables.md](../docs/entra-id-tables.md) |

To write a job that has no sample, use the
[configuration generator](../docs/configuration-generator.md): it lists every setting of every
connector with its description, example and default.

## Using one

The samples name `corp.example.com` and `sql.example.com`. A job for a real environment names
real servers, so it does not belong in this repository: `samples/local/` is ignored by Git and is
where filled-in copies go.

```bash
# 1. Copy and fill in what is marked CHANGE: server, base DN, connection string, domain.
cp samples/ActiveDirectory/ADUser.yaml samples/local/ADUser.yaml

# 2. Look before writing: what the source delivers, and the table that fits it. Nothing is written.
CMDSYNTRA --configuration=samples/local/ADUser.yaml --schema

# 3. Synchronize.
CMDSYNTRA --configuration=samples/local/ADUser.yaml
```

The target tables come from the database project. Deploy `Consumer.AzureSQL.Database` to the
database the connection string names before the first run; a consumer writes to tables that
exist and creates none.

## From a sample to production

- **Secrets.** Protect the connection string and a bind password with Keyra and set
  `Protected: true`; see the [user guide](../docs/user-guide.md).
- **LDAPS.** Keep `Port: 636` and `SecureSocketLayer: true`. Port 389 is for a lab whose domain
  controllers have no certificate.
- **The anchor.** `PrimaryKeys` names the immutable key of the source. The samples use
  `objectGUID`, which a directory never changes; a job for another source needs its own.
- **Reconciliation.** `ReconcileDeletions` marks rows deleted that a run no longer finds, at most
  `DeletePercent` percent of the rows in scope per run (under `Thresholds`). `DeletionConstraints` keeps it to the rows of
  one domain when several domains share a table: set it to the value `ServerName` has.
- **Scope.** Narrow `BaseDN` and `LdapFilter` to what the job is meant to hold.
- **Schedule.** The service host runs a job on its `Schedule`; the console host runs it once.

## What the Active Directory jobs do

| Job | Reads | Anchor |
|---|---|---|
| `ADUser` | `(&(objectCategory=person)(objectClass=user))` | `objectGUID` |
| `ADGroup` | `(objectCategory=group)` | `objectGUID` |
| `ADComputer` | `(objectCategory=computer)` | `objectGUID` |
| `ADOrganizationalUnit` | `(objectCategory=organizationalUnit)` | `objectGUID` |
| `ADGroupManagedServiceAccount` | `(objectClass=msDS-GroupManagedServiceAccount)` | `objectGUID` |
| `ADForeignSecurityPrincipals` | `(objectClass=foreignSecurityPrincipal)` | `objectGUID` |
| `ADMember` | The `member` values of every group, one row each | group, member and domain |

Each job asks the directory for exactly the attributes its table has columns for. A column the
directory returns nothing for is reported as a warning at the end of a run and stays empty; that
is a statement about the data, not an error in the job.

`description` and `canonicalName` are declared multi-valued by the directory schema and held as
one value by the tables, so the jobs take the first value (`Attributes: { MultiValue: false }`).
`objectClass` is kept whole, as a JSON array.

Every job is a full synchronization. See [docs/active-directory.md](../docs/active-directory.md)
for every setting of the connector.

## What the Entra ID jobs do

Each job signs in as an app registration with a client secret, or, without `ClientId`, as the
managed identity of the host. The app needs the application permission each file names, with
admin consent; the jobs only read.

A job named `-DELTA` reads the delta query of its endpoint: the first run reads everything, each
later run only what changed, deletions included. A job named `-FULL` reads everything every time
and marks deleted what it no longer finds, for what Graph has no delta for and for what the delta
leaves out.

| Job | Reads | Application permission |
|---|---|---|
| `EIUser-DELTA` | `users/delta` | User.Read.All |
| `EIGroup-DELTA` | `groups/delta` | Group.Read.All |
| `EIApplication-DELTA` | `applications/delta` | Application.Read.All |
| `EIServicePrincipal-DELTA` | `servicePrincipals/delta` | Application.Read.All |
| `EIDevice-DELTA` | `devices/delta` | Device.Read.All |
| `EIDirectoryRole-DELTA` | `directoryRoles/delta` | RoleManagement.Read.Directory |
| `EIAdministrativeUnit-DELTA` | `directory/administrativeUnits/delta` | AdministrativeUnit.Read.All |
| `EIOAuth2PermissionGrant-DELTA` | `oauth2PermissionGrants/delta` | DelegatedPermissionGrant.Read.All |
| `EIMember-DELTA` | `members@delta` of `groups/delta` | GroupMember.Read.All |
| `EIMember-FULL` | `groups/{id}/members` | GroupMember.Read.All |
| `EIMember-DirectoryRole-FULL` | `directoryRoles/{id}/members` | RoleManagement.Read.Directory |
| `EIMember-AdministrativeUnit-FULL` | `directory/administrativeUnits/{id}/members` | AdministrativeUnit.Read.All |
| `EIOwner-{Kind}-DELTA` | `owners@delta` of `groups`, `applications`, `servicePrincipals` | Group.Read.All, Application.Read.All |
| `EIOwner-{Kind}-FULL` | `{endpoint}/{id}/owners` of the same | Group.Read.All, Application.Read.All |
| `EIRegisteredOwner-FULL` | `devices/{id}/registeredOwners` | Device.Read.All |
| `EIAppRole-FULL` | the `appRoles` of `servicePrincipals` | Application.Read.All |
| `EIAppRoleAssignment-FULL` | `servicePrincipals/{id}/appRoleAssignedTo` | Application.Read.All |
| `EIAuthenticationMethod-FULL` | `users/{id}/authentication/methods` | UserAuthenticationMethod.Read.All |
| `EIDomain-FULL` | `domains` | Domain.Read.All |
| `EIOrganization-FULL` | `organization` | Organization.Read.All |
| `EINamedLocation-FULL` | `identity/conditionalAccess/namedLocations` | Policy.Read.All |
| `EIDirectoryAudit-FULL` | `auditLogs/directoryAudits` | AuditLog.Read.All |
| `EIAccessPackage-FULL` | `identityGovernance/entitlementManagement/accessPackages` | EntitlementManagement.Read.All |
| `EIAccessPackageAssignmentRequest-FULL` | `identityGovernance/entitlementManagement/assignmentRequests` | EntitlementManagement.Read.All |

Run a `-FULL` job of a relationship less often than its `-DELTA` job, on the same table: Graph
does not report the memberships and owners of a deleted object or of a deleted member in the
delta, and the full job removes them. `ObjectClass` keeps each job to the rows of its own kind.
Access packages and their requests need a Microsoft Entra ID Governance or P2 licence in the
tenant; without one Graph answers 403 and the run writes nothing.
