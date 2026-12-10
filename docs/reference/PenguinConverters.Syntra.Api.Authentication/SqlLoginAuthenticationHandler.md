# PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationHandler class

Namespace: [PenguinConverters.Syntra.Api.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L20)

Authenticates a caller with the user name and password of a SQL Server login, sent with HTTP Basic authentication. The database is the judge of the credentials: they are accepted when a session opened with them succeeds. The API keeps no list of users or passwords and no credential between requests.

```csharp
public sealed class SqlLoginAuthenticationHandler : AuthenticationHandler<SqlLoginAuthenticationOptions>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [AuthenticationHandler](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationhandler-1 "Microsoft.AspNetCore.Authentication.AuthenticationHandler<TOptions>")&lt;[SqlLoginAuthenticationOptions](SqlLoginAuthenticationOptions.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationOptions")&gt; → SqlLoginAuthenticationHandler  
Implements: [IAuthenticationHandler](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.iauthenticationhandler "Microsoft.AspNetCore.Authentication.IAuthenticationHandler")  

## Constructors

| Name | Description |
|---|---|
| [SqlLoginAuthenticationHandler(IOptionsMonitor&lt;SqlLoginAuthenticationOptions&gt;, ILoggerFactory, UrlEncoder, SqlConnectionStrings)](#ctor-microsoft-extensions-options-ioptionsmonitor-penguinconverters-syntra-api-authentication-sqlloginauthenticationoptions-microsoft-extensions-logging-iloggerfactory-system-text-encodings-web-urlencoder-penguinconverters-syntra-api-execution-sqlconnectionstrings) | Initializes a new instance of the [`SqlLoginAuthenticationHandler`](SqlLoginAuthenticationHandler.md) class. |

<a id="ctor-microsoft-extensions-options-ioptionsmonitor-penguinconverters-syntra-api-authentication-sqlloginauthenticationoptions-microsoft-extensions-logging-iloggerfactory-system-text-encodings-web-urlencoder-penguinconverters-syntra-api-execution-sqlconnectionstrings"></a>

### SqlLoginAuthenticationHandler(IOptionsMonitor&lt;SqlLoginAuthenticationOptions&gt;, ILoggerFactory, UrlEncoder, SqlConnectionStrings)

Initializes a new instance of the [`SqlLoginAuthenticationHandler`](SqlLoginAuthenticationHandler.md) class.

```csharp
public SqlLoginAuthenticationHandler(IOptionsMonitor<SqlLoginAuthenticationOptions> options, ILoggerFactory logger, UrlEncoder encoder, SqlConnectionStrings connectionStrings)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [IOptionsMonitor](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptionsmonitor-1 "Microsoft.Extensions.Options.IOptionsMonitor<TOptions>")&lt;[SqlLoginAuthenticationOptions](SqlLoginAuthenticationOptions.md "PenguinConverters.Syntra.Api.Authentication.SqlLoginAuthenticationOptions")&gt; | The options of the scheme. |
| `logger` | [ILoggerFactory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.iloggerfactory "Microsoft.Extensions.Logging.ILoggerFactory") | The logger factory. |
| `encoder` | [UrlEncoder](https://learn.microsoft.com/dotnet/api/system.text.encodings.web.urlencoder "System.Text.Encodings.Web.UrlEncoder") | The URL encoder. |
| `connectionStrings` | [SqlConnectionStrings](../PenguinConverters.Syntra.Api.Execution/SqlConnectionStrings.md "PenguinConverters.Syntra.Api.Execution.SqlConnectionStrings") | The connection strings. |

Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L60)

## Fields

| Name | Description |
|---|---|
| [SchemeName](#schemename) | Name of the scheme. |

<a id="schemename"></a>

### SchemeName

Name of the scheme.

```csharp
public const string SchemeName = "Basic"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L27)

## Methods

| Name | Description |
|---|---|
| [GetChallenge(string)](#getchallenge-system-string) | Gets the challenge that asks a caller for the credentials of a SQL Server login. |
| [HandleAuthenticateAsync()](#handleauthenticateasync) | Allows derived types to handle authentication. |
| [HandleChallengeAsync(AuthenticationProperties)](#handlechallengeasync-microsoft-aspnetcore-authentication-authenticationproperties) | Override this method to deal with 401 challenge concerns if an authentication scheme in question deals an authentication interaction as part of its request flow (like adding a response header, or changing the 401 result to 302 of a login page or external sign-in location). |

<a id="getchallenge-system-string"></a>

### GetChallenge(string)

Gets the challenge that asks a caller for the credentials of a SQL Server login.

```csharp
public static string GetChallenge(string realm)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `realm` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The realm. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The value of the `WWW-Authenticate` header.

Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 127](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L127)

<a id="handleauthenticateasync"></a>

### HandleAuthenticateAsync()

Allows derived types to handle authentication.

```csharp
protected override Task<AuthenticateResult> HandleAuthenticateAsync()
```

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[AuthenticateResult](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticateresult "Microsoft.AspNetCore.Authentication.AuthenticateResult")&gt; - The [`AuthenticateResult`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticateresult).

Overrides: [`AuthenticationHandler<SqlLoginAuthenticationOptions>.HandleAuthenticateAsync`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationhandler-1.handleauthenticateasync)

**Remarks**

The credentials are proved by opening a session with them. With pooling on, SqlClient hands out the pooled session of that login and password when there is one, and the same session then serves the request; a login or password without a pool is checked by the database.

Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L81)

<a id="handlechallengeasync-microsoft-aspnetcore-authentication-authenticationproperties"></a>

### HandleChallengeAsync(AuthenticationProperties)

Override this method to deal with 401 challenge concerns if an authentication scheme in question deals an authentication interaction as part of its request flow (like adding a response header, or changing the 401 result to 302 of a login page or external sign-in location).

```csharp
protected override Task HandleChallengeAsync(AuthenticationProperties properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [AuthenticationProperties](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationproperties "Microsoft.AspNetCore.Authentication.AuthenticationProperties") |   |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A Task.

Overrides: [`AuthenticationHandler<SqlLoginAuthenticationOptions>.HandleChallengeAsync`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.authenticationhandler-1.handlechallengeasync)

Source: [Api/Authentication/SqlLoginAuthenticationHandler.cs line 115](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Authentication/SqlLoginAuthenticationHandler.cs#L115)
