# PenguinConverters.Syntra.Core.Target.ISynchronizable interface

Namespace: [PenguinConverters.Syntra.Core.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Target/ISynchronizable.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/ISynchronizable.cs#L9)

Provides entity-level synchronization support on the consumer side. Implement this interface on a consumer to receive per-entity update callbacks.

```csharp
public interface ISynchronizable
```

Implemented by: [PenguinConverters.Syntra.Consumer.ActiveDirectory.Consumer](../PenguinConverters.Syntra.Consumer.ActiveDirectory/Consumer.md)  

## Methods

| Name | Description |
|---|---|
| [UpdateEntityAsync(IEntity, CancellationToken)](#updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken) | Asynchronously updates or processes a single entity during synchronization on the target side. |

<a id="updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken"></a>

### UpdateEntityAsync(IEntity, CancellationToken)

Asynchronously updates or processes a single entity during synchronization on the target side.

```csharp
ValueTask UpdateEntityAsync(IEntity entity, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entity` | [IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity") | The entity to synchronize to the target. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the update. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the entity has been written to the target.

Source: [Core/Target/ISynchronizable.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Target/ISynchronizable.cs#L19)
