# PenguinConverters.Syntra.ActiveDirectory.ReplValueMetaData class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ReplValueMetaData.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L10)

Represents value-level replication metadata for an Active Directory attribute. Deserialized from the `msDS-ReplValueMetaData` attribute XML format.

```csharp
public class ReplValueMetaData
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReplValueMetaData  

## Fields

| Name | Description |
|---|---|
| [Attribute](#attribute) | The constructed attribute that exposes value-level replication metadata on a directory object. It is only returned when requested explicitly, and its values must be read through range retrieval because an object may carry more link values than a single response can hold. |

<a id="attribute"></a>

### Attribute

The constructed attribute that exposes value-level replication metadata on a directory object. It is only returned when requested explicitly, and its values must be read through range retrieval because an object may carry more link values than a single response can hold.

```csharp
public const string Attribute = "msDS-ReplValueMetaData"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/ReplValueMetaData.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L19)

## Properties

| Name | Description |
|---|---|
| [AttributeName](#attributename) | Gets or sets the attribute name. |
| [CreatedTime](#createdtime) | Gets or sets the time this value was created, as ISO 8601 text. |
| [DataSize](#datasize) | Gets or sets the value size in bytes. |
| [DeletedTime](#deletedtime) | Gets or sets the time this value was deleted, as ISO 8601 text. `1601-01-01T00:00:00Z` indicates the value has not been deleted. |
| [IsDeleted](#isdeleted) | Gets a value indicating whether this value has been deleted. |
| [LastOriginatingChangeTime](#lastoriginatingchangetime) | Gets or sets the time of the last originating change, as ISO 8601 text. |
| [LastOriginatingDsaDn](#lastoriginatingdsadn) | Gets or sets the distinguished name of the server where the last originating change was made. |
| [LastOriginatingDsaInvocationId](#lastoriginatingdsainvocationid) | Gets or sets the invocation ID of the DSA at which the last originating change was made. |
| [LocalChangeUsn](#localchangeusn) | Gets or sets the local USN at which the last change was applied. |
| [ObjectDn](#objectdn) | Gets or sets the distinguished name of the object this value is associated with. |
| [OriginatingChangeUsn](#originatingchangeusn) | Gets or sets the USN assigned at the originating DSA for the last change. |
| [Version](#version) | Gets or sets the version number of the value, incremented with each change. |

<a id="attributename"></a>

### AttributeName

Gets or sets the attribute name.

```csharp
public string? AttributeName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L35)

<a id="createdtime"></a>

### CreatedTime

Gets or sets the time this value was created, as ISO 8601 text.

```csharp
public string? CreatedTime { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L65)

<a id="datasize"></a>

### DataSize

Gets or sets the value size in bytes.

```csharp
public int DataSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/ReplValueMetaData.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L47)

<a id="deletedtime"></a>

### DeletedTime

Gets or sets the time this value was deleted, as ISO 8601 text. `1601-01-01T00:00:00Z` indicates the value has not been deleted.

```csharp
public string? DeletedTime { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L72)

<a id="isdeleted"></a>

### IsDeleted

Gets a value indicating whether this value has been deleted.

```csharp
public bool IsDeleted { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/ReplValueMetaData.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L101)

<a id="lastoriginatingchangetime"></a>

### LastOriginatingChangeTime

Gets or sets the time of the last originating change, as ISO 8601 text.

```csharp
public string? LastOriginatingChangeTime { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L59)

<a id="lastoriginatingdsadn"></a>

### LastOriginatingDsaDn

Gets or sets the distinguished name of the server where the last originating change was made.

```csharp
public string? LastOriginatingDsaDn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L96)

<a id="lastoriginatingdsainvocationid"></a>

### LastOriginatingDsaInvocationId

Gets or sets the invocation ID of the DSA at which the last originating change was made.

```csharp
public string? LastOriginatingDsaInvocationId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L78)

<a id="localchangeusn"></a>

### LocalChangeUsn

Gets or sets the local USN at which the last change was applied.

```csharp
public long LocalChangeUsn { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [ActiveDirectory/ReplValueMetaData.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L90)

<a id="objectdn"></a>

### ObjectDn

Gets or sets the distinguished name of the object this value is associated with.

```csharp
public string? ObjectDn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplValueMetaData.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L41)

<a id="originatingchangeusn"></a>

### OriginatingChangeUsn

Gets or sets the USN assigned at the originating DSA for the last change.

```csharp
public long OriginatingChangeUsn { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [ActiveDirectory/ReplValueMetaData.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L84)

<a id="version"></a>

### Version

Gets or sets the version number of the value, incremented with each change.

```csharp
public int Version { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/ReplValueMetaData.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L53)

## Methods

| Name | Description |
|---|---|
| [GetLastOriginatingChangeDateTime()](#getlastoriginatingchangedatetime) | Parses the [`ReplValueMetaData.LastOriginatingChangeTime`](#lastoriginatingchangetime) to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) value. |
| [TryParse(string, out ReplValueMetaData)](#tryparse-system-string-penguinconverters-syntra-activedirectory-replvaluemetadata) | Attempts to parse a single `msDS-ReplValueMetaData` value. |

<a id="getlastoriginatingchangedatetime"></a>

### GetLastOriginatingChangeDateTime()

Parses the [`ReplValueMetaData.LastOriginatingChangeTime`](#lastoriginatingchangetime) to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) value.

```csharp
public DateTime? GetLastOriginatingChangeDateTime()
```

**Returns:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")? - The parsed [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime), or `null` if the value cannot be parsed.

Source: [ActiveDirectory/ReplValueMetaData.cs line 145](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L145)

<a id="tryparse-system-string-penguinconverters-syntra-activedirectory-replvaluemetadata"></a>

### TryParse(string, out ReplValueMetaData)

Attempts to parse a single `msDS-ReplValueMetaData` value.

```csharp
public static bool TryParse(string? value, out ReplValueMetaData? metaData)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The XML fragment of one metadata entry. |
| `metaData` | [ReplValueMetaData](ReplValueMetaData.md "PenguinConverters.Syntra.ActiveDirectory.ReplValueMetaData")? | When this method returns, contains the parsed metadata, or `null` when parsing failed. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value was parsed; otherwise, `false`.

Source: [ActiveDirectory/ReplValueMetaData.cs line 118](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/ReplValueMetaData.cs#L118)
