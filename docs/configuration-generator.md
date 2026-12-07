# Configuration generator

The configuration generator writes a Syntra job file - the YAML that `CMDSYNTRA` and the service
host run - in a browser, on any platform, without .NET installed. Pick a provider and a consumer,
fill in what the run needs, and copy or download the result. Every property shows its description,
an example and its default, taken from the XML documentation of the connector.

The same information is published as a JSON schema, `schemas/syntra.schema.json`, which gives an
editor completion and validation for job files.

## Using the page

The page is one self-contained file, `index.html`. It needs no server and no network: open it from
disk in any current browser.

- **Get it** from a [release](https://github.com/PenguinConverters/Syntra/releases):
  `syntra-configuration-generator-<version>.html`, or `ConfigurationGenerator.html` inside any
  host archive. Between releases, take the `ConfigurationGenerator` artifact of the *Build*
  workflow, or build it (below).
- **Job** - the settings of the job itself: `ObjectNamespace`, `Schedule` (service host only),
  `Delta` and the `Keyra` key location.
- **Source** / **Target** - choose the connector; its `Type` is written for you and its properties
  appear below it. Sections such as `Authentication`, `Pagination` or a Keyra secret open into
  their own fields.
- **Inputs** - a property left empty is not written, so the connector uses its default. Each field
  shows its default (or an example) as a placeholder; **Use example** copies the example in. A list
  of values takes one value per line. Maps and nested lists such as `Properties`, `PrimaryKeys` or
  `Children` take YAML, in flow style (`{ objectGUID: }`) or block style.
- **Filter properties** narrows every section to the properties whose name or description contains
  the text.
- **Descriptions as comments** writes the first sentence of each description above its key.
- **Load schema...** replaces the embedded schema with another `syntra.schema.json`, for example
  one exported from a build that carries a newer connector.

The page writes what you fill in; it does not check dependencies between settings. Review the file,
then run it with `CMDSYNTRA --configuration=<file> --schema` first to see what the source delivers
without writing anything.

## Editor completion with the schema

Editors that use the YAML language server (Visual Studio Code with the *YAML* extension, among
others) validate and complete a job file against the schema when the file names it on its first
line:

```yaml
# yaml-language-server: $schema=https://raw.githubusercontent.com/PenguinConverters/Syntra/main/schemas/syntra.schema.json
ObjectNamespace: "ActiveDirectory.ADGroup"
Source:
  Type: "PenguinConverters.Syntra.Provider.ActiveDirectory"
```

A local path works too: `$schema=../schemas/syntra.schema.json`. Hovering a key shows its
description, and the properties offered under `Source` and `Target` follow the connector `Type`
names.

## How it is built

```
Configuration classes + XML documentation
        │  ConfigurationSchema (dotnet run)       JsonSchemaExporter + <summary>/<example>/"Defaults to"
        ▼
schemas/syntra.schema.json                        committed; ConfigurationSchema.Tests keeps it current
        │  tools/ConfigurationGenerator (npm run build)   TypeScript, compiled and inlined
        ▼
tools/ConfigurationGenerator/dist/index.html      the page, schema embedded
```

**The schema.** `ConfigurationSchema` is a console application that references every connector.
For each assembly named `PenguinConverters.Syntra.Provider.*` with a `Source.Configuration` class,
or `PenguinConverters.Syntra.Consumer.*` with a `Target.Configuration` class, it exports the shape
of that class with `System.Text.Json.Schema.JsonSchemaExporter` and documents every property from
the XML documentation files beside it: `<summary>` and `<remarks>` become the description,
`<example>` the example and the value after `Defaults to` the default. The root of the job file
takes its settings from `Core.Settings.Configuration`. A connector is documented by its own XML
comments only - how to write them is in
[connector-development.md](connector-development.md#documenting-the-configuration).

```bash
dotnet run --project ConfigurationSchema -- schemas/syntra.schema.json
```

It writes nothing and lists what is missing when a property lacks a summary or an example, or
states a default its type cannot hold. Without a file name it writes `schemas/syntra.schema.json`
of the repository it was built in, the nearest directory above its output that holds
`Syntra.slnx`.

**The page.** `tools/ConfigurationGenerator` holds the TypeScript sources. Its only dependency is
the TypeScript compiler; it needs Node.js to build, not to run.

```bash
cd tools/ConfigurationGenerator
npm install
npm run build          # writes dist/index.html with schemas/syntra.schema.json embedded
```

`node out/build/bundle.js <schema> <page>` embeds another schema file into another page.
`package-lock.json` pins the compiler, so every build uses the same one.

### In Visual Studio

Both halves are projects of `Syntra.slnx`.

- **The page** is `tools/ConfigurationGenerator/ConfigurationGenerator.esproj`, a JavaScript
  project (`Microsoft.VisualStudio.JavaScript.Sdk`) in the solution folder `tools`. *Build
  Solution* runs `npm install` when `package.json` or `package-lock.json` changed and
  `npm run build` when a source, the schema or the configuration changed, so a build with nothing
  changed skips both. TypeScript errors appear in the Error List; the page is
  `tools/ConfigurationGenerator/dist/index.html`. *Clean* removes `out/` and `dist/`.
- **Node.js** is taken from `PATH`, and otherwise from the copy Visual Studio installs with its
  *Node.js development* workload, so a separate installation is not needed. With neither, the
  project builds nothing and reports warning `SYNTRA0003`; the rest of the solution builds as
  usual. `dotnet build Syntra.slnx` behaves the same way, finding Node.js on `PATH` only.
- **The schema** is regenerated by starting `ConfigurationSchema`: set it as the startup project
  and press Ctrl+F5. Started without arguments, it writes `schemas/syntra.schema.json`. Build the
  page afterwards to embed the new schema.

The page project does not use `Directory.Build.props` or `Directory.Build.targets`: they describe
.NET assemblies, which a page is not. It is not part of `Syntra.CI.slnf`; the *Build* workflow
builds the page with npm.

## Limits

- The page shows what the configuration classes declare. A setting read from somewhere else, such
  as the `Logging` section of `appsettings.json`, is not part of a job file and does not appear.
- Defaults set in code after the file is read are shown where the class states them. A RESTful
  connector's own defaults for nested sections (for example the authentication mode CMDB uses) are
  described on the connector, not on each nested field.
- Values are not validated beyond their type. A connector reports what it cannot use when it runs.
