# PenguinConverters.Syntra.Provider.Tufin.Provider class

Namespace: [PenguinConverters.Syntra.Provider.Tufin](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tufin](../assemblies/PenguinConverters.Syntra.Provider.Tufin.md)  
Source: [Provider.Tufin/Provider.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Provider.cs#L12)

Tufin source provider, reading devices, policies and rules from a Tufin appliance.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Everything this connector does is configuration against [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md): Basic authentication, the nested response path, and the parent-child endpoint walk that turns a device into its policies and a policy into its rules. Naming the configuration type is all that is left.

## Methods

| Name | Description |
|---|---|
| [ReadConfiguration()](#readconfiguration) | Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it. |

<a id="readconfiguration"></a>

### ReadConfiguration()

Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it.

```csharp
protected override Configuration? ReadConfiguration()
```

**Returns:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")? - The configuration, or `null` when none could be deserialized.

Overrides: [`Provider.ReadConfiguration`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readconfiguration)

Source: [Provider.Tufin/Provider.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Provider.cs#L17)
