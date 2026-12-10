# PenguinConverters.Syntra.Core.Mapping.Template class

Namespace: [PenguinConverters.Syntra.Core.Mapping](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Mapping/Template.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L19)

The placeholder language every connector shares: a text written once in a configuration and filled from the properties of one object.

```csharp
public static class Template
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Template  

## Remarks

A placeholder is a name between [`Template.Prefix`](#prefix) and [`Template.Suffix`](#suffix): `<%id%>`. A name with dots reaches into a nested object - `<%properties.tenantId%>` - unless a property carries that whole name itself. A name with a scope in front of a colon is not data of the object but a fact about the run: `<%Source:TenantId%>` is a setting of the source connector and `<%Job:ObjectNamespace%>` the name of the synchronization.

## Fields

| Name | Description |
|---|---|
| [JobScope](#jobscope) | Scope of the settings of the synchronization itself. |
| [PathSeparator](#pathseparator) | Separator between the segments of a path into a nested object. |
| [Prefix](#prefix) | Opening delimiter of a placeholder. |
| [ScopeSeparator](#scopeseparator) | Separator between a scope and the name within it. |
| [SourceScope](#sourcescope) | Scope of the settings and run-time facts of the source connector. |
| [Suffix](#suffix) | Closing delimiter of a placeholder. |

<a id="jobscope"></a>

### JobScope

Scope of the settings of the synchronization itself.

```csharp
public const string JobScope = "Job"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Mapping/Template.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L46)

<a id="pathseparator"></a>

### PathSeparator

Separator between the segments of a path into a nested object.

```csharp
public const char PathSeparator = '.'
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

Source: [Core/Mapping/Template.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L51)

<a id="prefix"></a>

### Prefix

Opening delimiter of a placeholder.

```csharp
public const string Prefix = "<%"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Mapping/Template.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L26)

<a id="scopeseparator"></a>

### ScopeSeparator

Separator between a scope and the name within it.

```csharp
public const char ScopeSeparator = ':'
```

**Type:** [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")

Source: [Core/Mapping/Template.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L36)

<a id="sourcescope"></a>

### SourceScope

Scope of the settings and run-time facts of the source connector.

```csharp
public const string SourceScope = "Source"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Mapping/Template.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L41)

<a id="suffix"></a>

### Suffix

Closing delimiter of a placeholder.

```csharp
public const string Suffix = "%>"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Mapping/Template.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L31)

## Methods

| Name | Description |
|---|---|
| [Declare(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;, PlaceholderResolver, IDictionary&lt;string, object&gt;)](#declare-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object-penguinconverters-syntra-core-mapping-placeholderresolver-system-collections-generic-idictionary-system-string-system-object) | Evaluates what a level declares for one object: a single placeholder takes the value it names as it is, a text with placeholders is composed from them, and anything else is a constant. A placeholder that names nothing declares no value. |
| [EncodeJson(string)](#encodejson-system-string) | Encodes a value for the inside of a JSON string. |
| [EncodePath(string)](#encodepath-system-string) | Encodes a value for the path of a URL: each segment is escaped and the slashes between them are kept, so that an identifier which is itself a path stays one. |
| [GetPlaceholders(string)](#getplaceholders-system-string) | Returns the names of every placeholder a text carries, in the order they appear. |
| [GetReferencedProperties(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;)](#getreferencedproperties-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object) | Returns the names of the data properties a set of declarations is made from, leaving out names that lie in a scope or call a function. A path into a nested object is reduced to the property holding that object. |
| [GetRootProperty(string)](#getrootproperty-system-string) | Returns the property a placeholder name has to be loaded as: the name itself, or for a path into a nested object the property holding that object. An annotation such as `@odata.type`, whose own name carries a dot, is kept whole. |
| [HasPlaceholder(string)](#hasplaceholder-system-string) | Determines whether a text carries a placeholder. |
| [IsFunction(string)](#isfunction-system-string) | Determines whether a placeholder name calls a function of the connector, such as `ReportId(Weekly Scan)`, which the connector resolves itself. |
| [IsScoped(string)](#isscoped-system-string) | Determines whether a placeholder name lies in a scope rather than naming data of an object. |
| [ReadPlaceholder(string)](#readplaceholder-system-string) | Returns the name a text carries when the text is one placeholder and nothing else. |
| [Render(string, PlaceholderResolver, Func&lt;string, string&gt;)](#render-system-string-penguinconverters-syntra-core-mapping-placeholderresolver-system-func-system-string-system-string) | Replaces the placeholders of a text that can be resolved and leaves the others as written. |
| [Render(string, Func&lt;string, object&gt;, Func&lt;string, string&gt;)](#render-system-string-system-func-system-string-system-object-system-func-system-string-system-string) | Replaces every placeholder of a text. |
| [Scope(string, string)](#scope-system-string-system-string) | Composes the placeholder name of a name within a scope. |
| [TryReadScope(string, string, out string)](#tryreadscope-system-string-system-string-system-string) | Splits a placeholder name into its scope and the name within it. |
| [TryResolve(IDictionary&lt;string, object&gt;, string, out object)](#tryresolve-system-collections-generic-idictionary-system-string-system-object-system-string-system-object) | Reads the property a placeholder names from an object. |

<a id="declare-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object-penguinconverters-syntra-core-mapping-placeholderresolver-system-collections-generic-idictionary-system-string-system-object"></a>

### Declare(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;, PlaceholderResolver, IDictionary&lt;string, object&gt;)

Evaluates what a level declares for one object: a single placeholder takes the value it names as it is, a text with placeholders is composed from them, and anything else is a constant. A placeholder that names nothing declares no value.

```csharp
public static void Declare(IEnumerable<KeyValuePair<string, object>>? declarations, PlaceholderResolver resolve, IDictionary<string, object?> declared)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `declarations` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;&gt;? | The declarations of the level, or `null` when it has none. |
| `resolve` | [PlaceholderResolver](PlaceholderResolver.md "PenguinConverters.Syntra.Core.Mapping.PlaceholderResolver") | Resolves a placeholder name against what is in scope. |
| `declared` | [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | Receives the declared values. A later declaration may refer to an earlier one when `resolve` consults this dictionary. |

Source: [Core/Mapping/Template.cs line 245](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L245)

<a id="encodejson-system-string"></a>

### EncodeJson(string)

Encodes a value for the inside of a JSON string.

```csharp
public static string EncodeJson(string value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The value. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The encoded value, without enclosing quotes.

Source: [Core/Mapping/Template.cs line 385](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L385)

<a id="encodepath-system-string"></a>

### EncodePath(string)

Encodes a value for the path of a URL: each segment is escaped and the slashes between them are kept, so that an identifier which is itself a path stays one.

```csharp
public static string EncodePath(string value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The value. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The encoded value.

Source: [Core/Mapping/Template.cs line 375](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L375)

<a id="getplaceholders-system-string"></a>

### GetPlaceholders(string)

Returns the names of every placeholder a text carries, in the order they appear.

```csharp
public static IEnumerable<string> GetPlaceholders(string? text)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The text, or `null`. |

**Returns:** [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The names.

Source: [Core/Mapping/Template.cs line 99](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L99)

<a id="getreferencedproperties-system-collections-generic-ienumerable-system-collections-generic-keyvaluepair-system-string-system-object"></a>

### GetReferencedProperties(IEnumerable&lt;KeyValuePair&lt;string, object&gt;&gt;)

Returns the names of the data properties a set of declarations is made from, leaving out names that lie in a scope or call a function. A path into a nested object is reduced to the property holding that object.

```csharp
public static IEnumerable<string> GetReferencedProperties(IEnumerable<KeyValuePair<string, object>>? declarations)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `declarations` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2 "System.Collections.Generic.KeyValuePair<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;&gt;? | The declarations, or `null`. |

**Returns:** [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The property names.

Source: [Core/Mapping/Template.cs line 285](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L285)

<a id="getrootproperty-system-string"></a>

### GetRootProperty(string)

Returns the property a placeholder name has to be loaded as: the name itself, or for a path into a nested object the property holding that object. An annotation such as `@odata.type`, whose own name carries a dot, is kept whole.

```csharp
public static string GetRootProperty(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The placeholder name. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The property name.

Source: [Core/Mapping/Template.cs line 307](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L307)

<a id="hasplaceholder-system-string"></a>

### HasPlaceholder(string)

Determines whether a text carries a placeholder.

```csharp
public static bool HasPlaceholder(string? text)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The text, or `null`. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the text carries at least one placeholder.

Source: [Core/Mapping/Template.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L62)

<a id="isfunction-system-string"></a>

### IsFunction(string)

Determines whether a placeholder name calls a function of the connector, such as `ReportId(Weekly Scan)`, which the connector resolves itself.

```csharp
public static bool IsFunction(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The placeholder name. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name is a function call.

Source: [Core/Mapping/Template.cs line 320](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L320)

<a id="isscoped-system-string"></a>

### IsScoped(string)

Determines whether a placeholder name lies in a scope rather than naming data of an object.

```csharp
public static bool IsScoped(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The placeholder name. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name lies in the source or the job scope.

Source: [Core/Mapping/Template.cs line 330](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L330)

<a id="readplaceholder-system-string"></a>

### ReadPlaceholder(string)

Returns the name a text carries when the text is one placeholder and nothing else.

```csharp
public static string? ReadPlaceholder(string? text)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The text, or `null`. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The name, or `null` when the text is not a single placeholder.

Source: [Core/Mapping/Template.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L79)

<a id="render-system-string-penguinconverters-syntra-core-mapping-placeholderresolver-system-func-system-string-system-string"></a>

### Render(string, PlaceholderResolver, Func&lt;string, string&gt;)

Replaces the placeholders of a text that can be resolved and leaves the others as written.

```csharp
public static string Render(string text, PlaceholderResolver resolve, Func<string, string>? encode = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The text. |
| `resolve` | [PlaceholderResolver](PlaceholderResolver.md "PenguinConverters.Syntra.Core.Mapping.PlaceholderResolver") | Resolves the value a placeholder name stands for. |
| `encode` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | Encodes a value for the place the text is used in, or `null` to insert it as it is. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The text with its resolvable placeholders replaced.

Source: [Core/Mapping/Template.cs line 156](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L156)

<a id="render-system-string-system-func-system-string-system-object-system-func-system-string-system-string"></a>

### Render(string, Func&lt;string, object&gt;, Func&lt;string, string&gt;)

Replaces every placeholder of a text.

```csharp
public static string Render(string text, Func<string, object?> resolve, Func<string, string>? encode = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The text. |
| `resolve` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | Returns the value a placeholder name stands for. |
| `encode` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | Encodes a value for the place the text is used in, or `null` to insert it as it is. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The text with its placeholders replaced.

Source: [Core/Mapping/Template.cs line 133](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L133)

<a id="scope-system-string-system-string"></a>

### Scope(string, string)

Composes the placeholder name of a name within a scope.

```csharp
public static string Scope(string scope, string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `scope` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The scope. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name within it. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The scoped name.

Source: [Core/Mapping/Template.cs line 364](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L364)

<a id="tryreadscope-system-string-system-string-system-string"></a>

### TryReadScope(string, string, out string)

Splits a placeholder name into its scope and the name within it.

```csharp
public static bool TryReadScope(string name, string scope, out string scoped)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The placeholder name. |
| `scope` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The scope to look for, such as [`Template.SourceScope`](#sourcescope). |
| `scoped` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | When this method returns `true`, the name within the scope. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name lies in the scope.

Source: [Core/Mapping/Template.cs line 342](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L342)

<a id="tryresolve-system-collections-generic-idictionary-system-string-system-object-system-string-system-object"></a>

### TryResolve(IDictionary&lt;string, object&gt;, string, out object)

Reads the property a placeholder names from an object.

```csharp
public static bool TryResolve(IDictionary<string, object?> properties, string name, out object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The properties of the object. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The property name, with dots to reach into a nested object. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When this method returns `true`, the value of the property. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the object carries the property.

Source: [Core/Mapping/Template.cs line 208](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Mapping/Template.cs#L208)
