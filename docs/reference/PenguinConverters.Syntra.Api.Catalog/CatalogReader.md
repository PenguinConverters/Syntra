# PenguinConverters.Syntra.Api.Catalog.CatalogReader class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogReader.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogReader.cs#L12)

Reads the shape of database objects from the catalog views, on the session of the caller. The catalog shows a caller only the objects that caller holds a permission on, so what is read is what the caller may reach.

```csharp
public static class CatalogReader
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → CatalogReader  

## Methods

| Name | Description |
|---|---|
| [ReadAllAsync(SqlConnection, IReadOnlyList&lt;string&gt;, int, CancellationToken)](#readallasync-microsoft-data-sqlclient-sqlconnection-system-collections-generic-ireadonlylist-system-string-system-int32-system-threading-cancellationtoken) | Reads every object of the exposed schemas the caller can see. |
| [ReadAsync(SqlConnection, IReadOnlyList&lt;string&gt;, string, string, int, CancellationToken)](#readasync-microsoft-data-sqlclient-sqlconnection-system-collections-generic-ireadonlylist-system-string-system-string-system-string-system-int32-system-threading-cancellationtoken) | Reads one object. |

<a id="readallasync-microsoft-data-sqlclient-sqlconnection-system-collections-generic-ireadonlylist-system-string-system-int32-system-threading-cancellationtoken"></a>

### ReadAllAsync(SqlConnection, IReadOnlyList&lt;string&gt;, int, CancellationToken)

Reads every object of the exposed schemas the caller can see.

```csharp
public static Task<IReadOnlyList<CatalogObject>> ReadAllAsync(SqlConnection connection, IReadOnlyList<string> schemas, int commandTimeoutSeconds, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection") | An open connection of the caller. |
| `schemas` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The exposed schemas; the first is the default one. |
| `commandTimeoutSeconds` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Number of seconds the read may run. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token that cancels the read. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[CatalogObject](CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject")&gt;&gt; - The objects, ordered by schema and name.

Source: [Api/Catalog/CatalogReader.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogReader.cs#L62)

<a id="readasync-microsoft-data-sqlclient-sqlconnection-system-collections-generic-ireadonlylist-system-string-system-string-system-string-system-int32-system-threading-cancellationtoken"></a>

### ReadAsync(SqlConnection, IReadOnlyList&lt;string&gt;, string, string, int, CancellationToken)

Reads one object.

```csharp
public static Task<CatalogObject?> ReadAsync(SqlConnection connection, IReadOnlyList<string> schemas, string schema, string name, int commandTimeoutSeconds, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [SqlConnection](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlconnection "Microsoft.Data.SqlClient.SqlConnection") | An open connection of the caller. |
| `schemas` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The exposed schemas; the first is the default one. |
| `schema` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the schema of the object. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the object. |
| `commandTimeoutSeconds` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Number of seconds the read may run. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | Token that cancels the read. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[CatalogObject](CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject")?&gt; - The object, or `null` when the caller can see none of that name.

Source: [Api/Catalog/CatalogReader.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/CatalogReader.cs#L40)
