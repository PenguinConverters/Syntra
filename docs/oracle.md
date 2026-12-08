# Syntra - Oracle Connector

`Provider.Oracle` reads one table or view of an Oracle database, one entity per row. It talks to
the database through Oracle's managed ADO.NET provider (`Oracle.ManagedDataAccess.Core`), which
needs no Oracle client installation on Windows or Linux.

## A job

```yaml
ObjectNamespace: HR.EMPLOYEES-DELTA
Delta: true

Keyra:
  KeyFile: /etc/syntra/syntra.keyra

Source:
  Type: "PenguinConverters.Syntra.Provider.Oracle"
  ConnectionString:
    Value: "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.example.com)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCLPDB1)))"
    Protected: false
  Username: { Value: "SYNTRA_READER", Protected: false }
  Password: { Value: "<ciphertext>", Protected: true }
  TableName: HR.EMPLOYEES
  OffsetColumn: MODIFIED
  DeletedColumn: DELETED_AT
  Clause: "STATUS = 'A'"

Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  TableName: "HREmployee"
  PrimaryKeys:
    EMPLOYEE_ID:
```

| Setting | Meaning |
|---|---|
| `ConnectionString` | Any connection string the managed provider accepts: a connect descriptor, an EZConnect string (`oracle.example.com:1521/ORCLPDB1`) or a TNS alias. It may carry `User Id` and `Password` itself |
| `Username`, `Password` | The database account, sent as an `OracleCredential` beside the connection string so the password never becomes part of it. Both or neither |
| `TableName` | The table or view, written as Oracle reads it: `HR.EMPLOYEES` is upper-cased by the database, `"Hr"."Employees"` is taken as written |
| `OffsetColumn` | The column whose highest value marks how far a run has read |
| `DeletedColumn` | A column that marks a row as deleted when it holds a value |
| `Clause` | The condition of the `WHERE` clause; `1=1` when not set |
| `CommandTimeoutSeconds` | How long the query may run; `0`, the default, waits without limit |

Every setting with its description and example is also in the
[configuration generator](configuration-generator.md).

## The query

The provider sends one statement:

```sql
SELECT
    "EMPLOYEE_ID",
    "EMAIL",
    "MODIFIED",
    "DELETED_AT"
FROM
    HR.EMPLOYEES
WHERE
    (STATUS = 'A')
    AND "MODIFIED" > :metadata
```

- **Columns.** The columns are the properties the target asks for, quoted. A quoted Oracle
  identifier keeps its case, so a column created without quotes is asked for in upper case, and
  the target table names its columns the same way or maps them under `Properties`. The offset
  and deleted columns are always added. A target that asks for every property (the
  [Schema Designer](schema-designer.md)) gets `SELECT *`. A setting asked for as
  `Source:TableName` is no column; it is added to every entity from the configuration.
- **Clause.** `Clause` is inserted as written and is the place for a filter. It is configuration,
  not input, and is trusted as such.
- **Offset.** The offset of the previous run is always a bind variable, typed like the offset
  column, so Oracle compares it without converting the column and an index on it is used.

## Full and delta

Every run that reads an offset column stores the highest value it read as its metadata: a number,
a date, a timestamp or a text, with the type of the column. A run that reads no row keeps the
metadata of the previous run.

A **delta** run (`Delta: true`) that has such metadata reads only the rows above it: the provider
adds `AND "<OffsetColumn>" > :metadata` to the clause. A clause that places the offset itself
uses two placeholders instead, and the provider then adds nothing:

| Placeholder | Stands for |
|---|---|
| `<%OffsetColumn%>` | The name of `OffsetColumn` as configured, unquoted |
| `<%Metadata%>` | The bind variable `:metadata`: the offset of the previous run, `NULL` on the first run |

```yaml
  OffsetColumn: MODIFIED
  Clause: |
    "<%OffsetColumn%>" > NVL(<%Metadata%>, 0)
```

Any other placeholder in the clause stops the run with an error.

A delta run without metadata - the first one, or one whose stored offset was read from another
column than the one now configured - reads every row the clause admits.

A **full** run reads every row the clause admits and leaves deletion to the target:
`ReconcileDeletions` of `Consumer.AzureSQL` marks the rows deleted that the run no longer
delivered. A delta run cannot see a row that is gone; only a `DeletedColumn` delivers deletions
to it. With a `DeletedColumn` a row that holds a value there is delivered as deleted and every
other row as updated.

What an offset can and cannot do:

- A row whose offset column is not updated when the row changes is never read again by a delta
  run. The column has to be maintained by the application or a trigger.
- A transaction that commits after a run, but with an offset below the highest value that run
  read, is not read by the next delta run. Schedule a full run alongside the delta runs when the
  source has long transactions.
- A timestamp is kept to .NET precision, 100 nanoseconds. A column with finer fractions is
  rounded down, so the last rows of a run may be read once more, never missed.
- An offset column of another type - `RAW`, a `BLOB` - stores no offset, and every delta run
  reads every row.

## Numbers

Oracle `NUMBER` arrives as `decimal`. A value with more digits than `decimal` holds (28 to 29
significant digits) is rounded to fit instead of failing the run.

## Authentication

| Mode | How | Verified |
|---|---|---|
| Database account, credential | `Username` and `Password` | Not run against a database |
| Database account in the connection string | `User Id=...;Password=...` | Not run against a database |
| Operating system / Kerberos (`User Id=/`) | The managed provider's external authentication, configured in `sqlnet.ora` | Not run against a database |

No Oracle database was available while the connector was written. What is covered by tests is
everything between the result and the entities: the statement, the bind variable and its type,
the offset that is stored and read back, deletions, and the configuration. The connection, the
credential and the query itself have not been run against Oracle.
