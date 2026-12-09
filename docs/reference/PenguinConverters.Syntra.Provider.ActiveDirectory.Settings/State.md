# PenguinConverters.Syntra.Provider.ActiveDirectory.Settings.State class

Namespace: [PenguinConverters.Syntra.Provider.ActiveDirectory.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md)  
Source: [Provider.ActiveDirectory/Settings/State.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Settings/State.cs#L8)

Tracks the synchronization state for the Active Directory provider. Stores the USN watermark and domain controller identity to ensure delta sync consistency across runs.

```csharp
public class State
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → State  

## Properties

| Name | Description |
|---|---|
| [DateTime](#datetime) | Gets or sets the UTC time of the last successful synchronization, or `null` when none has completed. Its age decides whether a domain controller that cannot be found is waited for or replaced. |
| [HighestCommittedUSN](#highestcommittedusn) | Gets or sets the highest committed USN from the domain controller at the time of the last successful synchronization. |
| [Server](#server) | Gets or sets the DNS hostname of the domain controller used in the last sync. |
| [ServerObjectGuid](#serverobjectguid) | Gets or sets the objectGUID of the domain controller server object. Used to verify DC affinity between sync runs. |

<a id="datetime"></a>

### DateTime

Gets or sets the UTC time of the last successful synchronization, or `null` when none has completed. Its age decides whether a domain controller that cannot be found is waited for or replaced.

```csharp
public DateTime? DateTime { get; set; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")?

Source: [Provider.ActiveDirectory/Settings/State.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Settings/State.cs#L34)

<a id="highestcommittedusn"></a>

### HighestCommittedUSN

Gets or sets the highest committed USN from the domain controller at the time of the last successful synchronization.

```csharp
public long HighestCommittedUSN { get; set; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")

Source: [Provider.ActiveDirectory/Settings/State.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Settings/State.cs#L16)

<a id="server"></a>

### Server

Gets or sets the DNS hostname of the domain controller used in the last sync.

```csharp
public string? Server { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.ActiveDirectory/Settings/State.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Settings/State.cs#L21)

<a id="serverobjectguid"></a>

### ServerObjectGuid

Gets or sets the objectGUID of the domain controller server object. Used to verify DC affinity between sync runs.

```csharp
public string? ServerObjectGuid { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.ActiveDirectory/Settings/State.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Settings/State.cs#L27)
