# PenguinConverters.Syntra.Api.Execution.SqlErrorMapper class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/SqlErrorMapper.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L12)

Turns an error raised by the database into the failure reported to the caller: a status, a code that names the kind of failure, and a message written for the caller. The message of the database itself reaches the caller only for an error a procedure raised on purpose; any other stays in the log.

```csharp
public static class SqlErrorMapper
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SqlErrorMapper  

## Fields

| Name | Description |
|---|---|
| [DatabaseErrorCode](#databaseerrorcode) | Code of an error a procedure raised itself. |
| [FirstStatusError](#firststatuserror) | First error number that states the HTTP status of the failure: the number minus [`SqlErrorMapper.FirstUserError`](#firstusererror) is the status. |
| [FirstUserError](#firstusererror) | First error number a procedure raises itself. |
| [LastStatusError](#laststatuserror) | Last error number that states the HTTP status of the failure. |
| [ServerErrorCode](#servererrorcode) | Code of a failure the caller can do nothing about. |
| [ServerErrorMessage](#servererrormessage) | Message of a failure the caller can do nothing about. |

<a id="databaseerrorcode"></a>

### DatabaseErrorCode

Code of an error a procedure raised itself.

```csharp
public const string DatabaseErrorCode = "DatabaseError"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlErrorMapper.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L35)

<a id="firststatuserror"></a>

### FirstStatusError

First error number that states the HTTP status of the failure: the number minus [`SqlErrorMapper.FirstUserError`](#firstusererror) is the status.

```csharp
public const int FirstStatusError = 50400
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Execution/SqlErrorMapper.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L25)

<a id="firstusererror"></a>

### FirstUserError

First error number a procedure raises itself.

```csharp
public const int FirstUserError = 50000
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Execution/SqlErrorMapper.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L19)

<a id="laststatuserror"></a>

### LastStatusError

Last error number that states the HTTP status of the failure.

```csharp
public const int LastStatusError = 50599
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/Execution/SqlErrorMapper.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L30)

<a id="servererrorcode"></a>

### ServerErrorCode

Code of a failure the caller can do nothing about.

```csharp
public const string ServerErrorCode = "ServerError"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlErrorMapper.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L40)

<a id="servererrormessage"></a>

### ServerErrorMessage

Message of a failure the caller can do nothing about.

```csharp
public const string ServerErrorMessage = "The request could not be completed. Quote the trace identifier when you report this."
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/SqlErrorMapper.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L45)

## Methods

| Name | Description |
|---|---|
| [Map(SqlException, string)](#map-microsoft-data-sqlclient-sqlexception-system-string) | Maps a database exception. |
| [Map(int, byte, string, string)](#map-system-int32-system-byte-system-string-system-string) | Maps a database error. |

<a id="map-microsoft-data-sqlclient-sqlexception-system-string"></a>

### Map(SqlException, string)

Maps a database exception.

```csharp
public static ApiException Map(SqlException exception, string target)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `exception` | [SqlException](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlexception "Microsoft.Data.SqlClient.SqlException") | The exception. |
| `target` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |

**Returns:** [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") - The failure reported to the caller.

**Remarks**

An exception can carry several errors. The first decides the failure, and only its message can reach the caller: the joined message of the exception could carry the text of a later error, with the names of tables, columns and constraints.

Source: [Api/Execution/SqlErrorMapper.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L77)

<a id="map-system-int32-system-byte-system-string-system-string"></a>

### Map(int, byte, string, string)

Maps a database error.

```csharp
public static ApiException Map(int number, byte severity, string message, string target)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `number` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | Number of the error. |
| `severity` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte") | Severity of the error. |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Message of the error. |
| `target` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |

**Returns:** [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") - The failure reported to the caller. An error a procedure raises itself carries its message to the caller: a number from 50400 to 50599 sets the status to that number minus 50000, and any other number from 50000 is a bad request. A denied permission and a missing object are both reported as not found. A known error of the database is reported with a status, a code and a message of the API. The message of any other error stays in the log.

Source: [Api/Execution/SqlErrorMapper.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Execution/SqlErrorMapper.cs#L101)
