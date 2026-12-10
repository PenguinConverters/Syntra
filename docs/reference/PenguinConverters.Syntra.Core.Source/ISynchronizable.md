# PenguinConverters.Syntra.Core.Source.ISynchronizable interface

Namespace: [PenguinConverters.Syntra.Core.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Source/ISynchronizable.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/ISynchronizable.cs#L9)

Provides entity-level synchronization support on the source side. Implement this interface on a provider to receive per-entity update callbacks.

```csharp
public interface ISynchronizable
```


## Methods

| Name | Description |
|---|---|
| [UpdateEntityAsync(IEntity, CancellationToken)](#updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken) | Asynchronously updates or processes a single entity during synchronization. |

<a id="updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken"></a>

### UpdateEntityAsync(IEntity, CancellationToken)

Asynchronously updates or processes a single entity during synchronization.

```csharp
ValueTask UpdateEntityAsync(IEntity entity, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entity` | [IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity") | The entity to update. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the update. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the entity has been processed.

Source: [Core/Source/ISynchronizable.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Source/ISynchronizable.cs#L19)
