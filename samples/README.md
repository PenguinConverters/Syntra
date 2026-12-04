# Sample jobs

Complete job configurations to test a connector with and to start a production job from. Every
file is a whole job: source, target, anchor, soft delete and reconciliation, with a comment on
each setting that has to change.

| Folder | Jobs | Tables |
|---|---|---|
| `ActiveDirectory/` | `ADUser`, `ADGroup`, `ADComputer`, `ADOrganizationalUnit`, `ADGroupManagedServiceAccount`, `ADForeignSecurityPrincipals`, `ADMember`, `ADPermission`, `ADAllowedToDelegateTo` | The tables of the same names in `Consumer.AzureSQL.Database`; `ADResourceBasedDelegation` and `ADGroupManagedServiceAccountPasswordReader` also write `ADPermission` |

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
