/**
 * A JSON Schema 2020-12 node as the Syntra configuration schema writes it: the shape of a value,
 * its documentation and the Syntra extensions naming a connector.
 */
interface JsonSchema {
    $ref?: string;
    $defs?: Record<string, JsonSchema>;
    title?: string;
    description?: string;
    type?: string | string[];
    enum?: unknown[];
    enumDescriptions?: string[];
    properties?: Record<string, JsonSchema>;
    items?: JsonSchema;
    additionalProperties?: JsonSchema | boolean;
    required?: string[];
    default?: unknown;
    examples?: unknown[];
    deprecated?: boolean;
    "x-syntra-type"?: string;
    "x-syntra-role"?: string;
}

/**
 * The input a property is edited with.
 */
type FieldKind = "boolean" | "integer" | "number" | "string" | "enum" | "list" | "object" | "yaml";

/**
 * A connector a job file can name in the Type of its Source or Target section.
 */
interface ConnectorDefinition {
    name: string;
    title: string;
    role: string;
    schema: JsonSchema;
}

/**
 * Resolves the references of one schema document.
 */
class SchemaResolver {
    private readonly root: JsonSchema;

    /**
     * Creates a resolver over a schema document.
     * @param root The schema document.
     */
    public constructor(root: JsonSchema) {
        this.root = root;
    }

    /**
     * Returns a schema with its reference followed: the keywords of the schema referred to,
     * overridden by the keywords written beside the reference.
     * @param schema The schema, which may hold a reference.
     * @returns The resolved schema.
     */
    public resolve(schema: JsonSchema | boolean | undefined): JsonSchema {
        if (schema === undefined || typeof schema === "boolean") {
            return {};
        }

        let resolved: JsonSchema = schema;
        let depth: number = 0;

        while (resolved.$ref !== undefined && depth < 32) {
            const target: JsonSchema = this.pointer(resolved.$ref);
            const siblings: JsonSchema = { ...resolved };
            delete siblings.$ref;
            resolved = { ...target, ...siblings };
            depth++;
        }

        return resolved;
    }

    /**
     * Returns every connector the document defines for a section, ordered by title.
     * @param role "Source" or "Target".
     * @returns The connectors.
     */
    public connectors(role: string): ConnectorDefinition[] {
        const definitions: Record<string, JsonSchema> = this.root.$defs ?? {};

        return Object.keys(definitions)
            .map((name: string): ConnectorDefinition => {
                const schema: JsonSchema = definitions[name];
                return { name: schema["x-syntra-type"] ?? name, title: schema.title ?? name, role: schema["x-syntra-role"] ?? "", schema };
            })
            .filter((connector: ConnectorDefinition): boolean => connector.role === role)
            .sort((left: ConnectorDefinition, right: ConnectorDefinition): number => left.title.localeCompare(right.title));
    }

    /**
     * Returns the node a local JSON pointer reference names.
     * @param reference The reference, starting with "#".
     * @returns The node, or an empty schema when the document holds none there.
     */
    private pointer(reference: string): JsonSchema {
        let node: unknown = this.root;

        for (const token of reference.replace(/^#\/?/, "").split("/").filter((part: string): boolean => part.length > 0)) {
            const name: string = token.replace(/~1/g, "/").replace(/~0/g, "~");

            if (node === null || typeof node !== "object") {
                return {};
            }

            node = (node as Record<string, unknown>)[name];
        }

        return node !== null && typeof node === "object" ? node as JsonSchema : {};
    }
}

/**
 * Returns the types a schema allows, null left out.
 * @param schema The resolved schema.
 * @returns The types.
 */
function typesOf(schema: JsonSchema): string[] {
    const types: string[] = schema.type === undefined ? [] : Array.isArray(schema.type) ? schema.type : [schema.type];

    return types.filter((type: string): boolean => type !== "null");
}

/**
 * Returns the input a property is edited with: a field per scalar, a nested section per object
 * with properties, a line per item for a list of scalars, and YAML text for anything else.
 * @param schema The resolved schema of the property.
 * @param resolver The resolver of the document.
 * @returns The kind of input.
 */
function kindOf(schema: JsonSchema, resolver: SchemaResolver): FieldKind {
    const types: string[] = typesOf(schema);

    if (schema.enum !== undefined) {
        return "enum";
    }

    if (types.includes("object") && schema.properties !== undefined) {
        return "object";
    }

    if (types.includes("array")) {
        const items: string[] = typesOf(resolver.resolve(schema.items));
        return items.length === 1 && ["string", "integer", "number"].includes(items[0]) ? "list" : "yaml";
    }

    if (types.length === 1 && ["boolean", "integer", "number", "string"].includes(types[0])) {
        return types[0] as FieldKind;
    }

    return "yaml";
}

/**
 * Returns a short name for the type of a property, as the form labels it.
 * @param schema The resolved schema of the property.
 * @param kind The kind of input.
 * @param resolver The resolver of the document.
 * @returns The label.
 */
function typeLabel(schema: JsonSchema, kind: FieldKind, resolver: SchemaResolver): string {
    const types: string[] = typesOf(schema);

    if (kind === "enum") {
        return "one of";
    }

    if (types.includes("array")) {
        const items: string[] = typesOf(resolver.resolve(schema.items));
        return items.length === 1 ? `list of ${items[0]}` : "list";
    }

    if (types.includes("object")) {
        return schema.properties !== undefined ? "section" : "map";
    }

    return types.length > 0 ? types.join(" | ") : "any";
}
