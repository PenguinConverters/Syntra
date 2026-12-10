# PenguinConverters.Syntra.Consumer.AzureSQL.Target.Configuration class

Namespace: [PenguinConverters.Syntra.Consumer.AzureSQL.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.AzureSQL](../assemblies/PenguinConverters.Syntra.Consumer.AzureSQL.md)  
Source: [Consumer.AzureSQL/Target/Configuration.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L11)

Configuration settings for the Azure SQL consumer. Defines MSSQL destination parameters including connection, table schema, MERGE behavior, and parallel processing options.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Fields

| Name | Description |
|---|---|
| [DefaultBatchSize](#defaultbatchsize) | Default number of rows staged before each bulk copy and MERGE. |
| [DefaultCommandTimeoutSeconds](#defaultcommandtimeoutseconds) | Default SQL command timeout, in seconds. Bulk MERGE batches can be long-running. |
| [DefaultDeletedColumnName](#defaultdeletedcolumnname) | Default name of the soft-delete column when [`Configuration.HasDeletedColumn`](#hasdeletedcolumn) is set. |
| [DefaultMaxDegreeOfParallelism](#defaultmaxdegreeofparallelism) | Default maximum degree of parallelism for MERGE operations. |

<a id="defaultbatchsize"></a>

### DefaultBatchSize

Default number of rows staged before each bulk copy and MERGE.

```csharp
public const int DefaultBatchSize = 2000
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.AzureSQL/Target/Configuration.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L23)

<a id="defaultcommandtimeoutseconds"></a>

### DefaultCommandTimeoutSeconds

Default SQL command timeout, in seconds. Bulk MERGE batches can be long-running.

```csharp
public const int DefaultCommandTimeoutSeconds = 300
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.AzureSQL/Target/Configuration.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L28)

<a id="defaultdeletedcolumnname"></a>

### DefaultDeletedColumnName

Default name of the soft-delete column when [`Configuration.HasDeletedColumn`](#hasdeletedcolumn) is set.

```csharp
public const string DefaultDeletedColumnName = "Deleted"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.AzureSQL/Target/Configuration.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L33)

<a id="defaultmaxdegreeofparallelism"></a>

### DefaultMaxDegreeOfParallelism

Default maximum degree of parallelism for MERGE operations.

```csharp
public const int DefaultMaxDegreeOfParallelism = 4
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.AzureSQL/Target/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L18)

## Properties

| Name | Description |
|---|---|
| [BatchSize](#batchsize) | Gets or sets the number of rows staged before each bulk copy and MERGE. Defaults to `2000`. |
| [ColumnsToIgnore](#columnstoignore) | Gets or sets the columns that are never written, although the source may return a property of the same name. A column named after the table, which the database maintains itself, needs no entry: it is left alone unless it is stated under [`Configuration.PrimaryKeys`](#primarykeys) or [`Configuration.Properties`](#properties). |
| [CommandTimeoutSeconds](#commandtimeoutseconds) | Gets or sets the SQL command timeout in seconds. Defaults to `300`. |
| [ConnectionString](#connectionstring) | Gets or sets the SQL Server connection string. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [DeletedColumnName](#deletedcolumnname) | Gets or sets the name of the soft-delete column used when [`Configuration.HasDeletedColumn`](#hasdeletedcolumn) is set. Defaults to `Deleted`. |
| [DeletionConstraints](#deletionconstraints) | Gets or sets the column values a target row must carry to take part in reconciliation. Keys are target column names; a `null` value selects rows where the column is null. |
| [Delta](#delta) | Gets or sets a value indicating whether the run is a delta synchronization, as given by `Delta` at the root of the job configuration. Defaults to `false`. |
| [HasDeletedColumn](#hasdeletedcolumn) | Gets or sets a value indicating whether the target table has a soft-delete column, named by [`Configuration.DeletedColumnName`](#deletedcolumnname), instead of physical row deletion. Defaults to `false`. |
| [MaxDegreeOfParallelism](#maxdegreeofparallelism) | Gets or sets the maximum degree of parallelism for MERGE operations. Defaults to `4`. |
| [ObjectNamespace](#objectnamespace) | Gets or sets the name identifying the synchronization this consumer runs for, as given by `ObjectNamespace` at the root of the job configuration. |
| [PrimaryKeys](#primarykeys) | Gets or sets the primary key columns used for MERGE matching, each with the value it takes. This is the short form of stating a key under [`Configuration.Properties`](#properties). |
| [Properties](#properties) | Gets or sets the columns whose value is not simply the source property of the same name, keyed by column name. Every other writable column of the table is filled from the source property named like it and needs no entry. |
| [ReconcileDeletions](#reconciledeletions) | Gets or sets a value indicating whether a full synchronization removes the target rows whose key the source no longer returns. Defaults to `false`. |
| [SaveDeltaStateOnErrors](#savedeltastateonerrors) | Gets or sets a value indicating whether the delta state of a run that reported errors is stored for the next run. Defaults to `false`: a run with errors keeps the state it started from, so the next delta run reads the same changes again. |
| [ShadowColumn](#shadowcolumn) | Gets or sets a value indicating whether a shadow column is used to store a JSON snapshot of the source entity for audit purposes. Defaults to `false`. |
| [TableName](#tablename) | Gets or sets the destination table name. |
| [Thresholds](#thresholds) | Gets or sets the limits on how many rows one reconciliation may remove. Keys are `DeletePercent`, the largest share of the rows in scope in percent (0 to 100, default `10`), and `DeleteCount`, the largest number of rows; when both apply the stricter one decides. |

<a id="batchsize"></a>

### BatchSize

Gets or sets the number of rows staged before each bulk copy and MERGE. Defaults to `2000`.

```csharp
public int BatchSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Remarks**

A batch locks the target rows it reads until its `MERGE` completes. Above roughly 3,000 rows the server replaces those row locks with one exclusive lock on the whole table for the duration of the batch, which blocks every other writer of the table and, unless the database uses row versioning, its readers. Batches below that size lock only the rows they write. A larger value suits a table with a single writer and readers on row versioning, or a table whose lock escalation is disabled.

**Example**

2000

Source: [Consumer.AzureSQL/Target/Configuration.cs line 183](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L183)

<a id="columnstoignore"></a>

### ColumnsToIgnore

Gets or sets the columns that are never written, although the source may return a property of the same name. A column named after the table, which the database maintains itself, needs no entry: it is left alone unless it is stated under [`Configuration.PrimaryKeys`](#primarykeys) or [`Configuration.Properties`](#properties).

```csharp
public List<string>? ColumnsToIgnore { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

\[ thumbnailPhoto, userCertificate \]

Source: [Consumer.AzureSQL/Target/Configuration.cs line 93](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L93)

<a id="commandtimeoutseconds"></a>

### CommandTimeoutSeconds

Gets or sets the SQL command timeout in seconds. Defaults to `300`.

```csharp
public int CommandTimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

600

Source: [Consumer.AzureSQL/Target/Configuration.cs line 189](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L189)

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the SQL Server connection string. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ConnectionString { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "Server=sql.contoso.com;Database=Syntra;Integrated Security=true;Encrypt=true", Protected: false }

Source: [Consumer.AzureSQL/Target/Configuration.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L44)

<a id="deletedcolumnname"></a>

### DeletedColumnName

Gets or sets the name of the soft-delete column used when [`Configuration.HasDeletedColumn`](#hasdeletedcolumn) is set. Defaults to `Deleted`.

```csharp
public string DeletedColumnName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

ADUserDeleted

Source: [Consumer.AzureSQL/Target/Configuration.cs line 209](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L209)

<a id="deletionconstraints"></a>

### DeletionConstraints

Gets or sets the column values a target row must carry to take part in reconciliation. Keys are target column names; a `null` value selects rows where the column is null.

```csharp
public Dictionary<string, string?>? DeletionConstraints { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

**Remarks**

Required when several synchronizations write the same table: each one names the values that mark its own rows, so that it never removes the rows of another.

**Example**

{ ADUserDomainFQDN: contoso.com }

Source: [Consumer.AzureSQL/Target/Configuration.cs line 128](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L128)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether the run is a delta synchronization, as given by `Delta` at the root of the job configuration. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

A delta synchronization returns only what changed, so the keys it does not return say nothing about what was deleted and no reconciliation takes place.

**Example**

true

Source: [Consumer.AzureSQL/Target/Configuration.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L117)

<a id="hasdeletedcolumn"></a>

### HasDeletedColumn

Gets or sets a value indicating whether the target table has a soft-delete column, named by [`Configuration.DeletedColumnName`](#deletedcolumnname), instead of physical row deletion. Defaults to `false`.

```csharp
public bool HasDeletedColumn { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

When set, an entity the source reports as deleted is staged like any other row with [`Configuration.DeletedColumnName`](#deletedcolumnname) stamped, and the MERGE applies it as an UPDATE. No separate delete staging table is created.

**Example**

true

Source: [Consumer.AzureSQL/Target/Configuration.cs line 202](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L202)

<a id="maxdegreeofparallelism"></a>

### MaxDegreeOfParallelism

Gets or sets the maximum degree of parallelism for MERGE operations. Defaults to `4`.

```csharp
public int MaxDegreeOfParallelism { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Remarks**

No longer used by this consumer. Writes go through a session-scoped temporary staging table, which requires a single connection held open for the run, and `SqlConnection` is not thread-safe. Parallelism previously served to hide per-row round-trip latency; bulk loading removes the per-row round-trip, so there is nothing left to hide. Retained so existing configuration files continue to bind. Use [`Configuration.BatchSize`](#batchsize) to tune throughput.

**Example**

4

Source: [Consumer.AzureSQL/Target/Configuration.cs line 168](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L168)

<a id="objectnamespace"></a>

### ObjectNamespace

Gets or sets the name identifying the synchronization this consumer runs for, as given by `ObjectNamespace` at the root of the job configuration.

```csharp
public string? ObjectNamespace { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Remarks**

The staging table is named after this value. The host supplies it and guarantees that only one run carrying a given name is active at a time. When it is empty the staging table is named after [`Configuration.TableName`](#tablename).

**Example**

ActiveDirectory.ADUser

Source: [Consumer.AzureSQL/Target/Configuration.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L62)

<a id="primarykeys"></a>

### PrimaryKeys

Gets or sets the primary key columns used for MERGE matching, each with the value it takes. This is the short form of stating a key under [`Configuration.Properties`](#properties).

```csharp
public Dictionary<string, string?>? PrimaryKeys { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

**Remarks**

Nothing written takes the source property named like the column. `<%name%>` takes another property, or a setting of the source written as `<%Source:Name%>`. A text with placeholders in it is composed from them. Any other text is a constant, and a constant marks the rows this synchronization owns: only rows carrying it are considered by reconciliation.

**Example**

{ objectGUID: , ADUserDomainFQDN: "&lt;%Source:ServerName%&gt;" }

Source: [Consumer.AzureSQL/Target/Configuration.cs line 76](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L76)

<a id="properties"></a>

### Properties

Gets or sets the columns whose value is not simply the source property of the same name, keyed by column name. Every other writable column of the table is filled from the source property named like it and needs no entry.

```csharp
public Dictionary<string, PropertyDefinition?>? Properties { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [PropertyDefinition](PropertyDefinition.md "PenguinConverters.Syntra.Consumer.AzureSQL.Target.PropertyDefinition")?&gt;?

**Example**

{ mail: { Value: "&lt;%proxyMail%&gt;" } }

Source: [Consumer.AzureSQL/Target/Configuration.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L84)

<a id="reconciledeletions"></a>

### ReconcileDeletions

Gets or sets a value indicating whether a full synchronization removes the target rows whose key the source no longer returns. Defaults to `false`.

```csharp
public bool ReconcileDeletions { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

Applies only when [`Configuration.Delta`](#delta) is `false`, the source stream was read to its end and no error was recorded. The rows are deleted, or stamped in the soft-delete column when [`Configuration.HasDeletedColumn`](#hasdeletedcolumn) is set. [`Configuration.DeletionConstraints`](#deletionconstraints) limits which rows are considered and [`Configuration.Thresholds`](#thresholds) limits how many may be removed.

**Example**

true

Source: [Consumer.AzureSQL/Target/Configuration.cs line 106](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L106)

<a id="savedeltastateonerrors"></a>

### SaveDeltaStateOnErrors

Gets or sets a value indicating whether the delta state of a run that reported errors is stored for the next run. Defaults to `false`: a run with errors keeps the state it started from, so the next delta run reads the same changes again.

```csharp
public bool SaveDeltaStateOnErrors { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

The host reads this setting, not the connector. When it is on, a row that failed to be written is not read again by the next delta run. A state the source withdrew because its own read failed, and the state of a run that stopped with an exception, are never stored.

**Example**

false

Source: [Consumer.AzureSQL/Target/Configuration.cs line 152](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L152)

<a id="shadowcolumn"></a>

### ShadowColumn

Gets or sets a value indicating whether a shadow column is used to store a JSON snapshot of the source entity for audit purposes. Defaults to `false`.

```csharp
public bool ShadowColumn { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.AzureSQL/Target/Configuration.cs line 217](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L217)

<a id="tablename"></a>

### TableName

Gets or sets the destination table name.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

ADUser

Source: [Consumer.AzureSQL/Target/Configuration.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L50)

<a id="thresholds"></a>

### Thresholds

Gets or sets the limits on how many rows one reconciliation may remove. Keys are `DeletePercent`, the largest share of the rows in scope in percent (0 to 100, default `10`), and `DeleteCount`, the largest number of rows; when both apply the stricter one decides.

```csharp
public Dictionary<string, int>? Thresholds { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt;?

**Remarks**

When a reconciliation would remove more, none is removed and the run is recorded as failed.

**Example**

{ DeletePercent: 10 }

Source: [Consumer.AzureSQL/Target/Configuration.cs line 139](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.AzureSQL/Target/Configuration.cs#L139)
