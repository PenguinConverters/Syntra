# PenguinConverters.Syntra.Core.Settings.SourceConfiguration class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/SourceConfiguration.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L8)

Configuration for a source connector (provider).

```csharp
public class SourceConfiguration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SourceConfiguration  

## Properties

| Name | Description |
|---|---|
| [Columns](#columns) | Gets or sets the list of column/property names to retrieve. |
| [ConnectionString](#connectionstring) | Gets or sets the connection string for the source system. May be a Keyra-protected value; disclose it with the pipeline's decryptor. |
| [PrimaryKeys](#primarykeys) | Gets or sets the primary key columns used for entity identification. |
| [TableName](#tablename) | Gets or sets the source table or object name. |
| [Type](#type) | Gets or sets the assembly name of the provider connector to load dynamically. |

<a id="columns"></a>

### Columns

Gets or sets the list of column/property names to retrieve.

```csharp
public List<string> Columns { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Core/Settings/SourceConfiguration.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L31)

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the connection string for the source system. May be a Keyra-protected value; disclose it with the pipeline's decryptor.

```csharp
public Secret? ConnectionString { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

Source: [Core/Settings/SourceConfiguration.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L26)

<a id="primarykeys"></a>

### PrimaryKeys

Gets or sets the primary key columns used for entity identification.

```csharp
public List<string> PrimaryKeys { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Core/Settings/SourceConfiguration.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L36)

<a id="tablename"></a>

### TableName

Gets or sets the source table or object name.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Settings/SourceConfiguration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L20)

<a id="type"></a>

### Type

Gets or sets the assembly name of the provider connector to load dynamically.

```csharp
public string Type { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/SourceConfiguration.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Settings/SourceConfiguration.cs#L15)
