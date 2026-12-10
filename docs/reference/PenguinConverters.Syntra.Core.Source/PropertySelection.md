# PenguinConverters.Syntra.Core.Source.PropertySelection class

Namespace: [PenguinConverters.Syntra.Core.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Source/PropertySelection.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/PropertySelection.cs#L7)

Names with a meaning of their own in the property selection passed to [`IProvider.RetrieveAsync`](IProvider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken).

```csharp
public static class PropertySelection
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PropertySelection  

## Fields

| Name | Description |
|---|---|
| [All](#all) | Asks a provider for every property the source returns, rather than for the ones a target names. A provider that projects its query leaves the projection out when it finds this name in the selection. |

<a id="all"></a>

### All

Asks a provider for every property the source returns, rather than for the ones a target names. A provider that projects its query leaves the projection out when it finds this name in the selection.

```csharp
public const string All = "*"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Source/PropertySelection.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/PropertySelection.cs#L16)
