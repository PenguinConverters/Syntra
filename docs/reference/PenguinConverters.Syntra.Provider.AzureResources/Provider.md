# PenguinConverters.Syntra.Provider.AzureResources.Provider class

Namespace: [PenguinConverters.Syntra.Provider.AzureResources](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.AzureResources](../assemblies/PenguinConverters.Syntra.Provider.AzureResources.md)  
Source: [Provider.AzureResources/Provider.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Provider.cs#L12)

Azure Resources source provider, reading management groups, subscriptions, resource groups, resources and whatever else Azure Resource Manager lists below them.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Everything this connector does is configuration against [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md): the client credentials grant, the response shape, and the walk from one level of Azure objects to the next. Naming the configuration type is all that is left.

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

Source: [Provider.AzureResources/Provider.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.AzureResources/Provider.cs#L17)
