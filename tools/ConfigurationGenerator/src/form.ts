/**
 * A set of properties shown in the form, read back as the mapping a job file writes.
 */
interface FieldSet {
    /** The element holding the fields. */
    element: HTMLElement;
    /** Returns the values set, in the order of the properties; an unset property is left out. */
    collect(): YamlMap;
    /** Returns the first sentence of the description of every property set, by its path. */
    describe(path: string, comments: Map<string, string>): void;
    /** Hides every field whose name and description do not contain the text. */
    filter(text: string): boolean;
}

/**
 * Creates an element with a class and text.
 * @param tag The tag name.
 * @param className The class, or an empty string.
 * @param text The text, or undefined.
 * @returns The element.
 */
function element<K extends keyof HTMLElementTagNameMap>(tag: K, className: string = "", text?: string): HTMLElementTagNameMap[K] {
    const created: HTMLElementTagNameMap[K] = document.createElement(tag);

    if (className.length > 0) {
        created.className = className;
    }

    if (text !== undefined) {
        created.textContent = text;
    }

    return created;
}

/**
 * Renders a description: paragraphs, lines starting with a dash as a list, and text in
 * backticks as code.
 * @param text The description.
 * @returns The element holding it.
 */
function renderDescription(text: string): HTMLElement {
    const container: HTMLDivElement = element("div", "description");

    for (const paragraph of text.split(/\n\n+/)) {
        const lines: string[] = paragraph.split("\n");

        if (lines.every((line: string): boolean => line.startsWith("- "))) {
            const list: HTMLUListElement = element("ul");

            for (const line of lines) {
                const item: HTMLLIElement = element("li");
                appendInline(item, line.substring(2));
                list.appendChild(item);
            }

            container.appendChild(list);
        } else {
            const block: HTMLParagraphElement = element("p");
            appendInline(block, lines.join(" "));
            container.appendChild(block);
        }
    }

    return container;
}

/**
 * Appends text, with the parts in backticks as code.
 * @param parent The element appended to.
 * @param text The text.
 */
function appendInline(parent: HTMLElement, text: string): void {
    text.split("`").forEach((part: string, index: number): void => {
        parent.appendChild(index % 2 === 1 ? element("code", "", part) : document.createTextNode(part));
    });
}

/**
 * Returns the first sentence of a description, as a comment above a key.
 * @param text The description.
 * @returns The sentence, without backticks.
 */
function firstSentence(text: string): string {
    const paragraph: string = text.split("\n\n")[0].replace(/`/g, "");
    const match: RegExpMatchArray | null = paragraph.match(/^.*?[.!?](?=\s|$)/);
    const sentence: string = (match === null ? paragraph : match[0]).replace(/^Gets or sets (a value indicating )?/, "");

    return sentence.charAt(0).toUpperCase() + sentence.substring(1);
}

/**
 * Builds the fields of a set of properties.
 * @param properties The properties, by name.
 * @param resolver The resolver of the document.
 * @param onChange Called whenever a value changes.
 * @param skip Names of properties not shown.
 * @returns The field set.
 */
function buildFieldSet(properties: Record<string, JsonSchema>, resolver: SchemaResolver, onChange: () => void, skip: string[] = []): FieldSet {
    const container: HTMLDivElement = element("div", "fields");
    const fields: Field[] = Object.keys(properties)
        .filter((name: string): boolean => !skip.includes(name))
        .map((name: string): Field => buildField(name, resolver.resolve(properties[name]), resolver, onChange));

    for (const field of fields) {
        container.appendChild(field.element);
    }

    return {
        element: container,
        collect(): YamlMap {
            const map: YamlMap = new Map();

            for (const field of fields) {
                const value: YamlNode | undefined = field.value();

                if (value !== undefined) {
                    map.set(field.name, value);
                }
            }

            return map;
        },
        describe(path: string, comments: Map<string, string>): void {
            for (const field of fields) {
                if (field.value() !== undefined) {
                    const keyPath: string = path.length === 0 ? field.name : path + "." + field.name;

                    if (field.description.length > 0) {
                        comments.set(keyPath, firstSentence(field.description));
                    }

                    field.nested?.describe(keyPath, comments);
                }
            }
        },
        filter(text: string): boolean {
            let any: boolean = false;

            for (const field of fields) {
                const nested: boolean = field.nested?.filter(text) ?? false;
                const own: boolean = text.length === 0 || (field.name + " " + field.description).toLowerCase().includes(text);
                const shown: boolean = own || nested;
                field.element.hidden = !shown;
                any = any || shown;

                if (nested && text.length > 0 && field.element instanceof HTMLDetailsElement) {
                    field.element.open = true;
                }
            }

            return any;
        },
    };
}

/**
 * One property in the form.
 */
interface Field {
    name: string;
    description: string;
    element: HTMLElement;
    nested?: FieldSet;
    value(): YamlNode | undefined;
}

/**
 * Builds the field of one property: its name and type, its input, its description, its example
 * and its default.
 * @param name The name of the property.
 * @param schema The resolved schema of the property.
 * @param resolver The resolver of the document.
 * @param onChange Called whenever a value changes.
 * @returns The field.
 */
function buildField(name: string, schema: JsonSchema, resolver: SchemaResolver, onChange: () => void): Field {
    const kind: FieldKind = kindOf(schema, resolver);
    const description: string = schema.description ?? "";
    const example: unknown = schema.examples !== undefined && schema.examples.length > 0 ? schema.examples[0] : undefined;
    const hasDefault: boolean = schema.default !== undefined;

    if (kind === "object") {
        const details: HTMLDetailsElement = element("details", "field section");
        const summary: HTMLElement = element("summary");
        summary.appendChild(element("code", "name", name));
        summary.appendChild(element("span", "type", "section"));
        details.appendChild(summary);

        if (description.length > 0) {
            details.appendChild(renderDescription(description));
        }

        if (example !== undefined) {
            details.appendChild(meta("Example", toFlow(example)));
        }

        const nested: FieldSet = buildFieldSet(schema.properties ?? {}, resolver, onChange);
        details.appendChild(nested.element);

        return {
            name,
            description,
            element: details,
            nested,
            value(): YamlNode | undefined {
                const map: YamlMap = nested.collect();
                return map.size === 0 ? undefined : map;
            },
        };
    }

    const container: HTMLDivElement = element("div", "field");
    const header: HTMLDivElement = element("div", "header");
    const label: HTMLLabelElement = element("label");
    label.appendChild(element("code", "name", name));
    label.appendChild(element("span", "type", typeLabel(schema, kind, resolver)));

    if (schema.deprecated === true) {
        label.appendChild(element("span", "deprecated", "deprecated"));
    }

    header.appendChild(label);
    container.appendChild(header);

    const input: HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement = buildInput(kind, schema, example);
    input.id = "field-" + Math.random().toString(36).substring(2);
    label.htmlFor = input.id;
    input.addEventListener("input", onChange);
    input.addEventListener("change", onChange);

    if (example !== undefined && kind !== "boolean" && kind !== "enum") {
        const use: HTMLButtonElement = element("button", "use", "Use example");
        use.type = "button";
        use.title = "Put the example into the field";
        use.addEventListener("click", (): void => {
            input.value = kind === "list" && Array.isArray(example) ? example.map(String).join("\n") : kind === "yaml" ? toFlow(example) : String(example);
            onChange();
        });
        header.appendChild(use);
    }

    container.appendChild(input);

    if (description.length > 0) {
        container.appendChild(renderDescription(description));
    }

    const facts: HTMLDivElement = element("div", "facts");

    if (example !== undefined) {
        facts.appendChild(meta("Example", toFlow(example)));
    }

    if (hasDefault) {
        facts.appendChild(meta("Default", toFlow(schema.default)));
    }

    if (facts.childElementCount > 0) {
        container.appendChild(facts);
    }

    return {
        name,
        description,
        element: container,
        value(): YamlNode | undefined {
            return readInput(kind, input, schema, resolver);
        },
    };
}

/**
 * Builds the input of a property.
 * @param kind The kind of input.
 * @param schema The resolved schema of the property.
 * @param example The example, or undefined.
 * @returns The input.
 */
function buildInput(kind: FieldKind, schema: JsonSchema, example: unknown): HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement {
    const fallback: string = schema.default !== undefined ? "default: " + toFlow(schema.default) : example !== undefined ? "e.g. " + toFlow(example) : "";

    if (kind === "boolean" || kind === "enum") {
        const select: HTMLSelectElement = element("select");
        const unset: HTMLOptionElement = element("option", "", schema.default !== undefined ? `(not set - ${toFlow(schema.default)})` : "(not set)");
        unset.value = "";
        select.appendChild(unset);

        const values: unknown[] = kind === "boolean" ? [true, false] : (schema.enum ?? []).filter((value: unknown): boolean => value !== null);
        values.forEach((value: unknown): void => {
            const option: HTMLOptionElement = element("option", "", String(value));
            option.value = String(value);
            const help: string | undefined = schema.enumDescriptions?.[(schema.enum ?? []).indexOf(value)];

            if (help !== undefined && help.length > 0) {
                option.title = help;
                option.textContent = `${String(value)} - ${help.length > 90 ? help.substring(0, 87) + "..." : help}`;
            }

            select.appendChild(option);
        });

        return select;
    }

    if (kind === "list" || kind === "yaml") {
        const area: HTMLTextAreaElement = element("textarea");
        area.rows = kind === "list" ? 3 : 4;
        area.spellcheck = false;
        area.placeholder = kind === "list"
            ? (Array.isArray(example) ? "one per line, e.g.\n" + example.map(String).join("\n") : "one per line")
            : "YAML, e.g. " + toFlow(example);
        return area;
    }

    const input: HTMLInputElement = element("input");
    input.type = kind === "integer" || kind === "number" ? "number" : "text";
    input.spellcheck = false;
    input.placeholder = fallback;

    if (kind === "integer") {
        input.step = "1";
    }

    return input;
}

/**
 * Reads the value of an input.
 * @param kind The kind of input.
 * @param input The input.
 * @param schema The resolved schema of the property.
 * @param resolver The resolver of the document.
 * @returns The value, or undefined when it is not set.
 */
function readInput(kind: FieldKind, input: HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement, schema: JsonSchema, resolver: SchemaResolver): YamlNode | undefined {
    const text: string = input.value;

    if (text.trim().length === 0) {
        return undefined;
    }

    switch (kind) {
        case "boolean":
            return text === "true";
        case "integer":
        case "number":
            return Number(text);
        case "list": {
            const numeric: boolean = typesOf(resolver.resolve(schema.items)).some((type: string): boolean => type === "integer" || type === "number");
            return text.split(/\r?\n/)
                .map((line: string): string => line.trim())
                .filter((line: string): boolean => line.length > 0)
                .map((line: string): YamlNode => numeric && !isNaN(Number(line)) ? Number(line) : line);
        }
        case "yaml":
            return new RawYaml(text);
        default:
            return text;
    }
}

/**
 * Builds a line naming a fact about a property, its value as code.
 * @param label The fact.
 * @param value The value, as YAML.
 * @returns The element.
 */
function meta(label: string, value: string): HTMLElement {
    const line: HTMLSpanElement = element("span", "fact");
    line.appendChild(element("span", "label", label + ": "));
    line.appendChild(element("code", "", value.length === 0 ? "(empty)" : value));
    return line;
}
