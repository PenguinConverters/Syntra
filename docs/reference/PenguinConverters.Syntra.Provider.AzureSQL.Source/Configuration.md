# PenguinConverters.Syntra.Provider.AzureSQL.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.AzureSQL.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.AzureSQL](../assemblies/PenguinConverters.Syntra.Provider.AzureSQL.md)  
Source: [Provider.AzureSQL/Source/Configuration.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureSQL/Source/Configuration.cs#L10)

Configuration settings for the Azure SQL source provider. Defines SQL connection parameters and offset-based delta synchronization settings.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Properties

| Name | Description |
|---|---|
| [ConnectionString](#connectionstring) | Gets or sets the SQL Server connection string. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [OffsetColumn](#offsetcolumn) | Gets or sets the column name used for offset-based delta synchronization. Typically a datetime column such as `ModifiedDate` or `LastUpdated`. |
| [TableName](#tablename) | Gets or sets the name of the source table or view to query. |
| [WhereClause](#whereclause) | Gets or sets an optional WHERE clause appended to the base query. Applied during both full and delta synchronization. |

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the SQL Server connection string. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? ConnectionString { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "Server=sql.contoso.com;Database=Syntra;Integrated Security=true;Encrypt=true", Protected: false }

Source: [Provider.AzureSQL/Source/Configuration.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureSQL/Source/Configuration.cs#L19)

<a id="offsetcolumn"></a>

### OffsetColumn

Gets or sets the column name used for offset-based delta synchronization. Typically a datetime column such as `ModifiedDate` or `LastUpdated`.

```csharp
public string? OffsetColumn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

ModifiedDate

Source: [Provider.AzureSQL/Source/Configuration.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureSQL/Source/Configuration.cs#L32)

<a id="tablename"></a>

### TableName

Gets or sets the name of the source table or view to query.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

dbo.Employee

Source: [Provider.AzureSQL/Source/Configuration.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureSQL/Source/Configuration.cs#L25)

<a id="whereclause"></a>

### WhereClause

Gets or sets an optional WHERE clause appended to the base query. Applied during both full and delta synchronization.

```csharp
public string? WhereClause { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"Active = 1"

Source: [Provider.AzureSQL/Source/Configuration.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.AzureSQL/Source/Configuration.cs#L39)
