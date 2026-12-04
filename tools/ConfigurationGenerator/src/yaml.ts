/**
 * YAML text the user typed for a value, written into the job file as it is.
 */
class RawYaml {
    public readonly text: string;

    /**
     * Wraps YAML text.
     * @param text The YAML value, in flow or block style.
     */
    public constructor(text: string) {
        this.text = text;
    }
}

/**
 * A value of a job file.
 */
type YamlNode = null | boolean | number | string | RawYaml | YamlNode[] | YamlMap;

/**
 * A mapping of a job file, its keys in the order they are written.
 */
type YamlMap = Map<string, YamlNode>;

/**
 * Plain scalars YAML would read as something other than a string.
 */
const reservedScalar: RegExp = /^(?:~|null|true|false|yes|no|on|off|y|n|[-+]?(?:\d[\d_]*(?:\.\d*)?|\.\d+)(?:e[-+]?\d+)?|0x[0-9a-f]+|0o[0-7]+|[-+]?\.inf|\.nan|\d{4}-\d\d-\d\d.*)$/i;

/**
 * Returns a string as a YAML scalar: plain when YAML reads it back as the same string,
 * double-quoted otherwise.
 * @param value The string.
 * @returns The scalar.
 */
function quoteString(value: string): string {
    const plain: boolean = value.length > 0
        && !reservedScalar.test(value)
        && !/^[\s\-?:,[\]{}#&*!|>'"%@`]/.test(value)
        && !/\s$/.test(value)
        && !/: |:$| #|[\t\n\r]/.test(value)
        && !/[,[\]{}]/.test(value);

    if (plain) {
        return value;
    }

    return "\"" + value
        .replace(/\\/g, "\\\\")
        .replace(/"/g, "\\\"")
        .replace(/\n/g, "\\n")
        .replace(/\r/g, "\\r")
        .replace(/\t/g, "\\t") + "\"";
}

/**
 * Returns a value as one line of YAML flow style, as the form shows an example or a default.
 * @param value The value, as JSON parses it.
 * @returns The YAML text.
 */
function toFlow(value: unknown): string {
    if (value === null || value === undefined) {
        return "";
    }

    if (typeof value === "string") {
        return quoteString(value);
    }

    if (typeof value === "number" || typeof value === "boolean") {
        return String(value);
    }

    if (Array.isArray(value)) {
        return value.length === 0 ? "[]" : "[ " + value.map(toFlow).join(", ") + " ]";
    }

    const entries: string[] = Object.keys(value as Record<string, unknown>).map((key: string): string => {
        const item: string = toFlow((value as Record<string, unknown>)[key]);
        return item.length === 0 ? quoteString(key) + ":" : quoteString(key) + ": " + item;
    });

    return entries.length === 0 ? "{}" : "{ " + entries.join(", ") + " }";
}

/**
 * Writes a mapping as YAML block style.
 * @param map The mapping.
 * @param indent The indentation of its keys.
 * @param comments The comment written above a key, by the path of the key.
 * @param path The path of the mapping, keys joined by dots.
 * @returns The lines.
 */
function writeMap(map: YamlMap, indent: number = 0, comments: Map<string, string> = new Map(), path: string = ""): string[] {
    const lines: string[] = [];
    const space: string = " ".repeat(indent);

    map.forEach((value: YamlNode, key: string): void => {
        const keyPath: string = path.length === 0 ? key : path + "." + key;
        const comment: string | undefined = comments.get(keyPath);

        if (comment !== undefined) {
            for (const line of comment.split("\n")) {
                lines.push(space + "# " + line);
            }
        }

        const name: string = quoteString(key);

        if (value instanceof Map) {
            lines.push(space + name + ":");
            lines.push(...writeMap(value, indent + 2, comments, keyPath));
        } else if (Array.isArray(value)) {
            lines.push(space + name + ":");
            lines.push(...writeSequence(value, indent + 2));
        } else if (value instanceof RawYaml) {
            const text: string[] = value.text.replace(/\s+$/, "").split(/\r?\n/);

            if (text.length === 1) {
                lines.push(space + name + ": " + text[0].trim());
            } else {
                lines.push(space + name + ":");
                lines.push(...text.map((line: string): string => " ".repeat(indent + 2) + line));
            }
        } else {
            const scalar: string = writeScalar(value);
            lines.push(scalar.length === 0 ? space + name + ":" : space + name + ": " + scalar);
        }
    });

    return lines;
}

/**
 * Writes a sequence as YAML block style.
 * @param items The items.
 * @param indent The indentation of its dashes.
 * @returns The lines.
 */
function writeSequence(items: YamlNode[], indent: number): string[] {
    const space: string = " ".repeat(indent);

    return items.flatMap((item: YamlNode): string[] => {
        if (item instanceof Map) {
            const nested: string[] = writeMap(item, indent + 2);
            return nested.length === 0 ? [space + "- {}"] : [space + "- " + nested[0].trimStart(), ...nested.slice(1)];
        }

        if (item instanceof RawYaml) {
            return [space + "- " + item.text.trim()];
        }

        if (Array.isArray(item)) {
            return [space + "- " + toFlow(item)];
        }

        return [space + "- " + writeScalar(item)];
    });
}

/**
 * Writes a scalar.
 * @param value The scalar.
 * @returns The YAML text; empty for null.
 */
function writeScalar(value: null | boolean | number | string): string {
    if (value === null) {
        return "";
    }

    return typeof value === "string" ? quoteString(value) : String(value);
}
