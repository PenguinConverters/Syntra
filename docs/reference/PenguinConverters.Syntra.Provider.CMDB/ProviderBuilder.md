# PenguinConverters.Syntra.Provider.CMDB.ProviderBuilder class

Namespace: [PenguinConverters.Syntra.Provider.CMDB](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.CMDB](../assemblies/PenguinConverters.Syntra.Provider.CMDB.md)  
Source: [Provider.CMDB/ProviderBuilder.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.CMDB/ProviderBuilder.cs#L12)

Builds a CMDB [`Provider`](Provider.md).

```csharp
public class ProviderBuilder : ProviderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [ProviderBuilder](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md "PenguinConverters.Syntra.Provider.RESTful.ProviderBuilder") → ProviderBuilder  
Implements: [IProviderBuilder](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder")  

## Remarks

The credentials, the transport and the middleware pipeline are assembled by [`ProviderBuilder`](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md) from what [`Configuration`](../PenguinConverters.Syntra.Provider.CMDB.Source/Configuration.md) declares - including the JWT session, which the base builder establishes and releases. Naming the provider type is all this builder adds.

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

Source: [Provider.CMDB/ProviderBuilder.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.CMDB/ProviderBuilder.cs#L17)
