# PenguinConverters.Syntra.Core.Target.IConsumer interface

Namespace: [PenguinConverters.Syntra.Core.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Target/IConsumer.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumer.cs#L8)

Defines a destination consumer that writes entities to an external system.

```csharp
public interface IConsumer
```

Implemented by: [PenguinConverters.Syntra.Core.Target.Consumer](Consumer.md)  

## Properties

| Name | Description |
|---|---|
| [HadErrors](#haderrors) | Gets a value indicating whether errors occurred during synchronization. |

<a id="haderrors"></a>

### HadErrors

Gets a value indicating whether errors occurred during synchronization.

```csharp
bool HadErrors { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Core/Target/IConsumer.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumer.cs#L15)

## Methods

| Name | Description |
|---|---|
| [FinalizeAsync(IProvider, CancellationToken)](#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously finalizes the synchronization, performing any cleanup or post-processing. |
| [SynchronizeAsync(IProvider, CancellationToken)](#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously synchronizes entities from the given provider to the target system. |

<a id="finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### FinalizeAsync(IProvider, CancellationToken)

Asynchronously finalizes the synchronization, performing any cleanup or post-processing.

```csharp
Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider used during synchronization. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the finalization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when finalization has finished.

Source: [Core/Target/IConsumer.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumer.cs#L35)

<a id="synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### SynchronizeAsync(IProvider, CancellationToken)

Asynchronously synchronizes entities from the given provider to the target system.

```csharp
Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider to read entities from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the synchronization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when synchronization has finished.

Source: [Core/Target/IConsumer.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Target/IConsumer.cs#L27)
