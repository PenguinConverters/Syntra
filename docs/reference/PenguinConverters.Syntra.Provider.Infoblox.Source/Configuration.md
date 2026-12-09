# PenguinConverters.Syntra.Provider.Infoblox.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Infoblox.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Infoblox](../assemblies/PenguinConverters.Syntra.Provider.Infoblox.md)  
Source: [Provider.Infoblox/Source/Configuration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L20)

Configuration for the Infoblox source provider.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

The WAPI returns a bare array by default and has to be asked for the envelope that carries a continuation token, which is what `_return_as_object` and `_paging` do. Those, the page size and the field projection are all query parameters, so the whole connector is these defaults.

`_ref` is the object reference every WAPI record carries. It names the record, so it is the identity - but the WAPI rejects a request that asks for it in `_return_fields`, because it is returned whether or not it was asked for. Naming it as the identity and withholding it from the projection at the same time is what these two settings do together.

## Constructors

| Name | Description |
|---|---|
| [Configuration()](#ctor) | Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the WAPI needs. Every one of them may be overridden by the configuration file. |

<a id="ctor"></a>

### Configuration()

Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the WAPI needs. Every one of them may be overridden by the configuration file.

```csharp
public Configuration()
```

Source: [Provider.Infoblox/Source/Configuration.cs line 77](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L77)

## Fields

| Name | Description |
|---|---|
| [DefaultIdentityProperty](#defaultidentityproperty) | Object reference every WAPI record carries, which names it. |
| [DefaultPageSize](#defaultpagesize) | Records requested per page. |
| [DefaultPropertiesParameter](#defaultpropertiesparameter) | Query parameter the field projection is sent under. |
| [DefaultResultPath](#defaultresultpath) | Path to the collection within the response envelope. |
| [DefaultTokenParameter](#defaulttokenparameter) | Query parameter the continuation token is sent back under. |
| [DefaultTokenPath](#defaulttokenpath) | Path to the continuation token within the response envelope. |
| [MaxResultsParameter](#maxresultsparameter) | Query parameter carrying the page size. |
| [PagingParameter](#pagingparameter) | Query parameter switching paging on. |
| [ReturnAsObjectParameter](#returnasobjectparameter) | Query parameter asking for the response envelope rather than a bare array. |

<a id="defaultidentityproperty"></a>

### DefaultIdentityProperty

Object reference every WAPI record carries, which names it.

```csharp
public const string DefaultIdentityProperty = "_ref"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L32)

<a id="defaultpagesize"></a>

### DefaultPageSize

Records requested per page.

```csharp
public const int DefaultPageSize = 1000
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.Infoblox/Source/Configuration.cs line 67](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L67)

<a id="defaultpropertiesparameter"></a>

### DefaultPropertiesParameter

Query parameter the field projection is sent under.

```csharp
public const string DefaultPropertiesParameter = "_return_fields"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L37)

<a id="defaultresultpath"></a>

### DefaultResultPath

Path to the collection within the response envelope.

```csharp
public const string DefaultResultPath = "result"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L27)

<a id="defaulttokenparameter"></a>

### DefaultTokenParameter

Query parameter the continuation token is sent back under.

```csharp
public const string DefaultTokenParameter = "_page_id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 62](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L62)

<a id="defaulttokenpath"></a>

### DefaultTokenPath

Path to the continuation token within the response envelope.

```csharp
public const string DefaultTokenPath = "next_page_id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 57](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L57)

<a id="maxresultsparameter"></a>

### MaxResultsParameter

Query parameter carrying the page size.

```csharp
public const string MaxResultsParameter = "_max_results"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L52)

<a id="pagingparameter"></a>

### PagingParameter

Query parameter switching paging on.

```csharp
public const string PagingParameter = "_paging"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L47)

<a id="returnasobjectparameter"></a>

### ReturnAsObjectParameter

Query parameter asking for the response envelope rather than a bare array.

```csharp
public const string ReturnAsObjectParameter = "_return_as_object"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Infoblox/Source/Configuration.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L42)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |

<a id="applydefaults"></a>

### ApplyDefaults()

Re-applies this connector's defaults after a configuration file has been deserialized over it.

```csharp
public override void ApplyDefaults()
```

Overrides: [`Configuration.ApplyDefaults`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#applydefaults)

**Remarks**

A deserializer fills an object it is given rather than merging into one, so a nested section a configuration file mentions arrives whole and replaces what the constructor put there. A file naming nothing but a username and a password under [`Configuration.Authentication`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#authentication) would therefore also silently discard the authentication mode the connector defaults to, and its requests would go out anonymous.

A derived configuration overrides this to restore the defaults of any nested section it sets, filling in only what is still unset so that a configured value always wins. It runs once, after deserialization, whichever serializer the host uses.

Source: [Provider.Infoblox/Source/Configuration.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Infoblox/Source/Configuration.cs#L87)
