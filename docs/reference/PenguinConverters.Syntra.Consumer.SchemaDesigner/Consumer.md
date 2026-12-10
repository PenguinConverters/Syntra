# PenguinConverters.Syntra.Consumer.SchemaDesigner.Consumer class

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Consumer.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L20)

A consumer that writes nothing to a target. It reads every entity of one source, profiles the values of each property, and reports the schema it recommends for them: an assistant for the person who designs the table, not a tool that creates it.

```csharp
public class Consumer : Consumer
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Consumer](../PenguinConverters.Syntra.Core.Target/Consumer.md "PenguinConverters.Syntra.Core.Target.Consumer") → Consumer  
Implements: [IConsumer](../PenguinConverters.Syntra.Core.Target/IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer")  

## Remarks

The recommendation is an approximation drawn from the data the source delivers now. The designer does not inspect the data types the source system declares, and data delivered later may differ from what it saw.

## Fields

| Name | Description |
|---|---|
| [Caveat](#caveat) | The caveat every output carries. |

<a id="caveat"></a>

### Caveat

The caveat every output carries.

```csharp
public const string Caveat = "An approximation drawn from the data delivered now. The data types the source system declares are not inspected."
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.SchemaDesigner/Consumer.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L27)

## Properties

| Name | Description |
|---|---|
| [Output](#output) | Gets or sets where the report and the table definition are written. Standard output unless a host or a test sets another writer. |

<a id="output"></a>

### Output

Gets or sets where the report and the table definition are written. Standard output unless a host or a test sets another writer.

```csharp
public TextWriter Output { get; set; }
```

**Type:** [TextWriter](https://learn.microsoft.com/dotnet/api/system.io.textwriter "System.IO.TextWriter")

Source: [Consumer.SchemaDesigner/Consumer.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L51)

## Methods

| Name | Description |
|---|---|
| [DeserializeAndApplyConfiguration()](#deserializeandapplyconfiguration) | Reads the settings of the designer from the configuration section it was handed. |
| [FinalizeAsync(IProvider, CancellationToken)](#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously finalizes the synchronization, performing any cleanup or post-processing. |
| [SynchronizeAsync(IProvider, CancellationToken)](#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously synchronizes entities from the given provider to the target system. |

<a id="deserializeandapplyconfiguration"></a>

### DeserializeAndApplyConfiguration()

Reads the settings of the designer from the configuration section it was handed.

```csharp
public void DeserializeAndApplyConfiguration()
```

**Remarks**

The section is the target section of a job, written for another consumer. Where it cannot be read as the description of a table, the designer goes on without it: the table name and the key then come from the command line.

Source: [Consumer.SchemaDesigner/Consumer.cs line 65](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L65)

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

Source: [Consumer.SchemaDesigner/Consumer.cs line 112](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L112)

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

Source: [Consumer.SchemaDesigner/Consumer.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Consumer.cs#L81)
