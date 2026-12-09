# PenguinConverters.Syntra.Core.Settings.DeletionThresholds class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/DeletionThresholds.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L13)

The limits a deletion reconciliation is held to, configured as `Thresholds` on a target.

```csharp
public static class DeletionThresholds
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DeletionThresholds  

## Remarks

`DeletePercent` is the largest share, from 0 to 100 percent, of the rows or values in scope that one run may remove. It always applies and defaults to 10. `DeleteCount` is an optional largest number of rows or values that one run may remove. When both apply, the stricter one decides.

## Fields

| Name | Description |
|---|---|
| [DefaultDeletePercent](#defaultdeletepercent) | The share, in percent, that applies when `DeletePercent` is not configured. |
| [DeleteCountKey](#deletecountkey) | The key of the largest number that one run may remove. |
| [DeletePercentKey](#deletepercentkey) | The key of the largest share, in percent, that one run may remove. |

<a id="defaultdeletepercent"></a>

### DefaultDeletePercent

The share, in percent, that applies when `DeletePercent` is not configured.

```csharp
public const int DefaultDeletePercent = 10
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Core/Settings/DeletionThresholds.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L30)

<a id="deletecountkey"></a>

### DeleteCountKey

The key of the largest number that one run may remove.

```csharp
public const string DeleteCountKey = "DeleteCount"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/DeletionThresholds.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L25)

<a id="deletepercentkey"></a>

### DeletePercentKey

The key of the largest share, in percent, that one run may remove.

```csharp
public const string DeletePercentKey = "DeletePercent"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/DeletionThresholds.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L20)

## Methods

| Name | Description |
|---|---|
| [Problem(IReadOnlyDictionary&lt;string, int&gt;)](#problem-system-collections-generic-ireadonlydictionary-system-string-system-int32) | Checks that the thresholds name only known keys and carry values within their range. |
| [Refusal(long, long, IReadOnlyDictionary&lt;string, int&gt;, string)](#refusal-system-int64-system-int64-system-collections-generic-ireadonlydictionary-system-string-system-int32-system-string) | Checks a removal against the thresholds. |

<a id="problem-system-collections-generic-ireadonlydictionary-system-string-system-int32"></a>

### Problem(IReadOnlyDictionary&lt;string, int&gt;)

Checks that the thresholds name only known keys and carry values within their range.

```csharp
public static string? Problem(IReadOnlyDictionary<string, int>? thresholds)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `thresholds` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt;? | The configured thresholds, or `null` for none. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The problem to report, or `null` when the thresholds are valid.

Source: [Core/Settings/DeletionThresholds.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L41)

<a id="refusal-system-int64-system-int64-system-collections-generic-ireadonlydictionary-system-string-system-int32-system-string"></a>

### Refusal(long, long, IReadOnlyDictionary&lt;string, int&gt;, string)

Checks a removal against the thresholds.

```csharp
public static string? Refusal(long removals, long inScope, IReadOnlyDictionary<string, int>? thresholds, string unit)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `removals` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") | The number of rows or values the run would remove. |
| `inScope` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64") | The number of rows or values in scope. |
| `thresholds` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt;? | The configured thresholds, or `null` for none. |
| `unit` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | What is counted, such as `row(s)`, named in the reason. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? - The reason the removal is refused, such as `would remove 7 of 40 row(s) (17.50%), above DeletePercent 10%`; or `null` when the removal is within the thresholds.

Source: [Core/Settings/DeletionThresholds.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/DeletionThresholds.cs#L78)
