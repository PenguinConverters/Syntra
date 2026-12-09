# PenguinConverters.Syntra.ActiveDirectory.AttributeSchema record

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/AttributeSchema.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L68)

The definition of one attribute as the directory schema declares it.

```csharp
public sealed record AttributeSchema : IEquatable<AttributeSchema>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AttributeSchema  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[AttributeSchema](AttributeSchema.md "PenguinConverters.Syntra.ActiveDirectory.AttributeSchema")&gt;  

## Constructors

| Name | Description |
|---|---|
| [AttributeSchema(string, string, int, bool, AttributeType)](#ctor-system-string-system-string-system-int32-system-boolean-penguinconverters-syntra-activedirectory-attributetype) | The definition of one attribute as the directory schema declares it. |

<a id="ctor-system-string-system-string-system-int32-system-boolean-penguinconverters-syntra-activedirectory-attributetype"></a>

### AttributeSchema(string, string, int, bool, AttributeType)

The definition of one attribute as the directory schema declares it.

```csharp
public AttributeSchema(string Name, string AttributeSyntax, int OMSyntax, bool IsSingleValued, AttributeType Type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The LDAP display name of the attribute. |
| `AttributeSyntax` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The `attributeSyntax` object identifier. |
| `OMSyntax` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The `oMSyntax` number that refines the attribute syntax. |
| `IsSingleValued` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the schema allows the attribute one value only. |
| `Type` | [AttributeType](AttributeType.md "PenguinConverters.Syntra.ActiveDirectory.AttributeType") | The representation the syntax pair maps to. |

Source: [ActiveDirectory/AttributeSchema.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L68)

## Properties

| Name | Description |
|---|---|
| [AttributeSyntax](#attributesyntax) | The `attributeSyntax` object identifier. |
| [IsSingleValued](#issinglevalued) | Whether the schema allows the attribute one value only. |
| [Name](#name) | The LDAP display name of the attribute. |
| [OMSyntax](#omsyntax) | The `oMSyntax` number that refines the attribute syntax. |
| [Type](#type) | The representation the syntax pair maps to. |

<a id="attributesyntax"></a>

### AttributeSyntax

The `attributeSyntax` object identifier.

```csharp
public string AttributeSyntax { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/AttributeSchema.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L70)

<a id="issinglevalued"></a>

### IsSingleValued

Whether the schema allows the attribute one value only.

```csharp
public bool IsSingleValued { get; init; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/AttributeSchema.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L72)

<a id="name"></a>

### Name

The LDAP display name of the attribute.

```csharp
public string Name { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/AttributeSchema.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L69)

<a id="omsyntax"></a>

### OMSyntax

The `oMSyntax` number that refines the attribute syntax.

```csharp
public int OMSyntax { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/AttributeSchema.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L71)

<a id="type"></a>

### Type

The representation the syntax pair maps to.

```csharp
public AttributeType Type { get; init; }
```

**Type:** [AttributeType](AttributeType.md "PenguinConverters.Syntra.ActiveDirectory.AttributeType")

Source: [ActiveDirectory/AttributeSchema.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/AttributeSchema.cs#L73)
