# PenguinConverters.Syntra.Provider.ServiceNow.Provider class

Namespace: [PenguinConverters.Syntra.Provider.ServiceNow](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ServiceNow](../assemblies/PenguinConverters.Syntra.Provider.ServiceNow.md)  
Source: [Provider.ServiceNow/Provider.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Provider.cs#L14)

ServiceNow source provider that retrieves entities via the ServiceNow REST API. Authenticates using JWT (OAuth client credentials) and supports delta synchronization based on a DateTime offset tracking the "Modified Date" field.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider")  

## Methods

| Name | Description |
|---|---|
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |

<a id="retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken"></a>

### RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)

Asynchronously streams entities from the source system, projecting only the specified properties.

```csharp
public override IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The property names to retrieve for each entity. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")&gt; - An asynchronous stream of entities from the source.

Overrides: [`Provider.RetrieveAsync`](../PenguinConverters.Syntra.Core.Source/Provider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Provider.ServiceNow/Provider.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ServiceNow/Provider.cs#L61)
