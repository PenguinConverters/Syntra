# PenguinConverters.Syntra.Core.Settings.DeltaState class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/DeltaState.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/DeltaState.cs#L13)

Decides whether the state a provider reports at the end of a run is stored, so that the next delta run continues from it. The state is configured as `saveDeltaStateOnErrors` on a target, beside `thresholds`.

```csharp
public static class DeltaState
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DeltaState  

## Remarks

A run that ends with an exception never reaches this decision: its source stream was cut off, and the state would describe a read that did not happen. That is never stored, whatever the setting says.

## Fields

| Name | Description |
|---|---|
| [SaveOnErrorsKey](#saveonerrorskey) | Name of the target setting that lets the state be stored after a run with errors. |

<a id="saveonerrorskey"></a>

### SaveOnErrorsKey

Name of the target setting that lets the state be stored after a run with errors.

```csharp
public const string SaveOnErrorsKey = "saveDeltaStateOnErrors"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/DeltaState.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/DeltaState.cs#L20)

## Methods

| Name | Description |
|---|---|
| [Refusal(bool, bool, byte\[\])](#refusal-system-boolean-system-boolean-system-byte) | Gives the reason the state of a run is not stored. |

<a id="refusal-system-boolean-system-boolean-system-byte"></a>

### Refusal(bool, bool, byte\[\])

Gives the reason the state of a run is not stored.

```csharp
public static string? Refusal(bool hadErrors, bool saveOnErrors, byte[]? state)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `hadErrors` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the provider or the consumer reported an error. |
| `saveOnErrors` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the target allows the state to be stored after a run with errors. |
| `state` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The state the provider reported, or `null` when it reported none. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - `null` when the state is stored; otherwise why it is not, for the log. A run with errors keeps the stored state unless `saveOnErrors` is set. A state that is missing or empty is never stored: a provider withdraws its state when its own read failed, and an empty one would make the next delta run start from nothing.

Source: [Core/Settings/DeltaState.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/DeltaState.cs#L40)
