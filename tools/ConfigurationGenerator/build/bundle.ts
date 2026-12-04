/**
 * The functions of the Node.js file system module the bundle step uses.
 */
interface FileSystem {
    readFileSync(path: string, encoding: "utf8"): string;
    writeFileSync(path: string, data: string, encoding: "utf8"): void;
    mkdirSync(path: string, options: { recursive: boolean }): void;
}

/**
 * The functions of the Node.js path module the bundle step uses.
 */
interface PathModule {
    resolve(...segments: string[]): string;
    dirname(path: string): string;
}

declare const require: (id: string) => unknown;
declare const __dirname: string;
declare const process: { argv: string[]; exitCode: number | undefined };

const fileSystem: FileSystem = require("fs") as FileSystem;
const paths: PathModule = require("path") as PathModule;

/**
 * Writes the generator as one HTML file: the page with its style, its script and the schema
 * inlined, so it opens from disk in any browser without a server.
 * @param schemaPath The schema to embed, by default the one in the repository.
 * @param outputPath The page to write.
 */
function bundle(schemaPath: string, outputPath: string): void {
    const project: string = paths.resolve(__dirname, "..", "..");
    const template: string = fileSystem.readFileSync(paths.resolve(project, "src", "index.html"), "utf8");
    const style: string = fileSystem.readFileSync(paths.resolve(project, "src", "style.css"), "utf8");
    const script: string = fileSystem.readFileSync(paths.resolve(project, "out", "generator.js"), "utf8");
    const schema: string = JSON.stringify(JSON.parse(fileSystem.readFileSync(schemaPath, "utf8")));

    const page: string = template
        .split("/*STYLE*/").join(style.trim())
        .split("/*SCHEMA*/").join(schema.replace(/</g, "\\u003c"))
        .split("/*SCRIPT*/").join(script.replace(/<\/script/gi, "<\\/script").trim());

    fileSystem.mkdirSync(paths.dirname(outputPath), { recursive: true });
    fileSystem.writeFileSync(outputPath, page, "utf8");
}

const projectRoot: string = paths.resolve(__dirname, "..", "..");
const schemaArgument: string = process.argv[2] ?? paths.resolve(projectRoot, "..", "..", "schemas", "syntra.schema.json");
const outputArgument: string = process.argv[3] ?? paths.resolve(projectRoot, "dist", "index.html");

bundle(paths.resolve(schemaArgument), paths.resolve(outputArgument));
