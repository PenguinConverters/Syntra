# PenguinConverters.Syntra.Provider.EntraID.Settings.State class

Namespace: [PenguinConverters.Syntra.Provider.EntraID.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md)  
Source: [Provider.EntraID/Settings/State.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Settings/State.cs#L14)

Tracks the synchronization state for the Entra ID provider. Stores the Microsoft Graph delta token issued by the last successful run, alongside the endpoint it was issued for.

```csharp
public class State
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → State  

## Remarks

A delta token is scoped to the endpoint and the property projection that produced it, so replaying one against a different endpoint yields an error rather than a delta. Recording [`State.EndPoint`](#endpoint) next to the token lets a changed configuration be detected and answered with a full pass instead.

## Properties

| Name | Description |
|---|---|
| [DateTime](#datetime) | Gets the UTC timestamp when this state was recorded. |
| [DeltaToken](#deltatoken) | Gets or sets the Graph delta token extracted from the `@odata.deltaLink` of the last successful run. `null` when no delta pass has completed yet. |
| [EndPoint](#endpoint) | Gets or sets the Graph endpoint the [`State.DeltaToken`](#deltatoken) was issued for. |

<a id="datetime"></a>

### DateTime

Gets the UTC timestamp when this state was recorded.

```csharp
public DateTime DateTime { get; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")

Source: [Provider.EntraID/Settings/State.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Settings/State.cs#L32)

<a id="deltatoken"></a>

### DeltaToken

Gets or sets the Graph delta token extracted from the `@odata.deltaLink` of the last successful run. `null` when no delta pass has completed yet.

```csharp
public string? DeltaToken { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.EntraID/Settings/State.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Settings/State.cs#L22)

<a id="endpoint"></a>

### EndPoint

Gets or sets the Graph endpoint the [`State.DeltaToken`](#deltatoken) was issued for.

```csharp
public string? EndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.EntraID/Settings/State.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Settings/State.cs#L27)
