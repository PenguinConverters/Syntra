# Dummy history

`SyntraDummyHistory.sql` fills the synchronized Active Directory tables of a test or demo
database with history: rows removed from the directory, `{Table}Deleted` set, **more of them than
there are live rows** (`@Factor` times as many, 1.5 by default). Reports on leavers, joiners and
trends, such as [`FN_S1IdentitySummary`](../../docs/identity-summary.md), then have something to
show on a database that was synchronized only recently.

**Run it against a test or demo database only.**

It is one script and names nothing of a particular directory: every dummy row is a copy of a live
row of the same table, so the history looks like the directory it is run on.

| Table | Dummy rows |
|---|---|
| `ADOrganizationalUnit`, `ADUser`, `ADComputer`, `ADGroup`, `ADGroupManagedServiceAccount`, `ADForeignSecurityPrincipals` | Copies with a new objectGUID, a new SID (RID above 100,000,000) and `~{n}` after the name and the first part of the distinguished name: `CN=Doe\, John~4711,OU=Sales,...`, `jdoe~4711@contoso.com`, `APP01~4711$` - in the organizational unit of the original |
| `ADMember` | The memberships of every copied object, with the copy as member |
| `ADPermission`, `ADAllowedToDelegateTo` | The entries of every copied object, on the copy |

A table that still has fewer than `@Factor` times its live rows gets more copies of its own rows.
`{Table}Deleted` lies in the last `@Months` months, `{Table}Inserted` 30 to `@MaxLifetimeDays`
days before it; the memberships and entries of an object share its dates.

## Settings

At the top of the script:

| Setting | Default | Is |
|---|---|---|
| `@Factor` | `1.5` | Dummy rows per live row, more than 1 |
| `@Months` | `24` | The months the removals are spread over, up to now |
| `@MaxLifetimeDays` | `1460` | The longest time a dummy row lived before it was removed |
| `@Marker` | `Syntra dummy history` | Written to `{Table}InsertedBy` and `{Table}UpdatedBy` of every dummy row |
| `@RemoveOnly` | `0` | `1` removes the dummy rows and adds none |
| `@BackdateLive` | `0` | `1` moves the `{Table}Inserted` of the live rows of the first synchronization back by up to `@MaxLifetimeDays` |

```bash
sqlcmd -S <server> -d <database> -I -i tools/DummyHistory/SyntraDummyHistory.sql
```

`-I` (quoted identifiers on) is needed by `sqlcmd`; SQL Server Management Studio and Azure Data
Studio have it on already. The script ends with the live, dummy and deleted rows of every table.

## Safe to repeat

A run first removes the dummy rows of an earlier run (`{Table}InsertedBy = @Marker`), so running it
again replaces the history instead of adding to it, and `@RemoveOnly = 1` takes it away. The live
rows are only read - the views `VA_*` and everything built on them, the security graph included,
see none of the dummy rows, as every one of them is deleted.

## Live rows and joiners

A database filled by one first synchronization has every live row inserted on the same day. With
history added, that day looks like the day all of today's accounts joined, and the months before
it have only the dummy accounts. `@BackdateLive = 1` spreads the `{Table}Inserted` of those live
rows over the `@MaxLifetimeDays` before the first synchronization, so that the population, the
joiners and the leavers of every month fit together. On a lab directory of 59,000 users it gives
some 92,000 users eighteen months ago, about 1,200-2,500 joiners and 3,700 leavers a month, and
today's 59,000.

That change cannot be undone: use it on a database whose data is itself a test or a demo. Rows
synchronized after the first day keep their dates.
