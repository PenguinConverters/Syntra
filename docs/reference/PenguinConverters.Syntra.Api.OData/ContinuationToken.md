# PenguinConverters.Syntra.Api.OData.ContinuationToken class

Namespace: [PenguinConverters.Syntra.Api.OData](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/OData/ContinuationToken.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L12)

The position a page continues from. It holds the position only: the filter, the ordering and the selection travel in the link beside it, so no state is kept between two pages.

```csharp
public sealed class ContinuationToken
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ContinuationToken  

## Constructors

| Name | Description |
|---|---|
| [ContinuationToken(bool, string, IReadOnlyList&lt;string&gt;, long?)](#ctor-system-boolean-system-string-system-collections-generic-ireadonlylist-system-string-system-nullable-system-int64) | Initializes a new instance of the [`ContinuationToken`](ContinuationToken.md) class. |

<a id="ctor-system-boolean-system-string-system-collections-generic-ireadonlylist-system-string-system-nullable-system-int64"></a>

### ContinuationToken(bool, string, IReadOnlyList&lt;string&gt;, long?)

Initializes a new instance of the [`ContinuationToken`](ContinuationToken.md) class.

```csharp
public ContinuationToken(bool backward, string signature, IReadOnlyList<string?>? values, long? skip)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `backward` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | Whether the page lies before the position rather than after it. |
| `signature` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Signature of the ordering the position belongs to. |
| `values` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;? | Values of the ordering columns of the row the page continues from, or `null` when the position is a number of rows. |
| `skip` | [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")? | Number of rows to pass over, or `null` when the position is a row. |

Source: [Api/OData/ContinuationToken.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L28)

## Properties

| Name | Description |
|---|---|
| [Backward](#backward) | Gets a value indicating whether the page lies before the position rather than after it. |
| [Signature](#signature) | Gets the signature of the ordering the position belongs to. |
| [Skip](#skip) | Gets the number of rows to pass over, or `null` when the position is a row. |
| [Values](#values) | Gets the values of the ordering columns of the row the page continues from, or `null` when the position is a number of rows. |

<a id="backward"></a>

### Backward

Gets a value indicating whether the page lies before the position rather than after it.

```csharp
public bool Backward { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Api/OData/ContinuationToken.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L43)

<a id="signature"></a>

### Signature

Gets the signature of the ordering the position belongs to.

```csharp
public string Signature { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/OData/ContinuationToken.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L48)

<a id="skip"></a>

### Skip

Gets the number of rows to pass over, or `null` when the position is a row.

```csharp
public long? Skip { get; }
```

**Type:** [long](https://learn.microsoft.com/dotnet/api/system.int64 "System.Int64")?

Source: [Api/OData/ContinuationToken.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L59)

<a id="values"></a>

### Values

Gets the values of the ordering columns of the row the page continues from, or `null` when the position is a number of rows.

```csharp
public IReadOnlyList<string?>? Values { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

Source: [Api/OData/ContinuationToken.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L54)

## Methods

| Name | Description |
|---|---|
| [Decode(string)](#decode-system-string) | Reads a token from the text carried in a link. |
| [Encode()](#encode) | Writes the token as the text carried in a link. |
| [Sign(IEnumerable&lt;SortColumn&gt;)](#sign-system-collections-generic-ienumerable-penguinconverters-syntra-api-odata-sortcolumn) | Computes the signature of an ordering. |

<a id="decode-system-string"></a>

### Decode(string)

Reads a token from the text carried in a link.

```csharp
public static ContinuationToken Decode(string text)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `text` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The token. |

**Returns:** [ContinuationToken](ContinuationToken.md "PenguinConverters.Syntra.Api.OData.ContinuationToken") - The token.

**Exceptions**

| Exception | Condition |
|---|---|
| [ApiException](../PenguinConverters.Syntra.Api/ApiException.md "PenguinConverters.Syntra.Api.ApiException") | The text is not a token. |

Source: [Api/OData/ContinuationToken.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L117)

<a id="encode"></a>

### Encode()

Writes the token as the text carried in a link.

```csharp
public string Encode()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The token.

Source: [Api/OData/ContinuationToken.cs line 82](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L82)

<a id="sign-system-collections-generic-ienumerable-penguinconverters-syntra-api-odata-sortcolumn"></a>

### Sign(IEnumerable&lt;SortColumn&gt;)

Computes the signature of an ordering.

```csharp
public static string Sign(IEnumerable<SortColumn> sort)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `sort` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn")&gt; | The ordering. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - A short text that differs when the columns or their directions differ.

Source: [Api/OData/ContinuationToken.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/OData/ContinuationToken.cs#L70)
