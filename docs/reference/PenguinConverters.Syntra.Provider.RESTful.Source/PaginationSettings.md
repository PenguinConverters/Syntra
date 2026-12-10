# PenguinConverters.Syntra.Provider.RESTful.Source.PaginationSettings class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/PaginationSettings.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L6)

How a collection response is continued past its first page.

```csharp
public class PaginationSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → PaginationSettings  

## Fields

| Name | Description |
|---|---|
| [DefaultMaximumPages](#defaultmaximumpages) | Pages a single retrieval is allowed to read before it is abandoned. A server that keeps answering with a next link it never retires would otherwise loop forever. |

<a id="defaultmaximumpages"></a>

### DefaultMaximumPages

Pages a single retrieval is allowed to read before it is abandoned. A server that keeps answering with a next link it never retires would otherwise loop forever.

```csharp
public const int DefaultMaximumPages = 100000
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/PaginationSettings.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L14)

## Properties

| Name | Description |
|---|---|
| [FirstPage](#firstpage) | Gets or sets the number the first page is addressed by, which is `0` for an API that counts pages from zero and `1` for one that counts from one. Defaults to `1`. |
| [MaximumPages](#maximumpages) | Gets or sets the pages a single retrieval is allowed to read. Defaults to `100000`. |
| [Mode](#mode) | Gets or sets how the next page is requested. Defaults to `None`. |
| [NextLinkPath](#nextlinkpath) | Gets or sets the path to the next page URL within the response, such as `@odata.nextLink` or `_links.next.0.href`. A relative URL is resolved against the request it came from. |
| [OffsetParameter](#offsetparameter) | Gets or sets the query parameter carrying the record offset. |
| [PageParameter](#pageparameter) | Gets or sets the query parameter carrying the page number. |
| [PageSize](#pagesize) | Gets or sets the number of records requested per page. It also decides when an offset-paged or number-paged collection is exhausted: a page shorter than this is the last one. Defaults to `0`, which sends no page size and reads a single page of an offset-paged or number-paged collection. |
| [PageSizeParameter](#pagesizeparameter) | Gets or sets the query parameter carrying the page size. |
| [TokenParameter](#tokenparameter) | Gets or sets the query parameter the continuation token is sent back under. |
| [TokenPath](#tokenpath) | Gets or sets the path to the continuation token within the response, such as `next_page_id`. |
| [TokenReplacesQuery](#tokenreplacesquery) | Gets or sets a value indicating whether the continuation token replaces the query of the next request rather than joining it. Defaults to `true`, because an API that issues a continuation token has already bound the original query to it and rejects the two together. |

<a id="firstpage"></a>

### FirstPage

Gets or sets the number the first page is addressed by, which is `0` for an API that counts pages from zero and `1` for one that counts from one. Defaults to `1`.

```csharp
public int FirstPage { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

0

Source: [Provider.RESTful/Source/PaginationSettings.cs line 88](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L88)

<a id="maximumpages"></a>

### MaximumPages

Gets or sets the pages a single retrieval is allowed to read. Defaults to `100000`.

```csharp
public int MaximumPages { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

1000

Source: [Provider.RESTful/Source/PaginationSettings.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L95)

<a id="mode"></a>

### Mode

Gets or sets how the next page is requested. Defaults to `None`.

```csharp
public PaginationMode Mode { get; set; }
```

**Type:** [PaginationMode](PaginationMode.md "PenguinConverters.Syntra.Provider.RESTful.Source.PaginationMode")

**Example**

NextLink

Source: [Provider.RESTful/Source/PaginationSettings.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L24)

<a id="nextlinkpath"></a>

### NextLinkPath

Gets or sets the path to the next page URL within the response, such as `@odata.nextLink` or `_links.next.0.href`. A relative URL is resolved against the request it came from.

```csharp
public string? NextLinkPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"@odata.nextLink"

Source: [Provider.RESTful/Source/PaginationSettings.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L32)

<a id="offsetparameter"></a>

### OffsetParameter

Gets or sets the query parameter carrying the record offset.

```csharp
public string? OffsetParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

offset

Source: [Provider.RESTful/Source/PaginationSettings.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L60)

<a id="pageparameter"></a>

### PageParameter

Gets or sets the query parameter carrying the page number.

```csharp
public string? PageParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

page

Source: [Provider.RESTful/Source/PaginationSettings.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L66)

<a id="pagesize"></a>

### PageSize

Gets or sets the number of records requested per page. It also decides when an offset-paged or number-paged collection is exhausted: a page shorter than this is the last one. Defaults to `0`, which sends no page size and reads a single page of an offset-paged or number-paged collection.

```csharp
public int PageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

500

Source: [Provider.RESTful/Source/PaginationSettings.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L81)

<a id="pagesizeparameter"></a>

### PageSizeParameter

Gets or sets the query parameter carrying the page size.

```csharp
public string? PageSizeParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

limit

Source: [Provider.RESTful/Source/PaginationSettings.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L72)

<a id="tokenparameter"></a>

### TokenParameter

Gets or sets the query parameter the continuation token is sent back under.

```csharp
public string? TokenParameter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

page\_id

Source: [Provider.RESTful/Source/PaginationSettings.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L45)

<a id="tokenpath"></a>

### TokenPath

Gets or sets the path to the continuation token within the response, such as `next_page_id`.

```csharp
public string? TokenPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

next\_page\_id

Source: [Provider.RESTful/Source/PaginationSettings.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L39)

<a id="tokenreplacesquery"></a>

### TokenReplacesQuery

Gets or sets a value indicating whether the continuation token replaces the query of the next request rather than joining it. Defaults to `true`, because an API that issues a continuation token has already bound the original query to it and rejects the two together.

```csharp
public bool TokenReplacesQuery { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

false

Source: [Provider.RESTful/Source/PaginationSettings.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationSettings.cs#L54)
