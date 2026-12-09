# ApiDocs - the Markdown API reference

`ApiDocs` writes the API reference in `docs/reference/`: one Markdown page for every public
type of every Syntra assembly and of the Keyra SDK, built from their XML documentation, with
every type in a signature linked to its own page.

The reference is generated for each release, from the tagged commit, and replaces
`docs/reference/` as a whole. Do not edit the pages by hand: the next release overwrites them.

## Running it

From the repository root, after a restore:

```
dotnet restore Syntra.CI.slnf -p:Version=1.0.14.0
dotnet run --project tools/ApiDocs -c Release -- --solution Syntra.CI.slnf --out <folder> --version 1.0.14.0 --sha <commit>
```

| Option | Meaning |
|---|---|
| `--solution` | The solution or solution filter whose projects are documented |
| `--out` | The folder to write to. It must be new, empty, or hold an earlier reference, which is replaced |
| `--version` | The release version. It is also the tag that source links point at |
| `--sha` | The commit the reference is generated from, shown on the entry page |
| `--repository` | The repository that source links point into. Defaults to the public GitHub repository |

The run stops without writing anything when a project fails to compile. A missing restore is
the usual cause.

## What it documents

- **Every C# project in the solution filter**, except the `*.Tests` projects and anything under
  `tools/`. It reads them from source, so the pages show the assembly identity a release builds
  and every type and member links to the line that declares it.
- **The Keyra SDK**, the `PenguinConverters.Keyra` package, read from the referenced assembly and
  the XML documentation file that ships beside it. It has no public source, so its pages have no
  source links. Only the assemblies the generator names are documented. Any other Keyra assembly
  stays undocumented until someone adds it there.
- **Public and protected members only.** Internal and private members, accessors and
  compiler-generated members are left out.

## Layout

```
docs/reference/
  README.md                         version and commit; assemblies; namespaces
  assemblies/<Assembly>.md          identity, version, source folder, references, namespaces
  <Namespace>/README.md             the types of the namespace, with their assemblies
  <Namespace>/<Type>.md             one page per type; each member has an anchor of its own
```

Folders and pages carry fully qualified names. A generic type carries its number of type
parameters after a dash, so `Result` and `Result<T>` get `Result.md` and `Result-1.md`. A nested
type is named after the types containing it, as in `Outer.Inner.md`.

## Links

- A Syntra or Keyra SDK type links to its page in the reference.
- A type from the .NET runtime or a Microsoft library that Microsoft's API browser covers links to
  its page on learn.microsoft.com.
- Any other type is shown by name only, without a link.

`<inheritdoc/>` is resolved against the overridden member, the implemented interface member, or
the member its `cref` names.
