# PenguinConverters.Syntra.Provider.RESTful.Source.RestPage record

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/RestPage.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/RestPage.cs#L16)

A single page of a REST collection response.

```csharp
public sealed record RestPage : IEquatable<RestPage>
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → RestPage  
Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[RestPage](RestPage.md "PenguinConverters.Syntra.Provider.RESTful.Source.RestPage")&gt;  

## Constructors

| Name | Description |
|---|---|
| [RestPage(IReadOnlyList&lt;QuickDictionary&gt;, string, string)](#ctor-system-collections-generic-ireadonlylist-penguinconverters-syntra-core-types-quickdictionary-system-string-system-string) | A single page of a REST collection response. |

<a id="ctor-system-collections-generic-ireadonlylist-penguinconverters-syntra-core-types-quickdictionary-system-string-system-string"></a>

### RestPage(IReadOnlyList&lt;QuickDictionary&gt;, string, string)

A single page of a REST collection response.

```csharp
public RestPage(IReadOnlyList<QuickDictionary> Entries, string? NextLink, string? NextToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `Entries` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt; | The objects the page carries, one property bag each. |
| `NextLink` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The URL of the following page as the response stated it, absolute or relative, or `null` when the response carried none. |
| `NextToken` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The continuation token the response carried, or `null` when it carried none. |

Source: [Provider.RESTful/Source/RestPage.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/RestPage.cs#L16)

## Properties

| Name | Description |
|---|---|
| [Entries](#entries) | The objects the page carries, one property bag each. |
| [NextLink](#nextlink) | The URL of the following page as the response stated it, absolute or relative, or `null` when the response carried none. |
| [NextToken](#nexttoken) | The continuation token the response carried, or `null` when it carried none. |

<a id="entries"></a>

### Entries

The objects the page carries, one property bag each.

```csharp
public IReadOnlyList<QuickDictionary> Entries { get; init; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary")&gt;

Source: [Provider.RESTful/Source/RestPage.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/RestPage.cs#L17)

<a id="nextlink"></a>

### NextLink

The URL of the following page as the response stated it, absolute or relative, or `null` when the response carried none.

```csharp
public string? NextLink { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.RESTful/Source/RestPage.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/RestPage.cs#L18)

<a id="nexttoken"></a>

### NextToken

The continuation token the response carried, or `null` when it carried none.

```csharp
public string? NextToken { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.RESTful/Source/RestPage.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/RestPage.cs#L19)
