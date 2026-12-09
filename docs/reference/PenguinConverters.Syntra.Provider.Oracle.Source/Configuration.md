# PenguinConverters.Syntra.Provider.Oracle.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Oracle.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md)  
Source: [Provider.Oracle/Source/Configuration.cs line 9](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L9)

Configuration settings for the Oracle source provider: the connection, the table or view that is read, and the columns that drive delta synchronization and deletion.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Fields

| Name | Description |
|---|---|
| [DefaultClause](#defaultclause) | The condition used when [`Configuration.Clause`](#clause) is not set: every row. |

<a id="defaultclause"></a>

### DefaultClause

The condition used when [`Configuration.Clause`](#clause) is not set: every row.

```csharp
public const string DefaultClause = "1=1"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Oracle/Source/Configuration.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L16)

## Properties

| Name | Description |
|---|---|
| [Clause](#clause) | Gets or sets the condition of the `WHERE` clause. `<%OffsetColumn%>` stands for the name of [`Configuration.OffsetColumn`](#offsetcolumn) as configured, which the condition quotes where it needs to, and `<%Metadata%>` for a bind variable holding the offset of the previous run, `NULL` when there is none. A delta run whose condition does not name `<%Metadata%>` reads the rows whose offset column is greater than that offset. Defaults to `1=1`. |
| [CommandTimeoutSeconds](#commandtimeoutseconds) | Gets or sets the number of seconds the query may run before it is cancelled; `0` waits without limit. Defaults to `0`. |
| [ConnectionString](#connectionstring) | Gets or sets the Oracle connection string. It may carry `User Id` and `Password` itself, or leave them to [`Configuration.Username`](#username) and [`Configuration.Password`](#password). |
| [DeletedColumn](#deletedcolumn) | Gets or sets the column that marks a row as deleted. A row with a value in it is delivered as deleted, a row without as updated. |
| [Delta](#delta) | Gets or sets a value indicating whether the run is a delta synchronization. The host sets it from the `Delta` setting of the job. Defaults to `false`. |
| [OffsetColumn](#offsetcolumn) | Gets or sets the column whose highest value marks how far a run has read, such as a modification time or a change number. A run stores the highest value it read; a delta run reads only the rows above the value the previous run stored. |
| [Password](#password) | Gets or sets the password of [`Configuration.Username`](#username). |
| [TableName](#tablename) | Gets or sets the table or view that is read, written as Oracle reads it: an unquoted name is upper-cased by the database, a quoted one is taken as written. |
| [Username](#username) | Gets or sets the database user the connection signs in as. Sent as a credential beside the connection string, so it never becomes part of it. Requires [`Configuration.Password`](#password). |

<a id="clause"></a>

### Clause

Gets or sets the condition of the `WHERE` clause. `<%OffsetColumn%>` stands for the name of [`Configuration.OffsetColumn`](#offsetcolumn) as configured, which the condition quotes where it needs to, and `<%Metadata%>` for a bind variable holding the offset of the previous run, `NULL` when there is none. A delta run whose condition does not name `<%Metadata%>` reads the rows whose offset column is greater than that offset. Defaults to `1=1`.

```csharp
public string Clause { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"STATUS = 'A'"

Source: [Provider.Oracle/Source/Configuration.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L73)

<a id="commandtimeoutseconds"></a>

### CommandTimeoutSeconds

Gets or sets the number of seconds the query may run before it is cancelled; `0` waits without limit. Defaults to `0`.

```csharp
public int CommandTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

600

Source: [Provider.Oracle/Source/Configuration.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L87)

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the Oracle connection string. It may carry `User Id` and `Password` itself, or leave them to [`Configuration.Username`](#username) and [`Configuration.Password`](#password).

```csharp
public Secret? ConnectionString { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.example.com)(PORT=1521))(CONNECT\_DATA=(SERVICE\_NAME=ORCLPDB1)))", Protected: false }

Source: [Provider.Oracle/Source/Configuration.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L27)

<a id="deletedcolumn"></a>

### DeletedColumn

Gets or sets the column that marks a row as deleted. A row with a value in it is delivered as deleted, a row without as updated.

```csharp
public string? DeletedColumn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

DELETED\_AT

Source: [Provider.Oracle/Source/Configuration.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L62)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether the run is a delta synchronization. The host sets it from the `Delta` setting of the job. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.Oracle/Source/Configuration.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L80)

<a id="offsetcolumn"></a>

### OffsetColumn

Gets or sets the column whose highest value marks how far a run has read, such as a modification time or a change number. A run stores the highest value it read; a delta run reads only the rows above the value the previous run stored.

```csharp
public string? OffsetColumn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

MODIFIED

Source: [Provider.Oracle/Source/Configuration.cs line 55](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L55)

<a id="password"></a>

### Password

Gets or sets the password of [`Configuration.Username`](#username).

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.Oracle/Source/Configuration.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L40)

<a id="tablename"></a>

### TableName

Gets or sets the table or view that is read, written as Oracle reads it: an unquoted name is upper-cased by the database, a quoted one is taken as written.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

HR.EMPLOYEES

Source: [Provider.Oracle/Source/Configuration.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L47)

<a id="username"></a>

### Username

Gets or sets the database user the connection signs in as. Sent as a credential beside the connection string, so it never becomes part of it. Requires [`Configuration.Password`](#password).

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "SYNTRA\_READER", Protected: false }

Source: [Provider.Oracle/Source/Configuration.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Source/Configuration.cs#L34)
