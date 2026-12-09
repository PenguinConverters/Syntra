# PenguinConverters.Syntra.Api.Execution.SqlConnectionStrings class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/SqlConnectionStrings.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L9)

Derives the connection strings the API opens sessions with from the configured one.

```csharp
public sealed class SqlConnectionStrings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlConnectionStrings  

## Constructors

| Name | Description |
|---|---|
| [SqlConnectionStrings(DatabaseSettings)](#ctor-penguinconverters-syntra-api-settings-databasesettings) | Initializes a new instance of the [`SqlConnectionStrings`](SqlConnectionStrings.md) class. |

<a id="ctor-penguinconverters-syntra-api-settings-databasesettings"></a>

### SqlConnectionStrings(DatabaseSettings)

Initializes a new instance of the [`SqlConnectionStrings`](SqlConnectionStrings.md) class.

```csharp
public SqlConnectionStrings(DatabaseSettings settings)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `settings` | [DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings") | The database settings. |

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The configured connection string is empty, or carries a user name, a password or an authentication keyword. |

Source: [Api/Execution/SqlConnectionStrings.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L30)

## Fields

| Name | Description |
|---|---|
| [ApplicationName](#applicationname) | Application name every session of the API reports to the database. |

<a id="applicationname"></a>

### ApplicationName

Application name every session of the API reports to the database.

```csharp
public const string ApplicationName = "Syntra.Api"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlConnectionStrings.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L16)

## Properties

| Name | Description |
|---|---|
| [IsPooled](#ispooled) | Gets a value indicating whether SqlClient pools the sessions. Pooling is on unless the configured connection string states `Pooling=false`, which is kept as configured: every request then opens and closes a physical session of its own, and the API puts no pool of its own in its place. |
| [ReadOnly](#readonly) | Gets the connection string of a session that only reads. |
| [ReadWrite](#readwrite) | Gets the connection string of a session that may write. |

<a id="ispooled"></a>

### IsPooled

Gets a value indicating whether SqlClient pools the sessions. Pooling is on unless the configured connection string states `Pooling=false`, which is kept as configured: every request then opens and closes a physical session of its own, and the API puts no pool of its own in its place.

```csharp
public bool IsPooled { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Execution/SqlConnectionStrings.cs line 83](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L83)

<a id="readonly"></a>

### ReadOnly

Gets the connection string of a session that only reads.

```csharp
public string ReadOnly { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlConnectionStrings.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L75)

<a id="readwrite"></a>

### ReadWrite

Gets the connection string of a session that may write.

```csharp
public string ReadWrite { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlConnectionStrings.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L70)

## Methods

| Name | Description |
|---|---|
| [Get(bool)](#get-system-boolean) | Gets the connection string for a request. |
| [Get(bool, string, string)](#get-system-boolean-system-string-system-string) | Gets the connection string for a request of a caller that signs in with a SQL Server login. SqlClient pools a connection by its exact connection string, so every login and password has a pool of its own, and a different password never reaches a session opened with the right one. |

<a id="get-system-boolean"></a>

### Get(bool)

Gets the connection string for a request.

```csharp
public string Get(bool readOnly)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `readOnly` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the request only reads. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The connection string.

Source: [Api/Execution/SqlConnectionStrings.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L94)

<a id="get-system-boolean-system-string-system-string"></a>

### Get(bool, string, string)

Gets the connection string for a request of a caller that signs in with a SQL Server login. SqlClient pools a connection by its exact connection string, so every login and password has a pool of its own, and a different password never reaches a session opened with the right one.

```csharp
public string Get(bool readOnly, string userName, string password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `readOnly` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the request only reads. |
| `userName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The user name of the login. |
| `password` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The password of the login. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The connection string. It holds the password and must never be logged.

**Remarks**

The values are written by the builder, which quotes them, so neither can add or change a keyword of the connection string.

Source: [Api/Execution/SqlConnectionStrings.cs line 113](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/SqlConnectionStrings.cs#L113)
