# Syntra

[![License: Apache 2.0](https://img.shields.io/badge/License-Apache_2.0-blue.svg)](LICENSE)
[![Build](https://github.com/PenguinConverters/Syntra/actions/workflows/build.yml/badge.svg)](https://github.com/PenguinConverters/Syntra/actions/workflows/build.yml)
[![CodeQL](https://github.com/PenguinConverters/Syntra/actions/workflows/codeql.yml/badge.svg)](https://github.com/PenguinConverters/Syntra/actions/workflows/codeql.yml)
[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/download)

**Syntra** is an IAM (Identity & Access Management) and Automation framework by **Penguin Converters AG**.

It reads from multiple sources (databases, APIs, directories) and writes to multiple destinations using a connector-agnostic architecture. Syntra supports full and delta synchronization, transaction workflows with approval chains, and exposes a dynamic REST API with OData and OpenAPI support.

## Development, Collaboration and Release Process

Penguin Converters carries out its internal development, code reviews, automated testing, and CI/CD validation within its own private, on-premises GitLab environment.

This public GitHub repository is maintained to promote transparency, encourage community collaboration, and welcome external contributions. We encourage developers, integrators, and users to share their ideas, propose alternative solutions, suggest improvements, and contribute through standard GitHub workflows, including issues and pull requests.

Changes published by Penguin Converters may have already undergone extensive internal development, testing, and validation. Therefore, the timing of public commits, pull requests, and merges does not necessarily reflect the complete development lifecycle.

Our goal is to combine engineering excellence, security, and operational integrity with openness, knowledge sharing, and collaborative innovation.

## Key Features

- **Connector-Agnostic Synchronization** - Plugin-based providers (sources) and consumers (destinations) loaded dynamically via reflection
- **Full & Delta Sync** - USN tracking for Active Directory, delta tokens for Microsoft Graph, DateTime offset for APIs
- **Host Agnostic** - Runs as CLI tool, Windows Service, Linux Daemon (systemd), or Azure Function
- **Dynamic REST API** - Views, functions and procedures of the database served on a session of the caller: Entra on-behalf-of or Kerberos delegation, per-record authorization in SQL
- **Stateless paging** - Links that carry the request and the position; keyed objects are continued by seeking
- **Dynamic $metadata and OpenAPI** - Both generated at run time from the database catalog, per caller
- **Transaction Workflows** - Approval chains with dynamic approver selection, audit trails
- **Security Graph** - Graph-based security modeling with confidentiality/availability factor scoring
- **Schema Designer** - Automatic SQL schema inference from source data
- **Credential Protection** - Keyra SDK integration for encrypted configuration

## Supported Connectors

### Providers (Sources)
| Connector | System | Delta |
|-----------|--------|-------|
| ActiveDirectory | On-premises AD (LDAP) | USN |
| EntraID | Microsoft Entra ID | Graph delta |
| AzureResources | Azure Resource Manager | Full |
| AzureSQL | SQL Server / Azure SQL | DateTime |
| ServiceNow | ServiceNow ITSM | DateTime |
| CMDB | Generic CMDB | DateTime |
| Exchange | Exchange Online | Graph |
| DevOps | Azure DevOps | REST |

### Consumers (Destinations)
| Connector | System |
|-----------|--------|
| AzureSQL | SQL Server / Azure SQL (includes platform schema) |
| ActiveDirectory | On-premises AD (LDAP write-back) |
| SchemaDesigner | Profiles what a source delivers and recommends a schema for it |

## Solution Structure

One solution, `Syntra.slnx`, holds every project. Folder and project-file names drop the
`PenguinConverters.` prefix; assembly and package identity keep it in full, so the tier
prefix does the grouping without a folder tree:

```
Core/                       # Core interfaces, entities, configuration
ActiveDirectory/            # LDAP operations library
Api/                        # REST API (OData, OpenAPI, $metadata)
Host.Console/               # CLI application
Host.Service/               # Windows Service / Linux Daemon
Provider.*/                 # Source connectors
Consumer.*/                 # Destination connectors
Consumer.AzureSQL.Database/ # SSDT database project (builds with MSBuild.exe)
ConfigurationSchema/        # Exports the job-file schema from the connectors' XML documentation
*.Tests/                    # Test project, next to its subject
schemas/                    # syntra.schema.json: the schema of a job file
tools/                      # Tools that are not .NET projects (configuration generator, lab directory)
```

`Syntra.CI.slnf` is a solution filter over the C# projects. It exists because the database
project is a Visual Studio SSDT project that the dotnet CLI cannot build, so command-line and
CI builds use the filter while Visual Studio opens the full solution.

Each project remains independently publishable as a NuGet package
(`dotnet pack Core/Core.csproj` produces `PenguinConverters.Syntra.Core`).

## Quick Start

```bash
# Build everything (solution filter: the C# projects; this is what CI runs)
dotnet build Syntra.CI.slnf

# Build one project
dotnet build Core/Core.csproj

# Run a one-time sync
dotnet run --project Host.Console/ -- --configuration=config.yaml

# Run schema discovery
dotnet run --project Host.Console/ -- --configuration=config.yaml --schema
```

## Documentation

- [Architecture](ARCHITECTURE.md) - System design and patterns
- [User Guide](docs/user-guide.md) - Installation and usage
- [API Reference](docs/api-reference.md) - REST API contract
- [Hosting the API](docs/api-hosting.md) - Entra on-behalf-of, Kerberos delegation, checking a deployment
- [Database Objects for the API](docs/api-database-objects.md) - Writing views, functions and procedures the API serves
- [Schema Designer](docs/schema-designer.md) - Finding out what a source delivers and which table fits it
- [Sample Jobs](samples/README.md) - Complete job configurations to test with and to start a production job from
- [Configuration Generator](docs/configuration-generator.md) - Writing a job file in the browser, and editor completion from the job-file schema
- [Connector Development](docs/connector-development.md) - Building new connectors

- [Contributing](.github/CONTRIBUTING.md) - Build instructions, coding standards, pull request process
- [Security Policy](.github/SECURITY.md) - How to report a vulnerability

## Requirements

- .NET 10.0 SDK
- SQL Server 2016+ (for the SQL schema projects and `Consumer.AzureSQL`)

## Third-Party Components

### Keyra SDK

`PenguinConverters.Syntra.Core` depends on the **Keyra SDK** (`PenguinConverters.Keyra`) for
credential protection, and every other component depends on Core. Keyra supplies the `Secret`
configuration node, the `Decryptor` that opens it, and `DecryptorBuilder`.

> **The Keyra SDK is proprietary and separately licensed.** It is **not** covered by the
> Apache-2.0 license that governs Syntra, and its source is not public.

Keyra is published on nuget.org, so cloning and building this repository needs no feed
configuration and no credentials:

```bash
git clone https://github.com/PenguinConverters/Syntra.git
dotnet build Syntra.CI.slnf
```

Being able to restore the packages is not a licence to use them. Nothing in Syntra's
Apache-2.0 grant conveys any right to use, copy, modify, or redistribute the Keyra SDK.
See [NOTICE](NOTICE) for the full statement, and
[CONTRIBUTING.md](.github/CONTRIBUTING.md#the-keyra-sdk-dependency) for how credentials are
protected.

The SQL schema project (`Consumer.AzureSQL.Database`) has no Keyra dependency and
builds with the .NET SDK alone.

### Other dependencies

All remaining dependencies come from nuget.org under their own licenses - Azure SDK,
Microsoft.Graph, Microsoft.Identity.Web, Microsoft.Data.SqlClient, Microsoft.OData.Core,
Microsoft.OpenApi.OData, YamlDotNet, NCrontab.Signed and NUnit among them.

## Contributing

Contributions are welcome. Please read [CONTRIBUTING.md](.github/CONTRIBUTING.md) before
opening a pull request, and note that this project follows the
[Contributor Covenant](.github/CODE_OF_CONDUCT.md).

Found a security issue? **Do not open a public issue** - use
[private vulnerability reporting](https://github.com/PenguinConverters/Syntra/security/advisories/new).
See [SECURITY.md](.github/SECURITY.md).

## License

Copyright 2026 Penguin Converters AG.

Licensed under the [Apache License, Version 2.0](LICENSE). You may obtain a copy of the
License at http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software distributed under the
License is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND,
either express or implied.

The Keyra SDK is excluded from this grant - see [Third-Party Components](#third-party-components).
