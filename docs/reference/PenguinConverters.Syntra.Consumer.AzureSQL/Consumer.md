# PenguinConverters.Syntra.Consumer.AzureSQL.Consumer class

Namespace: [PenguinConverters.Syntra.Consumer.AzureSQL](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.AzureSQL](../assemblies/PenguinConverters.Syntra.Consumer.AzureSQL.md)  
Source: [Consumer.AzureSQL/Consumer.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Consumer.cs#L42)

Azure SQL consumer that writes entities to a SQL Server target table in set-based batches.

```csharp
public class Consumer : Consumer, IAsyncDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Consumer](../PenguinConverters.Syntra.Core.Target/Consumer.md "PenguinConverters.Syntra.Core.Target.Consumer") → Consumer  
Implements: [IConsumer](../PenguinConverters.Syntra.Core.Target/IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer"), [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  

## Remarks

Entities are buffered up to the configured batch size, bulk-copied into a staging table and applied to the target with a single `MERGE` per batch. The server decides per staged key whether the row is inserted, updated, deleted or left alone, and reads only the target rows whose key is staged. The last, partial batch is applied the same way, and a run that receives no entities sends no `MERGE` at all.

The staging table is a local temporary table named after the synchronization. It holds the configured columns that exist on the target, declared with the target's own types and collations. It is dropped if present and created before the first entity is read, and dropped again when the run ends, whether it completed, failed or was cancelled.

One connection is held open for the whole run and the entity stream is processed sequentially.

Deletions the source reports are applied with their batch. A full synchronization configured to reconcile deletions also collects every key it sees in a second temporary table and, once the stream has completed without errors, removes the target rows in scope whose key was not seen, unless they exceed the configured threshold.

## Methods

| Name | Description |
|---|---|
| [DisposeAsync()](#disposeasync) | Drops the staging table and closes the session connection. |
| [FinalizeAsync(IProvider, CancellationToken)](#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously finalizes the synchronization, performing any cleanup or post-processing. |
| [SynchronizeAsync(IProvider, CancellationToken)](#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously synchronizes entities from the given provider to the target system. |

<a id="disposeasync"></a>

### DisposeAsync()

Drops the staging table and closes the session connection.

```csharp
public ValueTask DisposeAsync()
```

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the session has been released.

Implements: [`IAsyncDisposable.DisposeAsync`](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable.disposeasync)

Source: [Consumer.AzureSQL/Consumer.cs line 333](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Consumer.cs#L333)

<a id="finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### FinalizeAsync(IProvider, CancellationToken)

Asynchronously finalizes the synchronization, performing any cleanup or post-processing.

```csharp
public override Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider used during synchronization. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the finalization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when finalization has finished.

Overrides: [`Consumer.FinalizeAsync`](../PenguinConverters.Syntra.Core.Target/Consumer.md#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Consumer.AzureSQL/Consumer.cs line 296](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Consumer.cs#L296)

<a id="synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### SynchronizeAsync(IProvider, CancellationToken)

Asynchronously synchronizes entities from the given provider to the target system.

```csharp
public override Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider to read entities from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the synchronization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when synchronization has finished.

Overrides: [`Consumer.SynchronizeAsync`](../PenguinConverters.Syntra.Core.Target/Consumer.md#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Consumer.AzureSQL/Consumer.cs line 241](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Consumer.cs#L241)
