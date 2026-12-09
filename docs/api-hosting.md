# Syntra - Hosting the API

The API is a transport. It authenticates a caller, opens a database session **as that caller**
and runs one statement on it. The identity the API itself runs under needs no right to any data.

Three deployments are supported. They are chosen together: the way a caller authenticates decides
the way the caller is carried into the database, and a mismatch is refused when the API starts.

| | Cloud | On-premises | SQL Server logins |
|---|---|---|---|
| `Authentication:Mode` | `Entra` | `Negotiate` | `Basic` |
| `Database:Mode` | `EntraOnBehalfOf` | `KerberosDelegation` | `SqlPassword` |
| Caller presents | Bearer token for the API | Kerberos ticket for the API | User name and password of its SQL Server login, over HTTPS |
| Session is opened with | A database token acquired on behalf of the caller | The Windows identity of the caller | That user name and password |
| Host | Windows or Linux | Windows | Windows or Linux |
| Database | Azure SQL, or SQL Server with Entra authentication | SQL Server in the domain | SQL Server or Azure SQL with SQL authentication enabled |

The connection string names the server and the database, nothing else. A user name, a password
or an `Authentication` keyword in it is refused at start, because every session is opened with
the identity of a caller. That holds for SQL Server logins too: the password comes from the
caller with each request, never from the configuration.

## What has been verified

Stated plainly, because a deployment should not rely on what was not run:

| Path | Verified by |
|---|---|
| Session opened as the Windows identity of the caller, through impersonation | Integration tests on SQL Server LocalDB |
| Session identity read back and compared with the caller after every open | The same tests |
| No session state, transaction or lock carried from one request to the next on a pooled connection | The same tests, with a pool of four connections |
| A cancelled read and a failed read leave the pool usable | The same tests |
| Session opened as the SQL Server login of the caller, with the password the caller sent | Integration tests on SQL Server LocalDB, with three logins of different grants |
| A wrong password, an unknown login, a password sent over HTTP, malformed credentials: status 401 | The same tests; a wrong password is refused also while the correct one has a pooled session |
| A changed password and a disabled login stop working once the pooled session has passed `ConnectionLifetimeSeconds` | The same tests |
| A password holding `;Database=master` does not change the connection string | The same tests: every login of the fixture has such a password |
| Two logins at once through a pool of four connections each see only themselves | The same tests |
| Each physical connection (`ClientConnectionId`) serves one login only, over 300 interleaved, concurrent opens of two logins with refused passwords among them, and the pool is reused | The same tests, through the real handler and connection factory |
| A shape held in the catalog cache is not revealed to a login without a grant | The same tests |
| Kerberos constrained delegation to a database on another host | **Not run.** Needs a domain, a service account with delegation and a SQL Server in that domain |
| Entra on-behalf-of for a user | **Not run.** Needs a tenant, an app registration and a database with Entra authentication |
| Entra application caller | **Not run.** Same |

The local tests exercise the same connection factory a Windows deployment uses, with one user and
without a second hop. They prove the mechanism, not a deployment. Run the
[checks below](#checking-a-deployment) against each environment before it serves callers.

## Cloud: Microsoft Entra ID

```json
{
  "Authentication": {
    "Mode": "Entra",
    "Scope": "user_impersonation",
    "ApplicationRole": "Syntra.AccessAsApp",
    "Entra": {
      "Instance": "https://login.microsoftonline.com/",
      "TenantId": "<tenant id>",
      "ClientId": "<client id of the API>",
      "Audience": "api://<client id of the API>"
    }
  },
  "Database": {
    "Mode": "EntraOnBehalfOf",
    "ConnectionString": "Server=example.database.windows.net;Database=Syntra;Encrypt=True;",
    "SqlScope": "https://database.windows.net/.default",
    "AllowApplicationCallers": false
  }
}
```

The API is a resource server, so it does not matter how the client obtained its token. What
matters is what the token says:

| The token carries | The caller is | The session |
|---|---|---|
| the delegated scope (`Authentication:Scope`) | a person, whatever flow signed them in: authorization code, device code, or another API acting on their behalf | Opened with a database token of that same person |
| the application role (`Authentication:ApplicationRole`) and no scope | an application: client credentials or a managed identity | See below |
| neither | not a caller | Refused |

**A person.** The API exchanges the token for a database token on behalf of the person. The
database sees the person: `SUSER_SNAME()` is their user principal name, and their grants apply.
The API registration needs the delegated permission to the database and a credential to perform
the exchange. Keep that credential out of `appsettings.json`: use a certificate or a federated
credential, which Microsoft.Identity.Web reads from the `Entra` section.

**An application.** A token without a user cannot be exchanged for one. With
`AllowApplicationCallers` off - the default - such a caller is refused with status 403. With it
on, the session is opened as the identity of the API, and every application caller shares that
one database identity. Grant it only the procedures applications are meant to call. A function
that resolves the current person returns nothing on such a session.

**No fallback.** When the exchange for a person fails, the request fails. It is never retried as
another identity.

When the identity provider requires the person to sign in again - a conditional access policy,
a revoked session - the answer is status 401 with a `WWW-Authenticate` header carrying the
claims challenge, which the client passes to its next sign-in.

Connections are pooled by token, so a pooled session is only reused for the token it was opened
with. `Database:ConnectionLifetimeSeconds` (default 300) closes a pooled connection instead of
reusing it once it is older than that, which bounds how long a session outlives a revoked token.

The token cache is held in memory, per instance. Several instances each perform their own
exchange; that costs round trips, not correctness.

## On-premises: Kerberos constrained delegation

```json
{
  "Authentication": { "Mode": "Negotiate" },
  "Database": {
    "Mode": "KerberosDelegation",
    "ConnectionString": "Server=sql01.corp.example.com;Database=Syntra;Encrypt=True;",
    "RequireKerberos": true
  }
}
```

```
Client ──ticket for HTTP/syntra-api──► API (service account, no database login)
                                        │ impersonates the caller while it opens the connection
                                        │ the domain issues a ticket for MSSQLSvc/sql01 on behalf of the caller
                                        ▼
                                   SQL Server: the session login is CORP\caller
```

### Directory

| What | Setting |
|---|---|
| Account of the API | A group managed service account, so no password is stored |
| Service principal name of the API | `HTTP/syntra-api.corp.example.com` on that account; with several nodes, the name clients use |
| Service principal name of the database | `MSSQLSvc/sql01.corp.example.com:1433` on the account SQL Server runs under, and one for the listener of an availability group |
| Delegation | On the account of the API: constrained delegation to the service principal name of the database, **Kerberos only** |
| Privileged accounts | "Account is sensitive and cannot be delegated", or membership in Protected Users |

**Kerberos only** is the setting that makes this the equivalent of acting on behalf of a caller:
the account of the API can obtain a ticket for the database only from a ticket the caller
actually presented. Delegation with protocol transition, and resource-based delegation, also let
a service obtain a ticket for a user who never signed in. Do not use them here.

### Host

- Windows. On Linux a caller authenticated with Negotiate is not a Windows identity that can be
  impersonated, and the API refuses to start a request.
- Run the API under the service account, as a Windows service or in IIS.
- Terminate TLS on the host, or pass it through the load balancer, so channel binding holds.
- Serve HTTP/1.1. Negotiate authenticates a connection and does not work over HTTP/2.

### Database

- Logins for groups of the domain, `CREATE LOGIN [CORP\Syntra-Users] FROM WINDOWS`, with grants
  given to database roles. The account of the API gets no login.
- A service that calls the API authenticates with its own account and is delegated like a
  person. It has its own login and its own grants, so application callers need no shared
  identity here.

### What the API does

- **NTLM is refused** (`RequireKerberos`). A caller authenticated with NTLM has no ticket to
  delegate; without the refusal the open would fail at the database as an anonymous logon.
  Status 403, code `KerberosRequired`. Turn it off only where the database runs on the same host.
- **The session is verified.** After the connection is opened, the login of the session is read
  back and compared with the security identifier of the caller. A session that belongs to
  somebody else is discarded with its pool, the request fails, and the event is logged as
  critical. This costs one round trip per request and is not optional.
- Connections are pooled by Windows identity.

## SQL Server logins: Basic authentication

For a database whose callers are SQL Server logins: a database without a domain or a tenant, or
a service account that exists only in SQL Server.

```json
{
  "Authentication": {
    "Mode": "Basic",
    "Basic": { "Realm": "Syntra", "RequireHttps": true }
  },
  "Database": {
    "Mode": "SqlPassword",
    "ConnectionString": "Server=sql01.example.com;Database=Syntra;Encrypt=True;"
  }
}
```

The caller sends `Authorization: Basic <base64 of user:password>`, in UTF-8, on every request.
The API keeps no list of users and no password: the database is the judge. A credential is
accepted when a session opened with it succeeds, and the session belongs to that login, with its
grants.

```
curl -u "syntra_reader:<password>" "https://syntra-api.example.com/api/VW_S1Session"
```

### What the API does

- **HTTPS only.** Credentials that arrive over plain HTTP are refused with status 401, even when
  they are right (`RequireHttps`). Behind a proxy that terminates TLS, apply its forwarded
  headers so the request counts as encrypted; turn the check off only where nothing but the
  proxy can reach the API.
- **The database decides.** A wrong password, an unknown login, a disabled or locked-out login,
  an expired password and a login without access to the database are all answered with status
  401 and the challenge `WWW-Authenticate: Basic realm="Syntra", charset="UTF-8"`. The reason is
  in the log, never in the answer, so the answer does not tell a missing login from a wrong
  password.
- **Pooling is that of SqlClient, and nothing else.** The API has no pool and no credential
  cache of its own. For each request it adds the user name and the password of the caller to
  the configured connection string. SqlClient reuses a connection only from its matching pool,
  and the pool key is the exact connection string, so every login and password has a pool of
  its own: a pooled session only ever goes back to the same account, and a wrong password never
  reaches a session opened with the right one. The integration tests verify the separation per
  physical connection.
- **Where the password is.** It is part of that connection string, in the memory of the API,
  for as long as SqlClient keeps the pool of that login. It is written by the connection string
  builder, which quotes it, so a password cannot add or change a keyword. It is never written to
  the configuration, a claim or the log, and `Persist Security Info` is off.
- **Revocation.** SqlClient discards a pooled session older than `ConnectionLifetimeSeconds`
  (default 300) when it returns to the pool, and the database checks the password on every new
  physical session. A changed password or a disabled login therefore stops working once the
  sessions pooled for it have passed that age: shortly after `ConnectionLifetimeSeconds`, by at
  most one request for each session still idle in the pool. With pooling off it stops with the
  next request.

### Database

- `CREATE LOGIN [syntra_reader] WITH PASSWORD = N'…', CHECK_POLICY = ON;` with a user in the
  database and grants given to database roles. Keep `CHECK_POLICY` on, so the lockout policy of
  the host limits how often a password can be guessed through the API.
- The server must allow SQL Server authentication (mixed mode). Azure SQL allows it unless the
  server is set to Entra-only authentication.

## Checking a deployment

Run these against every environment, and again after its delegation, its service principal
names or its app registration change.

1. **Who am I.** Create a view the caller may read:

   ```sql
   CREATE VIEW [dbo].[VW_S1Session]
   As
       SELECT
           SUSER_SNAME() As [Login],
           ORIGINAL_LOGIN() As [OriginalLogin],
           (SELECT [auth_scheme] FROM [sys].[dm_exec_connections] WHERE [session_id] = @@SPID) As [AuthScheme]
   ```

   `GET api/VW_S1Session` has to return the caller, not the account of the API. On-premises
   `AuthScheme` has to read `KERBEROS`; `NTLM` there means a service principal name is missing or
   duplicated. (`sys.dm_exec_connections` needs `VIEW SERVER STATE`; leave the column out where
   the caller does not hold it.)
2. **Two callers at once.** Have two different identities read that view in a loop, in parallel,
   with `Database:MaxPoolSize` set low. Each has to see only itself, every time.
3. **A caller without a grant** has to get status 404 for an object another caller can read.
4. **The account of the API** has to be unable to log in to the database at all (on-premises),
   or to hold only what application callers are meant to reach (cloud).
5. **A revoked caller.** Disable a test account and confirm its requests fail within
   `ConnectionLifetimeSeconds`.

## Settings

```json
{
  "Database": {
    "ConnectionString": "Server=…;Database=…;Encrypt=True;",
    "Mode": "EntraOnBehalfOf",
    "SqlScope": "https://database.windows.net/.default",
    "AllowApplicationCallers": false,
    "RequireKerberos": true,
    "ReadOnlyIntentForReads": false,
    "CommandTimeoutSeconds": 120,
    "ConnectTimeoutSeconds": 30,
    "MaxPoolSize": 100,
    "ConnectionLifetimeSeconds": 300
  },
  "Cors": { "AllowedOrigins": [ "https://syntra.example.com" ] }
}
```

| Setting | Effect |
|---|---|
| `ReadOnlyIntentForReads` | Opens the session of a `GET` with read-only intent, so an availability group can route it to a readable secondary. A secondary lags behind; leave it off where a read has to see the newest data |
| `MaxPoolSize` | Per caller, since every caller has a pool of their own |
| `Pooling` in `ConnectionString` | Pooling by SqlClient is on by default, and that is the recommended setting. `Pooling=false` in the connection string is kept as configured: every request then opens and closes a physical session of its own, which costs a login per request, and the API puts no pool of its own in its place. The API logs a warning at start when pooling is off. The connection string is the only place this is decided |
| `Cors:AllowedOrigins` | The origins a browser may call from. Empty means none |

Every session reports the application name `Syntra.Api` to the database.

## Logging

The API logs through `Microsoft.Extensions.Logging`, so the `Logging` section of the
configuration decides where entries go and from which level. The providers of the host are
active as on any ASP.NET Core application: the console, and on Windows the event log. The file
logger of Syntra is added when the configuration holds a `Logging:File` section, which the
`appsettings.json` that ships with the API does:

```json
{
  "Logging": {
    "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" },
    "File": {
      "LogLevel": { "Default": "Information" },
      "Folder": "Logs",
      "MaxFileSizeInMB": 10,
      "RetainPolicyFileCount": 30,
      "FormatterName": "default"
    }
  }
}
```

The settings of the file logger are those of the other hosts; see
[user-guide.md](user-guide.md). Remove the `File` section to log without files. The account the
API runs under needs the right to write to the folder; a relative folder is resolved against the
folder of the executable.

Every failed request is logged once, and the entry holds what the answer leaves out:

```
PATCH SP_S1Request_UPDATE for CORP\jane answered with 409 Duplicate, trace 0HNQLREFKJH43.
Database error 2627, state 1, severity 14, procedure dbo.SP_S1Request_UPDATE, line 31:
[2627] Violation of PRIMARY KEY constraint …
```

The caller received status 409, the code `Duplicate`, a message without any name of the database
and the trace identifier `0HNQLREFKJH43`. Search the log for that identifier to find the cause.

| Level | What |
|---|---|
| Error | A failure of the server (5xx), with the stack trace |
| Warning | A refused caller (401, 403); no database connection could be opened; a read that failed after its answer was begun |
| Information | Any other failure of a request (4xx), with the error of the database when there is one |

Set `Logging:File:LogLevel:Default` to `Warning` to keep the failures of requests out of the
files, or to `Information` to have them all.
