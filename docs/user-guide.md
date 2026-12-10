# Syntra - User Guide

## Introduction

Syntra is an IAM (Identity & Access Management) and Automation framework by Penguin Converters AG. It synchronizes data from multiple sources to multiple destinations, provides transaction workflows with approval chains, and exposes a dynamic REST API.

## Use Cases

### Data Synchronization
- Sync Active Directory users/groups to Azure SQL
- Sync Entra ID (Azure AD) service principals and roles
- Sync ServiceNow CMDB records
- Sync Azure Resource Manager subscriptions, policies, role assignments

### Data Auditing
- Track changes to synced rows with shadow copies: the changed rows, serialized into the S1Shadow history table
- Use PowerBI or other reporting tools on synced data
- Identify security gaps on near-live data

### Security Analysis
- Model security relationships as directed graph (S1Node/S1Edge)
- Calculate Confidentiality and Availability factors
- Identify cross-domain lateral movement paths

### Identity Governance
- Transaction-based change management with approval workflows
- Role-based access with dynamic approver selection
- Audit trail for all operations

## Installing Syntra

Every [release](https://github.com/PenguinConverters/Syntra/releases) carries an installer for
Windows and packages for the two Linux families, beside the plain archives. Each installs both
hosts - the command-line host `CMDSYNTRA` and the service host `svcsyntra` - into one folder,
with the `Configuration`, `Data` and `Logs` folders beside them. Both hosts read those folders
beside their own executable, so a job tried out from the command line continues from the same
delta state when the service runs it. Each carries its own .NET runtime.

The service is installed but **not started**: a server may already run its jobs another way,
and a service that started on install would run every job in `Configuration` a second time.

### Windows

```powershell
msiexec /i syntra-1.0.12.3-win-x64.msi
```

| Where | What |
|---|---|
| `C:\Program Files\Penguin Converters\Syntra\` | both hosts; the folder is on the system `PATH` |
| `...\Syntra\Configuration\` | your job files |
| `...\Syntra\Data\` | delta state of the file data store |
| service `Syntra` | `svcsyntra.exe` as Local System, manual start |

Start the service when Syntra should run its jobs on their schedules, or install with it set
to start automatically and started at once:

```powershell
sc.exe config Syntra start= auto
sc.exe start Syntra

# or, at install time
msiexec /i syntra-1.0.12.3-win-x64.msi SERVICE_START=auto
```

An upgrade keeps a service that starts automatically starting automatically, and starts it
again. Upgrades and removal leave your configuration files, `Data`, `Logs` and
`appsettings.json` in place. An upgrade installs into the folder the installed version is in,
also when that is not the default folder, so it finds them there; `INSTALLFOLDER=...` on the
command line chooses another. This holds for an upgrade from 1.0.19.0, the first release with an
installer, too. The installer and every program Penguin Converters built in it
are code-signed.

### Linux

```bash
# Debian, Ubuntu
sudo apt install ./syntra_1.0.12.3_amd64.deb

# Red Hat Enterprise Linux, Fedora, Rocky, Alma
sudo dnf install ./syntra-1.0.12.3-1.x86_64.rpm
```

| Where | What |
|---|---|
| `/opt/syntra/` | both hosts |
| `/opt/syntra/Configuration/` | your job files; `root:syntra`, mode `0750` |
| `/opt/syntra/Data/`, `/opt/syntra/Logs/` | delta state and logs; `syntra:syntra`, mode `0750` |
| `/usr/bin/cmdsyntra` | the command-line host |
| unit `syntra.service` | `svcsyntra` as the system account `syntra`, neither enabled nor started |

```bash
sudo systemctl enable --now syntra
journalctl -u syntra

# Run the command-line host as the service account, so what it writes stays the service's
sudo -u syntra cmdsyntra --configuration=Configuration/ADUser-DELTA.yaml
```

The package installs what the runtime loads from the system - ICU, OpenSSL and the C and C++
runtimes. An upgrade restarts the service only if it was running. Removal keeps your
configuration files, `Data`, `Logs` and the `syntra` account; purging the `.deb` also removes
`appsettings.json`. The packages are not signed: check them against `SHA256SUMS.txt` on the
release.

### From an archive

The `.zip` and `.tar.gz` archives hold one host each, for an installation by hand. Each has a
`README.txt` naming the executable and the command that runs it. See
[releasing.md](releasing.md#what-a-release-contains).

## Running Syntra

### Choosing how jobs are scheduled

Each job is one configuration file, and there are two ways to run it on a schedule.

**The service host** (`svcsyntra`, the Windows service `Syntra` or the systemd unit `syntra`)
runs every job in its `Configuration` folder on the cron expression in that job's `Schedule`.
It needs no scheduler of the operating system. Its limits:

- **Every change needs a restart of the whole service.** The service reads `Configuration` once,
  when it starts. Adding, changing, pausing or removing a single job, or changing its schedule,
  takes effect only after the service restarts - which stops every job with it. A job that is
  running when the service stops is cancelled.
- **Minute precision.** `Schedule` takes the classic five-field cron expression - minute, hour,
  day of month, month, day of week - so the shortest interval is one minute: `*/1 * * * *`. A
  six-field expression with seconds is not accepted, and the service skips that job with an
  error in the log.
- **UTC.** Schedules are evaluated in UTC, not in the server's time zone. `0 2 * * *` runs at
  02:00 UTC, which is 03:00 in Zurich in winter and 04:00 in summer.

**The command-line host** (`CMDSYNTRA`, `cmdsyntra` on Linux) runs one job once and exits, so
any scheduler can start it. Each job is then scheduled, paused and changed on its own, and
nothing else restarts:

- **cron on Linux.** One line per job, with minute precision and in the server's time zone
  unless the crontab sets `CRON_TZ`. Run it as the service account:

  ```cron
  # /etc/cron.d/syntra
  */15 * * * *  syntra  /usr/bin/cmdsyntra --configuration=Configuration/ADUser-DELTA.yaml
  0 2 * * *     syntra  /usr/bin/cmdsyntra --configuration=Configuration/ADUser-FULL.yaml
  ```

- **Windows Task Scheduler.** One task per job. The trigger dialog offers 5 minutes as the
  shortest repetition; 1 minute can be typed into it or set with `schtasks`, and nothing
  shorter is possible. A relative `--configuration` path is found under the installation
  folder, whatever the task's "Start in":

  ```powershell
  schtasks /Create /TN "Syntra\ADUser-DELTA" /RU SYSTEM /SC MINUTE /MO 15 `
      /TR "\"C:\Program Files\Penguin Converters\Syntra\CMDSYNTRA.exe\" --configuration=Configuration\ADUser-DELTA.yaml"
  ```

- **Containers and other schedulers.** The Linux archive runs in any container with the
  libraries the Linux packages depend on, started by a Kubernetes `CronJob`, a CI schedule or
  an orchestrator of your own. Mount `Configuration`, `Data` and `Logs` beside the executable,
  so delta state survives the container.

Do not schedule the same job both ways. Whichever starts second while the other runs does not
run at all - the console host exits with `Another run holds the data of '<name>'` and code 1,
the service skips that run (see
[The data is locked for the whole run](#the-data-is-locked-for-the-whole-run)) - so nothing is
corrupted, but runs are lost.

### Console Mode (One-Time Sync)

```bash
# Full sync
CMDSYNTRA --configuration=config.yaml

# Schema designer: read the source, write nothing, report the schema recommended for it
CMDSYNTRA --configuration=config.yaml --schema

# The same, with a Microsoft SQL Server table definition
CMDSYNTRA --configuration=config.yaml --schema --mssql --key=objectGUID
```

A relative `--configuration` path is taken from the working directory when the file is there, and
from the folder of `CMDSYNTRA.exe` otherwise. The `Data` and `Logs` folders are always beside the
executable. A Windows Task Scheduler task starts in `C:\Windows\System32` unless "Start in" is set,
so `--configuration=Configuration\ADUser-DELTA.yaml` finds the file under the installation folder.

### Windows Service

The installer registers the service `Syntra`; see [Installing Syntra](#installing-syntra). From
a service archive instead, register it by hand from an elevated prompt:

```powershell
sc.exe create Syntra binPath= "C:\Syntra\svcsyntra.exe" start= auto
sc.exe start Syntra
```

The service loads every `.yaml`, `.yml` or `.json` file in the `Configuration` folder beside
`svcsyntra.exe` when it starts. Each file defines a job with a cron schedule of its own.
Restart the service after changing them.

### Linux Daemon (systemd)

The packages install the unit `syntra.service`; see [Installing Syntra](#installing-syntra).
From a service archive instead, unpacked to `/opt/syntra`, a minimal unit reads:

```ini
[Unit]
Description=Syntra Synchronization Service

[Service]
Type=notify
ExecStart=/opt/syntra/svcsyntra

[Install]
WantedBy=multi-user.target
```

## Logging

Both hosts log to the console and to log files. The levels are set in `appsettings.json` beside the
executable, under `Logging`, and `appsettings.<DOTNET_ENVIRONMENT>.json` overrides them when that
environment variable is set.

- `Logging:Console:LogLevel:Default` - what the console shows. The console host defaults to `Warning`,
  so only warnings and errors appear there.
- `Logging:File:LogLevel:Default` - what the log files record. Defaults to `Information`.
- `Logging:File:Folder` - where the files go; a relative path is resolved against the executable's
  folder. Defaults to `Logs`.
- `Logging:File:MaxFileSizeInMB` - the size at which a new file is started. Defaults to 1.
- `Logging:File:RetainPolicyFileCount` - how many files are kept; the oldest are deleted beyond it.
- `Logging:File:FormatterName` - `default` for fixed-width lines with a header per file, or `json`
  for one JSON object per line.
- `Logging:File:FormatterOptions:JsonSerializerOptions:WriteIndented` - `true` places each JSON object
  over several lines.
- `Logging:File:CustomInfo` - key-value pairs written with every entry.
- `Logging:File:TimestampInUtc` and `Logging:File:TimestampFormatter` - the timestamp in the file names
  and in the entries.
- `Logging:File:QueueCapacity` - how many entries may wait for the writer. A full queue makes the
  logging caller wait, so a slow disk slows the run rather than filling memory.

A run that completes with warnings or errors still exits with code 0, but the console host ends by
writing `Completed with N error(s) and M warning(s). Details: <file>` to the error stream, naming the
file that holds the full log.

## Data files

After every run without errors (see [A run with errors](#a-run-with-errors)), the console and service hosts write what the provider reports for
the next run to `Data/<configuration-file-name>.data`, beside the executable. A job in `Lab.yaml`
stores `Data/Lab.data`.

The root `Delta` setting decides whether the stored data is used:

- `Delta: true` resumes from the data file. A run with no data file yet starts from nothing.
- `Delta: false`, the default, runs a full synchronization and ignores the data file. Its result
  is still stored, so a later delta run resumes from it.

Schema mode writes nothing and neither reads nor stores data.

### A run with errors

By default a run that reports an error keeps the data it started from. The next delta run reads
the same changes again, so an entity that failed to be written gets another chance. That is the
safe choice and what the engine has always done.

`saveDeltaStateOnErrors`, set on the target beside `thresholds`, stores the data of such a run
anyway:

```yaml
target:
  type: PenguinConverters.Syntra.Consumer.AzureSQL
  tableName: dbo.ADUser
  thresholds:
    DeletePercent: 10
  saveDeltaStateOnErrors: true
```

Use it where reading the same changes again costs more than losing a few: a source with millions
of changes a day, where one entity that never fits would otherwise hold every later run on the
same window. An entity that failed is then not read again until it changes at the source, or until
a full run. The log of each such run says `Saved data to ... despite the errors`.

Some data is never stored, whatever the setting says:

| The run | What happens |
|---|---|
| stopped with an exception | the source was not read to its end; nothing is stored |
| had a source that could not read everything | the source withdraws its data, and nothing is stored; the Entra ID and REST sources do this |
| reported empty data | nothing is stored; the next run would otherwise start from nothing |

The value has to be `true` or `false`; anything else stops the job before it runs.

### The data is locked for the whole run

A run holds the data of its configuration exclusively from before it reads the source until after it
has stored the result. Nothing else can read or change the data in that time, and a second run of the
same configuration does not start: the console host stops with
`Another run holds the data of '<name>'` and exit code 1, the service host logs a warning and skips
that run. The hold is released when the run ends, also when it fails or is cancelled.

The `Data` section of `appsettings.json` chooses where the data is kept and how it is locked:

```json
"Data": {
  "Store": "File",
  "Folder": "Data",
  "ContainerUri": "",
  "LeaseSeconds": 60
}
```

- `Store: File`, the default, keeps `<configuration-file-name>.data` in `Folder` (relative to the executable). The file is
  opened exclusively for the run, so the file itself is the lock. This is the store for a host on one
  machine.
- `Store: AzureBlob` keeps the data as a blob named by the `ObjectNamespace` of the job (the configuration file name when it sets none) in the container at `ContainerUri`, reached with the
  Azure identity of the host (a managed identity in Azure; no secret is configured). A blob lease of
  `LeaseSeconds` (15 to 60) is taken for the run and renewed in the background, and every write carries
  it, so hosts on different machines that share the container never run two jobs of the same `ObjectNamespace`
  at once, and those jobs share one stored state. A run whose lease could not be renewed does not write its data.

## Configuration

A job file can be written without looking anything up. The
[configuration generator](configuration-generator.md) is a page that opens in any browser: choose
the provider and the consumer, and every setting is shown with its description, an example and
its default. `schemas/syntra.schema.json` gives the same help in an editor (completion,
descriptions on hover, validation) when the first line of the file names it:

```yaml
# yaml-language-server: $schema=https://raw.githubusercontent.com/PenguinConverters/Syntra/main/schemas/syntra.schema.json
```

### YAML Configuration File

```yaml
ObjectNamespace: "ActiveDirectory.Users"
Delta: true
MaxDegreeOfParallelism: 3

Source:
  Type: "PenguinConverters.Syntra.Provider.ActiveDirectory"
  BaseDN: "DC=corp,DC=example,DC=com"
  ServerName: "dc01.corp.example.com"
  Port: 636
  SecureSocketLayer: true
  LdapFilter: "(objectClass=user)"
  Username:
    Value: "svc-syntra@corp.example.com"
    Protected: false
  Password:
    Value: "BASE64_ENCRYPTED_VALUE"
    Protected: true
  Delta: true

Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  TableName: "ADUser"
  ConnectionString:
    Value: "BASE64_ENCRYPTED_VALUE"
    Protected: true
  PrimaryKeys:
    objectGUID:
  Properties:
    mail: { Value: "<%proxyMail%>" }
  BatchSize: 2000
  HasDeletedColumn: true
  DeletedColumnName: "ADUserDeleted"

Schedule: "0 */4 * * *"
```

The Active Directory connector - LDAP client per operating system, attribute casting and its
overrides, deleted objects, relationships and the write-back consumer - is described in
[active-directory.md](active-directory.md).

The Azure Resources connector - walking from subscriptions down to resources, and its defaults -
is described in [azure-resources.md](azure-resources.md).

The Oracle connector - the query it sends, full and delta runs on an offset column, and deleted
rows - is described in [oracle.md](oracle.md).

Everything inside `Source` and `Target` is handed to the connector named by `Type` as
written; the host itself reads only `Type`. The name in `ObjectNamespace` (the file name
when it is not set) is passed to the target as well, where `Consumer.AzureSQL` names its
staging table after it.

For `Consumer.AzureSQL` the table is the column list: every writable column is filled from the
source property named like it. `PrimaryKeys` names the key columns, and `Properties` states a
column whose value is something else - another property, a composed text or a constant. How
values, placeholders and nested levels are written is described once, for every connector, in
[configuration-mapping.md](configuration-mapping.md).
`BatchSize` is the number of rows applied per `MERGE`; above roughly 3,000 rows SQL Server
locks the whole table for the duration of a batch instead of the rows written. A batch holds
each key once: an entity whose key is already in the batch replaces the earlier one, keys being
compared as the collation of their column compares them. When the target holds ten batches or
more at the start of a run, the `MERGE` is compiled for the first batch and that plan is kept for
the rest of the run (`OPTION (KEEPFIXED PLAN)`), so a larger batch is not needed to save
compilations. A run into an empty or small target compiles the statement again as the target
grows, so the plan keeps seeking the staged keys instead of reading the whole table.

A value longer than its column is cut to the length of the column and written
(`TruncateText`, on by default). Without that, one `nvarchar(50)` that is too short for one
value fails the whole batch, and with it the run: no row of that run is written.

```yaml
Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  # ...
  TruncateText: true    # the default; false fails the batch and the run, as before
```

- **Which columns.** `char`, `varchar`, `nchar`, `nvarchar`, `binary` and `varbinary` of a
  declared length. A `MAX` column holds any length anyway. Numbers, dates and every other type
  are not affected.
- **Never a primary key.** Two keys cut to the same value would become one row. A key longer
  than its column still fails the batch.
- **Cut to what the column holds.** A `varchar` of a UTF-8 or double-byte collation is cut by
  the bytes it holds, never in the middle of a character: `'äöü'` into `varchar(5)` of a UTF-8
  collation stores `'äö'`.
- **Not written again.** A row whose only difference from the source lies beyond the length of
  a column is unchanged after the cut, so the next run leaves it, and its row version, as they
  are.
- **Logged.** At the end of the run, every column that was cut is logged as a warning, once,
  with the number of values: `2 value(s) of column 'Name' (VARCHAR(5)) in 'ADUser' were longer
  than the column and were cut to fit (TruncateText). Widen the column to keep them whole.` A
  column too short for its data is a design fault of the table; this is where it shows.

How it works: the staging table holds these columns without a length limit, so the bulk copy
accepts any value, and the `MERGE` reads them as `CAST(<column> AS <declared type>)`. No session
option is changed.

A full synchronization can also remove the rows the source no longer returns:

```yaml
Delta: false

Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  # ...
  ReconcileDeletions: true
  Thresholds:
    DeletePercent: 10
  DeletionConstraints:
    objectClass: "user"
```

| Setting | Meaning |
|---------|---------|
| `ReconcileDeletions` | Remove target rows whose key the run did not see. Off by default. |
| `Delta` (root) | Reconciliation never runs for a delta synchronization. |
| `Thresholds` | Limits on what one run may remove. `DeletePercent` is the largest share of the rows in scope, in percent from 0 to 100, default `10`. `DeleteCount` is an optional largest number of rows. When both are set the stricter one decides. When more would be removed, nothing is removed and the run fails. |
| `DeletionConstraints` | Column values a row must carry to be considered. Set them when several synchronizations write the same table, so that each only removes its own rows. |

Rows are deleted, or stamped in the soft-delete column when `HasDeletedColumn` is set.
Reconciliation is skipped when the run was cancelled, failed, or left out any entity.

### Credential Protection

Credentials are encrypted using the Keyra SDK:

```bash
# Encrypt a value using Keyra CLI
CMDKEYRA encrypt --keyfile vault.keyra --value "MyPassword123"
# Output: BASE64_ENCRYPTED_VALUE
```

Put the output in the configuration with `Protected: true`, and add a `Keyra` section naming
the key that opens it:

```yaml
Keyra:
  KeyFile: "D:/secure/vault.keyra"
  # With no key file on disk, name the variable holding an armored share instead:
  # ShareVariable: "SYNTRA_KEYRA_SHARE"

Source:
  Password:
    Value: "BASE64_ENCRYPTED_VALUE"
    Protected: true
```

The key password is deliberately not stored in the configuration file, since that file is
what the key protects. Supply it in `SYNTRA_KEYRA_PASSWORD`, or name a different variable
with `PasswordVariable`. A Windows-identity key needs no password at all, but does need
`PenguinConverters.Keyra.KeyStorageProvider.DpapiNg` deployed beside the host.

A value left as `Protected: false` is read as plaintext, so no key is needed. If a value is
marked protected and no key is available, the run fails with a message naming the problem
rather than attempting to authenticate with the undecrypted ciphertext.

## REST API

The API exposes the views, tables, table-valued functions and stored procedures of the database
a caller has been granted. Every request runs on a database session of the caller.

### Authentication
- **Microsoft Entra ID**: a bearer token, exchanged on behalf of the caller for a database token
- **Windows Integrated (Negotiate)**: Kerberos constrained delegation for on-premises

Both are described in [api-hosting.md](api-hosting.md).

### Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `api` | Everything the caller can address |
| GET | `api/{view, table or function}` | A page of rows |
| GET | `api/{view or table}/{key}` | One row |
| POST, PATCH, PUT, DELETE | `api/{procedure}` | Executes a stored procedure; the name of the procedure decides the method |
| GET | `api/$metadata` | EDM/CSDL schema (OData $metadata) |
| GET | `api/$metadata/{object}` | Kind, method, key, columns and parameters of one object |
| GET | `api/openapi` | OpenAPI 3.0 description; `Accept: application/json` or `application/yaml` chooses the format |
| GET | `api/openapi.json`, `api/openapi.yaml` | OpenAPI 3.0 description in the format of the extension |
| GET | `swagger/` | Swagger UI, a browser page to explore and try the API; off unless `Api:SwaggerUI:Enabled` is set, and not available with Entra ID |

### Reading

```
GET api/VA_ADUser?$filter=department eq 'Engineering'&$orderby=displayName&$top=50
GET api/VA_ADUser?$select=displayName,mail&$filter=contains(mail,'@example.com')&$count=true
GET api/VA_ADUser/7f0a1c1e-0000-4000-8000-000000000001
GET api/FN_ADGroup_Members(sAMAccountName='Domain Admins')?$top=100
```

| Parameter | Description |
|-----------|-------------|
| `$filter` | Filter expression (eq, ne, gt, ge, lt, le, and, or, not, in, contains, startswith, endswith) |
| `$orderby` | Sort columns (asc/desc) |
| `$top` | Rows per page (default 100, max 1500) |
| `$select` | Column projection |
| `$count` | `true` adds the number of matching rows |
| `$skiptoken` | Position of a page; follow `@odata.nextLink` and `@syntra.previousLink` instead of building it |

### Executing

```
PATCH api/SP_S1Sample_UPDATE
{ "S1SampleId": "7f0a…", "Name": "Ada" }
```

The full contract is in [api-reference.md](api-reference.md).

## Schema Designer

The Schema Designer analyzes source data to infer SQL table schemas:

```bash
CMDSYNTRA --configuration=config.yaml --schema
```

Output includes:
- JSON field definitions with detected data types
- T-SQL `CREATE TABLE` statement with appropriate column types
- MaxLength calculations for string columns

## Transaction Workflows

### Creating Transactions
Transactions are created via the API or directly in SQL:

```sql
EXEC SP_S1Transaction_CREATE
    @S1TransactionOperationName = 'CreateUser',
    @ObjectId01 = 'user-guid-here',
    @PropertyJson01 = '{"displayName": "John Doe", "department": "Engineering"}'
```

### Approval Chains
Approvals are configured with dynamic approver selection:

```sql
-- S1Approval table defines the workflow
-- ApproverSelectionSql contains SQL to dynamically select approvers
-- ApprovalsRequiredCount sets how many approvals are needed
```

Logic Apps or other automation tools poll S1Transaction for new records and execute operations.

## Supported Connectors

### Providers (Sources)
| Connector | System | Delta Support |
|-----------|--------|---------------|
| ActiveDirectory | On-premises AD (LDAP) | USN-based |
| EntraID | Microsoft Entra ID / Azure AD | Graph delta tokens |
| AzureResources | Azure Resource Manager | Full sync |
| AzureSQL | SQL Server / Azure SQL | DateTime offset |
| ServiceNow | ServiceNow ITSM | DateTime offset |
| CMDB | Generic CMDB systems | DateTime offset |
| Exchange | Exchange Online | Graph API |
| DevOps | Azure DevOps | REST API |
| Oracle | Oracle Database | Offset column (number, date, timestamp) |
| Tenable | Tenable Security Center | Planned |
| Tufin | Tufin Firewall Policy | Planned |
| Infoblox | Infoblox DNS/DHCP | Planned |
| Ciphersuite | Cipher audit | Planned |

### Consumers (Destinations)
| Connector | System | Features |
|-----------|--------|----------|
| AzureSQL | SQL Server / Azure SQL | MERGE, soft delete, thresholds, text cut to fit its column |
| ActiveDirectory | On-premises AD (LDAP) | Attribute modification, object creation, reconciliation |
| SchemaDesigner | Console output | Profiles a source and recommends a schema; see [Schema Designer](schema-designer.md) |
