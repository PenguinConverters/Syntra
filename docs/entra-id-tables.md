# Syntra - Entra ID Tables

`Consumer.AzureSQL.Database` holds one table per Microsoft Graph entity read from Entra ID,
named `EI{Entity}`. Each table has the standard columns of the
[naming conventions](naming-conventions.md#synced-entity-table-columns), an update trigger, the
base view `VW_EI{Entity}` and the view of active rows `VA_EI{Entity}`. The table, and every
column read from Graph, carries an `MS_Description` taken from the Graph definition of the
entity.

[samples/EntraID](../samples/EntraID) holds a complete job for every table, with the application
permission each one needs.

## Tables

| Table | Graph entity | Anchor |
|-------|--------------|--------|
| `EIAccessPackage` | accessPackage | `id` |
| `EIAccessPackageAssignmentRequest` | accessPackageAssignmentRequest | `id` |
| `EIAdministrativeUnit` | administrativeUnit | `id` |
| `EIApplication` | application | `id` |
| `EIAppRole` | appRole of an application, one row per application and role | `appId`, `id` |
| `EIAppRoleAssignment` | appRoleAssignment | `id` |
| `EIAuthenticationMethod` | authenticationMethod of a user, one row per user and method | `objectId`, `id` |
| `EIDevice` | device | `id` |
| `EIDirectoryAudit` | directoryAudit | `id` |
| `EIDirectoryRole` | directoryRole | `id` |
| `EIDomain` | domain | `id`, `EIDomainTenantId` |
| `EIGroup` | group | `id` |
| `EIMember` | members of a group, directory role or administrative unit | `objectId`, `id` |
| `EINamedLocation` | namedLocation (IP and country) | `id` |
| `EIOAuth2PermissionGrant` | oAuth2PermissionGrant | `id` |
| `EIOrganization` | organization | `id` |
| `EIOwner` | owners of a group, application or service principal | `objectId`, `id` |
| `EIRegisteredOwner` | registeredOwners of a device | `objectId`, `id` |
| `EIServicePrincipal` | servicePrincipal | `id` |
| `EIUser` | user | `id` |

In the relationship tables `EIMember`, `EIOwner` and `EIRegisteredOwner`, `objectId` is the object
that holds the relationship (the group, the owned application, the device), `id` the member or
owner, `ObjectClass` the kind of the holding object and `ODataType` the Graph type of the member
or owner.

## Columns

- **Tenant.** `EI{Entity}TenantId` holds the tenant the row was read from. Graph does not return
  it; the target section sets it, such as `EIUserTenantId: "<%Source:TenantId%>"`.
- **Names.** A column is named as Graph v1.0 spells the property. A property Graph offers in beta
  only says so in its description. `@odata.type` is stored as `ODataType`, since a name starting
  with `@` is an OData annotation in an API response.
- **Dates.** Graph `DateTimeOffset` properties are `DATETIME2`, in UTC.
- **Collections and complex types** are `NVARCHAR(MAX)` holding JSON.
- **Text.** Names and free text people write are `NVARCHAR`; identifiers and enumerations are
  `VARCHAR`. The columns that join to Active Directory - `userPrincipalName`, `mail`,
  `onPremisesSamAccountName`, `onPremisesDistinguishedName` - have the type of their `AD` column,
  so a join converts neither side.
- **Case-sensitive identifiers.** The `id` of an app role assignment and of a delegated permission
  grant is case-sensitive; its column uses the binary collation `Latin1_General_100_BIN2`.
- **Nullability.** Only the anchor and the `ODataType` of a relationship or authentication method
  are `NOT NULL`. A delta response leaves out a property that holds its default - an empty
  collection, a `false` flag such as `appRoleAssignmentRequired` - and the column then receives
  `NULL`, so the flags have no default and allow `NULL` as well.

## Delta jobs

A delta job reads `{endpoint}/delta` and keeps the delta token as its state: the first run reads
everything, each later run only what changed since. Group members ride along on the groups
delta as `members@delta`, removals included:

```yaml
Delta: true
Source:
  Type: "PenguinConverters.Syntra.Provider.EntraID"
  EndPoint: "groups"
  Delta: true
  Properties: { objectId: "<%id%>" }
  Children:
    - Property: "members@delta"
Target:
  TableName: "EIMember"
  PrimaryKeys:
    id:
    objectId:
  Properties:
    EIMemberTenantId: { Value: "<%Source:TenantId%>" }
    ODataType: { Value: "<%@odata.type%>" }
    ObjectClass: { Value: "Group" }
```

A delta pass sees a member added to or removed from a group, but not the memberships that go
with a deleted object: Graph reports a deleted group as removed without its `members@delta`,
and a deleted user does not appear in the delta of its groups at all. Those rows are removed
by a full pass over the same table, run less often, that reconciles deletions for the rows of
its own kind:

```yaml
Delta: false
Source:
  Type: "PenguinConverters.Syntra.Provider.EntraID"
  EndPoint: "groups"
  Properties: { objectId: "<%id%>" }
  Children:
    - EndPoint: "groups/<%objectId%>/members"
      Parameters: { "$select": "id" }
Target:
  TableName: "EIMember"
  PrimaryKeys:
    id:
    objectId:
  Properties:
    EIMemberTenantId: { Value: "<%Source:TenantId%>" }
    ODataType: { Value: "<%@odata.type%>" }
    ObjectClass: { Value: "Group" }
  ReconcileDeletions: true
  DeletionConstraints:
    ObjectClass: "Group"
```

`DeletionConstraints` keeps the pass to group memberships, so that the members of directory
roles and administrative units in the same table are left to their own synchronizations.

Owners follow the same pattern: `owners@delta` rides along on the delta of `groups`,
`applications` and `servicePrincipals`, one synchronization per kind writing `EIOwner` with its
own `ObjectClass` (`Group`, `Application`, `ServicePrincipal`).

App role assignments have no delta: the delta of `servicePrincipals` accepts
`appRoleAssignedTo` and `appRoleAssignments` in `$select` but returns neither, and a granted or
revoked assignment does not appear in it. `EIAppRoleAssignment` is kept by a full pass that
reconciles deletions:

```yaml
Delta: false
Source:
  Type: "PenguinConverters.Syntra.Provider.EntraID"
  EndPoint: "servicePrincipals"
  Properties: { resourceId: "<%id%>" }
  Children:
    - EndPoint: "servicePrincipals/<%resourceId%>/appRoleAssignedTo"
Target:
  TableName: "EIAppRoleAssignment"
  PrimaryKeys:
    id:
  Properties:
    EIAppRoleAssignmentTenantId: { Value: "<%Source:TenantId%>" }
  ReconcileDeletions: true
```

Some properties a full read returns are refused by the delta query of their endpoint; list their
columns under `ColumnsToIgnore`:

| Table | Columns a delta query refuses or that need further permissions |
|-------|-----------------------------------------------------------------|
| `EIUser` | `signInActivity`, `customSecurityAttributes` |
| `EIServicePrincipal` | `publisherName`, `preferredTokenSigningKeyThumbprint`, and the beta-only `createdDateTime`, `publishedPermissionScopes`, `preferredTokenSigningKeyEndDateTime`; `customSecurityAttributes` |
| `EIApplication` | the beta-only `onPremisesPublishing` |
