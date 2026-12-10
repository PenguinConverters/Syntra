# PenguinConverters.Syntra.Api.Catalog.ExtendedProperty class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/ExtendedProperty.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L6)

Names of the extended properties that describe a database object to the API.

```csharp
public static class ExtendedProperty
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ExtendedProperty  

## Fields

| Name | Description |
|---|---|
| [Description](#description) | Description of an object, a column or a parameter. |
| [DisplayName](#displayname) | Name an object, a column or a parameter is shown under. |
| [Key](#key) | Comma-separated names of the columns that identify a row of a view or a function. |
| [Method](#method) | HTTP method a stored procedure answers to. |
| [Pattern](#pattern) | Regular expression a value of a column or a parameter has to match. |
| [Required](#required) | States, with `1` or `true`, that a parameter has to be supplied. |

<a id="description"></a>

### Description

Description of an object, a column or a parameter.

```csharp
public const string Description = "MS_Description"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L13)

<a id="displayname"></a>

### DisplayName

Name an object, a column or a parameter is shown under.

```csharp
public const string DisplayName = "Syntra.DisplayName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L18)

<a id="key"></a>

### Key

Comma-separated names of the columns that identify a row of a view or a function.

```csharp
public const string Key = "Syntra.Key"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L28)

<a id="method"></a>

### Method

HTTP method a stored procedure answers to.

```csharp
public const string Method = "Syntra.Method"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L33)

<a id="pattern"></a>

### Pattern

Regular expression a value of a column or a parameter has to match.

```csharp
public const string Pattern = "Syntra.Pattern"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L23)

<a id="required"></a>

### Required

States, with `1` or `true`, that a parameter has to be supplied.

```csharp
public const string Required = "Syntra.Required"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Catalog/ExtendedProperty.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/ExtendedProperty.cs#L38)
