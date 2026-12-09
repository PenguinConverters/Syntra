# PenguinConverters.Syntra.Api.Execution.ISqlConnectionFactory interface

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/ISqlConnectionFactory.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/ISqlConnectionFactory.cs#L10)

Opens the database session a request runs on. The session belongs to the caller: what the caller may read or execute is decided by the database, not by the API.

```csharp
public interface ISqlConnectionFactory
```

Implemented by: [PenguinConverters.Syntra.Api.Execution.EntraOnBehalfOfConnectionFactory](EntraOnBehalfOfConnectionFactory.md), [PenguinConverters.Syntra.Api.Execution.KerberosDelegationConnectionFactory](KerberosDelegationConnectionFactory.md), [PenguinConverters.Syntra.Api.Execution.SqlLoginConnectionFactory](SqlLoginConnectionFactory.md)  

## Methods

| Name | Description |
|---|---|
| [OpenAsync(ClaimsPrincipal, bool, CancellationToken)](#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken) | Opens a connection for a caller. |

<a id="openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken"></a>

### OpenAsync(ClaimsPrincipal, bool, CancellationToken)

Opens a connection for a caller.

```csharp
Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `caller` | [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal "System.Security.Claims.ClaimsPrincipal") | The authenticated caller. |
| `readOnly` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the request only reads. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token that cancels the opening. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection")&gt; - An open connection, which the caller of this method disposes.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The caller cannot be carried into the database. |

Source: [Api/Execution/ISqlConnectionFactory.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/ISqlConnectionFactory.cs#L22)
