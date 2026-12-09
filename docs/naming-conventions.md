# Syntra - Naming Conventions & Schema Standards

This document is the **golden standard** for Syntra's naming conventions. All future extensions, connectors, database objects, and code must follow these rules.

## 1. Namespace Conventions

### Root Namespace
```
PenguinConverters.Syntra
```

### Component Namespaces
| Pattern | Example | Purpose |
|---------|---------|---------|
| `PenguinConverters.Syntra.Core` | Core library | Interfaces, entities, configuration, builders |
| `PenguinConverters.Syntra.Provider.{System}` | `Provider.EntraID` | Source connector (reads data) |
| `PenguinConverters.Syntra.Consumer.{System}` | `Consumer.AzureSQL` | Destination connector (writes data) |
| `PenguinConverters.Syntra.Host.{Type}` | `Host.Service` | Execution host (Console, Service) |
| `PenguinConverters.Syntra.{Library}` | `ActiveDirectory` | Shared library |

### Rules
- Provider = **Source** (reads from external system)
- Consumer = **Destination** (writes to external system)
- A system can be both a Provider AND a Consumer (e.g., ActiveDirectory, AzureSQL)
- All namespaces must be rooted at `PenguinConverters.Syntra`; no other root is permitted

## 2. Database Naming Conventions

### Schema Prefixes

| Prefix | Domain | Description |
|--------|--------|-------------|
| `S1` | Syntra Core | Platform tables: transactions, approvals, identities, roles, relationships |
| `S1` | Security Graph | Security graph: nodes, edges, factor scoring |
| `S1FE` | Frontend | Functions that return the rows and forms of a frontend, and the procedures behind its actions |

Future extensions should use new prefixes (e.g., `C0` for compliance, `A0` for auditing) to maintain namespace separation.

### Table Naming

**Format:** `{Prefix}{EntityName}`

| Convention | Example | Description |
|------------|---------|-------------|
| Core table | `S1Transaction` | Platform entity |
| Enum/lookup table | `S1ApprovalState` | Static lookup values |
| Junction table | `S1ApprovalRequestApprover` | Many-to-many relationship |
| Synced entity table | `ADUser` | Data imported from connector |
| Relationship table | `S1Relationship` | Generic entity-to-entity link |

### Column Naming

**Standard Columns (EVERY table must have these):**

| Column | Type | Default | Purpose |
|--------|------|---------|---------|
| `{Table}Id` | `UNIQUEIDENTIFIER` | `NEWSEQUENTIALID()` | Primary key, clustered; sequential so rows are appended |
| `{Table}Identity` | `INT IDENTITY(0,1)` | Auto-increment | Sequential identifier |
| `{Table}Inserted` | `DATETIME2` | `SYSUTCDATETIME()` | Record creation timestamp |
| `{Table}InsertedBy` | `VARCHAR(128)` | `SUSER_SNAME()` | Creator identity |
| `{Table}Updated` | `DATETIME2` | `SYSUTCDATETIME()` | Last modification timestamp |
| `{Table}UpdatedBy` | `VARCHAR(128)` | `SUSER_SNAME()` | Last modifier identity |
| `{Table}Deleted` | `DATETIME2 NULL` | `NULL` | Soft-delete timestamp (NULL = active) |
| `{Table}RowVersion` | `ROWVERSION` | Auto | Concurrency control |

**Example for `S1Transaction`:**
```sql
[S1TransactionId]         UNIQUEIDENTIFIER NOT NULL DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
[S1TransactionIdentity]   INT IDENTITY(0,1) NOT NULL,
[S1TransactionInserted]   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
[S1TransactionInsertedBy] VARCHAR(128) NOT NULL DEFAULT SUSER_SNAME(),
[S1TransactionUpdated]    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
[S1TransactionUpdatedBy]  VARCHAR(128) NOT NULL DEFAULT SUSER_SNAME(),
[S1TransactionDeleted]    DATETIME2 NULL,
[S1TransactionRowVersion] ROWVERSION NOT NULL
```

**Entity-Specific Columns:**
- Business columns use **camelCase** or **PascalCase** matching the source system
- Foreign keys: `{ReferencedTable}Id` (e.g., `S1ApprovalId`)
- Flexible payload: `ObjectId01-04` (VARCHAR), `PropertyJson01-04` (VARCHAR MAX), `PropertyText01-02` (NVARCHAR MAX), `PropertyHtml01` (VARCHAR MAX)

### Synced Entity Table Columns

`Consumer.AzureSQL` writes to a table that exists; it creates none. A table for synced data
carries the standard columns above, then one column per source property, named as the source
spells it:

| Column | Type | Purpose |
|--------|------|---------|
| `{Table}Id` | `UNIQUEIDENTIFIER` | Internal primary key the database generates (`DEFAULT NEWSEQUENTIALID()`) |
| `{Table}Identity` … `{Table}RowVersion` | See above | Standard columns, maintained by the database |
| `{property1..N}` | Various | Source properties, the anchor among them |

`{Table}Id` is internal. The anchor between source and target is the immutable primary key of the
source (`objectGUID`, `id`), stated under `primaryKeys` in the target section; it requires a
unique constraint on the table, which creates its index.

Constraints are named, so that every deployment produces the same names:

| Constraint | Name | Example |
|------------|------|---------|
| Internal primary key | `PK_{Table}` | `CONSTRAINT [PK_ADUser] PRIMARY KEY CLUSTERED ([ADUserId] ASC)` |
| Anchor | `UQ_{Table}_{Column[_Column]}` | `CONSTRAINT [UQ_ADUser_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)` |
| Anchor whose column names exceed the 128 characters of a name | `UQ_{Table}_Anchor` | `CONSTRAINT [UQ_ADPermission_Anchor] UNIQUE NONCLUSTERED ([objectGUID] ASC, …)` |
| Default | `DF_{Table}_{Column}` | `CONSTRAINT [DF_ADUser_ADUserUpdated] DEFAULT SYSUTCDATETIME()` |
| Other index | `IX_{Table}_{Column}` | `IX_ADUser_distinguishedName` |

Each table comes with two default views: `VW_{Table}`, the base view that adds `RowVersion`, and
`VA_{Table}`, its active rows (`{Table}Deleted Is NULL`). `FN_S1GenerateTableScript(@TableName,
@Anchor)` returns this default structure as scripts: the table with its standard columns and
internal primary key, the update trigger, both views, and - once the anchor columns exist - the
unique constraint on the anchor.

The consumer leaves every column whose name starts with the table name to the database, unless
the target section states it. The [schema designer](schema-designer.md) proposes such a table
from what a source delivers.

### Trigger Naming

**Format:** `Trigger_{Table}_{Column}-{Operation}`

```sql
CREATE TRIGGER [dbo].[Trigger_S1Transaction_S1TransactionUpdated-UPDATE]
    ON [dbo].[S1Transaction]
    AFTER UPDATE
    AS BEGIN
        SET NOCOUNT ON
        IF NOT EXISTS (SELECT 1 FROM Inserted)
            RETURN
        UPDATE DST
        SET DST.[S1TransactionUpdated] = SYSUTCDATETIME(),
            DST.[S1TransactionUpdatedBy] = SUSER_SNAME()
        FROM [dbo].[S1Transaction] DST
        JOIN Inserted SRC ON SRC.[S1TransactionId] = DST.[S1TransactionId]
    END
```

The trigger returns at once for an update that touched no row - a `MERGE` with an update branch
fires it for every batch, changed rows or not - and stamps the touched rows through a join on the
key. Timestamps use `SYSUTCDATETIME()`, which returns `DATETIME2` and needs no conversion.

### View Naming

| Pattern | Example | Purpose |
|---------|---------|---------|
| `S1Table` | System views | Table metadata (MD5-hashed IDs) |
| `S1Schema` | System views | Column metadata |
| `VW_{Prefix}{Entity}` | `VW_S1Edge` | Extended data view |
| `VX_{Prefix}{Entity}` | `VX_S1Edge` | Cross-reference view |
| `VA_{Entity}` | `VA_AZUser_RiskScore` | Analytical/aggregation view |
| `VW_CSR_{Entity}` | `VW_CSR_AZGovernanceRoleAssignment` | Compliance reporting view |

### Function Naming

| Pattern | Example | Purpose |
|---------|---------|---------|
| `FN_{Prefix}{Description}` | `FN_S1GenerateTableScript` | Domain-specific function |
| `FN_DBObject{Description}` | `FN_DBObjectParameters` | Database metadata function |
| `FN_{Entity}_{Property}` | `FN_ADGroupType` | Entity-specific calculation |

### Stored Procedure Naming

| Pattern | Example | Purpose |
|---------|---------|---------|
| `SP_{Table}_CREATE` | `SP_S1Transaction_CREATE` | Insert operation |
| `SP_{Table}_READ` | `SP_S1Identity_READ` | Select operation |
| `SP_{Table}_UPDATE` | `SP_S1TransactionTrigger_UPDATE` | Update operation |
| `SP_{Table}_DELETE` | `SP_AZSignIn_DELETE` | Delete/cleanup operation |
| `SP_{Table}_MERGE` | `SP_S1Node_From_ADUser_MERGE` | Sync MERGE operation |
| `SP_{Table}_{Action}_UPDATE` | `SP_S1Node_AFactorInherited_UPDATE` | Specific action |

### Objects Served by the API

The API reads with `GET` from views and inline table-valued functions and executes stored
procedures with the other methods; a read never executes a procedure. The objects written for a
frontend carry the `S1FE` prefix:

| Object | Format | Example |
|--------|--------|---------|
| Function that returns rows or a form | `FN_S1FE_{Entity}[_{Qualifier}]` | `FN_S1FE_S1ApprovalRequest_Pending` |
| Procedure that changes something | `SP_S1FE_{Entity}[_{Qualifier}]_{VERB}` | `SP_S1FE_S1ApprovalRequest_Decision_UPDATE` |

The verb of a procedure name decides the HTTP method it answers to:

| Verb | HTTP Method |
|------|-------------|
| `_CREATE` | POST |
| `_UPDATE` | PATCH |
| `_MERGE` | PUT |
| `_DELETE` | DELETE |
| any other name | POST |

The extended property `Syntra.Method` on a procedure states a method its name does not.

An object describes itself through the catalog and through extended properties
(`MS_Description`, `Syntra.DisplayName`, `Syntra.Pattern`, `Syntra.Key`, `Syntra.Method`,
`Syntra.Required`). No object takes a parameter that switches it between returning data and
returning a description of itself.

A column whose name holds `=>` is a path into a nested object of the response:
`[Buttons=>Approve=>.Method]` is the member `.Method` of `Approve` inside `Buttons`. A member that
describes its parent carries a leading dot.

How to write these objects - access control, keys, errors, transactions - is described in
[api-database-objects.md](api-database-objects.md).

## 3. Code Naming Conventions

### C# Standards
- **Always use explicit types** - never `var`
- Namespaces match folder structure
- Interfaces prefixed with `I` (e.g., `IProvider`, `IConsumer`)
- Builder classes suffixed with `Builder` (e.g., `ProviderBuilder`, `ConnectionBuilder`)
- Configuration classes named `Configuration` in their respective namespace
- Test classes suffixed with `Tests` (e.g., `EntityTests`, `ConnectionBuilderTests`)

### Member Regions

Every type groups its members into `#region` blocks named after the **member type**, so any
file can be collapsed to its structure and scanned the same way. Emit only the regions a type
actually needs — never an empty region — and use this order:

| Order | Region | Contains |
|-------|--------|----------|
| 1 | `#region Constants` | `const` fields |
| 2 | `#region Fields` | instance and `static readonly` fields |
| 3 | `#region Constructors` | instance constructors, static constructors, finalizers |
| 4 | `#region Properties` | properties, including auto-properties |
| 5 | `#region Indexers` | `this[...]` members |
| 6 | `#region Events` | `event` members |
| 7 | `#region Methods` | all methods, including operators and `[GeneratedRegex]` partials |
| 8 | `#region Nested Types` | nested classes, structs, records, enums |

Rules:
- Region names are **singular in meaning, plural in form** and spelled exactly as above,
  in Title Case. `Nested Types` takes two words.
- Applies to classes, structs, records and interfaces. Enums and file-scoped top-level
  statements take no regions — they have a single member kind.
- Where a file declares several types, each type carries its own regions.
- Blank line after `#region` and before `#endregion`.
- A type whose layout is driven by the contracts it implements rather than by member kind —
  `QuickDictionary` is the one such case — may keep contract-named regions instead
  (`Enumeration`, `Non-generic IDictionary`), because splitting them by member type would
  scatter each interface implementation.

```csharp
public class Handler
{
    #region Fields

    private readonly ILogger _logger;

    #endregion

    #region Constructors

    internal Handler(ILogger logger) => _logger = logger;

    #endregion

    #region Methods

    public Task SynchronizeAsync(CancellationToken cancellationToken = default) { }

    #endregion
}
```

### Interface Pattern
```
IProvider         → Provider (abstract base) → {System}Provider (concrete)
IProviderBuilder  → ProviderBuilder (concrete per system)
IConsumer         → Consumer (abstract base) → {System}Consumer (concrete)
IConsumerBuilder  → ConsumerBuilder (concrete per system)
```

### Configuration File Naming
| Format | Use Case | Location |
|--------|----------|----------|
| `{description}.yaml` | Service/Console sync job | `Configuration/` directory |
| `{description}.json` | Service/Console sync job (alternative) | `Configuration/` directory |
| `appsettings.json` | API configuration | API project root |

### Assembly Naming
Every assembly follows the namespace: `PenguinConverters.Syntra.{Component}.dll`

### Folder and Project-File Naming
Folder and project-file names carry the **short form** — the component name with the
`PenguinConverters.Syntra.` prefix removed. The full identity lives in `AssemblyName` and
`RootNamespace`, which every project sets explicitly:

| On disk | `AssemblyName` / `RootNamespace` |
|---------|----------------------------------|
| `Core/Core.csproj` | `PenguinConverters.Syntra.Core` |
| `Provider.EntraID/Provider.EntraID.csproj` | `PenguinConverters.Syntra.Provider.EntraID` |
| `Core.Tests/Core.Tests.csproj` | `PenguinConverters.Syntra.Core.Tests` |

Do not "fix" this by lengthening folder names. The tier prefix (`Provider.`, `Consumer.`,
`Host.`) sorts related projects together in a flat solution, which is what replaces a folder
tree. The database project is outside this rule: a `.dacpac` carries no assembly identity, is
never loaded by name, and ships as `Consumer.AzureSQL.Database.dacpac`.

The hosts are the deliberate exceptions. An executable's assembly name is what an operator
types or writes into a service definition, so it is short:

| Project | Ships as |
|---------|----------|
| `Host.Console` | `CMDSYNTRA.exe` |
| `Host.Service` | `svcsyntra.exe` |

Only an executable may do this. `Directory.Build.targets` enforces the rest:

| Code | Fails when | Because |
|------|------------|---------|
| `SYNTRA0001` | a library's `AssemblyName` is not `PenguinConverters.Syntra.{project name}` | a `.csproj` copied from a neighbour with its `AssemblyName` left behind ships a second assembly claiming the neighbour's identity - which is the identity `InstanceBuilder` resolves by name |
| `SYNTRA0002` | a project name already carries the `PenguinConverters.Syntra.` prefix | the prefix is added by `Directory.Build.props`, so such a folder derives `PenguinConverters.Syntra.PenguinConverters.Syntra.{...}` - a name `SYNTRA0001` cannot see is wrong, since it is exactly what the default produced |

The configuration generator page, `tools/ConfigurationGenerator/ConfigurationGenerator.esproj`,
is outside these rules as well: it builds a web page, not an assembly, and imports neither
`Directory.Build.props` nor `Directory.Build.targets`. Its one code is a warning:

| Code | Reported when | Because |
|------|---------------|---------|
| `SYNTRA0003` | no Node.js is found on `PATH` or in Visual Studio | the page needs Node.js to build; the solution still builds without it, so the page is skipped rather than failing every build on a machine without Node.js - see [configuration-generator.md](configuration-generator.md#in-visual-studio) |

## 4. API Naming Conventions

### Route Pattern
```
api                           → Service document
api/{view, table or function} → GET: a page of rows
api/{view or table}/{key}     → GET: one row
api/{procedure}               → POST / PATCH / PUT / DELETE: executes the procedure
api/$metadata                 → OData EDM/CSDL schema
api/$metadata/{object}        → Description of one object
api/openapi                   → OpenAPI description, JSON or YAML by the Accept header
api/openapi.json              → OpenAPI description as JSON
api/openapi.yaml              → OpenAPI description as YAML
```

The address of an object is its name in the database, with the schema in front where it is not
the default schema.

### OData Parameter Prefix
Standard OData: `$filter`, `$orderby`, `$top`, `$skip`, `$skiptoken`, `$select`, `$count`

An argument of a function or a parameter of a procedure given in the query string carries its
`@`: `@Category='A'`.

### Response Properties
```json
{
  "@odata.context": "api/$metadata#{Object}",
  "@odata.count": 1234,
  "value": [...],
  "@odata.nextLink": "api/{Object}?$skiptoken=...",
  "@syntra.previousLink": "api/{Object}?$skiptoken=..."
}
```

Annotations the API adds itself carry the `@syntra.` prefix: `@syntra.previousLink`,
`@syntra.output` and `@syntra.returnValue`. The full contract is in
[api-reference.md](api-reference.md).

## 5. Security Graph Naming (S1 Schema)

See [security-graph.md](security-graph.md) for the model and the scoring.

### Factor Scoring
| Factor | Column | Description |
|--------|--------|-------------|
| CFactor | `CFactor` / `CFactorInherited` | Confidentiality and integrity factor (0-100) |
| AFactor | `AFactor` / `AFactorRights` / `AFactorInherited` | Availability factor (0-100) |

### Edge Types
Named as verbs describing the relationship, read "From gains To", listed in `S1EdgeType`:
- `isMemberOf` - Group membership
- `isTokenExposureTo` - Credential exposure path
- `isAssignedTo` - Role/permission assignment
- `has…Of`, `can…Of`, `can…To` - a right over the object (`hasFullControlOf`, `canResetPasswordOf`, `canDelegateTo`)
- `contains` - a container and what is directly below it

### Node Types
`S1Node.TableName` is the source table (`ADUser`, `ADGroup`, `ADComputer`, `AZServicePrincipal`);
`S1Node.Type` the structural class (`user`, `group`, `organizationalUnit`, `host`).

### Procedures
`SP_S1Node_From_{Source}_MERGE` and `SP_S1Edge_{Type}_From_{Table}_MERGE` rebuild the nodes and
edges of one source and leave those of every other source alone.

## 6. Adding New Components

### New Provider
1. Create `Provider.{System}/` at repo root containing `Provider.{System}.csproj`
2. Set `RootNamespace` and `AssemblyName` to `PenguinConverters.Syntra.Provider.{System}`
3. Files: `Provider.cs`, `ProviderBuilder.cs`, `Source/Configuration.cs`
4. Add the project to `Syntra.slnx`
5. Reference Core with `<ProjectReference Include="..\Core\Core.csproj" />`
6. Give every property of `Source/Configuration.cs` a `<summary>`, an `<example>` holding the YAML
   value, and `Defaults to <c>value</c>.` when it has a default
   (see [connector-development.md](connector-development.md#documenting-the-configuration))
7. Reference the project from `ConfigurationSchema/ConfigurationSchema.csproj` and regenerate the
   schema: `dotnet run --project ConfigurationSchema -- schemas/syntra.schema.json`

### New Consumer
Same pattern with `Consumer.{System}/` and `Target/Configuration.cs`, steps 6 and 7 included

### New Database Tables
1. Add to `Consumer.AzureSQL.Database` under `Tables/`
2. Follow the `{Prefix}{Entity}` naming
3. Include ALL standard columns (Id, Identity, Inserted, InsertedBy, Updated, UpdatedBy, Deleted, RowVersion)
4. Create UPDATE trigger for timestamp maintenance
5. Add a `<Build Include="..." />` item to the `.sqlproj` - a Visual Studio SSDT project lists its
   files explicitly. Visual Studio does this for you when you add the file through the IDE.

### Database Project Architecture

`Consumer.AzureSQL.Database` is a **Visual Studio SSDT project** (`ToolsVersion 4.0`, DSP Sql170,
`TargetFrameworkVersion v4.7.2`). It is the single database project: tables, views and functions,
building to a `.dacpac`.

**It builds with `MSBuild.exe`, not `dotnet build`.** It imports SSDT targets that ship with
Visual Studio, so `dotnet build` fails with `MSB4278`. Consequences:

- `Syntra.slnx` is the Visual Studio solution and contains it.
- CI and `dotnet build` use `Syntra.CI.slnf`, a solution filter covering the C# projects only.
  Add new C# projects to both files.
- **Do not convert it to `Microsoft.Build.Sql` SDK style.** That format needs the SDK-style SQL
  project system (`MSBuild\Sdks\Microsoft.SqlProject.Sdk`), which is absent from a stock Visual
  Studio install. Without it the project does not load in the IDE at all - the symptom is
  *"The item '...' does not exist in the project directory; Document load is being skipped"*.
- `Directory.Build.targets` rules for SQL projects are gated on `UsingMicrosoftBuildSqlSdk`, so
  they never touch this project. An SSDT project sets its own `TargetFrameworkVersion`; imposing
  one from `Directory.Build.*` breaks it with `MSB3644`.

### New Objects for the API
1. A read is an inline table-valued function `FN_S1FE_{Entity}[_{Qualifier}]` or a view; a change
   is a procedure `SP_S1FE_{Entity}[_{Qualifier}]_{VERB}`
2. Declare the key with `Syntra.Key` where the object is not named after its entity
3. Describe the object, its columns and its parameters with extended properties
4. Grant it to the database role of the consumer it is written for, not to the tables below it
5. Add it to `Consumer.AzureSQL.Database` under `Functions/` or `Stored Procedures/`
6. Follow [api-database-objects.md](api-database-objects.md)
