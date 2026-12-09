# PenguinConverters.Syntra.Api.Execution.EntraOnBehalfOfConnectionFactory class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/EntraOnBehalfOfConnectionFactory.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/EntraOnBehalfOfConnectionFactory.cs#L15)

Opens sessions with a database token acquired on behalf of the caller. The token of a user is exchanged for one of that same user, so the database sees the person. A connection is pooled by its token, so a pooled session is only ever reused for the token it was opened with.

```csharp
public sealed class EntraOnBehalfOfConnectionFactory : ISqlConnectionFactory
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → EntraOnBehalfOfConnectionFactory  
Implements: [ISqlConnectionFactory](ISqlConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.ISqlConnectionFactory")  

## Constructors

| Name | Description |
|---|---|
| [EntraOnBehalfOfConnectionFactory(ITokenAcquisition, IOptions&lt;DatabaseSettings&gt;, SqlConnectionStrings, ILogger&lt;EntraOnBehalfOfConnectionFactory&gt;)](#ctor-microsoft-identity-web-itokenacquisition-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-execution-entraonbehalfofconnectionfactory) | Initializes a new instance of the [`EntraOnBehalfOfConnectionFactory`](EntraOnBehalfOfConnectionFactory.md) class. |

<a id="ctor-microsoft-identity-web-itokenacquisition-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-penguinconverters-syntra-api-execution-sqlconnectionstrings-microsoft-extensions-logging-ilogger-penguinconverters-syntra-api-execution-entraonbehalfofconnectionfactory"></a>

### EntraOnBehalfOfConnectionFactory(ITokenAcquisition, IOptions&lt;DatabaseSettings&gt;, SqlConnectionStrings, ILogger&lt;EntraOnBehalfOfConnectionFactory&gt;)

Initializes a new instance of the [`EntraOnBehalfOfConnectionFactory`](EntraOnBehalfOfConnectionFactory.md) class.

```csharp
public EntraOnBehalfOfConnectionFactory(ITokenAcquisition tokenAcquisition, IOptions<DatabaseSettings> settings, SqlConnectionStrings connectionStrings, ILogger<EntraOnBehalfOfConnectionFactory> logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `tokenAcquisition` | [ITokenAcquisition](https://learn.microsoft.com/dotnet/api/microsoft.identity.web.itokenacquisition "Microsoft.Identity.Web.ITokenAcquisition") | Acquires the database tokens. |
| `settings` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings")&gt; | The database settings. |
| `connectionStrings` | [SqlConnectionStrings](SqlConnectionStrings.md "PenguinConverters.Syntra.Api.Execution.SqlConnectionStrings") | The connection strings. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger-1 "Microsoft.Extensions.Logging.ILogger<TCategoryName>")&lt;[EntraOnBehalfOfConnectionFactory](EntraOnBehalfOfConnectionFactory.md "PenguinConverters.Syntra.Api.Execution.EntraOnBehalfOfConnectionFactory")&gt; | The logger. |

Source: [Api/Execution/EntraOnBehalfOfConnectionFactory.cs line 64](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/EntraOnBehalfOfConnectionFactory.cs#L64)

## Methods

| Name | Description |
|---|---|
| [IsUser(ClaimsPrincipal)](#isuser-system-security-claims-claimsprincipal) | Determines whether a caller acts for a signed-in user. |
| [OpenAsync(ClaimsPrincipal, bool, CancellationToken)](#openasync-system-security-claims-claimsprincipal-system-boolean-system-threading-cancellationtoken) | Opens a connection for a caller. |

<a id="isuser-system-security-claims-claimsprincipal"></a>

### IsUser(ClaimsPrincipal)

Determines whether a caller acts for a signed-in user.

```csharp
public static bool IsUser(ClaimsPrincipal caller)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `caller` | [ClaimsPrincipal](https://learn.microsoft.com/dotnet/api/system.security.claims.claimsprincipal "System.Security.Claims.ClaimsPrincipal") | The caller. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the token of the caller carries a delegated scope.

Source: [Api/Execution/EntraOnBehalfOfConnectionFactory.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/EntraOnBehalfOfConnectionFactory.cs#L130)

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

A caller whose token carries a delegated scope is a user, and the session is opened as that user. A caller without one is an application: it is served on a session of the API identity when [`DatabaseSettings.AllowApplicationCallers`](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md#allowapplicationcallers) is on, and refused otherwise. A failed exchange is never answered with a session of another identity.

Source: [Api/Execution/EntraOnBehalfOfConnectionFactory.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/EntraOnBehalfOfConnectionFactory.cs#L87)
