/**
 * The Source or Target section of the form: the connector chosen and its fields.
 */
interface Section {
    role: string;
    connector(): ConnectorDefinition | undefined;
    fields(): FieldSet | undefined;
}

/**
 * The configuration generator: a form built from the Syntra configuration schema, and the job
 * file it writes.
 */
class Generator {
    private readonly host: HTMLElement;
    private readonly output: HTMLElement;
    private readonly comments: HTMLInputElement;
    private readonly search: HTMLInputElement;
    private resolver: SchemaResolver = new SchemaResolver({});
    private root: FieldSet | undefined;
    private sections: Section[] = [];

    /**
     * Creates the generator over the elements of the page.
     * @param host The element the form is built in.
     * @param output The element the job file is shown in.
     * @param comments The option writing descriptions as comments.
     * @param search The text filtering the fields.
     */
    public constructor(host: HTMLElement, output: HTMLElement, comments: HTMLInputElement, search: HTMLInputElement) {
        this.host = host;
        this.output = output;
        this.comments = comments;
        this.search = search;
        this.comments.addEventListener("change", (): void => this.render());
        this.search.addEventListener("input", (): void => this.filter());
    }

    /**
     * Builds the form for a schema document.
     * @param schema The Syntra configuration schema.
     */
    public load(schema: JsonSchema): void {
        this.resolver = new SchemaResolver(schema);
        this.host.replaceChildren();
        this.sections = [];

        const properties: Record<string, JsonSchema> = schema.properties ?? {};
        const job: HTMLElement = this.panel("Job", schema.description ?? "");
        this.root = buildFieldSet(properties, this.resolver, (): void => this.render(), ["Source", "Target"]);
        job.appendChild(this.root.element);

        for (const role of ["Source", "Target"]) {
            this.sections.push(this.buildSection(role, this.resolver.resolve(properties[role])));
        }

        this.render();
    }

    /**
     * Returns the job file the form describes.
     * @returns The YAML text.
     */
    public yaml(): string {
        const comments: Map<string, string> = new Map();
        const job: YamlMap = this.root?.collect() ?? new Map();

        if (this.comments.checked) {
            this.root?.describe("", comments);
        }

        for (const section of this.sections) {
            const connector: ConnectorDefinition | undefined = section.connector();

            if (connector === undefined) {
                continue;
            }

            const map: YamlMap = new Map<string, YamlNode>([["Type", connector.name]]);
            section.fields()?.collect().forEach((value: YamlNode, key: string): void => {
                map.set(key, value);
            });
            job.set(section.role, map);

            if (this.comments.checked) {
                comments.set(section.role, `${connector.title}: ${firstSentence(connector.schema.description ?? section.role)}`);
                section.fields()?.describe(section.role, comments);
            }
        }

        const header: string[] = [
            "# Syntra job configuration",
            "# Written by the Syntra configuration generator. Check every value before a run;",
            "# a key the connector does not know is ignored.",
            "",
        ];

        return header.concat(writeMap(job, 0, comments)).join("\n") + "\n";
    }

    /**
     * Returns the file name the job file is saved under: its object namespace, or job.yaml.
     * @returns The file name.
     */
    public fileName(): string {
        const name: YamlNode | undefined = this.root?.collect().get("ObjectNamespace");
        return (typeof name === "string" && name.trim().length > 0 ? name.trim().replace(/[^\w.-]+/g, "_") : "job") + ".yaml";
    }

    /**
     * Builds the Source or Target section: the choice of connector and its fields.
     * @param role "Source" or "Target".
     * @param schema The resolved schema of the section.
     * @returns The section.
     */
    private buildSection(role: string, schema: JsonSchema): Section {
        const panel: HTMLElement = this.panel(role, schema.description ?? "");
        const connectors: ConnectorDefinition[] = this.resolver.connectors(role);
        const choice: HTMLSelectElement = element("select", "connector");
        const placeholder: HTMLOptionElement = element("option", "", role === "Source" ? "Choose a provider..." : "Choose a consumer...");
        placeholder.value = "";
        choice.appendChild(placeholder);

        for (const connector of connectors) {
            const option: HTMLOptionElement = element("option", "", connector.title);
            option.value = connector.name;
            option.title = connector.name;
            choice.appendChild(option);
        }

        const label: HTMLLabelElement = element("label", "connector-label");
        label.appendChild(element("code", "name", "Type"));
        label.appendChild(choice);
        panel.appendChild(label);

        const about: HTMLDivElement = element("div", "connector-about");
        const body: HTMLDivElement = element("div");
        panel.appendChild(about);
        panel.appendChild(body);

        let fields: FieldSet | undefined;
        let selected: ConnectorDefinition | undefined;

        choice.addEventListener("change", (): void => {
            selected = connectors.find((connector: ConnectorDefinition): boolean => connector.name === choice.value);
            about.replaceChildren();
            body.replaceChildren();
            fields = undefined;

            if (selected !== undefined) {
                about.appendChild(element("div", "assembly", selected.name));
                about.appendChild(renderDescription(selected.schema.description ?? ""));
                fields = buildFieldSet(selected.schema.properties ?? {}, this.resolver, (): void => this.render(), ["Type"]);
                body.appendChild(fields.element);
            }

            this.filter();
            this.render();
        });

        return {
            role,
            connector: (): ConnectorDefinition | undefined => selected,
            fields: (): FieldSet | undefined => fields,
        };
    }

    /**
     * Adds a titled panel to the form.
     * @param title The title.
     * @param description The description shown under it.
     * @returns The panel.
     */
    private panel(title: string, description: string): HTMLElement {
        const panel: HTMLElement = element("section", "panel");
        panel.appendChild(element("h2", "", title));

        if (description.length > 0) {
            const about: HTMLDetailsElement = element("details", "about");
            about.appendChild(element("summary", "", firstSentence(description)));
            about.appendChild(renderDescription(description));
            panel.appendChild(about);
        }

        this.host.appendChild(panel);
        return panel;
    }

    /**
     * Shows only the fields matching the search text.
     */
    private filter(): void {
        const text: string = this.search.value.trim().toLowerCase();
        this.root?.filter(text);

        for (const section of this.sections) {
            section.fields()?.filter(text);
        }
    }

    /**
     * Writes the job file into the output.
     */
    private render(): void {
        this.output.textContent = this.yaml();
    }
}

/**
 * Starts the generator on the schema embedded in the page.
 */
function start(): void {
    const embedded: HTMLElement | null = document.getElementById("syntra-schema");
    const output: HTMLElement = document.getElementById("yaml")!;
    const status: HTMLElement = document.getElementById("status")!;
    const generator: Generator = new Generator(
        document.getElementById("form")!,
        output,
        document.getElementById("comments") as HTMLInputElement,
        document.getElementById("search") as HTMLInputElement);

    try {
        generator.load(JSON.parse(embedded?.textContent ?? "{}") as JsonSchema);
    } catch (error) {
        status.textContent = "The embedded schema could not be read: " + String(error);
    }

    document.getElementById("copy")!.addEventListener("click", (): void => {
        navigator.clipboard.writeText(generator.yaml()).then(
            (): void => { status.textContent = "Copied to the clipboard."; },
            (): void => { status.textContent = "The clipboard is not available; select the text and copy it."; });
    });

    document.getElementById("download")!.addEventListener("click", (): void => {
        const link: HTMLAnchorElement = element("a");
        link.href = URL.createObjectURL(new Blob([generator.yaml()], { type: "application/yaml" }));
        link.download = generator.fileName();
        link.click();
        URL.revokeObjectURL(link.href);
        status.textContent = "Saved as " + link.download + ".";
    });

    document.getElementById("schema-file")!.addEventListener("change", (event: Event): void => {
        const file: File | undefined = (event.target as HTMLInputElement).files?.[0];

        if (file === undefined) {
            return;
        }

        file.text().then((text: string): void => {
            generator.load(JSON.parse(text) as JsonSchema);
            status.textContent = "Loaded " + file.name + ".";
        }).catch((error: unknown): void => {
            status.textContent = file.name + " is not a Syntra configuration schema: " + String(error);
        });
    });
}

document.addEventListener("DOMContentLoaded", start);
