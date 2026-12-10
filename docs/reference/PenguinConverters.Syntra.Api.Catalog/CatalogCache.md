# PenguinConverters.Syntra.Api.Catalog.CatalogCache class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogCache.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/CatalogCache.cs#L14)

Holds the shape of database objects between requests. A shape is the same for every caller; whether a caller may use the object is decided by the database on each execution, so a held shape grants nothing. A held shape is only handed to a caller the database lets see the object, so it never reveals an object, its columns or its parameters to anyone else.

```csharp
public sealed class CatalogCache
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogCache  

## Constructors

| Name | Description |
|---|---|
| [CatalogCache(IOptions&lt;ApiSettings&gt;, IOptions&lt;DatabaseSettings&gt;, TimeProvider)](#ctor-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-apisettings-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-system-timeprovider) | Initializes a new instance of the [`CatalogCache`](CatalogCache.md) class. |

<a id="ctor-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-apisettings-microsoft-extensions-options-ioptions-penguinconverters-syntra-api-settings-databasesettings-system-timeprovider"></a>

### CatalogCache(IOptions&lt;ApiSettings&gt;, IOptions&lt;DatabaseSettings&gt;, TimeProvider)

Initializes a new instance of the [`CatalogCache`](CatalogCache.md) class.

```csharp
public CatalogCache(IOptions<ApiSettings> settings, IOptions<DatabaseSettings> database, TimeProvider timeProvider)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `settings` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[ApiSettings](../PenguinConverters.Syntra.Api.Settings/ApiSettings.md "PenguinConverters.Syntra.Api.Settings.ApiSettings")&gt; | The API settings. |
| `database` | [IOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options.ioptions-1 "Microsoft.Extensions.Options.IOptions<TOptions>")&lt;[DatabaseSettings](../PenguinConverters.Syntra.Api.Settings/DatabaseSettings.md "PenguinConverters.Syntra.Api.Settings.DatabaseSettings")&gt; | The database settings. |
| `timeProvider` | [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider "System.TimeProvider") | Supplies the current time. |

Source: [Api/Catalog/CatalogCache.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/CatalogCache.cs#L62)

## Methods

| Name | Description |
|---|---|
| [GetAsync(SqlConnection, string, string, CancellationToken)](#getasync-microsoft-data-sqlclient-sqlconnection-system-string-system-string-system-threading-cancellationtoken) | Gets the shape of an object, reading it from the catalog when it is not held or was held for longer than the refresh interval. |
| [Invalidate(string, string)](#invalidate-system-string-system-string) | Forgets the held shape of an object, so the next request reads it from the catalog. |

<a id="getasync-microsoft-data-sqlclient-sqlconnection-system-string-system-string-system-threading-cancellationtoken"></a>

### GetAsync(SqlConnection, string, string, CancellationToken)

Gets the shape of an object, reading it from the catalog when it is not held or was held for longer than the refresh interval.

```csharp
public Task<CatalogObject?> GetAsync(SqlConnection connection, string schema, string name, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection") | An open connection of the caller. |
| `schema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the schema of the object. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token that cancels the read. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[CatalogObject](CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject")?&gt; - The shape, or `null` when the schema is not exposed or the object is unknown and the caller can see none of that name.

Source: [Api/Catalog/CatalogCache.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/CatalogCache.cs#L85)

<a id="invalidate-system-string-system-string"></a>

### Invalidate(string, string)

Forgets the held shape of an object, so the next request reads it from the catalog.

```csharp
public void Invalidate(string schema, string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `schema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the schema of the object. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |

Source: [Api/Catalog/CatalogCache.cs line 144](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/CatalogCache.cs#L144)
