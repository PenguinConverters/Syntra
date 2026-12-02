# Schema Designer

The schema designer answers one question before a synchronization exists: *what does this source
actually deliver, and what should the table for it look like?* It reads every entity of one
source, profiles the values of every property, and reports the schema it recommends.

It is an assistant. It writes nothing to any target and creates no table: the person who designs
the table takes the proposal, reviews it and builds the table.

> **An approximation.** The proposal is drawn from the data the source delivers now. The designer
> does not inspect the data types the source system declares, and data delivered later may differ
> from what it saw. Every output carries this caveat.

## Running

```bash
# Report only: target-agnostic
CMDSYNTRA --configuration=job.yaml --schema

# Add a Microsoft SQL Server table definition
CMDSYNTRA --configuration=job.yaml --schema --mssql

# State the key, name the table, analyse a sample
CMDSYNTRA --configuration=job.yaml --schema --mssql --key=objectGUID --table=ADUser --sample=5000
```

| Argument | Meaning |
|---|---|
| `--schema` | Run the designer in place of the target. The source is read; nothing is written anywhere |
| `--mssql` | Add a Microsoft SQL Server table definition to the report |
| `--key={a[,b]}` | The anchor: the immutable key of the source, in the order an index should take its properties |
| `--table={name}` | The table the proposal is made for |
| `--sample={count}` | Analyse this many entities instead of all |
| `--margin={percent}` | Room a recommended length leaves above the longest value seen. Default 25 |

The report goes to standard output and the log to standard error, so `> proposal.txt` captures the
report alone.

The job configuration needs only a `source` section. One run analyses one source: a job has one
provider, and the proposal is one table for what that provider delivers.

```yaml
objectNamespace: "ADUser"
source:
  type: "PenguinConverters.Syntra.Provider.ActiveDirectory"
  baseDN: "DC=corp,DC=example,DC=com"
  serverName: "dc01.corp.example.com"
  ldapFilter: "(&(objectClass=user)(objectCategory=person))"
```

### The anchor, and where it and the table name come from

A synchronized table has two keys, and they are not the same thing:

- `{Table}Id` is the **internal primary key**. The database generates it; no source knows it.
- The **anchor** is the key of the source that ties a source entity to its row: `objectGUID` for
  Active Directory, `id` for Entra ID. It is what the job states under `primaryKeys`. It has to be
  **immutable in the source** - a row is found again by it on every run - and it needs a **unique
  index** in the target, which the consumer looks for.

The designer can show that a property is unique in the data it read. It cannot show that the
source never changes it: a `sAMAccountName` or a distinguished name is unique today and renamed
tomorrow. A suggested anchor is therefore a candidate to confirm, and the designer puts
properties whose names say they change - counters, stamps, names, mail addresses, paths - behind
the others.

| | First choice | Otherwise | Otherwise |
|---|---|---|---|
| Anchor | `--key` | The `primaryKeys` of the job's `target` section, if the job has one | A property the designer finds to identify every entity, marked as a suggestion |
| Table name | `--table` | `tableName` of the `target` section | `objectNamespace`, or the name of the configuration file |

A job that already has a `target` section keeps it: the designer reads the table name, the
anchor under `primaryKeys` and the stated `properties` from it, including a column filled from another
property (`MemberId: "<%id%>"`) or with a constant (`ObjectClass: "Group"`). On a first
reconnaissance there is no target section yet, and the command line or the designer's suggestion
takes its place.

A stated anchor is checked against the data: the report says whether it identified every entity,
how many share theirs with another, and how many lack a value for it.

## The report

```
Schema proposal: ADUser
=======================
Entities analysed : 59,071
Properties        : 52
Anchor            : objectGUID (suggested: none was stated, and this property identified every entity; confirm the source never changes it)
Also unique       : objectSid, sAMAccountName, distinguishedName
Note              : An approximation drawn from the data delivered now. The data types the source system declares are not inspected.

Property           Filled  Kinds seen                Length  Range                                 Recommended
-----------------  ------  ------------------------  ------  ------------------------------------  ---------------------------
objectGUID *       100%    Guid                      36      59,071 distinct                       uuid, required
    - Delivered as text; every value reads as a GUID.
whenCreated        100%    DateTime                  28      2026-06-05 23:44 .. 2026-12-01 21:22  timestamp(0), required
badPasswordTime    99.9%   Integer                   1       0 .. 0                                integer (64-bit), optional
    - The provider delivers 64-bit integers, so 64 bits are recommended although every value seen fits 32.
    - Absent from 7 of 59,071 entities.
employeeID         99.1%   Integer 91.5%, Text 8.5%  7       1000001 .. 1051509                    text(16), optional
    - Values are of mixed kinds (Integer 53,569, Text 4,997), so text is recommended.
memberOf           98.4%   Array                     52-12995  up to 96 values                     text(unbounded), optional
    - Multi-valued, up to 96 values at once: stored as a JSON array, or better in a table of its own.
```

| Column | Says |
|---|---|
| Property | The property as the source spells it; `*` marks the anchor |
| Filled | The share of entities with a value. `100%` and `0%` are exact; `99.9%` means at least one is missing |
| Kinds seen | What the values hold, judged by content, with shares where kinds are mixed |
| Length | The shortest and longest value as text |
| Range | Smallest and largest number or date, the number of distinct values, or how many values a multi-valued property carried |
| Recommended | A type named without reference to any target system, and whether a value is required |

Below a property the report lists what speaks for or against the recommendation and, as `e.g.`,
a few of the values seen.

### How values are judged

Most sources deliver text. A REST API hands over `"2026-01-05T10:00:00Z"`, `"42"` and a GUID as
strings, so the designer reads a string for what it carries. It counts a string as a typed value
only in the one spelling that every target converts without guessing:

| Kind | Recognised as |
|---|---|
| Date, date and time | ISO 8601: `2026-01-05`, `2026-01-05T10:00:00Z`, `2026-01-05 10:00:00.123+01:00` |
| Whole number | Digits with an optional minus sign and no leading zero |
| Decimal | Digits, a decimal point, digits; no exponent, no thousands separator |
| Boolean | `true` or `false` |
| GUID | The hyphenated form |
| JSON | Text that parses as an object or array |

Anything else stays text: `007` is an identifier, `05.01.2026` and `1/5/2026` are ambiguous, and
`1,5` is a number in one country and two in another.

### How a type is recommended

| Values seen | Recommended |
|---|---|
| Only booleans | boolean |
| Only whole numbers | integer (32-bit); 64-bit when a value lies outside 32 bits, or when the provider delivers 64-bit integers |
| Whole numbers and decimals | decimal, sized for the most digits seen before and after the point, with two digits of headroom |
| Any floating-point number | float (double precision) |
| Only dates | date |
| Dates and times | timestamp, with 0, 3 or 7 digits for the fraction of a second; timestamp with offset when a value states an offset other than zero |
| Only GUIDs | uuid |
| Only binary values | binary |
| Mixed kinds, text, JSON, multi-valued | text, sized for the longest value plus the margin, rounded up to 16, 32, 64, … 4000, 8000 |

Three rules sit behind this table:

- **The sample is not the domain.** A whole number is never recommended below 32 bits, however
  small the values seen: a table that holds employee numbers 1 to 200 today meets number 4711
  tomorrow. Lengths leave room for the same reason.
- **Unicode only when seen.** Text is recommended as unicode when a character outside ASCII was
  seen. Plain `text` means only that none was seen so far; choose unicode where names or free text
  may arrive.
- **Missing means optional.** A property is optional when an entity lacks it, when a value is
  missing, or when a typed property holds an empty string, which a target stores as a missing
  value.

## The SQL Server definition

`--mssql` adds a script after the report:

- `CREATE TABLE` with named constraints: the standard columns of a synchronized table (`{Table}Id`,
  `{Table}Identity`, `{Table}Updated`, `{Table}UpdatedBy`, `{Table}Inserted`, `{Table}InsertedBy`,
  `{Table}Deleted`, `{Table}RowVersion`; see [naming conventions](naming-conventions.md)), one
  column per property, the internal primary key `PK_{Table}` on `{Table}Id`, and the unique
  constraint `UQ_{Table}_{anchor}` on the anchor, which creates its index.
- The `FOR UPDATE` trigger that keeps `{Table}Updated` and `{Table}UpdatedBy`.
- When the anchor is too long for an index, the script leaves the constraint out and says so,
  with the statement to run once its columns are shortened.
- As a comment, the `target` section of the job configuration that fills the table. A property
  whose name starts with the table name is listed under `properties`, because the consumer leaves
  such columns to the database unless they are stated.

| Recommended | SQL Server |
|---|---|
| boolean | `BIT` |
| integer (32-bit), (64-bit) | `INT`, `BIGINT` |
| decimal(p,s) | `DECIMAL(p, s)` |
| float | `FLOAT` |
| date, timestamp(n), timestamp with offset(n) | `DATE`, `DATETIME2(n)`, `DATETIMEOFFSET(n)` |
| uuid | `UNIQUEIDENTIFIER` |
| binary(n) | `VARBINARY(n)` or `VARBINARY(MAX)` |
| text(n), unicode text(n) | `VARCHAR(n)`, `NVARCHAR(n)`; `MAX` without a bound, and for unicode above 4000 |

The script is a starting point to review: drop the properties the table does not need, move
multi-valued properties into tables of their own, and widen what the business knows will grow.

## What it asks of a provider

The designer asks for every property by passing `PropertySelection.All` (`*`) as the selection:

| Provider | With `*` |
|---|---|
| RESTful and the connectors built on it | Sends no projection, so the API returns its default set |
| Entra ID | Sends no `$select`, so Graph returns its default set |
| Active Directory | Passes `*` to LDAP, which returns every attribute that has a value, constructed and operational attributes excepted |

A property the source returns only on request does not appear in the report. Where the provider
has a setting that names the properties to load (`propertiesToLoad`), list such properties there
to have them analysed; the provider then loads the listed ones, so for Active Directory list `*`
alongside them to keep the rest.
