# PenguinConverters.Syntra.Api.Execution.KerberosDelegationConnectionFactory class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/KerberosDelegationConnectionFactory.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/KerberosDelegationConnectionFactory.cs#L16)

Opens sessions as the Windows identity of the caller. The caller is impersonated while the connection is opened, and Kerberos constrained delegation issues the ticket for the database, so the account the API runs under needs no login there. A connection is pooled by the Windows identity it was opened under.

```csharp
public sealed class KerberosDelegationConnectionFactory : ISqlConnectionFactory
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → KerberosDelegationConnectionFactory  
Implements: [ISqlConnectionFactory](ISqlConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.ISqlConnectionFactory")  

## Constructors

| Name | Description |
|---|---|
| [KerberosDelegationConnectionFactory(IOptions&lt;DatabaseSettings&gt;, SqlConnectionStrings, ILogger&lt;KerberosDelegationConnectionFactory&gt;)](#ctor-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-execution-kerberosdelegationconnectionfactory) | Initializes a new instance of the [`KerberosDelegationConnectionFactory`](KerberosDelegationConnectionFactory.md) class. |

<a id="ctor-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-execution-kerberosdelegationconnectionfactory"></a>

### KerberosDelegationConnectionFactory(IOptions&lt;DatabaseSettings&gt;, SqlConnectionStrings, ILogger&lt;KerberosDelegationConnectionFactory&gt;)

Initializes a new instance of the [`KerberosDelegationConnectionFactory`](KerberosDelegationConnectionFactory.md) class.

```csharp
public KerberosDelegationConnectionFactory(IOptions<DatabaseSettings> settings, SqlConnectionStrings connectionStrings, ILogger<KerberosDelegationConnectionFactory> logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `settings` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings")&gt; | The database settings. |
| `connectionStrings` | [SqlConnectionStrings](SqlConnectionStrings.md "PenguinConverters.Syntra.Api.Execution.SqlConnectionStrings") | The connection strings. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[KerberosDelegationConnectionFactory](KerberosDelegationConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.KerberosDelegationConnectionFactory")&gt; | The logger. |

Source: [Api/Execution/KerberosDelegationConnectionFactory.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/KerberosDelegationConnectionFactory.cs#L62)

## Methods

| Name | Description |
|---|---|
| [OpenAsync(ClaimsPrincipal, bool, CancellationToken)](#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken) | Opens a connection for a caller. |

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
| [PlatformNotSupportedException](https://learn.microsoft.com/dotnet/api/system.platformnotsupportedexception "System.PlatformNotSupportedException") | The host is not Windows. |
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The caller cannot be carried into the database. |

Implements: [`ISqlConnectionFactory.OpenAsync`](ISqlConnectionFactory.md#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken)

**Remarks**

After the connection is opened, the login of the session is read back and compared with the caller. A session that turns out to belong to somebody else is discarded with its pool, and the request fails.

Source: [Api/Execution/KerberosDelegationConnectionFactory.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/KerberosDelegationConnectionFactory.cs#L83)
