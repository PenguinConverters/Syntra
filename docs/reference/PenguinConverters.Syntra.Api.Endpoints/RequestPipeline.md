# PenguinConverters.Syntra.Api.Endpoints.RequestPipeline class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/RequestPipeline.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestPipeline.cs#L6)

Runs a request and turns every failure into one answer format.

```csharp
public static class RequestPipeline
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → RequestPipeline  

## Methods

| Name | Description |
|---|---|
| [BeginStreaming(HttpContext)](#beginstreaming-microsoft-aspnetcore-http-httpcontext) | Records that the request begins writing a streamed body. |
| [RunAsync(HttpContext, string, ILogger, Func&lt;Task&gt;)](#runasync-microsoft-aspnetcore-http-httpcontext-system-string-microsoft-extensions-logging-ilogger-system-func-system-threading-tasks-task) | Runs a request. |
| [Sanitize(string, int)](#sanitize-system-string-system-int32) | Makes a value safe to log: control characters are replaced, so a value cannot forge a log entry, and the length is capped. |

<a id="beginstreaming-microsoft-aspnetcore-http-httpcontext"></a>

### BeginStreaming(HttpContext)

Records that the request begins writing a streamed body.

```csharp
public static void BeginStreaming(HttpContext context)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |

Source: [Api/Endpoints/RequestPipeline.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestPipeline.cs#L68)

<a id="runasync-microsoft-aspnetcore-http-httpcontext-system-string-microsoft-extensions-logging-ilogger-system-func-system-threading-tasks-task"></a>

### RunAsync(HttpContext, string, ILogger, Func&lt;Task&gt;)

Runs a request.

```csharp
public static Task RunAsync(HttpContext context, string target, ILogger logger, Func<Task> action)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `target` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addresses. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger. |
| `action` | [Func](https://learn.microsoft.com/dotnet/api/system.func-1 "System.Func<TResult>")&lt;[Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task")&gt; | The work of the request. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the request is answered.

**Remarks**

Every failure is logged with its cause and answered through [`ApiErrors`](ApiErrors.md). A failure before the body is begun is answered with a status and an error object. A failure after that cannot change the status any more, so the connection is aborted and the caller sees an incomplete answer instead of a truncated one that looks complete.

Source: [Api/Endpoints/RequestPipeline.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestPipeline.cs#L33)

<a id="sanitize-system-string-system-int32"></a>

### Sanitize(string, int)

Makes a value safe to log: control characters are replaced, so a value cannot forge a log entry, and the length is capped.

```csharp
public static string Sanitize(string? value, int maxLength = 256)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The value. |
| `maxLength` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The largest number of characters kept. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - A single line of at most `maxLength` characters.

Source: [Api/Endpoints/RequestPipeline.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Endpoints/RequestPipeline.cs#L80)
