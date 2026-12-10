# PenguinConverters.Syntra.Host.Service.Worker class

Namespace: [PenguinConverters.Syntra.Host.Service](README.md)  
Assembly: [svcsyntra](../assemblies/svcsyntra.md)  
Source: [Host.Service/Worker.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Service/Worker.cs#L19)

Background service that loads synchronization configurations from the Configuration/ directory, schedules them via cron expressions, and runs them on timer-based intervals. Each run holds the data of its configuration exclusively, a locked data file or a leased blob, so two runs of the same configuration never overlap.

```csharp
public class Worker : IHostedService, IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Worker  
Implements: [IHostedService](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice "Microsoft.Extensions.Hosting.IHostedService"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Constructors

| Name | Description |
|---|---|
| [Worker(ILogger&lt;Worker&gt;, IDataLeaseProvider)](#ctor-microsoft-extensions-logging-ilogger-penguinconverters-syntra-host-service-worker-penguinconverters-syntra-lease-idataleaseprovider) | Initializes a new instance of the [`Worker`](Worker.md) class. |

<a id="ctor-microsoft-extensions-logging-ilogger-penguinconverters-syntra-host-service-worker-penguinconverters-syntra-lease-idataleaseprovider"></a>

### Worker(ILogger&lt;Worker&gt;, IDataLeaseProvider)

Initializes a new instance of the [`Worker`](Worker.md) class.

```csharp
public Worker(ILogger<Worker> logger, IDataLeaseProvider dataLeases)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[Worker](Worker.md "PenguinConverters.Syntra.Host.Service.Worker")&gt; | The logger instance. |
| `dataLeases` | [IDataLeaseProvider](../PenguinConverters.Syntra.Lease/IDataLeaseProvider.md "PenguinConverters.Syntra.Lease.IDataLeaseProvider") | The store that holds the data each run leaves for the next one. |

Source: [Host.Service/Worker.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Service/Worker.cs#L39)

## Methods

| Name | Description |
|---|---|
| [Dispose()](#dispose) | Releases all resources used by the worker. |
| [StartAsync(CancellationToken)](#startasync-system-threading-cancellationtoken) | Starts the hosted service by loading all configuration files and scheduling their timers. |
| [StopAsync(CancellationToken)](#stopasync-system-threading-cancellationtoken) | Stops the hosted service and disposes all timers. |

<a id="dispose"></a>

### Dispose()

Releases all resources used by the worker.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [Host.Service/Worker.cs line 445](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Service/Worker.cs#L445)

<a id="startasync-system-threading-cancellationtoken"></a>

### StartAsync(CancellationToken)

Starts the hosted service by loading all configuration files and scheduling their timers.

```csharp
public Task StartAsync(CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A completed task once initialization is finished.

Implements: [`IHostedService.StartAsync`](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice.startasync)

Source: [Host.Service/Worker.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Service/Worker.cs#L55)

<a id="stopasync-system-threading-cancellationtoken"></a>

### StopAsync(CancellationToken)

Stops the hosted service and disposes all timers.

```csharp
public Task StopAsync(CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A completed task once shutdown is finished.

Implements: [`IHostedService.StopAsync`](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.ihostedservice.stopasync)

Source: [Host.Service/Worker.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Service/Worker.cs#L75)
