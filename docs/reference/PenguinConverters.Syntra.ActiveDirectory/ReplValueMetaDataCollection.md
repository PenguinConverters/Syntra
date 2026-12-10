# PenguinConverters.Syntra.ActiveDirectory.ReplValueMetaDataCollection class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ReplValueMetaData.cs line 157](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplValueMetaData.cs#L157)

Container for deserializing a collection of [`ReplValueMetaData`](ReplValueMetaData.md) entries.

```csharp
public class ReplValueMetaDataCollection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReplValueMetaDataCollection  

## Properties

| Name | Description |
|---|---|
| [Entries](#entries) | Gets or sets the list of replication value metadata entries. |

<a id="entries"></a>

### Entries

Gets or sets the list of replication value metadata entries.

```csharp
public List<ReplValueMetaData> Entries { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[ReplValueMetaData](ReplValueMetaData.md "PenguinConverters.Syntra.ActiveDirectory.ReplValueMetaData")&gt;

Source: [ActiveDirectory/ReplValueMetaData.cs line 165](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplValueMetaData.cs#L165)
