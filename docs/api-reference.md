# Syntra - API Reference

The Syntra REST API exposes the tables, views, table-valued functions and stored procedures of
one database. It holds no definition of any of them: what exists, what it is called and what it
takes is read from the database catalog while the API runs.

Two rules shape everything else.

- **The database session belongs to the caller.** A request runs on a connection opened as the
  person or service that made it. What that caller may read or execute is decided by the grants
  in the database, and so is which rows a function returns. The API adds no access rule of its
  own and cannot widen one. How the caller is carried into the database is described in
  [api-hosting.md](api-hosting.md).
- **A read never executes a stored procedure.** `GET` reaches tables, views and table-valued
  functions, none of which can change data. `POST`, `PATCH`, `PUT` and `DELETE` reach stored
  procedures, and nothing else. Neither rule has a setting.

How to write database objects for the API is described in
[api-database-objects.md](api-database-objects.md).

## Addresses

| Method | Address | Does |
|---|---|---|
| `GET` | `api` | Service document: everything the caller can address |
| `GET` | `api/$metadata` | Entity data model of the service (CSDL, XML) |
| `GET` | `api/openapi` | OpenAPI 3.0 description, converted from the same model, as JSON or YAML by the `Accept` header |
| `GET` | `api/openapi.json` `api/openapi.yaml` | The same OpenAPI description, in the format of the extension |
| `GET` | `api/$metadata/{object}` | Description of one object: kind, method, key, columns, parameters |
| `GET` | `swagger/` | Swagger UI over `api/openapi.json`, when `Api:SwaggerUI:Enabled` is on; see [Swagger UI](#swagger-ui) |
| `GET` | `api/{table or view}` | A page of rows |
| `GET` | `api/{table or view}({key})` or `api/{table or view}/{key}` | One row |
| `GET` | `api/{function}({arguments})` | A page of the rows a table-valued function returns |
| `POST` `PATCH` `PUT` `DELETE` | `api/{procedure}` | Executes a stored procedure |

`{object}` is the name of the database object. An object outside the default schema is addressed
as `schema.Name`; the schemas the API serves are listed in `Api:Schemas`, the first being the
default.

Every description lists only what the calling identity holds a permission on, because the
catalog shows a caller nothing else. Two callers therefore see two different services.

## Reading

### Query options

| Option | Meaning |
|---|---|
| `$filter` | Condition on the columns |
| `$orderby` | Columns to order by, each `asc` or `desc` |
| `$select` | Columns to return |
| `$top` | Rows per page; default 100, at most 1500. A larger value is refused, not reduced |
| `$count=true` | Adds the number of matching rows as `@odata.count` |
| `$skiptoken` | Position of a page, taken from a link of the previous answer |
| `$skip` | Rows to pass over; switches the request to paging by position |

Any other option that starts with `$` is refused with status 400, so a client never believes an
option was applied that was ignored.

### Filter

```
$filter=department eq 'Engineering' and enabled eq true
$filter=amount gt 100 or amount eq null
$filter=contains(displayName,'ada') and not startswith(mail,'svc-')
$filter=category in ('A','B')
$filter=created ge 2026-01-01T00:00:00Z
```

Supported: `eq ne gt ge lt le`, `and or not`, parentheses, `in`, comparison with `null`, and the
text functions `contains`, `startswith` and `endswith`. A comparison has a column on one side and
a value or a column on the other.

Every value becomes a parameter of the declared type of the column it is compared with. Nothing
from the request is written into the statement, and no comparison makes the database convert a
column - which is what keeps an index usable.

**A value has to fit the column it is compared with.** A parameter of the type of the column
would cut a longer text and round a finer number without a word, and the comparison would then
select rows nobody asked for. Such a value is refused with status 400 and the reason instead:

| Compared with | Refused |
|---|---|
| a character or binary column | a value longer than the column: `code eq 'ABCDEFGHIJK'` on `varchar(10)` |
| a `decimal` or `money` column | more decimal places than the column holds, or more digits in front of the point: `amount ge 100.004` on `decimal(9,2)` |
| `datetime2`, `datetimeoffset`, `time` | more decimal places of a second than the column holds |
| `datetime` | fractions of a millisecond; `smalldatetime`: seconds |
| a `rowversion` column | a value that is not eight bytes |

The same holds for the key of [one row](#one-row) and for a `$skiptoken`. Write the value as the
column holds it - `amount ge 100.00`, not `100.004` - and state the boundary with the operator.

### Reading changes

A table that carries a `rowversion` column can be read for what changed since the last read:

```
GET api/S1Request?$orderby=S1RequestRowVersion&$top=1000
GET api/S1Request?$orderby=S1RequestRowVersion&$filter=S1RequestRowVersion gt binary'AAAAAAAAB9E='
```

The first reads everything in the order it was changed; follow `@odata.nextLink` to the end and
keep the row version of the last row. The second reads what changed after it; keep the row
version of its last row in turn. A read that returns no row leaves the value as it is. The row
version column has to be among the selected columns, and the Base64 value is percent-encoded in
the address (`+`, `/` and `=`).

A read that orders or filters by a row version column **returns only what is committed below the
oldest change still open** (`MIN_ACTIVE_ROWVERSION()`). A change made by a transaction that is
still running carries a lower row version than changes committed after it began, and cannot be
seen yet. Without the bound, a caller would take the row version of a later change as its new
starting point and never read the earlier one. With it, the later changes are held back until
the transaction is committed, and the next read returns them all. The consequences:

- A change may appear one read later than it was committed, never out of order and never lost.
- The bound is that of the whole database: one transaction left open for a long time holds back
  the changes of every table until it ends.
- A row that was deleted does not appear. A table whose deletions have to be read marks the row
  as deleted instead of removing it, as the Syntra tables do with their `Deleted` column.

### Paging

A page carries links to its neighbours:

```json
{
  "@odata.context": "https://host/api/$metadata#VA_ADUser",
  "@odata.count": 1234,
  "value": [ { "ADUserId": "…", "displayName": "Ada" } ],
  "@odata.nextLink": "https://host/api/VA_ADUser?$top=100&$skiptoken=eyJ…",
  "@syntra.previousLink": "https://host/api/VA_ADUser?$top=100&$skiptoken=eyJ…"
}
```

A link holds the whole request - filter, ordering, selection - and a token with the position.
Nothing is kept between two pages, neither by the API nor by the database, and a client needs to
keep nothing but the link.

- **An object with a key is continued from a row.** The token holds the ordering values of the
  last row, and the next page is read with a condition that seeks behind them. The cost of a page
  does not grow with its distance from the start, and a row inserted or deleted elsewhere neither
  repeats nor hides a row.
- **The ordering is always total.** The key is appended to whatever `$orderby` states, so two
  rows are never tied.
- **An object without a key is continued by position**, ordered by every returned column so that
  the pages are stable. Declare a key where the object has one; see
  [api-database-objects.md](api-database-objects.md#keys).
- **The count is computed for the page that asks for it.** It is left out of the links, so
  following them does not count again.
- **One row more than the page is read**, which is how the API knows whether a next page exists
  without counting.
- `@odata.nextLink` is absent on the last page and `@syntra.previousLink` on the first.

A token belongs to the ordering it was issued for. Used with another `$orderby` it is refused.

### One row

`GET api/S1Identity('7f0a…')` or `GET api/S1Identity/7f0a…` returns the row as an object, or
status 404. A composite key is given by name: `api/Table(A='x',B=2)`. An object without a key
cannot be addressed this way.

### Functions

Arguments are given by name in parentheses. An argument the request leaves out takes the default
the function declares.

```
GET api/FN_ADGroup_Members(sAMAccountName='Domain Admins')?$top=50&$orderby=memberCn
GET api/FN_ADGroup_Members?@sAMAccountName='Domain Admins'
GET api/FN_ADGroup_Members(sAMAccountName=@name)?@name='Domain Admins'
```

Text is written in single quotes with an embedded quote doubled; numbers, `true`, `false` and
`null` are written bare. A name that is no parameter of the function is refused, so a mistyped
argument cannot silently fall back to a default.

Only inline table-valued functions are served. A multi-statement function materialises its whole
result before the first row; it is served only when `Api:AllowMultiStatementFunctions` is on.

### Names

A column is returned under its own name where that is a valid identifier. Any other character is
replaced by an underscore - `msDS-PrincipalName` is `msDS_PrincipalName` - in the response, in
`$metadata` and in every query option alike.

### Values

| Database type | In JSON |
|---|---|
| character types, `uniqueidentifier` | string |
| integer types, `decimal`, `money`, `float`, `real` | number |
| `bit` | `true` / `false` |
| `datetime`, `datetime2`, `smalldatetime` | string, ISO 8601, written as UTC |
| `datetimeoffset` | string, ISO 8601 with its offset |
| `date`, `time` | string |
| `binary`, `varbinary`, `rowversion` | string, Base64 |
| `NULL` | `null` |

`Accept: application/json;odata.metadata=none` leaves `@odata.context` out.

### Nested content

A column whose name holds `=>` is a path into a nested object. A function that returns

```sql
[Link=>Open=>.Method] = 'GET',
[Link=>Open=>.Parameter=>@S1IdentityId] = IDN.[S1IdentityId]
```

is answered with

```json
"Link": { "Open": { ".Method": "GET", ".Parameter": { "@S1IdentityId": "7f0a…" } } }
```

This is how a function hands a client structured content - a link, a form, a set of buttons -
beside its data. Such a column is written to the response and takes no part in `$filter`,
`$orderby` or `$select`. A column that has both a value and nested columns writes its value as
the member `.Value`.

## Executing a procedure

```
PATCH api/SP_S1ApprovalRequest_Decision_UPDATE
Content-Type: application/json

{ "S1ApprovalRequestId": "7f0a…", "Decision": "Approved", "Justification": "Reviewed." }
```

The body is a JSON object of parameter names and values; the leading `@` is optional. A
parameter may also be given in the query string as `@Name=value`, which suits `DELETE`. A
parameter the request leaves out is not passed, so the procedure applies its default. A name
that is no parameter of the procedure is refused.

Each value is sent as a parameter of the declared type. A JSON object or array given for a text
parameter is passed as JSON text.

A text or binary value longer than its parameter is refused with status 400, and so is a number
with more digits in front of the decimal point than the parameter holds: the procedure would
otherwise receive, and store, something else than was sent. Decimal places and fractions of a
second beyond the scale of the parameter are rounded, as the database rounds them. The same
holds for the arguments of a table-valued function.

### Which method

A procedure answers to exactly one method:

| The procedure | Answers to |
|---|---|
| carries the extended property `Syntra.Method` | the method it states |
| is named `…_CREATE` | `POST` |
| is named `…_UPDATE` | `PATCH` |
| is named `…_MERGE` | `PUT` |
| is named `…_DELETE` | `DELETE` |
| anything else | `POST` |

Any other method is answered with status 405 and an `Allow` header naming the right one.
`Syntra.Method` cannot state `GET`.

### Answer

```json
{
  "@odata.context": "https://host/api/$metadata#SP_S1Sample_CREATE",
  "value": [ { "S1SampleId": "7f0a…", "Name": "Ada" } ],
  "@syntra.output": { "Total": 251 },
  "@syntra.returnValue": 0
}
```

`value` holds the rows of the first result the procedure returns, `@syntra.output` its output
parameters and `@syntra.returnValue` its return value. Further results are read to their end and
left out.

The whole outcome is read before the answer is begun. An error the procedure raises at any
point - also after it returned rows - is therefore answered with a status, never with a page
that looks complete. The price is a size limit, `Api:MaxProcedureResponseBytes`: a large result
belongs in a view or a function, where it is streamed and paged.

When a procedure fails or the caller walks away, the API rolls back any transaction the
procedure left open before the connection returns to its pool.

## Descriptions

### `GET api/$metadata`

| Database object | In the model |
|---|---|
| Table or view with a key | Entity type and entity set |
| Table or view without a key | Function returning a collection |
| Table-valued function | Function returning a collection, its parameters optional |
| Stored procedure | Action, annotated with `Syntra.HttpMethod` |

Descriptions from `MS_Description` are written as `Org.OData.Core.V1.Description`.

A generic OData client invokes every action with `POST`. That holds for a procedure that answers
to `POST`; for the others the `Syntra.HttpMethod` annotation and the OpenAPI document state the
method.

### `GET api/openapi`, `api/openapi.json`, `api/openapi.yaml`

The same model converted to OpenAPI 3.0. A procedure is listed under the method it answers to; a
table, view or function under `GET` only. The document is built for each request from the
catalog the caller sees, like every other description.

The three addresses write one document; only its format differs:

| Request | Format | `Content-Type` |
|---|---|---|
| `GET api/openapi` with `Accept: application/json`, `*/*`, `application/*` or no `Accept` | JSON | `application/json; charset=utf-8` |
| `GET api/openapi` with `Accept: application/yaml`, `application/x-yaml`, `text/yaml`, `text/x-yaml` or `text/*` | YAML | `application/yaml; charset=utf-8` |
| `GET api/openapi.json` | JSON | `application/json; charset=utf-8` |
| `GET api/openapi.yaml` | YAML | `application/yaml; charset=utf-8` |

```
GET api/openapi
Accept: application/json

GET api/openapi
Accept: application/yaml
```

On `api/openapi` the `Accept` header is negotiated as HTTP defines it: each format takes the
quality of the most specific media range that covers it, the highest quality wins, and among
equal qualities the range listed first. `Accept: application/json;q=0, */*` therefore yields YAML.
Parameters such as `charset` are ignored. A header that leaves neither format a quality above zero
is answered with `406 NotAcceptable`, a malformed header with `400 BadRequest`. The answer carries
`Vary: Accept`.

`api/openapi.{extension}` ignores `Accept`. An extension other than `json` or `yaml` is answered
with `404`.

`openapi` and `openapi.{extension}` are addresses of the service, so a database object or schema
named `openapi` cannot be read through the API.

### Swagger UI

A browser page that renders `api/openapi.json` and sends requests from it (*Try it out*). It is
off by default:

```json
{
  "Api": {
    "SwaggerUI": { "Enabled": true, "RoutePrefix": "swagger" }
  }
}
```

| Setting | Default | Effect |
|---|---|---|
| `Api:SwaggerUI:Enabled` | `false` | Serves the page |
| `Api:SwaggerUI:RoutePrefix` | `swagger` | Path of the page, next to `api`: `https://syntra-api.example.com/swagger/` |

- **Each caller sees only what they may reach.** The page loads the same description every
  caller gets, so it lists only the objects that caller may reach, and every request from it
  runs on the caller's own database session.
- **The page itself is static and holds no data.** The API serves it without authentication.
  The description it loads, and every request it sends, is authenticated like any other
  request:
  - **Negotiate:** the browser signs in with Kerberos by itself. In IIS, Windows Authentication
    covers the whole site, the page included.
  - **Basic:** the browser asks for the user name and password of the SQL Server login once,
    and sends them with every later request.
  - **Entra:** refused at start. The description requires a bearer token, and the page has no
    way to obtain one before the description is loaded. Use a client that acquires the token
    itself, and give it `api/openapi.json`.
- **The page finds the description by a relative address** (`../api/openapi.json`), so it also
  works when the API is hosted under a path base, as an IIS application is.
- The page is served by `Swashbuckle.AspNetCore.SwaggerUI`, without the document generator of
  Swashbuckle. Microsoft ships no such page: `Microsoft.AspNetCore.OpenApi` only generates a
  description, and the API writes its own.

### `GET api/$metadata/{object}`

```json
{
  "name": "FN_S1Sample_ByCategory", "kind": "InlineFunction", "method": "GET",
  "key": [ "S1SampleId" ],
  "columns": [ { "name": "Amount", "column": "Amount", "type": "decimal", "edmType": "Edm.Decimal",
                 "precision": 9, "scale": 2, "nullable": false, "queryable": true, "content": false } ],
  "parameters": [ { "name": "Category", "parameter": "@Category", "type": "varchar", "maxLength": 20,
                    "output": false, "required": false, "supported": true } ]
}
```

`description`, `displayName` and `pattern` appear where the object, column or parameter carries
the matching extended property.

All descriptions carry an `ETag` and answer `304` to a matching `If-None-Match`.

## Errors

```json
{ "error": { "code": "BadRequest", "message": "…", "innererror": { "traceId": "…" } } }
```

Every failure is answered in this one format, whatever part of the request failed: the work of
an address, the authentication, an address nothing answers to. The `code` names the kind of
failure and does not change between versions; a client decides on it, not on the `message`. The
`message` is written for the person who made the request. The `traceId` is the key to the log.

| Status | Code | When |
|---|---|---|
| 400 | `BadRequest` | Malformed address or body, unsupported option, unknown column or parameter, a parameter the object takes is missing |
| 400 | `InvalidValue` | A value is not of the type of its parameter or column |
| 400 | `ValueOutOfRange` | A number or a date is outside the range of its parameter or column |
| 400 | `ValueTooLong` | A text is longer than its parameter or column |
| 400 | `ValueRequired` | A value that is required was not supplied |
| 400 | `NotComparable` | The column is of a type that cannot be filtered or ordered by |
| 400 | `TooManyValues` | The request holds more values than one statement can take |
| 400, or 400 to 599 | `DatabaseError` | An error a procedure raised itself; its message is the message of the procedure |
| 401 | `Unauthorized` | No valid credentials; the message names every way this deployment accepts |
| 401 | `InteractionRequired` | The identity provider requires the caller to sign in again |
| 401 | `LoginRefused` | The database refused the SQL Server login |
| 403 | `CallerModeNotEnabled` | The caller was authenticated in a way this deployment does not carry into the database |
| 403 | `Forbidden` | The caller is authenticated but not allowed to use the API |
| 403 | `DatabaseAccessDenied` | The caller has no login in the database, or the login is disabled |
| 403 | `ApplicationCallersNotAllowed`, `KerberosRequired`, `WindowsIdentityRequired` | The caller cannot be carried into the database in this deployment |
| 404 | `NotFound` | The object or row does not exist, **or the caller may not reach it** |
| 405 | `MethodNotAllowed` | The object does not answer to the method; `Allow` names the one it does |
| 406 | `NotAcceptable` | The `Accept` header of `api/openapi` names neither JSON nor YAML |
| 409 | `Duplicate` | A row with the same key or unique value already exists |
| 409 | `ConstraintViolation` | A foreign key or a check constraint refused the change |
| 409 | `ConcurrentChange` | Somebody else changed the data while the request ran |
| 413 | `RequestTooLarge` | The request is too large |
| 502 | `IdentityProviderError` | The identity provider did not issue the token the database needs |
| 503 | `Deadlock`, `LockTimeout` | The request lost against another one; `Retry-After` says when to try again |
| 503 | `DatabaseBusy` | Every pooled connection of the caller is in use; `Retry-After` |
| 503 | `DatabaseUnavailable` | The database cannot be reached, is failing over or is throttling; `Retry-After` |
| 503 | `DatabaseReadOnly` | The database does not accept changes at the moment; `Retry-After` |
| 504 | `Timeout` | The database did not answer in time |
| 507 | `InsufficientStorage` | The database or its log is full |
| 500 | `ServerError` | Anything else; the cause is in the log under the `traceId` |

A missing object and a denied permission are deliberately not told apart, so the answer does not
reveal which objects exist.

**What never reaches the caller.** The message of the database, with its names of tables,
columns and constraints, the error number, a stack trace or the name of a server. The one
exception is the message of an error a procedure raised itself with a number from 50000, which
is written for the caller; when the database adds an error of its own after it, only the message
of the procedure is passed on. A procedure chooses the status with the error number; see
[api-database-objects.md](api-database-objects.md#errors).

**What reaches the log.** Every failure, once, with the method, the address, the caller, the
status, the code and the `traceId`. An error of the database is logged with its number, state,
severity, procedure and line and with every message it carries. A failure of the server (5xx) is
logged as an error with its stack trace, a refused caller (401, 403) as a warning, any other
failure of a request as information. Where the log goes is described in
[api-hosting.md](api-hosting.md#logging).

A read is streamed, so its status is sent before all rows are read. When a read fails after
that, the connection is aborted: the client sees an incomplete answer and never a truncated page
that parses.

## Settings

```json
{
  "Api": {
    "Schemas": [ "dbo" ],
    "DefaultPageSize": 100,
    "MaxPageSize": 1500,
    "CatalogRefreshSeconds": 60,
    "AllowMultiStatementFunctions": false,
    "MaxProcedureResponseBytes": 33554432
  }
}
```

The shape of an object is held for `CatalogRefreshSeconds` and is the same for every caller.
Holding it grants nothing: the database checks the permission of the caller on every execution.
A held shape is handed only to a caller the database lets see the object (`OBJECT_ID` on the
session of the caller), so a description, an `Allow` header or a parameter error never reveals
an object to a caller without a permission on it.
An object altered in the database is picked up when that time has passed, or at once after a
statement against it failed.

The `Database` and `Authentication` sections are described in [api-hosting.md](api-hosting.md).
