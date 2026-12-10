# PenguinConverters.Syntra.Core.Handler class

Namespace: [PenguinConverters.Syntra.Core](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Handler.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Handler.cs#L15)

Orchestrates the synchronization pipeline between a source provider and a target consumer. Use [`HandlerBuilder`](HandlerBuilder.md) to create an instance.

```csharp
public class Handler
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Handler  

## Properties

| Name | Description |
|---|---|
| [HadErrors](#haderrors) | Gets a value indicating whether the provider or the consumer reported errors during synchronization. |
| [SourceMetadata](#sourcemetadata) | Gets the source provider metadata after synchronization completes. Used to persist delta tokens for subsequent runs. |

<a id="haderrors"></a>

### HadErrors

Gets a value indicating whether the provider or the consumer reported errors during synchronization.

```csharp
public bool HadErrors { get; private set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Core/Handler.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Handler.cs#L66)

<a id="sourcemetadata"></a>

### SourceMetadata

Gets the source provider metadata after synchronization completes. Used to persist delta tokens for subsequent runs.

```csharp
public byte[]? SourceMetadata { get; private set; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Handler.cs line 61](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Handler.cs#L61)

## Methods

| Name | Description |
|---|---|
| [SynchronizeAsync(CancellationToken)](#synchronizeasync-system-threading-cancellationtoken) | Asynchronously executes the full synchronization pipeline: builds the provider and consumer, runs synchronization, and finalizes. |

<a id="synchronizeasync-system-threading-cancellationtoken"></a>

### SynchronizeAsync(CancellationToken)

Asynchronously executes the full synchronization pipeline: builds the provider and consumer, runs synchronization, and finalizes.

```csharp
public Task SynchronizeAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the pipeline. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the pipeline has finished.

Source: [Core/Handler.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Handler.cs#L78)
