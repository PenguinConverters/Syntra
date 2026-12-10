# PenguinConverters.Syntra.Host.Console.Worker class

Namespace: [PenguinConverters.Syntra.Host.Console](README.md)  
Assembly: [CMDSYNTRA](../assemblies/CMDSYNTRA.md)  
Source: [Host.Console/Worker.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Console/Worker.cs#L17)

Loads YAML configuration, creates provider and consumer instances, and runs synchronization. Supports an optional SchemaDesigner mode for schema inference.

```csharp
public class Worker
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Worker  

## Constructors

| Name | Description |
|---|---|
| [Worker(string, bool, ILogger, IDataLeaseProvider, IReadOnlyDictionary&lt;string, string&gt;)](#ctor-system-string-system-boolean-microsoft-extensions-logging-ilogger-penguinconverters-syntra-lease-idataleaseprovider-system-collections-generic-ireadonlydictionary-system-string-system-string) | Initializes a new instance of the [`Worker`](Worker.md) class. |

<a id="ctor-system-string-system-boolean-microsoft-extensions-logging-ilogger-penguinconverters-syntra-lease-idataleaseprovider-system-collections-generic-ireadonlydictionary-system-string-system-string"></a>

### Worker(string, bool, ILogger, IDataLeaseProvider, IReadOnlyDictionary&lt;string, string&gt;)

Initializes a new instance of the [`Worker`](Worker.md) class.

```csharp
public Worker(string configurationPath, bool schemaMode, ILogger logger, IDataLeaseProvider dataLeases, IReadOnlyDictionary<string, string?>? schemaSettings = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configurationPath` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The path to the YAML configuration file. |
| `schemaMode` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether to run in SchemaDesigner mode. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger instance. |
| `dataLeases` | [IDataLeaseProvider](../PenguinConverters.Syntra.Lease/IDataLeaseProvider.md "PenguinConverters.Syntra.Lease.IDataLeaseProvider") | The store that holds the data each run leaves for the next one. |
| `schemaSettings` | [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;? | The settings the command line gives the schema designer, by the name the designer reads them under; `null` for none. |

Source: [Host.Console/Worker.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Console/Worker.cs#L51)

## Methods

| Name | Description |
|---|---|
| [RunAsync(CancellationToken)](#runasync-system-threading-cancellationtoken) | Asynchronously executes the synchronization workflow: loads configuration, builds provider and consumer, and runs sync. |

<a id="runasync-system-threading-cancellationtoken"></a>

### RunAsync(CancellationToken)

Asynchronously executes the synchronization workflow: loads configuration, builds provider and consumer, and runs sync.

```csharp
public Task RunAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the workflow. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the workflow has finished.

Source: [Host.Console/Worker.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Console/Worker.cs#L75)
