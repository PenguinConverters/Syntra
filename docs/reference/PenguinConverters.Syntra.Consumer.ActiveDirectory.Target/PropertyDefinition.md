# PenguinConverters.Syntra.Consumer.ActiveDirectory.Target.PropertyDefinition class

Namespace: [PenguinConverters.Syntra.Consumer.ActiveDirectory.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Consumer.ActiveDirectory.md)  
Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 247](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L247)

Defines a target AD attribute and its mapping from source entities.

```csharp
public class PropertyDefinition
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PropertyDefinition  

## Properties

| Name | Description |
|---|---|
| [Array](#array) | Gets or sets a value indicating whether this is a multi-valued attribute. Defaults to `false`. |
| [Guid](#guid) | Gets or sets a value indicating whether the value is a GUID, written and searched in its 16-byte binary form. Defaults to `false`. |
| [Immutable](#immutable) | Gets or sets a value indicating whether the attribute is written only when the object is created and left alone afterwards. Defaults to `false`. |
| [Name](#name) | Gets or sets the AD attribute name. Left unset, the key the definition is configured under is the attribute name. |
| [PrimaryKey](#primarykey) | Gets or sets a value indicating whether the attribute identifies the object. Every single-valued primary key becomes part of the filter an existing object is found with. A multi-valued primary key makes each source entity one value of that attribute, such as one member of a group. Defaults to `false`. |
| [Value](#value) | Gets or sets the value template, which may include placeholders like `<%sourceProperty%>`. Without a template the source property named like the attribute is written. |

<a id="array"></a>

### Array

Gets or sets a value indicating whether this is a multi-valued attribute. Defaults to `false`.

```csharp
public bool Array { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 280](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L280)

<a id="guid"></a>

### Guid

Gets or sets a value indicating whether the value is a GUID, written and searched in its 16-byte binary form. Defaults to `false`.

```csharp
public bool Guid { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 294](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L294)

<a id="immutable"></a>

### Immutable

Gets or sets a value indicating whether the attribute is written only when the object is created and left alone afterwards. Defaults to `false`.

```csharp
public bool Immutable { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 287](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L287)

<a id="name"></a>

### Name

Gets or sets the AD attribute name. Left unset, the key the definition is configured under is the attribute name.

```csharp
public string? Name { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

sAMAccountName

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 256](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L256)

<a id="primarykey"></a>

### PrimaryKey

Gets or sets a value indicating whether the attribute identifies the object. Every single-valued primary key becomes part of the filter an existing object is found with. A multi-valued primary key makes each source entity one value of that attribute, such as one member of a group. Defaults to `false`.

```csharp
public bool PrimaryKey { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 273](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L273)

<a id="value"></a>

### Value

Gets or sets the value template, which may include placeholders like `<%sourceProperty%>`. Without a template the source property named like the attribute is written.

```csharp
public string? Value { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"&lt;%mailNickname%&gt;"

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 264](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Target/Configuration.cs#L264)
