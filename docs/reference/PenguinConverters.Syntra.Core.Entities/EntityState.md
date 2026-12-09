# PenguinConverters.Syntra.Core.Entities.EntityState enum

Namespace: [PenguinConverters.Syntra.Core.Entities](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Entities/EntityState.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Entities/EntityState.cs#L6)

Represents the synchronization state of an entity.

```csharp
public enum EntityState
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unclassified"></a>`Unclassified` | `0` | The entity has not yet been classified. |
| <a id="created"></a>`Created` | `1` | The entity was created since the last synchronization. |
| <a id="updated"></a>`Updated` | `2` | The entity was updated since the last synchronization. |
| <a id="deleted"></a>`Deleted` | `3` | The entity was deleted since the last synchronization. |
