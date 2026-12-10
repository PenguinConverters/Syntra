# PenguinConverters.Syntra.ActiveDirectory.ReplAttributeMetaDataCollection class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ReplAttributeMetaData.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L76)

Container for deserializing a collection of [`ReplAttributeMetaData`](ReplAttributeMetaData.md) entries.

```csharp
public class ReplAttributeMetaDataCollection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReplAttributeMetaDataCollection  

## Properties

| Name | Description |
|---|---|
| [Entries](#entries) | Gets or sets the list of replication attribute metadata entries. |

<a id="entries"></a>

### Entries

Gets or sets the list of replication attribute metadata entries.

```csharp
public List<ReplAttributeMetaData> Entries { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[ReplAttributeMetaData](ReplAttributeMetaData.md "PenguinConverters.Syntra.ActiveDirectory.ReplAttributeMetaData")&gt;

Source: [ActiveDirectory/ReplAttributeMetaData.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplAttributeMetaData.cs#L84)
