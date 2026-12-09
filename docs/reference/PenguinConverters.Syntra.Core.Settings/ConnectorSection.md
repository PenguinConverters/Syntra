# PenguinConverters.Syntra.Core.Settings.ConnectorSection class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/ConnectorSection.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L14)

One connector section of a job configuration document - `source` or `target` - kept as the author wrote it, so that every setting of the section reaches the connector.

```csharp
public sealed class ConnectorSection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ConnectorSection  

## Remarks

A host reads only the connector assembly name from a section. Everything else in it belongs to the connector, which deserializes [`ConnectorSection.Content`](#content) into its own configuration type.

## Properties

| Name | Description |
|---|---|
| [Content](#content) | Gets the complete section as UTF-8 encoded YAML. |
| [Type](#type) | Gets the assembly name of the connector the section configures. |

<a id="content"></a>

### Content

Gets the complete section as UTF-8 encoded YAML.

```csharp
public byte[] Content { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]

Source: [Core/Settings/ConnectorSection.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L60)

<a id="type"></a>

### Type

Gets the assembly name of the connector the section configures.

```csharp
public string Type { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/ConnectorSection.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L55)

## Methods

| Name | Description |
|---|---|
| [ForType(string)](#fortype-system-string) | Creates a section that names a connector and carries no further settings. |
| [Read(string, string, string)](#read-system-string-system-string-system-string) | Reads one connector section from a job configuration document. |
| [Retarget(string, IReadOnlyDictionary&lt;string, string&gt;)](#retarget-system-string-system-collections-generic-ireadonlydictionary-system-string-system-string) | Hands the settings of this section to another connector: the copy names that connector and carries every setting of this section, with the given settings added or replaced. |

<a id="fortype-system-string"></a>

### ForType(string)

Creates a section that names a connector and carries no further settings.

```csharp
public static ConnectorSection ForType(string type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The assembly name of the connector. |

**Returns:** [ConnectorSection](ConnectorSection.md "PenguinConverters.Syntra.Core.Settings.ConnectorSection") - The section.

Source: [Core/Settings/ConnectorSection.cs line 124](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L124)

<a id="read-system-string-system-string-system-string"></a>

### Read(string, string, string)

Reads one connector section from a job configuration document.

```csharp
public static ConnectorSection? Read(string document, string sectionName, string? objectNamespace = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `document` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The job configuration as YAML or JSON text. |
| `sectionName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The section key, matched without regard to case. |
| `objectNamespace` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The name of the synchronization to add to the section as `objectNamespace` when the section does not set it itself; `null` to add nothing. |

**Returns:** [ConnectorSection](ConnectorSection.md "PenguinConverters.Syntra.Core.Settings.ConnectorSection")? - The section, or `null` when the document has no such section. The `delta` value at the root of the document is added to a section that does not set `delta` itself.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the section is not a mapping or does not name a connector type. |

Source: [Core/Settings/ConnectorSection.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L82)

<a id="retarget-system-string-system-collections-generic-ireadonlydictionary-system-string-system-string"></a>

### Retarget(string, IReadOnlyDictionary&lt;string, string&gt;)

Hands the settings of this section to another connector: the copy names that connector and carries every setting of this section, with the given settings added or replaced.

```csharp
public ConnectorSection Retarget(string type, IReadOnlyDictionary<string, string?>? settings = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The assembly name of the connector that takes the section over. |
| `settings` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;? | Scalar settings to set on the copy, matched without regard to case; a `null` value leaves the setting as it is. May be `null` when nothing is to be set. |

**Returns:** [ConnectorSection](ConnectorSection.md "PenguinConverters.Syntra.Core.Settings.ConnectorSection") - The section for the other connector. This section is not changed.

Source: [Core/Settings/ConnectorSection.cs line 142](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/ConnectorSection.cs#L142)
