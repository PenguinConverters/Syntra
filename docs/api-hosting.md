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

One API can also accept several of these at once, for example Windows for people and a SQL
Server login for a scheduled job: see [Several ways at once](#several-ways-at-once). Each request
still uses exactly one, and its session is opened the way that belongs with it.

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
| Windows and a SQL Server login on one API: a request without a header runs as the Windows account, one with a Basic header as the login, also many of both at once | Integration tests on SQL Server LocalDB, with the Windows account of the test process standing in for the Negotiate handshake |
| No physical connection serves both ways, over 200 interleaved, concurrent opens | The same tests |
| A wrong password, and a bearer token while Entra is off, are answered with status 401 and never run as the Windows account the request also comes from | The same tests |
| Several ways at once behind IIS (*Anonymous* and *Windows Authentication* both on): a request without credentials gets the 401 of the API with its challenges, a Basic request with an unknown login is refused as Basic | A lab site in IIS. **Not run:** Kerberos and a SQL Server login on the same site, and the Basic prompt on macOS with `Negotiate:Kerberos`; see [In IIS](#in-iis) |
| Entra together with another way | **Not run.** Needs a tenant |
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

### Service principal names and delegation

Run as a domain administrator, or as an account allowed to write `servicePrincipalName` and
`msDS-AllowedToDelegateTo`. The examples use the domain `CORP`, the API name
`syntra-api.corp.example.com`, the group managed service account `svc-syntra-api$`, and SQL Server
`sql01.corp.example.com` on port 1433, running as `svc-sql01`.

**1. Service principal names of the API.** Register the name clients type in the URL, both
fully qualified and short. When the API runs in IIS under `ApplicationPoolIdentity` or
`NetworkService`, register the names on the computer account (`CORP\WEB01$`) instead.

```cmd
setspn -S HTTP/syntra-api.corp.example.com CORP\svc-syntra-api$
setspn -S HTTP/syntra-api CORP\svc-syntra-api$
```

- `-S` checks the whole forest for a duplicate before it adds the name. Never use `-A`, which
  skips that check. With a duplicate, the client falls back to NTLM, and the API answers status
  403 `KerberosRequired`.
- The service class is `HTTP` for HTTPS as well. A port belongs in the name only when clients
  type it in the URL: `HTTP/syntra-api.corp.example.com:8443`.
- A computer account already holds `HOST/WEB01`, which covers `HTTP/WEB01`. Register an
  `HTTP/` name only for an alias such as a DNS CNAME or a load balancer name, and never for the
  host name on a service account.
- Point the DNS name of the API at the host with an **A record**. Behind a CNAME, the client
  asks for a ticket for the name the CNAME points to.

**2. Service principal names of SQL Server.** SQL Server registers them itself only when its
service account may write its own `servicePrincipalName`. Otherwise register them:

```cmd
setspn -S MSSQLSvc/sql01.corp.example.com:1433 CORP\svc-sql01
setspn -S MSSQLSvc/sql01.corp.example.com CORP\svc-sql01
```

For a named instance, also register `MSSQLSvc/sql01.corp.example.com:<instance name>`. For an
availability group, register its listener name on the account of every replica.

**3. Constrained delegation, Kerberos only.** Allow the account of the API to delegate to the
SQL Server names, and to nothing else:

```powershell
Set-ADServiceAccount svc-syntra-api -Add @{ 'msDS-AllowedToDelegateTo' = @(
    'MSSQLSvc/sql01.corp.example.com:1433',
    'MSSQLSvc/sql01.corp.example.com') }
Set-ADAccountControl -Identity 'svc-syntra-api$' -TrustedForDelegation $false -TrustedToAuthForDelegation $false
```

- `TrustedToAuthForDelegation $false` is the *Use Kerberos only* setting, with no protocol
  transition.
- `TrustedForDelegation $false` turns off unconstrained delegation.
- For a computer account, use `Set-ADComputer WEB01 -Add @{ … }` with the same values. In
  *Active Directory Users and Computers*, the setting is on the *Delegation* tab: *Trust this
  user for delegation to specified services only*, then *Use Kerberos only*.

**4. Check.**

```cmd
setspn -L CORP\svc-syntra-api$
setspn -Q HTTP/syntra-api.corp.example.com
setspn -Q MSSQLSvc/sql01.corp.example.com:1433
setspn -X -F
```

- `-L` lists the names of an account.
- `-Q` finds the account that holds a name. Each name must belong to exactly one account.
- `-X -F` reports duplicates across the forest. It has to report none.

```powershell
Get-ADServiceAccount svc-syntra-api -Properties msDS-AllowedToDelegateTo, TrustedForDelegation, TrustedToAuthForDelegation
```

On a client, after a call to the API:

- `klist get HTTP/syntra-api.corp.example.com` has to return a ticket.
- `klist purge` clears cached tickets after a name or the delegation changed. On the API host,
  restart the application pool as well.

Changes reach the other domain controllers with replication, and tickets already issued stay
valid until they expire (10 hours by default). Clear them with `klist purge` rather than
waiting.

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

## Several ways at once

A person signs in with Windows and works as themselves, while a scheduled job calls the same API
with its own SQL Server login: `Authentication:Modes` names every way the API accepts.

```json
{
  "Authentication": {
    "Modes": [ "Negotiate", "Basic" ],
    "Basic": { "RequireHttps": true }
  },
  "Database": {
    "ConnectionString": "Server=sql01.corp.example.com;Database=Syntra;Encrypt=True;",
    "RequireKerberos": true
  }
}
```

`Modes` wins over `Mode`. `Database:Mode` is not read with it: each way decides how its caller
reaches the database, exactly as in its own deployment above. Any combination of `Negotiate`,
`Entra` and `Basic` is allowed; a way named twice stops the API at start.

### One way per request

The `Authorization` header of a request decides which way authenticates it, and only that way:

| The request carries | Authenticated by | Session opened |
|---|---|---|
| `Authorization: Bearer <token>` | Entra | on behalf of the person, or as the API for an application |
| `Authorization: Basic <base64 of login:password>` | the SQL Server login | as that login |
| `Authorization: Negotiate` or `NTLM`, or no header | Windows | as the Windows account, through Kerberos delegation |
| a scheme of a way that is not enabled, or any other | nothing | status 401 |

**There is no fallback.** A wrong password, an expired token or a scheme that is not enabled is
answered with status 401; the request is never tried again as another way, and never as the
Windows account the connection may also come from. A request without a header goes to Windows
because a connection Windows has authenticated carries none on later requests, and because IIS
authenticates before the API sees the request.

The session of each way comes from a pool of its own: Windows sessions use integrated security,
Entra sessions a token, SQL Server logins their user name and password. A connection opened for
one way is never handed to another.

### What a caller is told

A request that has not authenticated is answered with status 401 and a challenge for every
enabled way, Basic last:

```
WWW-Authenticate: Negotiate
WWW-Authenticate: Basic realm="Syntra", charset="UTF-8"
```

A browser on a computer in the domain signs in with Windows without asking. Anywhere else it
offers the Basic prompt, which takes a SQL Server login, not a Windows password, as long as no
NTLM is offered: see [In IIS](#in-iis). A request that presented a way is challenged for that way
only; behind IIS, IIS adds its own Windows challenges to every 401. The body names every enabled
way and how to send the login without waiting for a prompt:

```json
{ "error": { "code": "Unauthorized",
  "message": "The request carries no valid credentials. Sign in with Windows (Negotiate), or send 'Authorization: Basic <base64 of login:password>' with a SQL Server login, over HTTPS.",
  "innererror": { "traceId": "…" } } }
```

### A scheduled job

The job sends its login with the first request. It does not wait for the challenge: on a site
that also offers Windows, a client that answers challenges may try its credentials with Windows
first.

```powershell
# Stored once, as the account the job runs under: Get-Credential | Export-Clixml C:\Jobs\svc_reports.xml
# Windows protects the password in that file for this account on this computer only.
$credential = Import-Clixml -Path 'C:\Jobs\svc_reports.xml'

# PowerShell 7: -Authentication Basic sends the header at once.
Invoke-RestMethod -Uri 'https://syntra-api.corp.example.com/api/VW_S1Session' -Authentication Basic -Credential $credential

# Windows PowerShell 5.1: -Credential waits for a challenge, so the header is set by hand.
$pair = 'svc_reports:' + $credential.GetNetworkCredential().Password
$headers = @{ Authorization = 'Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($pair)) }
Invoke-RestMethod -Uri 'https://syntra-api.corp.example.com/api/VW_S1Session' -Headers $headers
```

```
curl -u "svc_reports:<password>" https://syntra-api.corp.example.com/api/VW_S1Session
```

`curl -u` sends the header at once. A .NET `HttpClient` sets `Authorization` on the request
itself, not through a `NetworkCredential`. Never write the password into the script; keep it
protected on the host of the job, as above or with Keyra.

### In IIS

A site that serves Windows next to another way needs **both** *Anonymous Authentication* and
*Windows Authentication* on. With *Anonymous* off, IIS answers every request that brings no
Windows credentials with status 401 before the API sees it, so a Basic or bearer caller can never
reach it; a client that answers the challenge signs in with Windows instead, which ends in status
403 `KerberosRequired` when it uses NTLM. With both on, IIS lets such a request through, and
authenticates a request that brings a Negotiate ticket before handing it on. *Basic
Authentication* of IIS stays off, as for a SQL Server login alone. Everything else is as for each
way above: the application pool runs as the service account, and `useAppPoolCredentials` is on.

**Offer Kerberos only, not NTLM.** With *Windows Authentication* on, IIS adds its own challenges
to every 401 the API answers, also to the answer of a failed Basic request:

```
WWW-Authenticate: Basic realm="Syntra", charset="UTF-8"
WWW-Authenticate: Negotiate
WWW-Authenticate: NTLM
```

A browser prefers Negotiate and NTLM to Basic, whatever their order. On a computer outside the
domain, a Mac for example, it has no Kerberos ticket, falls back to NTLM and shows a login box that
asks for a **Windows** account; the API refuses NTLM with `KerberosRequired`
(`Database:RequireKerberos`). Set the providers of *Windows Authentication* to
`Negotiate:Kerberos` only. A browser that cannot use Kerberos then falls back to the Basic prompt,
where the SQL Server login works, and a browser in the domain still signs in without asking.

The authentication sections are locked for `web.config` by default, so they are set in
`applicationHost.config` for the site, with `-Location`. As administrator, one line at a time,
for a site named `Api`:

```powershell
$a = 'system.webServer/security/authentication/anonymousAuthentication'
Set-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Location 'Api' -Filter $a -Name enabled -Value $true
$p = 'system.webServer/security/authentication/windowsAuthentication/providers'
Remove-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Location 'Api' -Filter $p -Name '.' -AtElement @{value='NTLM'}
Remove-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Location 'Api' -Filter $p -Name '.' -AtElement @{value='Negotiate'}
Add-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' -Location 'Api' -Filter $p -Name '.' -Value @{value='Negotiate:Kerberos'}
Restart-WebAppPool -Name 'Api'
```

`-PSPath 'IIS:\Sites\Api'` without `-Location` writes into the `web.config` of the site and fails
with *This configuration section cannot be used at this path*. `-Location` with an empty value
writes the default of the whole server instead of the site's setting.

A script or job still sends the Basic header with its first request, as above: it does not wait
for a prompt.

**What has run in IIS.** On a lab site with *Anonymous* and *Windows Authentication* both on:
a request without credentials is answered by the API with status 401, the instruction and the
challenges above, and a Basic request with an unknown login is refused as Basic, with status 401,
not taken as a Windows sign-in. **Not run yet:** a Windows sign-in with Kerberos and a SQL Server
login over Basic on the same site, and the Basic prompt of a browser on macOS after the
providers are set to `Negotiate:Kerberos`. Check them before the site serves callers: a browser
in the domain has to sign in without a prompt and `VW_S1Session` has to show its Windows account,
and `curl -u` with a login has to show the login.

## Hosting in IIS

IIS runs the API through the ASP.NET Core Module (`AspNetCoreModuleV2`). IIS does not ship it.

1. **Install the ASP.NET Core Hosting Bundle** for .NET 10 on the server, after IIS. It installs
   the module, and the runtime too. A self-contained publish still needs the module. Then restart
   IIS: `net stop was /y`, then `net start w3svc`. Without the module, IIS cannot read the
   `<aspNetCore>` element in `web.config` and answers every request with **HTTP 500.19, error
   code `0x8007000d`**. Check that
   `%windir%\System32\inetsrv\config\schema\aspnetcore_schema_v2.xml` exists.
2. **Application pool:** `.NET CLR version` set to *No Managed Code*. Its identity is the account
   of the API: the service account on-premises.
3. **Site:** HTTPS binding with a certificate, pointing at the publish folder.

`dotnet publish` writes the `web.config`. It holds the `<aspNetCore>` element and nothing else.

### The connection string

The API reads `Database:ConnectionString`, never `<connectionStrings>` in `web.config`. ASP.NET
Core does not read that section, so a connection string placed there is ignored. Set it in one of
these places:

- **`appsettings.Production.json` in the publish folder (recommended).** IIS runs the API in the
  `Production` environment, and ASP.NET Core reads that file on top of `appsettings.json`. The
  project does not ship it, so no publish overwrites it. Keep every setting of the server there,
  and only those settings:

  ```json
  {
    "Database": {
      "ConnectionString": "Server=sql01.corp.example.com;Database=Syntra;Encrypt=True;",
      "Mode": "KerberosDelegation"
    },
    "Authentication": { "Mode": "Negotiate" }
  }
  ```

- `appsettings.json` in the publish folder, as shown under [Settings](#settings). Every publish
  replaces it with the copy in the project, which holds placeholders.
- An environment variable on the `<aspNetCore>` element. The colon becomes a double underscore.
  Environment variables override `appsettings.json`.

  ```xml
  <aspNetCore processPath="dotnet" arguments=".\PenguinConverters.Syntra.Api.dll" hostingModel="inprocess">
    <environmentVariables>
      <environmentVariable name="Database__ConnectionString" value="Server=sql01.example.com;Database=Syntra;Encrypt=True;" />
    </environmentVariables>
  </aspNetCore>
  ```

  A publish overwrites `web.config` with its own copy, which drops these variables. Set them again
  after every publish, or keep the connection string in `appsettings.json`.

Either way, the connection string names only the server and the database (see above).

### Authentication in IIS

IIS has to authenticate exactly as the API expects for the chosen `Authentication:Mode`; see
the table of IIS settings under [Authentication reference](#authentication-reference).

### The log folder

The file logger writes to `Logging:File:Folder` (`Logs` in the publish folder) and creates it at
start. The account of the pool has no write access to `C:\inetpub\wwwroot`. Without the folder
and that access, the API fails at start with `UnauthorizedAccessException: Access to the path
'…\Logs' is denied`, and IIS answers HTTP 500.30. Create the folder and grant the pool account
*Modify* on it:

```cmd
mkdir C:\inetpub\wwwroot\Api\Logs
icacls C:\inetpub\wwwroot\Api\Logs /grant "IIS AppPool\SyntraApi:(OI)(CI)M"
```

With `ApplicationPoolIdentity`, the account is `IIS AppPool\<name of the pool>`. Otherwise
grant the service account.

### Kerberos under ApplicationPoolIdentity

On the network, a pool running as `ApplicationPoolIdentity` acts as the computer account
(`CORP\WEB01$`):

- The host name needs no `HTTP/` service principal name, because `HOST/` covers it.
- Delegation is set on the computer account:

  ```powershell
  Set-ADComputer WEB01 -Add @{ 'msDS-AllowedToDelegateTo' = @('MSSQLSvc/sql01.corp.example.com:1433', 'MSSQLSvc/sql01.corp.example.com') }
  ```

  It is Kerberos only, as for a service account. Every other process that runs as the computer
  account can then delegate to that database as well. A dedicated service account (gMSA) keeps
  the API apart, and is the recommended setup outside a lab.
- After the change, clear the tickets of the computer account so it fetches new ones, then
  restart the pool:

  ```cmd
  klist -li 0x3e7 purge
  klist -li 0x3e4 purge
  ```

### When it does not start

Set `stdoutLogEnabled="true"` in `web.config`, create the `logs` folder, give the account of the
pool write access to it, and repeat the request. A start failure, such as a refused connection
string or a mismatch between `Authentication:Mode` and `Database:Mode`, is written there and to
the *Application* event log as **HTTP 500.30**. HTTP 500.19 is never the API itself: the error
comes from IIS, before the API is loaded.

## Authentication reference

Every setting that decides how a caller authenticates and how the caller reaches the database,
in one place. Two settings choose the configuration, and they must belong together. Any other
pair is refused when the API starts:

| `Authentication:Mode` | `Database:Mode` | Caller sends |
|---|---|---|
| `Entra` (default) | `EntraOnBehalfOf` (default) | `Authorization: Bearer <token for the API>` |
| `Negotiate` | `KerberosDelegation` | `Authorization: Negotiate <Kerberos ticket>` |
| `Basic` | `SqlPassword` | `Authorization: Basic <base64 of user:password>`, over HTTPS |

### Settings

| Setting | Default | Used by | Effect |
|---|---|---|---|
| `Authentication:Mode` | `Entra` | all | How a caller authenticates: `Entra`, `Negotiate` or `Basic` |
| `Authentication:Modes` | none | all | Every way a caller may authenticate, when there is more than one. Wins over `Mode`; `Database:Mode` is then not read. See [Several ways at once](#several-ways-at-once) |
| `Authentication:Scope` | `user_impersonation` | Entra | Delegated scope a token of a person has to carry |
| `Authentication:ApplicationRole` | `Syntra.AccessAsApp` | Entra | Application role a token of an application has to carry |
| `Authentication:Entra:Instance` | none | Entra | Authority host, `https://login.microsoftonline.com/` |
| `Authentication:Entra:TenantId` | none | Entra | Tenant of the API registration |
| `Authentication:Entra:ClientId` | none | Entra | Client id of the API registration |
| `Authentication:Entra:Audience` | none | Entra | Audience the token has to be issued for, `api://<client id>` |
| `Authentication:Entra:ClientCredentials` | none | Entra | Credential of the API for the on-behalf-of exchange: certificate or federated credential, never a secret in the file |
| `Authentication:Basic:Realm` | `Syntra` | Basic | Realm named in the `WWW-Authenticate` challenge |
| `Authentication:Basic:RequireHttps` | `true` | Basic | Refuses credentials that arrive over plain HTTP with status 401 |
| `Database:Mode` | `EntraOnBehalfOf` | all | How the caller is carried into the session: `EntraOnBehalfOf`, `KerberosDelegation` or `SqlPassword` |
| `Database:ConnectionString` | none, required | all | Server and database only. A user name, a password or an `Authentication` keyword is refused at start |
| `Database:SqlScope` | `https://database.windows.net/.default` | Entra | Scope of the database token acquired on behalf of the caller |
| `Database:AllowApplicationCallers` | `false` | Entra | Lets an application token through, on the identity of the API. Off: status 403 |
| `Database:RequireKerberos` | `true` | Negotiate | Refuses a caller authenticated with NTLM with status 403, `KerberosRequired` |
| `Database:ConnectionLifetimeSeconds` | `300` | all | Age after which a pooled session is discarded, which bounds how long a revoked caller keeps working |

`Integrated Security` is set by the API itself, per session: on for a Windows caller, off for an
Entra caller and a SQL Server login. Whatever the connection string says about it is replaced.

### Entra ID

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
      "Audience": "api://<client id of the API>",
      "ClientCredentials": [
        {
          "SourceType": "StoreWithThumbprint",
          "CertificateStorePath": "LocalMachine/My",
          "CertificateThumbprint": "<thumbprint>"
        }
      ]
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

- **App registration of the API:** exposes the scope `user_impersonation` and the application
  role `Syntra.AccessAsApp`; holds the delegated permission `user_impersonation` of *Azure SQL
  Database*, with admin consent; and has a certificate or a federated credential. On Azure, use
  `"SourceType": "SignedAssertionFromManagedIdentity"` for a federated credential of a managed
  identity.
- **Database:** `CREATE USER [person@example.com] FROM EXTERNAL PROVIDER`, or the same for a
  group, with grants given to database roles.
- **Host:** Windows or Linux. In IIS: *Anonymous Authentication* on, *Windows Authentication*
  off.
- **Test:** `curl -H "Authorization: Bearer <token>" https://syntra-api.example.com/api/VW_S1Session`

Details: [Cloud: Microsoft Entra ID](#cloud-microsoft-entra-id).

### Kerberos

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

- **Directory:** the API runs as a service account, ideally a gMSA. That account carries
  `HTTP/syntra-api.corp.example.com`. The SQL Server account carries
  `MSSQLSvc/sql01.corp.example.com:1433`. The API account has constrained delegation to that
  `MSSQLSvc` name, **Kerberos only**. See [Directory](#directory), and for the `setspn` and
  delegation commands, [Service principal names and delegation](#service-principal-names-and-delegation).
- **Database:** `CREATE LOGIN [CORP\Syntra-Users] FROM WINDOWS`, a user in the database, and
  grants to database roles. The API account gets no login.
- **Host:** Windows only, HTTP/1.1. In IIS:
  - application pool identity: the service account;
  - *Windows Authentication* on, with the *Negotiate* provider (drop *NTLM* if
    `RequireKerberos` is on);
  - *Anonymous Authentication* off;
  - `useAppPoolCredentials="true"` on `windowsAuthentication`, so a ticket for the service
    principal name of the pool account can be decrypted.

  The *Windows Authentication* role service must be installed:
  `Install-WindowsFeature Web-Windows-Auth`.

  ```powershell
  $site = 'IIS:\Sites\Syntra API'
  Set-WebConfigurationProperty -PSPath $site -Filter system.webServer/security/authentication/anonymousAuthentication -Name enabled -Value $false
  Set-WebConfigurationProperty -PSPath $site -Filter system.webServer/security/authentication/windowsAuthentication -Name enabled -Value $true
  Set-WebConfigurationProperty -PSPath $site -Filter system.webServer/security/authentication/windowsAuthentication -Name useAppPoolCredentials -Value $true
  ```

  These sections are locked at server level by default. Run as administrator, or unlock them
  with `appcmd unlock config -section:system.webServer/security/authentication/windowsAuthentication`.
  Do the same for `anonymousAuthentication`.
- **Test:** `curl --negotiate -u : https://syntra-api.corp.example.com/api/VW_S1Session`, or
  `Invoke-RestMethod -UseDefaultCredentials`. `AuthScheme` has to read `KERBEROS`.
  `klist` on the client shows the `HTTP/` ticket.
- **Test from another computer.** A call from the API host to itself is a loopback logon. Its
  token belongs to the caller's own logon session, which can reach the database without any
  delegation. Such a test succeeds even when delegation is missing, and proves nothing.
- **Setting delegation needs a domain administrator.** Writing `msDS-AllowedToDelegateTo` needs
  the right *Enable computer and user accounts to be trusted for delegation*, which only Domain
  Admins hold by default. Without it, the change fails with *Insufficient access rights*
  (error 8344), even for an account that may otherwise edit the computer object.

Details: [On-premises: Kerberos constrained delegation](#on-premises-kerberos-constrained-delegation).

### SQL Server logins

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

- **Database:** the server allows SQL Server authentication (mixed mode). Create
  `CREATE LOGIN [syntra_reader] WITH PASSWORD = N'…', CHECK_POLICY = ON;` with a user in the
  database and grants to database roles.
- **Host:** Windows or Linux, HTTPS. In IIS: *Anonymous Authentication* on and *Windows
  Authentication* off. With *Basic Authentication* of IIS on, IIS would check the password
  against Windows accounts before the API ever saw it.
- **Test:** `curl -u "syntra_reader:<password>" https://syntra-api.example.com/api/VW_S1Session`

Details: [SQL Server logins: Basic authentication](#sql-server-logins-basic-authentication).

### What a wrong configuration looks like

| Symptom | Cause |
|---|---|
| API does not start: `Authentication:Mode 'Entra' belongs with Database:Mode 'EntraOnBehalfOf' …` | The two modes do not belong together |
| API does not start: `Database:ConnectionString must not carry a user name, a password or an authentication keyword` | `User ID`, `Password` or `Authentication` in the connection string |
| API does not start: `Authentication:Modes names a way to authenticate twice` | A way listed twice in `Modes` |
| API does not start: `Api:SwaggerUI cannot be enabled when 'Entra' is the only way to authenticate` | The Swagger UI needs a way a browser completes on its own: add `Negotiate` or `Basic`, or turn it off |
| Several ways, IIS: Basic or bearer callers get status 401 at once, before any log entry of the API | *Anonymous Authentication* off; it has to be on next to *Windows Authentication* |
| Several ways, a browser outside the domain: a login box asking for a Windows account, then status 403 `KerberosRequired` | IIS offers NTLM, which the browser prefers to Basic; set the Windows providers to `Negotiate:Kerberos` only ([In IIS](#in-iis)) |
| Several ways, IIS: `Set-WebConfigurationProperty` fails with *This configuration section cannot be used at this path* | The section is locked for `web.config`; set it with `-PSPath 'MACHINE/WEBROOT/APPHOST' -Location '<site>'` |
| Several ways: a job with a correct login gets status 401 | The client waited for a challenge and answered the Windows one; send the Basic header with the first request |
| Negotiate alone: status 401 at once in IIS | *Windows Authentication* off, or *Anonymous Authentication* on (with several ways it has to be on) |
| Negotiate: status 403 `KerberosRequired` | The client fell back to NTLM. The `HTTP/` service principal name is missing or duplicated, or the client called the API by IP address or by a name that has no service principal name |
| Negotiate: database refuses `NT AUTHORITY\ANONYMOUS LOGON` | Delegation to the `MSSQLSvc/` name is missing on the account of the API |
| Basic: status 401 although the password is right | The request arrived over HTTP (`RequireHttps`), or *Basic Authentication* of IIS is on |
| Entra: status 403 | The token carries neither the scope nor the application role, or an application called with `AllowApplicationCallers` off |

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
