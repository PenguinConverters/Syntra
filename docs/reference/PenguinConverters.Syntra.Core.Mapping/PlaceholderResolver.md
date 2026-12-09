# PenguinConverters.Syntra.Core.Mapping.PlaceholderResolver delegate

Namespace: [PenguinConverters.Syntra.Core.Mapping](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Mapping/PlaceholderResolver.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Mapping/PlaceholderResolver.cs#L9)

Resolves the value a placeholder name stands for.

```csharp
public delegate bool PlaceholderResolver(string name, out object? value);
```

Implements: [ICloneable](https://learn.microsoft.com/dotnet/api/system.icloneable "System.ICloneable"), [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The placeholder name. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When the delegate returns `true`, the value. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the name could be resolved.
