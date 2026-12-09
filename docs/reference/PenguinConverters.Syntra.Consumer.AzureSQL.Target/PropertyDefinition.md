# PenguinConverters.Syntra.Consumer.AzureSQL.Target.PropertyDefinition class

Namespace: [PenguinConverters.Syntra.Consumer.AzureSQL.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.AzureSQL](../assemblies/PenguinConverters.Syntra.Consumer.AzureSQL.md)  
Source: [Consumer.AzureSQL/Target/Configuration.cs line 212](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Target/Configuration.cs#L212)

States where one column of the target table takes its value from.

```csharp
public class PropertyDefinition
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PropertyDefinition  

## Properties

| Name | Description |
|---|---|
| [PrimaryKey](#primarykey) | Gets or sets a value indicating whether the column is part of the primary key. Defaults to `false`. |
| [Value](#value) | Gets or sets the value of the column: nothing for the source property named like the column, `<%name%>` for another property or a setting, a text with placeholders to compose one, or any other text as a constant. |

<a id="primarykey"></a>

### PrimaryKey

Gets or sets a value indicating whether the column is part of the primary key. Defaults to `false`.

```csharp
public bool PrimaryKey { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.AzureSQL/Target/Configuration.cs line 229](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Target/Configuration.cs#L229)

<a id="value"></a>

### Value

Gets or sets the value of the column: nothing for the source property named like the column, `<%name%>` for another property or a setting, a text with placeholders to compose one, or any other text as a constant.

```csharp
public string? Value { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"&lt;%proxyMail%&gt;"

Source: [Consumer.AzureSQL/Target/Configuration.cs line 222](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.AzureSQL/Target/Configuration.cs#L222)
