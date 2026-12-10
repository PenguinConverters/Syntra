# PenguinConverters.Syntra.Api.Settings.DatabaseSettings class

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/DatabaseSettings.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L6)

Settings of the database the API serves and of how a caller is carried into it.

```csharp
public sealed class DatabaseSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DatabaseSettings  

## Fields

| Name | Description |
|---|---|
| [SectionName](#sectionname) | Name of the configuration section these settings are read from. |

<a id="sectionname"></a>

### SectionName

Name of the configuration section these settings are read from.

```csharp
public const string SectionName = "Database"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/DatabaseSettings.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L13)

## Properties

| Name | Description |
|---|---|
| [AllowApplicationCallers](#allowapplicationcallers) | Gets or sets a value indicating whether a caller that is an application, and therefore carries no user, is served on a session opened with the identity of the API. When it is off such a caller is refused. |
| [CommandTimeoutSeconds](#commandtimeoutseconds) | Gets or sets the number of seconds a command may run. |
| [ConnectTimeoutSeconds](#connecttimeoutseconds) | Gets or sets the number of seconds a connection may wait to be opened. |
| [ConnectionLifetimeSeconds](#connectionlifetimeseconds) | Gets or sets the number of seconds after which a pooled connection is closed instead of reused. It bounds how long a session outlives the token it was opened with. |
| [ConnectionString](#connectionstring) | Gets or sets the connection string. It names the server and the database only; a user name, a password or an authentication keyword in it is refused at start. |
| [MaxPoolSize](#maxpoolsize) | Gets or sets the largest number of pooled connections per caller. |
| [Mode](#mode) | Gets or sets how the identity of the caller reaches the database. |
| [ReadOnlyIntentForReads](#readonlyintentforreads) | Gets or sets a value indicating whether a read is opened with read-only application intent, which lets an availability group route it to a readable secondary. |
| [RequireKerberos](#requirekerberos) | Gets or sets a value indicating whether a caller authenticated with NTLM is refused in [`DatabaseAuthenticationMode.KerberosDelegation`](DatabaseAuthenticationMode.md#kerberosdelegation). NTLM credentials cannot be delegated to a database on another host. |
| [SqlScope](#sqlscope) | Gets or sets the scope requested when a token for the database is acquired. |

<a id="allowapplicationcallers"></a>

### AllowApplicationCallers

Gets or sets a value indicating whether a caller that is an application, and therefore carries no user, is served on a session opened with the identity of the API. When it is off such a caller is refused.

```csharp
public bool AllowApplicationCallers { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Settings/DatabaseSettings.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L40)

<a id="commandtimeoutseconds"></a>

### CommandTimeoutSeconds

Gets or sets the number of seconds a command may run.

```csharp
public int CommandTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/DatabaseSettings.cs line 58](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L58)

<a id="connecttimeoutseconds"></a>

### ConnectTimeoutSeconds

Gets or sets the number of seconds a connection may wait to be opened.

```csharp
public int ConnectTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/DatabaseSettings.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L63)

<a id="connectionlifetimeseconds"></a>

### ConnectionLifetimeSeconds

Gets or sets the number of seconds after which a pooled connection is closed instead of reused. It bounds how long a session outlives the token it was opened with.

```csharp
public int ConnectionLifetimeSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/DatabaseSettings.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L74)

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the connection string. It names the server and the database only; a user name, a password or an authentication keyword in it is refused at start.

```csharp
public string ConnectionString { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/DatabaseSettings.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L23)

<a id="maxpoolsize"></a>

### MaxPoolSize

Gets or sets the largest number of pooled connections per caller.

```csharp
public int MaxPoolSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Settings/DatabaseSettings.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L68)

<a id="mode"></a>

### Mode

Gets or sets how the identity of the caller reaches the database.

```csharp
public DatabaseAuthenticationMode Mode { get; set; }
```

**Type:** [DatabaseAuthenticationMode](DatabaseAuthenticationMode.md "PenguinConverters.Syntra.Api.Settings.DatabaseAuthenticationMode")

Source: [Api/Settings/DatabaseSettings.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L28)

<a id="readonlyintentforreads"></a>

### ReadOnlyIntentForReads

Gets or sets a value indicating whether a read is opened with read-only application intent, which lets an availability group route it to a readable secondary.

```csharp
public bool ReadOnlyIntentForReads { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Settings/DatabaseSettings.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L53)

<a id="requirekerberos"></a>

### RequireKerberos

Gets or sets a value indicating whether a caller authenticated with NTLM is refused in [`DatabaseAuthenticationMode.KerberosDelegation`](DatabaseAuthenticationMode.md#kerberosdelegation). NTLM credentials cannot be delegated to a database on another host.

```csharp
public bool RequireKerberos { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/Settings/DatabaseSettings.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L47)

<a id="sqlscope"></a>

### SqlScope

Gets or sets the scope requested when a token for the database is acquired.

```csharp
public string SqlScope { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/DatabaseSettings.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseSettings.cs#L33)
