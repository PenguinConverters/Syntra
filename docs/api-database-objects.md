# Syntra - Database Objects for the API

The API has no code for any screen, report or operation. Whatever a client can do is a database
object the client was granted: a view or function to read, a procedure to execute. This page is
how to write those objects. The contract a client sees is in
[api-reference.md](api-reference.md).

## Three kinds of object

| To | Write | Reached with |
|---|---|---|
| read rows everybody with the grant may see | a view | `GET` |
| read rows that depend on who asks, or on arguments | an inline table-valued function | `GET` |
| change something | a stored procedure | `POST`, `PATCH`, `PUT`, `DELETE` |

A function cannot change data; SQL Server does not permit it. That is why every `GET` is safe to
repeat, to cache and to send to a readable secondary, by construction and not by discipline.

There is no read procedure. A read that seems to need one - a form with its fields and buttons,
a list scoped to the caller - is an inline function: the arguments scope it, and the columns can
be [nested content](#content-for-a-client).

## Access control

The session is the caller, so access is a matter of grants and of what an object returns.

- **Grant the object, not the tables.** A caller with `SELECT` on a function and nothing on the
  tables below it cannot go around the function: ownership chaining covers the tables as long as
  the objects have one owner and no dynamic SQL is involved.
- **Per-row access belongs in an inline function** that joins to the identity of the caller. A
  view can filter by the caller too, but it cannot take arguments.
- **Grant through database roles**, one per kind of consumer - a frontend, automation, a
  reporting tool - rather than to individual principals. Each consumer then sees its own surface
  in `$metadata`.
- **A caller that is not in the data is nobody.** A function that resolves the caller to a row
  returns nothing for a principal that has none. That is the correct answer, not an error.
- **What a client is shown is not what it may do.** A flag that greys out a button is a hint.
  The procedure behind the button checks the right again, checks that the row is still in the
  state the action applies to, and takes its decision values from a fixed list, never from the
  request as given.
- **Do the check and the change in one transaction**, and compare the row version when two
  callers can act on the same row.
- Built-in row-level security is the tool for a table that is granted directly, because it
  applies whichever way the table is reached. It also filters every other reader of the table,
  the synchronisation included, so it is not the default.

## Reading

### Inline only

Write table-valued functions inline (`RETURNS TABLE As RETURN SELECT …`). The optimiser merges an
inline function into the statement of the API, so the filter, the ordering and the page of a
request reach the indexes. A multi-statement function fills a table variable first; every
request then pays for the whole result, and the API does not serve such a function unless told
to.

For the same reason a predicate should not call a scalar function that reads data. Join to an
inline function instead.

### Arguments scope, the request refines

The API composes one statement over the object:

```sql
SELECT
    SRC.[Name],
    SRC.[Amount],
    SRC.[S1SampleId]
FROM
    [dbo].[FN_S1Sample_ByCategory](@p0, DEFAULT) As SRC
WHERE
    SRC.[Amount] > @p1
ORDER By
    SRC.[Amount] DESC,
    SRC.[S1SampleId] ASC
OFFSET
    @p3
ROWS FETCH NEXT
    @p2
ROWS ONLY;
```

So a function takes as arguments only what has to happen inside it: the scope of access, the
starting point of a recursion. Everything a client may filter, order or select by is a column,
and the request does the rest. Do not add a parameter per filterable column, and do not write
a parameter that matches everything by default (`LIKE @x` with `'%'`): such a predicate is
evaluated for every row whether or not the caller filtered.

An argument a request leaves out is passed as `DEFAULT`, so declare a default for every
parameter that is optional.

### Keys

A row that can be identified can be addressed (`api/Object/{key}`) and paged by seeking. The key
of an object is, in this order:

1. the primary key, for a table;
2. the columns named by the extended property `Syntra.Key`, comma-separated;
3. the column named after the entity followed by `Id` - `S1IdentityId` for `VW_S1Identity`,
   `VA_S1Identity` or `FN_S1Identity`.

A view over one table that selects `*` therefore has its key without doing anything. Declare
`Syntra.Key` where the convention does not reach: a union, a join, a function named after
something other than its entity. An object without a key still works; it is paged by position
and ordered by all its columns, which costs a sort over the whole result.

A key has to be unique in the result. A view that joins and can repeat a row has no key, whatever
its columns are called.

### Types

A value of a request is sent as a parameter of the type the column declares, so no comparison
converts a column. Keep it that way inside the object:

- compare columns of the same type and collation; a join between `VARCHAR` and `NVARCHAR`
  converts one side for every row;
- do not wrap a column in a function in a predicate;
- do not store dates as text.

A date and time without an offset is taken as UTC. Store UTC.

## Changing

### Names and methods

`SP_{Prefix}{Entity}[_{Qualifier}]_{VERB}` - the verb decides the method:

| Verb | Method |
|---|---|
| `_CREATE` | `POST` |
| `_UPDATE` | `PATCH` |
| `_MERGE` | `PUT` |
| `_DELETE` | `DELETE` |
| any other name | `POST` |

`PUT` is for a procedure that can be repeated with the same effect. To state a method the name
does not, set the extended property `Syntra.Method`.

### Parameters

A value arrives as the declared type of its parameter. A parameter the request leaves out is not
passed, so give it a default; SQL Server refuses the call when a parameter without one is
missing, and the API answers 400.

The catalog does not record which parameters have a default. Where a client has to know before
it calls, set the extended property `Syntra.Required` to `1` on the parameter.

### Errors

Raise an error with `THROW` and a number that states the outcome:

```sql
IF @@ROWCOUNT = 0
    THROW 50404, 'No such request.', 1;

IF @State <> 'Pending'
    THROW 50409, 'The request has already been decided.', 1;

IF @Allowed = 0
    THROW 50403, 'Only an approver of the request may decide it.', 1;
```

| Number | Status |
|---|---|
| 50400 to 50599 | The number minus 50000: `50403` is 403, `50404` is 404, `50409` is 409, `50422` is 422 |
| any other from 50000 | 400 |

The message of such an error is shown to the caller, so write it for the caller. The message of
any other error stays in the log.

Use `THROW`, not `RAISERROR` with a low severity. An error below severity 11 is an informational
message: the procedure carries on and the client is told it succeeded.

### Transactions

Start every procedure that writes with

```sql
SET NOCOUNT ON;
SET XACT_ABORT ON;
```

With `XACT_ABORT` on, an error rolls the transaction back where it is raised. Without it a
transaction stays open after the error. The API does roll back what a failed procedure left
behind before the connection is reused, but that is a safety net: until it runs, the locks are
held.

### Results

A procedure answers with its first result, its output parameters and its return value. The whole
answer is read before it is sent, and its size is limited, so a procedure returns the row it
changed, not a list. A list is a view or a function.

## Content for a client

A column whose name holds `=>` is a path into a nested object of the response. That lets a
function deliver, beside its data, what a client needs to present and act on it:

```sql
SELECT
    REQ.[S1ApprovalRequestId],
    REQ.[Headline],
    [Link=>Open=>.Address] = 'FN_S1FE_S1ApprovalRequest_Form',
    [Link=>Open=>.Method] = 'GET',
    [Link=>Open=>.Parameter=>@S1ApprovalRequestId] = REQ.[S1ApprovalRequestId],
    [Buttons=>Approve=>.Address] = 'SP_S1FE_S1ApprovalRequest_Decision_UPDATE',
    [Buttons=>Approve=>.Method] = 'PATCH',
    [Buttons=>Approve=>.IsActive] = ACC.[CanDecide]
```

- Segments are separated by `=>`. Give a member that describes its parent a leading dot
  (`.Method`), which keeps it apart from members that are data.
- Write every path the same way. A mistyped separator is a different, valid column name: nothing
  fails, the member just ends up somewhere else.
- A content column is not part of `$filter`, `$orderby` or `$select`, and is not listed in
  `$metadata`.
- What is the same for every row - a display name, a validation pattern - is not content. Put it
  on the column as an extended property, where it is read once.

## Describing an object

Extended properties are set beside the object in its `.sql` file and travel with it:

```sql
EXEC sys.sp_addextendedproperty
    @name = N'MS_Description', @value = N'Requests the caller has to decide.',
    @level0type = N'SCHEMA', @level0name = N'dbo',
    @level1type = N'FUNCTION', @level1name = N'FN_S1FE_S1ApprovalRequest_Pending';
```

| Property | On | Read as |
|---|---|---|
| `MS_Description` | object, column, parameter | Description in `$metadata`, OpenAPI and the object description |
| `Syntra.DisplayName` | object, column, parameter | `displayName` |
| `Syntra.Pattern` | column, parameter | `pattern`: a regular expression a value has to match |
| `Syntra.Key` | view, function | The key columns |
| `Syntra.Method` | procedure | The method it answers to |
| `Syntra.Required` | parameter | That a caller has to supply it |

Do not give a procedure a parameter that switches it between returning data and returning a
description of itself. The catalog describes every object, a procedure does one thing, and an
object with one result shape is one the database can describe.

## Not in an object

- **Dynamic SQL.** It breaks ownership chaining, so callers need grants on what lies below; it
  compiles a plan per value; and it turns every argument into a place where text becomes
  statement. The API composes the one statement that has to be composed, with parameters.
- **The identity of the caller as a parameter.** Who is asking comes from the session
  (`SUSER_SNAME()`, `SUSER_SID()`), never from the request.
- **Lists in a text column** that a predicate then searches with `LIKE`. A list is rows.
- **Names of environments, tenants, hosts or people.** A rule that holds for one installation is
  data in a table.
