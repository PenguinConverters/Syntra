# Syntra - Architecture Documentation

## Overview

Syntra is an enterprise IAM (Identity & Access Management) and Automation framework developed by Penguin Converters AG. It provides a unified platform for:

- **Data Synchronization**: Reading from multiple sources (databases, APIs, directories) and writing to multiple destinations
- **Identity Governance**: Managing identities, roles, relationships, and organizational structures
- **Transaction Workflows**: Approval chains, audit trails, and automated change management
- **Security Analysis**: Graph-based security modeling with factor scoring for risk assessment
- **Data Auditing**: Near-live data transformation tracking for compliance and security gap identification

## Core Concepts

### Connector Architecture

Syntra uses a **connector-agnostic** design based on the Factory/Builder pattern:

```
┌─────────────────────────────────────────────────────────────────┐
│                        Syntra Core                              │
│                                                                 │
│  ┌──────────┐    ┌──────────────┐    ┌───────────────────────┐  │
│  │ Handler  │───▶│InstanceBuilder│───▶│ Dynamic Assembly Load │  │
│  └──────────┘    └──────────────┘    └───────────────────────┘  │
│       │                                        │                │
│       ▼                                        ▼                │
│  ┌──────────┐                          ┌──────────────┐         │
│  │  Config  │                          │  IProvider /  │         │
│  │  (YAML)  │                          │  IConsumer    │         │
│  └──────────┘                          └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
        │                                        │
        ▼                                        ▼
┌───────────────┐                    ┌───────────────────┐
│  Source        │                    │  Destination       │
│  ─────────     │                    │  ────────────      │
│  Active Dir    │                    │  Azure SQL         │
│  Entra ID      │                    │  Active Directory  │
│  Azure Res     │                    │  Schema Designer   │
│  SQL / Oracle  │                    │                    │
│  ServiceNow    │                    │                    │
│  Exchange      │                    │                    │
│  DevOps        │                    │                    │
│  Tenable       │                    │                    │
│  Tufin         │                    │                    │
│  Infoblox      │                    │                    │
│  CMDB          │                    │                    │
│  Ciphersuite   │                    │                    │
└───────────────┘                    └───────────────────┘
```

### Provider (Source) Interface

```csharp
public interface IProvider
{
    byte[]? Metadata { get; }
    bool HadErrors { get; }
    IAsyncEnumerable<IEntity> RetrieveAsync(
        IEnumerable<string> properties,
        CancellationToken cancellationToken = default);
}

public interface IProviderBuilder
{
    void AddConfiguration(byte[] configuration);
    void AddMetadata(byte[]? metadata);
    void AddDeserializer(Func<byte[], Type, object> deserializer);
    void AddLogger(ILogger logger);
    void AddDecryptor(Decryptor decryptor);
    IProvider Build();
}
```

### Consumer (Destination) Interface

```csharp
public interface IConsumer
{
    bool HadErrors { get; }
    Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default);
    Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default);
}

public interface IConsumerBuilder
{
    void AddConfiguration(byte[] configuration);
    void AddDeserializer(Func<byte[], Type, object> deserializer);
    void AddLogger(ILogger logger);
    void AddDecryptor(Decryptor decryptor);
    IConsumer Build();
}
```

### Entity Model

Every synchronized record is wrapped in an `IEntity`:

```csharp
public interface IEntity
{
    string? Identifier { get; }
    EntityState State { get; set; }  // Unclassified, Created, Updated, Deleted
    IDictionary<string, object?> Properties { get; }
}
```

## Synchronization Modes

### Full Sync
1. Provider streams **all** entities from source as an `IAsyncEnumerable<IEntity>`
2. Consumer processes each entity (INSERT/UPDATE via MERGE)
3. Consumer runs `FinalizeAsync()` which marks unmatched destination rows as deleted
4. Threshold enforcement prevents accidental mass deletion

### Delta Sync
1. Provider receives previous metadata (e.g., USN, DateTime offset, delta token)
2. Provider streams only **changed** entities since last sync
3. Consumer processes changed entities only
4. `FinalizeAsync()` is skipped (no deletion reconciliation)
5. Updated metadata stored for next run

### Streaming and Parallelism
The pipeline is asynchronous end to end. `RetrieveAsync` yields entities as pages arrive
from the source rather than materializing the full result set, and consumers await that
stream directly. Consumers that support concurrent writes drive the stream with
`Parallel.ForEachAsync`, bounded by the connector's `MaxDegreeOfParallelism` setting;
consumers whose target requires ordered or single-threaded writes use `await foreach`.
A `CancellationToken` flows from the host through the consumer into the provider, so a
service shutdown or Ctrl+C stops an in-flight sync at the next await point.

The LDAP library reaches the directory through an `ILdapClient`, of which there are two. On
Windows it is `System.DirectoryServices.Protocols`, which binds with Negotiate or Kerberos. That
SDK exposes only the APM `BeginSendRequest`/`EndSendRequest` pair, which
`LdapConnectionExtensions.SendRequestAsync` bridges to `await`, mapping cancellation onto
`LdapConnection.Abort`; its bind remains synchronous — the SDK has no asynchronous bind, and
wrapping it would move the block to a thread-pool thread without gaining scalability. On Linux and
Unix it is the managed `Novell.Directory.Ldap.NETStandard`, which is asynchronous throughout,
needs no native LDAP library and speaks LDAPS through the .NET TLS stack. `LdapClientVendor`
overrides the choice. See [docs/active-directory.md](docs/active-directory.md).

A retrieval that leaves something out must say so, because a consumer reconciling deletions would
otherwise take everything it was not shown for deleted. A provider either throws, or completes its
stream with what it could read and reports `HadErrors`. A consumer reconciles only after a stream
that ended normally from a provider that reports no errors, and a host reports a run as failed
when either side does.

### Delta Mechanisms by Connector
| Connector | Delta Key | Mechanism |
|-----------|-----------|-----------|
| Active Directory | USN | `uSNChanged >= previousUSN` filter |
| Entra ID | Delta Token | Microsoft Graph `/delta` endpoint |
| SQL Sources | DateTime Offset | `WHERE ModifiedDate > @lastSync` |
| ServiceNow/CMDB | DateTime Offset | REST API date filter |
| Azure Resources | N/A | Full sync only |

## Host Patterns

Syntra's synchronization engine is **host agnostic**:

### 1. Console Application (`PenguinConverters.Syntra.Host.Console`)
- Single-run execution from command line
- Args: `--configuration={file.yaml} [--schema [--mssql] [--key=...] [--table=...] [--sample=...] [--margin=...]]`
- `--schema` runs the schema designer in place of the target: the source is read, nothing is written,
  and the schema recommended for it is reported (see [docs/schema-designer.md](docs/schema-designer.md))

### 2. Windows Service / Linux Daemon (`svcsyntra`)
- Long-running background service
- Cron-based scheduling via NCrontab
- Loads multiple configurations from `Configuration/` directory
- Lease file locking prevents concurrent execution
- Cross-platform: `.UseWindowsService()` + `.UseSystemd()`

### 3. REST API (`PenguinConverters.Syntra.Api`)
The API serves three kinds of consumer from one engine: a frontend that is rendered from what
the database returns, automation that creates changes, and tools that read near-live data.

- It holds no definition of any object. Tables, views, table-valued functions and stored
  procedures are read from the database catalog at run time, and `$metadata` and the OpenAPI
  document are generated from that same catalog for each caller.
- The database session belongs to the caller: Microsoft Entra ID on-behalf-of in the cloud,
  Kerberos constrained delegation on-premises. The identity of the API needs no right to data,
  and there is no fallback identity.
- `GET` reads views, tables and inline table-valued functions; it never executes a procedure.
  `POST`, `PATCH`, `PUT` and `DELETE` execute procedures and nothing else.
- A read is one parameterised statement composed over the object, with every value sent in the
  type of its column. Rows are streamed from the reader to the response.
- Paging is stateless: a link carries the request and the position, and an object with a key is
  continued by seeking from the last row.

See [docs/api-reference.md](docs/api-reference.md), [docs/api-hosting.md](docs/api-hosting.md)
and [docs/api-database-objects.md](docs/api-database-objects.md).

## Database Schema

### Naming Conventions
- Primary Key: `{TableName}Id` (UNIQUEIDENTIFIER, DEFAULT NEWSEQUENTIALID())
- Identity: `{TableName}Identity` (INT IDENTITY)
- Audit: `{TableName}Inserted`, `{TableName}InsertedBy`, `{TableName}Updated`, `{TableName}UpdatedBy`
- Soft Delete: `{TableName}Deleted` (DATETIME2 NULL)
- Concurrency: `{TableName}RowVersion` (ROWVERSION)

### Core Schema (S1 prefix)

#### Transaction & Workflow
- **S1Transaction** - Pending operations with predecessor chaining
- **S1TransactionOperation** - Operation definitions (target, method, URI)
- **S1TransactionResult** - Execution results with error tracking
- **S1Approval** - Approval workflow definitions with dynamic approver selection
- **S1ApprovalRequest** - Approval instances with state machine
- **S1ApprovalState** - State enum (New, Approved, Rejected, Expired, Cancelled)

#### Identity & Organization
- **S1Identity** - User/identity records (SCIM RFC-7643 compliant)
- **S1OrganizationalUnit** - Organizational hierarchy
- **S1Role** / **S1RoleType** - Role definitions and types
- **S1Relationship** / **S1RelationshipType** - Generic entity relationships

#### Infrastructure
- **S1Target** / **S1TargetType** / **S1TargetNamespace** - Target system registry
- **S1Streamer** - Stored SQL queries for report generation
- **S1Shadow** - History for all tables: the serialized rows that were changed, kept only for the tables
  configured for it. Filled by a database trigger, or by an external workflow listening on `{Table}Timestamp`
- **S1Messaging** - Internal messaging system

### Security Graph Schema (S1 prefix)
- **S1Node** - Security graph nodes with Confidentiality/Availability factors
- **S1Edge** - Graph relationships
- **S1EdgeType** - Edge type definitions with factor weights

### Frontend Content and Object Descriptions
- A frontend is defined in the database: inline functions `FN_S1FE_*` return rows and forms,
  procedures `SP_S1FE_*` perform the actions.
- A column whose name holds `=>` is written as a nested object, which is how a function hands a
  client links, fields and buttons beside its data.
- What an object is - its columns, parameters and key - is read from the catalog. Descriptions,
  display names and validation patterns are extended properties on the object itself.

## Credential Management

All credentials use the **Keyra SDK** (`PenguinConverters.Keyra`), a separately licensed
proprietary component distributed as a NuGet package. See [README](README.md#third-party-components).

```csharp
// Encrypt a credential
using var decryptor = new DecryptorBuilder()
    .UseKeyFile("path/to/key.keyra")
    .WithPassword("vaultPassword")
    .Build();

string ciphertext = decryptor.Encrypt("myDatabasePassword");

// Decrypt at runtime
char[] plaintext = decryptor.Decrypt(ciphertext);
```

Sensitive values are held in `PenguinConverters.Keyra.SecureBuffer<T>` rather than plain
strings. Protected values integrate with configuration:
```yaml
Source:
  ConnectionString:
    Value: "BASE64_ENCRYPTED_STRING"
    Protected: true
  Password:
    Value: "plaintext-for-dev"
    Protected: false
```

## Security Features

### Schema Designer
Analyzes entity structures to infer SQL schemas:
- Detects data types (numeric, boolean, datetime, string, unicode)
- Calculates MaxLength for string columns
- Generates T-SQL CREATE TABLE statements
- Outputs JSON definition for documentation

### Security Graph (S1)
- Models security relationships as directed graph
- **CFactor** (Confidentiality) and **AFactor** (Availability) scoring
- Inherited factor calculation via recursive CTE
- Identifies lateral movement paths across systems

### API Security
- Bearer tokens of Microsoft Entra ID, exchanged on behalf of the caller for a database token
- Windows Negotiate with Kerberos constrained delegation; a caller authenticated with NTLM is
  refused
- Every statement runs on a session of the caller; grants and inline functions in the database
  decide what is reachable and which rows are returned
- A missing object and a denied permission are answered alike, so an answer does not reveal
  which objects exist

## Solution Organization

Each component is an independent Solution that can be published as a NuGet package:

| Solution | Type | Purpose |
|----------|------|---------|
| PenguinConverters.Syntra.Core | Library | Core interfaces, entities, configuration, builders |
| PenguinConverters.Syntra.ActiveDirectory | Library | LDAP operations library |
| PenguinConverters.Syntra.Api | Web API | REST API with OData/OpenAPI |
| CMDSYNTRA | Console App | CLI synchronization runner |
| svcsyntra | Worker Service | Background service with scheduling |
| PenguinConverters.Syntra.Provider.* | Library | Source connectors (one per system) |
| PenguinConverters.Syntra.Consumer.* | Library | Destination connectors |
| Consumer.AzureSQL.Database | SSDT | Database project (DSP Sql170) - tables, views, functions; builds to .dacpac with MSBuild.exe |
| PenguinConverters.Syntra.ConfigurationSchema | Console App (not packed) | Exports `schemas/syntra.schema.json`, the schema of a job file, from the connectors' configuration classes and XML documentation |
| tools/ConfigurationGenerator | TypeScript (static page) | Writes a job file in any browser from that schema; see [docs/configuration-generator.md](docs/configuration-generator.md) |

The job-file schema is generated, not written: `JsonSchemaExporter` supplies the shape of each
connector's `Configuration`, and the XML documentation supplies the description, example
(`<example>`) and default (`Defaults to <c>…</c>`) of every property. `ConfigurationSchema.Tests`
fails when a property is undocumented or the committed schema is out of date, so the generator,
editor completion and the code cannot drift apart.
