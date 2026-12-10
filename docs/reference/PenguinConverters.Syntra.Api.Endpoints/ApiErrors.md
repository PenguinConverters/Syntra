# PenguinConverters.Syntra.Api.Endpoints.ApiErrors class

Namespace: [PenguinConverters.Syntra.Api.Endpoints](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Endpoints/ApiErrors.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiErrors.cs#L18)

The one place a failure becomes an answer. Whatever went wrong, the caller receives a status, a code that names the kind of failure, a message written for the caller and a trace identifier; the cause, with the error of the database, goes to the log under that same identifier and never into the answer.

```csharp
public static class ApiErrors
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ApiErrors  

## Methods

| Name | Description |
|---|---|
| [From(Exception, string)](#from-system-exception-system-string) | Turns an exception into the failure reported to the caller. |
| [FromStatus(int)](#fromstatus-system-int32) | Creates the failure of a status that was set without a body, such as a challenge of the authentication or an address nothing answers to. |
| [Log(ILogger, HttpContext, string, ApiException, Exception)](#log-microsoft-extensions-logging-ilogger-microsoft-aspnetcore-http-httpcontext-system-string-penguinconverters-syntra-api-apiexception-system-exception) | Writes a failure to the log, with everything the answer leaves out. |
| [WriteAsync(HttpContext, ApiException)](#writeasync-microsoft-aspnetcore-http-httpcontext-penguinconverters-syntra-api-apiexception) | Writes the answer of a failed request. |

<a id="from-system-exception-system-string"></a>

### From(Exception, string)

Turns an exception into the failure reported to the caller.

```csharp
public static ApiException From(Exception exception, string target)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `exception` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") | The exception. |
| `target` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |

**Returns:** [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") - The failure.

Source: [Api/Endpoints/ApiErrors.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiErrors.cs#L38)

<a id="fromstatus-system-int32"></a>

### FromStatus(int)

Creates the failure of a status that was set without a body, such as a challenge of the authentication or an address nothing answers to.

```csharp
public static ApiException FromStatus(int statusCode)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The status. |

**Returns:** [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") - The failure.

Source: [Api/Endpoints/ApiErrors.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiErrors.cs#L95)

<a id="log-microsoft-extensions-logging-ilogger-microsoft-aspnetcore-http-httpcontext-system-string-penguinconverters-syntra-api-apiexception-system-exception"></a>

### Log(ILogger, HttpContext, string, ApiException, Exception)

Writes a failure to the log, with everything the answer leaves out.

```csharp
public static void Log(ILogger logger, HttpContext context, string target, ApiException failure, Exception cause)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger. |
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `target` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |
| `failure` | [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The failure reported to the caller. |
| `cause` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") | The exception behind the failure. |

**Remarks**

A failure of the server is logged as an error with its exception. A refused caller is logged as a warning, and any other failure of a request as information. An error of the database is logged with its number, state, severity, procedure and line, and with its own message, at every level.

Source: [Api/Endpoints/ApiErrors.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiErrors.cs#L114)

<a id="writeasync-microsoft-aspnetcore-http-httpcontext-penguinconverters-syntra-api-apiexception"></a>

### WriteAsync(HttpContext, ApiException)

Writes the answer of a failed request.

```csharp
public static Task WriteAsync(HttpContext context, ApiException failure)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `context` | [HttpContext](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpcontext "Microsoft.AspNetCore.Http.HttpContext") | The request. |
| `failure` | [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The failure. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the answer is written.

Source: [Api/Endpoints/ApiErrors.cs line 154](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Endpoints/ApiErrors.cs#L154)
