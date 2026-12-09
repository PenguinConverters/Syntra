# PenguinConverters.Syntra.Api.Execution.SqlLoginConnectionFactory class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/SqlLoginConnectionFactory.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlLoginConnectionFactory.cs#L14)

Opens sessions with the user name and password of the SQL Server login the caller presented. The account the API runs under needs no login. Pooling is that of SqlClient alone: a connection is pooled by its exact connection string, which holds the login and the password, so a pooled session is only ever reused for the login and password it was opened with.

```csharp
public sealed class SqlLoginConnectionFactory : ISqlConnectionFactory
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlLoginConnectionFactory  
Implements: [ISqlConnectionFactory](ISqlConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.ISqlConnectionFactory")  

## Constructors

| Name | Description |
|---|---|
| [SqlLoginConnectionFactory(SqlConnectionStrings, IOptionsMonitor&lt;SqlLoginAuthenticationOptions&gt;)](#ctor-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-options-ioptionsmonitor-penguinconverters-syntra-api-authentication-sqlloginauthenticationoptions) | Initializes a new instance of the [`SqlLoginConnectionFactory`](SqlLoginConnectionFactory.md) class. |

<a id="ctor-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-options-ioptionsmonitor-penguinconverters-syntra-api-authentication-sqlloginauthenticationoptions"></a>

### SqlLoginConnectionFactory(SqlConnectionStrings, IOptionsMonitor&lt;SqlLoginAuthenticationOptions&gt;)

Initializes a new instance of the [`SqlLoginConnectionFactory`](SqlLoginConnectionFactory.md) class.

```csharp
public SqlLoginConnectionFactory(SqlConnectionStrings connectionStrings, IOptionsMonitor<SqlLoginAuthenticationOptions> authentication)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connectionStrings` | [SqlConnectionStrings](SqlConnectionStrings.md "PenguinConverters.Syntra.Api.Execution.SqlConnectionStrings") | The connection strings. |
| `authentication` | [IOptionsMonitor](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptionsmonitor-1 "Microsoft.Extensions.Options.IOptionsMonitor<TOptions>")&lt;[SqlLoginAuthenticationOptions](../PenguinConverters.Syntra.Api.Authentication/SqlLoginAuthenticationOptions.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationOptions")&gt; | The options of the authentication scheme. |

Source: [Api/Execution/SqlLoginConnectionFactory.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlLoginConnectionFactory.cs#L37)

## Methods

| Name | Description |
|---|---|
| [IsRefusedLogin(int)](#isrefusedlogin-system-int32) | Determines whether an error number means the database refused a login, rather than that it could not be reached. |
| [OpenAsync(ClaimsPrincipal, bool, CancellationToken)](#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken) | Opens a connection for a caller. |

<a id="isrefusedlogin-system-int32"></a>

### IsRefusedLogin(int)

Determines whether an error number means the database refused a login, rather than that it could not be reached.

```csharp
public static bool IsRefusedLogin(int number)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `number` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The error number. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` for a failed login (18456), a login not allowed for SQL Server authentication (18452), a disabled login (18470), a locked-out login (18486), an expired password (18487, 18488) and a login without access to the database (4060).

Source: [Api/Execution/SqlLoginConnectionFactory.cs line 100](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlLoginConnectionFactory.cs#L100)

<a id="openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken"></a>

### OpenAsync(ClaimsPrincipal, bool, CancellationToken)

Opens a connection for a caller.

```csharp
public Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken)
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

Implements: [`ISqlConnectionFactory.OpenAsync`](ISqlConnectionFactory.md#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken)

**Remarks**

A login the database refuses - a changed password, a disabled login - is answered with status 401, so the caller signs in again.

Source: [Api/Execution/SqlLoginConnectionFactory.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlLoginConnectionFactory.cs#L54)
