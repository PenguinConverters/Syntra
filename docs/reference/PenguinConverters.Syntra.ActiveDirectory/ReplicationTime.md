# PenguinConverters.Syntra.ActiveDirectory.ReplicationTime class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ReplicationTime.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplicationTime.cs#L10)

Reads the timestamps carried by replication metadata. A domain controller writes them as ISO 8601 text such as `2026-06-05T23:47:28Z`, with `1601-01-01T00:00:00Z` standing for no time at all; a 64-bit file time is accepted as well.

```csharp
public static class ReplicationTime
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ReplicationTime  

## Methods

| Name | Description |
|---|---|
| [TryParse(string, out DateTime)](#tryparse-system-string-system-datetime) | Attempts to read a replication metadata timestamp. |

<a id="tryparse-system-string-system-datetime"></a>

### TryParse(string, out DateTime)

Attempts to read a replication metadata timestamp.

```csharp
public static bool TryParse(string? value, out DateTime timestamp)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The timestamp text. |
| `timestamp` | [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime") | When this method returns `true`, the point in time in UTC. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the text denotes a point in time; `false` when it is empty, unreadable, or the value that stands for no time.

Source: [ActiveDirectory/ReplicationTime.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ReplicationTime.cs#L23)
