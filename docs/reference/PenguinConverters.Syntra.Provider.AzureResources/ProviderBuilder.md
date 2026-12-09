# PenguinConverters.Syntra.Provider.AzureResources.ProviderBuilder class

Namespace: [PenguinConverters.Syntra.Provider.AzureResources](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.AzureResources](../assemblies/PenguinConverters.Syntra.Provider.AzureResources.md)  
Source: [Provider.AzureResources/ProviderBuilder.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureResources/ProviderBuilder.cs#L6)

Builds an Azure Resources [`Provider`](Provider.md).

```csharp
public class ProviderBuilder : ProviderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [ProviderBuilder](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md "PenguinConverters.Syntra.Provider.RESTful.ProviderBuilder") → ProviderBuilder  
Implements: [IProviderBuilder](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder")  

## Methods

| Name | Description |
|---|---|
| [CreateProvider()](#createprovider) | Creates the provider instance this builder configures. A derived builder overrides this to return its own provider type. |

<a id="createprovider"></a>

### CreateProvider()

Creates the provider instance this builder configures. A derived builder overrides this to return its own provider type.

```csharp
protected override Provider CreateProvider()
```

**Returns:** [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") - The provider.

Overrides: [`ProviderBuilder.CreateProvider`](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md#createprovider)

Source: [Provider.AzureResources/ProviderBuilder.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureResources/ProviderBuilder.cs#L11)
