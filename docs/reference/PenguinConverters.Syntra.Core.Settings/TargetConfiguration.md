# PenguinConverters.Syntra.Core.Settings.TargetConfiguration class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/TargetConfiguration.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L8)

Configuration for a destination connector (consumer).

```csharp
public class TargetConfiguration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → TargetConfiguration  

## Properties

| Name | Description |
|---|---|
| [Columns](#columns) | Gets or sets the list of column/property names to write. |
| [ConnectionString](#connectionstring) | Gets or sets the connection string for the target system. May be a Keyra-protected value; disclose it with the pipeline's decryptor. |
| [Delta](#delta) | Gets or sets a value indicating whether the target is written by a delta synchronization. |
| [ObjectNamespace](#objectnamespace) | Gets or sets the name identifying the synchronization this target is written for. |
| [PrimaryKeys](#primarykeys) | Gets or sets the primary key columns used for entity identification. |
| [TableName](#tablename) | Gets or sets the target table or object name. |
| [Type](#type) | Gets or sets the assembly name of the consumer connector to load dynamically. |

<a id="columns"></a>

### Columns

Gets or sets the list of column/property names to write.

```csharp
public List<string> Columns { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Core/Settings/TargetConfiguration.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L49)

<a id="connectionstring"></a>

### ConnectionString

Gets or sets the connection string for the target system. May be a Keyra-protected value; disclose it with the pipeline's decryptor.

```csharp
public Secret? ConnectionString { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

Source: [Core/Settings/TargetConfiguration.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L44)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether the target is written by a delta synchronization.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

Carries [`Configuration.Delta`](Configuration.md#delta) to the consumer. The pipeline fills it in before the consumer is built.

Source: [Core/Settings/TargetConfiguration.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L38)

<a id="objectnamespace"></a>

### ObjectNamespace

Gets or sets the name identifying the synchronization this target is written for.

```csharp
public string? ObjectNamespace { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Remarks**

Carries [`Configuration.ObjectNamespace`](Configuration.md#objectnamespace) to the consumer. The pipeline fills it in before the consumer is built when the target section does not set it.

Source: [Core/Settings/TargetConfiguration.cs line 29](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L29)

<a id="primarykeys"></a>

### PrimaryKeys

Gets or sets the primary key columns used for entity identification.

```csharp
public List<string> PrimaryKeys { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [Core/Settings/TargetConfiguration.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L54)

<a id="tablename"></a>

### TableName

Gets or sets the target table or object name.

```csharp
public string? TableName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Core/Settings/TargetConfiguration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L20)

<a id="type"></a>

### Type

Gets or sets the assembly name of the consumer connector to load dynamically.

```csharp
public string Type { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Core/Settings/TargetConfiguration.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/TargetConfiguration.cs#L15)
