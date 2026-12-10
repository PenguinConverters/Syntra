# PenguinConverters.Syntra.ActiveDirectory.ReplAttributeMetaData class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ReplAttributeMetaData.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L10)

Represents replication metadata for an Active Directory attribute. Deserialized from the `msDS-ReplAttributeMetaData` attribute XML format.

```csharp
public class ReplAttributeMetaData
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReplAttributeMetaData  

## Properties

| Name | Description |
|---|---|
| [AttributeName](#attributename) | Gets or sets the attribute name. |
| [LastOriginatingChangeTime](#lastoriginatingchangetime) | Gets or sets the time of the last originating change, as ISO 8601 text. |
| [LastOriginatingDsaDn](#lastoriginatingdsadn) | Gets or sets the distinguished name of the server where the last originating change was made. |
| [LastOriginatingDsaInvocationId](#lastoriginatingdsainvocationid) | Gets or sets the invocation ID of the DSA at which the last originating change was made. |
| [LocalChangeUsn](#localchangeusn) | Gets or sets the local USN at which the last change to this attribute was applied. |
| [OriginatingChangeUsn](#originatingchangeusn) | Gets or sets the USN assigned at the originating DSA for the last change. |
| [Version](#version) | Gets or sets the version number of the attribute, incremented with each change. |

<a id="attributename"></a>

### AttributeName

Gets or sets the attribute name.

```csharp
public string? AttributeName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L18)

<a id="lastoriginatingchangetime"></a>

### LastOriginatingChangeTime

Gets or sets the time of the last originating change, as ISO 8601 text.

```csharp
public string? LastOriginatingChangeTime { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L30)

<a id="lastoriginatingdsadn"></a>

### LastOriginatingDsaDn

Gets or sets the distinguished name of the server where the last originating change was made.

```csharp
public string? LastOriginatingDsaDn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L54)

<a id="lastoriginatingdsainvocationid"></a>

### LastOriginatingDsaInvocationId

Gets or sets the invocation ID of the DSA at which the last originating change was made.

```csharp
public string? LastOriginatingDsaInvocationId { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L36)

<a id="localchangeusn"></a>

### LocalChangeUsn

Gets or sets the local USN at which the last change to this attribute was applied.

```csharp
public long LocalChangeUsn { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L48)

<a id="originatingchangeusn"></a>

### OriginatingChangeUsn

Gets or sets the USN assigned at the originating DSA for the last change.

```csharp
public long OriginatingChangeUsn { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L42)

<a id="version"></a>

### Version

Gets or sets the version number of the attribute, incremented with each change.

```csharp
public int Version { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L24)

## Methods

| Name | Description |
|---|---|
| [GetLastOriginatingChangeDateTime()](#getlastoriginatingchangedatetime) | Parses the [`ReplAttributeMetaData.LastOriginatingChangeTime`](#lastoriginatingchangetime) to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) value. |

<a id="getlastoriginatingchangedatetime"></a>

### GetLastOriginatingChangeDateTime()

Parses the [`ReplAttributeMetaData.LastOriginatingChangeTime`](#lastoriginatingchangetime) to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) value.

```csharp
public DateTime? GetLastOriginatingChangeDateTime()
```

**Returns:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")? - The parsed [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime), or `null` if the value cannot be parsed.

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L64)
