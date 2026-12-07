# Syntra - Entra ID Tables

`Consumer.AzureSQL.Database` holds one table per Microsoft Graph entity read from Entra ID,
named `EI{Entity}`. Each table has the standard columns of the
[naming conventions](naming-conventions.md#synced-entity-table-columns), an update trigger, the
base view `VW_EI{Entity}` and the view of active rows `VA_EI{Entity}`. The table, and every
column read from Graph, carries an `MS_Description` taken from the Graph definition of the
entity.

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
- **Nullability.** Only the anchor, the `ODataType` of a relationship or authentication method,
  and flags Graph always returns are `NOT NULL`. Everything else may be absent from a response.
