# PenguinConverters.Syntra.Provider.RESTful.Settings.State class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Settings/State.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Settings/State.cs#L11)

The watermark a delta run resumes from, recorded alongside the endpoint that produced it.

```csharp
public class State
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → State  

## Remarks

A watermark belongs to the endpoint it was read from, so one recorded against a different endpoint is discarded rather than replayed: filtering a new endpoint by the previous one's high-water mark would silently skip everything older than it.

## Properties

| Name | Description |
|---|---|
| [EndPoint](#endpoint) | Gets or sets the endpoint the watermark was read from. |
| [Offset](#offset) | Gets or sets the highest modification timestamp seen in the previous run. `null` when no delta run has completed yet, which produces a full pass. |
| [Recorded](#recorded) | Gets or sets the UTC timestamp the watermark was recorded at. |
| [Token](#token) | Gets or sets the opaque continuation token the previous run ended on, for an API that issues one instead of a timestamp. Unused by the built-in retrieval, and carried here so that a derived connector has somewhere to record it. |

<a id="endpoint"></a>

### EndPoint

Gets or sets the endpoint the watermark was read from.

```csharp
public string? EndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.RESTful/Settings/State.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Settings/State.cs#L31)

<a id="offset"></a>

### Offset

Gets or sets the highest modification timestamp seen in the previous run. `null` when no delta run has completed yet, which produces a full pass.

```csharp
public DateTime? Offset { get; set; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")?

Source: [Provider.RESTful/Settings/State.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Settings/State.cs#L19)

<a id="recorded"></a>

### Recorded

Gets or sets the UTC timestamp the watermark was recorded at.

```csharp
public DateTime Recorded { get; set; }
```

**Type:** [DateTime](https://learn.microsoft.com/dotnet/api/system.datetime "System.DateTime")

Source: [Provider.RESTful/Settings/State.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Settings/State.cs#L36)

<a id="token"></a>

### Token

Gets or sets the opaque continuation token the previous run ended on, for an API that issues one instead of a timestamp. Unused by the built-in retrieval, and carried here so that a derived connector has somewhere to record it.

```csharp
public string? Token { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.RESTful/Settings/State.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Settings/State.cs#L26)
