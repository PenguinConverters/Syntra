# Configuration generator

A static page, written in TypeScript, that writes Syntra job files (YAML) in any browser from the
configuration schema of the connectors, `schemas/syntra.schema.json`.

```bash
npm install
npm run build          # dist/index.html, self-contained: open it from disk
```

In Visual Studio, `ConfigurationGenerator.esproj` is part of `Syntra.slnx`: *Build Solution* runs
both commands, with the Node.js of Visual Studio when none is on `PATH`.

| Path | What it is |
|---|---|
| `src/schema.ts` | Reads the schema: references, connectors, the input a property takes |
| `src/yaml.ts` | Writes YAML, quoting a string only where YAML would read it otherwise |
| `src/form.ts` | One field per property, with its description, example and default |
| `src/main.ts` | The page: job settings, Source and Target, copy, download, load another schema |
| `src/index.html`, `src/style.css` | The page and its style |
| `build/bundle.ts` | Inlines the script, the style and the schema into `dist/index.html` |

See [docs/configuration-generator.md](../../docs/configuration-generator.md).
